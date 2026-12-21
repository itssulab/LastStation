using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastStation
{
    public struct RouteEvalResult
    {
        public bool canLaunch;
        public string blockReasonKo;
        public string blockReasonEn;
        public int fuelCost;
        public int partsCost;
        public int unopenedCount;
        public bool includesFloodedStation;
        public bool missingDrainPenalty;
        public bool isManualSalvage;
    }

    public static class ExpeditionSystem
    {
        public static int GetMotorcarSeatCap(int lv)
        {
            return lv == 1 ? 4 : (lv == 2 ? 6 : 8);
        }

        public static int GetMaxUnopenedRange(int lv)
        {
            return lv == 1 ? 1 : (lv == 2 ? 2 : 3);
        }

        public static int GetOperationCost(StationNodeType t)
        {
            switch (t)
            {
                case StationNodeType.Minor:  return 45;
                case StationNodeType.Branch: return 65;
                case StationNodeType.Gate:   return 75;
                case StationNodeType.Major:  return 100;
                case StationNodeType.Final:  return 340;
                default:                     return 0;
            }
        }

        public static RouteEvalResult EvaluateRoute(GameState s, string targetId)
        {
            var res = new RouteEvalResult();
            var so = ContentDatabase.GetStation(targetId);
            if (so == null)
            {
                res.canLaunch = false;
                res.blockReasonKo = $"역 데이터를 찾을 수 없습니다 ({targetId}).";
                res.blockReasonEn = $"Station data missing ({targetId}).";
                return res;
            }

            if (so.nodeType == StationNodeType.Base || targetId == "521-X")
            {
                res.canLaunch = false;
                res.blockReasonKo = "현재 위치한 우리 본진(521-X 양화나루)입니다. 다른 역을 클릭하세요.";
                res.blockReasonEn = "This is our Home Base (521-X Yanghwa). Click another station.";
                return res;
            }

            // Always calculate fuel cost, parts cost & distance first so UI displays accurate numbers even in Inspect Mode!
            int openSegFuel = FacilitySystem.HasChip(s, "CHIP_FAST_RAIL") ? 14 : 22;
            int cost = GetOperationCost(so.nodeType);
            if (FacilitySystem.HasChip(s, "CHIP_DIESEL_ADDITIVE"))
                cost = Mathf.RoundToInt(cost * 0.75f);
            int unopened = 0;
            bool flooded = false;

            if (so.pathFromBase != null)
            {
                foreach (string sid in so.pathFromBase)
                {
                    var rt = FacilitySystem.FindStationRuntime(s, sid);
                    bool isOpen = rt != null && rt.isOpened;
                    cost += isOpen ? openSegFuel : 60;
                    if (!isOpen) unopened++;
                    if (rt != null && rt.floodTimer == 0) flooded = true;
                }
            }

            bool hasDrain = FacilitySystem.HasEquippedModule(s, MotorcarModule.DrainPump);
            if (flooded && !hasDrain)
            {
                int floodExtraFuel = FacilitySystem.HasChip(s, "CHIP_FLOOD_BYPASS") ? 35 : 80;
                cost += floodExtraFuel; // Softlock prevention: passable with penalty
                res.missingDrainPenalty = true;
            }
            res.includesFloodedStation = flooded;
            res.unopenedCount = unopened;
            res.fuelCost = cost;
            res.partsCost = (targetId == "528") ? 2 : 0;

            if (s.pendingExpedition != null && s.pendingExpedition.active)
            {
                res.canLaunch = false;
                res.blockReasonKo = "현재 원정대가 출격 중입니다 (내일 오전 복귀).";
                res.blockReasonEn = "Expedition crew is currently in the tunnel (returns tomorrow dawn).";
                return res;
            }

            if (s.phase != DayPhase.AfternoonExpedition)
            {
                res.canLaunch = false;
                res.blockReasonKo = "원정 출격은 [오후: 5호선 원정] 단계에서만 가능합니다. (현재 노선 정찰 중)";
                res.blockReasonEn = "Expeditions launch only during [Afternoon] phase. (Inspecting map)";
                return res;
            }

            if (s.expeditionDoneToday)
            {
                res.canLaunch = false;
                res.blockReasonKo = "오늘 오후 원정은 이미 출발했습니다. 야간 설비 단계로 진행하세요.";
                res.blockReasonEn = "Today's afternoon expedition is already dispatched.";
                return res;
            }

            if (s.waterLevel >= 70f)
            {
                res.canLaunch = false;
                res.blockReasonKo = "B4 승강장 침수 위험(수위 70%+)으로 출격 불가.";
                res.blockReasonEn = "B4 flooded (Water 70%+). Expedition locked.";
                return res;
            }

            if (targetId == "234-3" && !FacilitySystem.IsStationOpened(s, "518"))
            {
                res.canLaunch = false;
                res.blockReasonKo = "518 까치산역을 먼저 개통해야 비밀 연결선 진입 가능.";
                res.blockReasonEn = "Must open 518 Kkachisan first to unlock the secret branch.";
                return res;
            }

            if (targetId == "527" && !FacilitySystem.IsStationOpened(s, "526"))
            {
                res.canLaunch = false;
                res.blockReasonKo = "526 여의도 IFC역을 먼저 개통해야 여의나루 방수문 구간에 진입할 수 있습니다.";
                res.blockReasonEn = "Must open 526 Yeouido IFC before advancing to Yeouinaru.";
                return res;
            }

            if (targetId == "528")
            {
                if (!FacilitySystem.IsStationOpened(s, "527"))
                {
                    res.canLaunch = false;
                    res.blockReasonKo = "527 여의나루역을 먼저 개통해야 44t 방수문에 접근할 수 있습니다.";
                    res.blockReasonEn = "Must open 527 Yeouinaru before breaching the 44t gate.";
                    return res;
                }
                if (s.motorcarLv < 3)
                {
                    res.canLaunch = false;
                    res.blockReasonKo = "하저터널 돌파에는 모터카 Lv.3가 필요합니다.";
                    res.blockReasonEn = "Requires Motorcar Lv.3 for the under-river breach.";
                    return res;
                }
                if (!hasDrain)
                {
                    res.canLaunch = false;
                    res.blockReasonKo = "44t 방수문 돌파를 위해 [배수 펌프] 모듈 제작(234-3 신정기지 해금) 및 장착이 필수입니다.";
                    res.blockReasonEn = "Must unlock (234-3 Depot) & equip [Drain Pump] module to drain the under-river tunnel.";
                    return res;
                }
                if (s.parts < res.partsCost)
                {
                    res.canLaunch = false;
                    res.blockReasonKo = $"44t 방수문 유압 해체에 설비 부품 {res.partsCost}개가 필요합니다. (보유: {s.parts})";
                    res.blockReasonEn = $"Needs {res.partsCost} Parts to cut the 44t floodgate hydraulics. (Have: {s.parts})";
                    return res;
                }
            }

            int range = GetMaxUnopenedRange(s.motorcarLv);
            if (unopened > range)
            {
                res.canLaunch = false;
                res.blockReasonKo = $"미개통 구간 {unopened}칸 필요 (현재 모터카 사거리: 최대 {range}칸). 가까운 역부터 개통하세요.";
                res.blockReasonEn = $"Needs {unopened} unopened segments (Current range: {range}). Open closer stations first.";
                return res;
            }

            if (s.fuel < cost)
            {
                // Blackout / low-fuel recovery: allow 0L manual handcar salvage on nearby already-opened stations
                var targetRt = FacilitySystem.FindStationRuntime(s, targetId);
                bool canManual = so.nodeType != StationNodeType.Final
                                 && targetRt != null && targetRt.isOpened
                                 && so.pathFromBase != null && so.pathFromBase.Length <= BalanceConfig.ManualSalvageMaxHops;
                if (canManual)
                {
                    res.isManualSalvage = true;
                    res.fuelCost = 0;
                    res.canLaunch = true;
                    return res;
                }

                res.canLaunch = false;
                res.blockReasonKo = $"경유 부족 (필요: {cost}L / 보유: {s.fuel}L). (개통 1~{BalanceConfig.ManualSalvageMaxHops}칸 인접역만 도보 강행군 가능)";
                res.blockReasonEn = $"Insufficient fuel (Need {cost}L / Have {s.fuel}L). (Opened stations within {BalanceConfig.ManualSalvageMaxHops} hops allow desperate foot march)";
                return res;
            }

            res.canLaunch = true;
            return res;
        }

        public static bool TryDispatchExpedition(GameState s, string targetId, List<string> crewIds)
        {
            var eval = EvaluateRoute(s, targetId);
            if (!eval.canLaunch || crewIds == null || crewIds.Count == 0) return false;

            s.fuel -= eval.fuelCost;
            s.parts -= eval.partsCost;
            s.expeditionDoneToday = true;

            if (eval.isManualSalvage)
            {
                s.discontent = Mathf.Min(100f, s.discontent + BalanceConfig.ManualSalvageDiscontentPenalty);
            }

            for (int i = 0; i < crewIds.Count; i++)
            {
                var r = FacilitySystem.FindResident(s, crewIds[i]);
                if (r != null && !r.isCommander)
                {
                    r.isOnExpedition = true;
                }
            }

            var rng = new System.Random(unchecked(s.seed + s.day * 313 + BalanceConfig.StableHash(targetId)));
            var events = ContentDatabase.Events;
            string pickedEventId = events[rng.Next(events.Count)].eventId;

            if (InkTunnelStoryRunner.HasCompiledStory())
            {
                var rtTarget = FacilitySystem.FindStationRuntime(s, targetId);
                bool firstVisit = rtTarget != null && rtTarget.visitCount == 0;
                bool hasTransponder = FacilitySystem.HasChip(s, "CHIP_LINE0_TRANSPONDER");
                bool useVariantB = ((s.seed ^ BalanceConfig.StableHash(targetId)) & 1) == 1;

                if (targetId == "528") pickedEventId = "EVT_528_HAN_RIVER";
                else if (firstVisit && targetId == "512") pickedEventId = "EVT_512_GIMPO";
                else if (firstVisit && targetId == "513") pickedEventId = "EVT_513_SONGJEONG";
                else if (firstVisit && targetId == "514") pickedEventId = "EVT_514_MAGOK";
                else if (firstVisit && targetId == "515") pickedEventId = useVariantB ? "EVT_515_BALSAN_B" : "EVT_MEDICAL_VAULT";
                else if (firstVisit && targetId == "518") pickedEventId = "EVT_518_KKACHISAN";
                else if (firstVisit && targetId == "234-3") pickedEventId = "EVT_234_DEPOT";
                else if (firstVisit && targetId == "520") pickedEventId = useVariantB ? "EVT_520_MOKDONG_B" : "EVT_520_MOKDONG";
                else if (firstVisit && targetId == "521") pickedEventId = useVariantB ? "EVT_521_OMOKGYO_B" : "EVT_521_OMOKGYO";
                else if (firstVisit && targetId == "522") pickedEventId = "EVT_522_YANGPYEONG";
                else if (firstVisit && targetId == "523") pickedEventId = useVariantB ? "EVT_523_YDP_GU_B" : "EVT_523_YDP_GU";
                else if (firstVisit && targetId == "524") pickedEventId = useVariantB ? "EVT_524_MARKET_B" : "EVT_524_GHOST_PLATFORM";
                else if (firstVisit && targetId == "525") pickedEventId = useVariantB ? "EVT_525_SINGIL_B" : "EVT_525_SINGIL";
                else if (firstVisit && targetId == "526") pickedEventId = "EVT_526_YEOUIDO_IFC";
                else if (firstVisit && targetId == "527") pickedEventId = "EVT_527_FLOODGATE";
                else if (s.line0AnomalyCount >= 2 && GameRng.NextInt(s, 100) < (hasTransponder ? 45 : 25))
                    pickedEventId = "EVT_LINE0_SIGNAL";
                else if (s.line0AnomalyCount >= 1 && GameRng.NextInt(s, 100) < (hasTransponder ? 44 : 22))
                    pickedEventId = "EVT_LINE0_ECHO";
                else
                {
                    var genericPool = new List<string>
                    {
                        "EVT_H2S", "EVT_RATS", "EVT_AMBUSH", "EVT_SHELTER",
                        "EVT_SURGE", "EVT_GHOST10", "EVT_FROZEN_TRAIN", "EVT_SPORE_BLOOM"
                    };
                    if (s.day >= 4 && !FacilitySystem.HasStoryFlag(s, "ghost_note"))
                        genericPool.Add("EVT_RADIO_GHOST");
                    pickedEventId = genericPool[GameRng.NextInt(s, genericPool.Count)];
                }
            }

            s.pendingExpedition = new PendingExpeditionData
            {
                active = true,
                departDay = s.day,
                targetStationId = targetId,
                crewIds = new List<string>(crewIds),
                fuelCost = eval.fuelCost,
                missingDrainPenalty = eval.missingDrainPenalty,
                isManualSalvage = eval.isManualSalvage,
                eventId = pickedEventId,
                eventResolved = false,
                inkStateJson = "",
                summaryKo = "",
                summaryEn = ""
            };

            var so = ContentDatabase.GetStation(targetId);
            string modeKo = eval.isManualSalvage ? "[도보 강행군 출격]" : "[원정 출발]";
            string modeEn = eval.isManualSalvage ? "[Desperate Foot March]" : "[Dispatched]";
            string penKo = eval.isManualSalvage ? $" · 불만 +{BalanceConfig.ManualSalvageDiscontentPenalty:0}% · 동상 위험" : "";
            string penEn = eval.isManualSalvage ? $" · +{BalanceConfig.ManualSalvageDiscontentPenalty:0}% Unrest · Frostbite risk" : "";
            FacilitySystem.AddScadaLog(s,
                $"{modeKo} {so.shortKo} 방면 출격 (대원 {crewIds.Count}명, 경유 -{eval.fuelCost}L{(eval.partsCost > 0 ? $", 부품 -{eval.partsCost}" : "")}{penKo}). 내일 오전 복귀 예정.",
                $"{modeEn} Departed for {so.shortEn} ({crewIds.Count} crew, -{eval.fuelCost}L{(eval.partsCost > 0 ? $", -{eval.partsCost} Pt" : "")}{penEn}). Returns tomorrow dawn."
            );
            if (eval.isManualSalvage) FacilitySystem.CheckGameOver(s);
            return true;
        }

        public static void ResolveReturningExpedition(GameState s, int choiceIndex)
        {
            // choiceIndex: 0 = Safe, 1 = Push, 2 = Retreat
            var pe = s.pendingExpedition;
            if (pe == null || !pe.active || pe.eventResolved) return;

            var so = ContentDatabase.GetStation(pe.targetStationId);
            var evt = ContentDatabase.GetEvent(pe.eventId);
            var rng = new System.Random(unchecked(s.seed + s.day * 617 + choiceIndex * 31));

            // Release crew from tunnel back to station (fatigued for today's Morning Gate, cleared in Afternoon)
            int guards = 0, doctors = 0, engineers = 0;
            for (int i = 0; i < pe.crewIds.Count; i++)
            {
                var r = FacilitySystem.FindResident(s, pe.crewIds[i]);
                if (r == null) continue;
                r.isOnExpedition = false;
                if (!r.isCommander) r.isFatigued = true;
                if (r.role == SpecialistRole.Guard) guards++;
                else if (r.role == SpecialistRole.Doctor) doctors++;
                else if (r.role == SpecialistRole.Engineer) engineers++;
            }

            float rewardScale = 1.0f;
            int bonusFuel = 0;
            int bonusParts = 0;
            bool crewExposed = false;

            string eventNoteKo;
            string eventNoteEn;

            if (choiceIndex == 0) // Safe / Engineering (zero surprise spore contamination!)
            {
                bool moduleCoversIt = evt.preferredModule != MotorcarModule.None && FacilitySystem.HasEquippedModule(s, evt.preferredModule);
                if (moduleCoversIt)
                {
                    eventNoteKo = $"[모듈 무효화] {FacilitySystem.GetModuleName(evt.preferredModule, true)} 덕에 소모 없이 안전 돌파!";
                    eventNoteEn = $"[Module Override] {FacilitySystem.GetModuleName(evt.preferredModule, false)} cleared the hazard for free!";
                }
                else if (evt.requiresMist)
                {
                    if (s.mist > 0)
                    {
                        s.mist--;
                        eventNoteKo = "[안전 돌파] 제독 미스트 1 소모하여 무피해 통과.";
                        eventNoteEn = "[Safe] Spent 1 Mist to purge the tunnel cleanly.";
                    }
                    else
                    {
                        int pay = Mathf.Min(s.fuel, 90);
                        s.fuel -= pay;
                        eventNoteKo = $"[비상 양압 환기] 미스트 대신 경유 {pay}L를 추가 가동해 오염 없이 통과!";
                        eventNoteEn = $"[Emergency Purge] Burned {pay}L extra diesel for positive-pressure purge (0% spore leak)!";
                    }
                }
                else
                {
                    int pay = Mathf.Min(s.fuel, evt.extraFuelCost);
                    s.fuel -= pay;
                    eventNoteKo = $"[안전 돌파] 경유 {pay}L 추가 소모로 무피해 통과.";
                    eventNoteEn = $"[Safe] Paid {pay}L extra diesel for a clean pass.";
                }
            }
            else if (choiceIndex == 1) // Push / Gamble
            {
                int risk = evt.riskChancePct;
                if (FacilitySystem.HasEquippedModule(s, MotorcarModule.SteelArmor)) risk -= 15;
                if (FacilitySystem.HasEquippedModule(s, MotorcarModule.UvcTurret) && evt.failInfectCrew) risk -= 15;
                if (evt.specialistMitigator == SpecialistRole.Guard && guards > 0) risk -= 18;
                if (evt.specialistMitigator == SpecialistRole.Engineer && engineers > 0) risk -= 18;
                if (evt.specialistMitigator == SpecialistRole.Doctor && doctors > 0) risk -= 18;
                risk = Mathf.Clamp(risk, 10, 85);

                if (GameRng.NextInt(s, 100) < risk)
                {
                    s.contamination = Mathf.Min(100f, s.contamination + evt.failContamination);
                    crewExposed = evt.failInfectCrew;

                    string injuryKo = "";
                    string injuryEn = "";
                    bool armorBlocks = FacilitySystem.HasEquippedModule(s, MotorcarModule.SteelArmor) && GameRng.NextInt(s, 100) < 50;
                    if (!armorBlocks && pe.crewIds.Count > 0)
                    {
                        string injId = pe.crewIds[GameRng.NextInt(s, pe.crewIds.Count)];
                        var injRes = FacilitySystem.FindResident(s, injId);
                        if (injRes != null && !injRes.isCommander)
                        {
                            FacilitySystem.ClearFloorSlotsFor(s, injRes.id);
                            injRes.injuryDaysLeft = BalanceConfig.ExpeditionPushInjuryDays;
                            injuryKo = $" + {injRes.nameKo} 부상!";
                            injuryEn = $" + {injRes.nameEn} injured!";
                        }
                    }

                    eventNoteKo = $"[강행 실패 ({risk}%)] 사고 발생! 포자 오염 +{evt.failContamination:0}%" + (crewExposed ? " + 대원 노출!" : "") + injuryKo;
                    eventNoteEn = $"[Push Failed ({risk}%)] Mishap! Spore +{evt.failContamination:0}%" + (crewExposed ? " + crew exposed!" : "") + injuryEn;
                }
                else
                {
                    bonusFuel = evt.bonusFuel;
                    bonusParts = evt.bonusParts;
                    eventNoteKo = $"[강행 성공!] 추가 전리품 확보 (+{bonusFuel}L / +{bonusParts} 부품).";
                    eventNoteEn = $"[Push Succeeded!] Extra salvage (+{bonusFuel}L / +{bonusParts} Parts).";
                }
            }
            else // choiceIndex == 2: Retreat
            {
                rewardScale = 0.5f;
                eventNoteKo = "[우회 철수] 대원 안전 확보. 보상 50% 감소.";
                eventNoteEn = "[Retreat] Pulled back safely. Haul reduced by 50%.";
            }

            // Final Target: 528 Mapo (Han River Tunnel Breach!)
            if (pe.targetStationId == "528" && choiceIndex != 2)
            {
                var st528 = FacilitySystem.FindStationRuntime(s, "528");
                if (st528 != null) st528.isOpened = true;

                pe.active = false;
                pe.eventResolved = true;
                pe.summaryKo = eventNoteKo + "\n44t 방수문 돌파 완료!";
                pe.summaryEn = eventNoteEn + "\n44t Floodgate breached!";
                AudioManager.PlaySfx(AudioManager.SFX_FLOODGATE_BREACH);

                if (s.residents.Count <= 8)
                {
                    s.phase = DayPhase.Victory;
                    EndingRegistry.Unlock("END_ESCAPE_ALL");
                    s.endTitleKo = "한강 하저터널 돌파 — 강북 생존망 합류!";
                    s.endTitleEn = "HAN RIVER BREACHED — JOINED GANGBUK GRID";
                    s.endDescKo = $"Day {s.day}: 모터카 Lv.3와 배수 펌프로 44톤 방수문을 개방하고 생존자 {s.residents.Count}명 전원이 강북 전력망에 합류했습니다!";
                    s.endDescEn = $"Day {s.day}: Breached the 44t floodgate and evacuated all {s.residents.Count} survivors safely to Gangbuk!";
                    AppendEpilogue(s, "EPILOGUE_ESCAPE_ALL");
                }
                else
                {
                    s.phase = DayPhase.EscapeChoice;
                }
                return;
            }

            // Open traversed path if not full retreat
            bool newlyOpened512 = false;
            bool newlyOpened526 = false;
            bool newlyOpened234 = false;
            if (choiceIndex != 2 && so != null && so.pathFromBase != null)
            {
                foreach (string sid in so.pathFromBase)
                {
                    var pRt = FacilitySystem.FindStationRuntime(s, sid);
                    if (pRt != null && !pRt.isOpened)
                    {
                        pRt.isOpened = true;
                        if (sid == "512") newlyOpened512 = true;
                        if (sid == "526") newlyOpened526 = true;
                        if (sid == "234-3") newlyOpened234 = true;
                    }
                }
            }

            if (newlyOpened512 || newlyOpened526)
            {
                float savePct = (1f - FacilitySystem.GetGridMultiplier(s)) * 100f;
                FacilitySystem.AddScadaLog(s,
                    $"[직결 송전 개통!] 대형 변전 거점 연결 — 본진 발전기 경유 소모 영구 -{savePct:0}% 절감!",
                    $"[GRID LINKED] Substation online—permanent -{savePct:0}% base diesel burn.");
            }
            if (newlyOpened234)
            {
                FacilitySystem.AddScadaLog(s,
                    "[설계도 확보] 234-3 신정차량기지 개통 — B4 [배수 펌프] 모듈 제작 해금!",
                    "[BLUEPRINT UNLOCKED] 234-3 Sinjeong Rail Depot opened—[Drain Pump] crafting unlocked.");
            }

            var rt = FacilitySystem.FindStationRuntime(s, pe.targetStationId);
            int visits = rt != null ? rt.visitCount : 0;
            if (rt != null && choiceIndex != 2) rt.visitCount++;

            float dim;
            if (so.nodeType == StationNodeType.Major)
                dim = visits == 0 ? 1.0f : (visits == 1 ? 0.65f : 0.45f);
            else
                dim = visits == 0 ? 1.0f : (FacilitySystem.HasChip(s, "CHIP_AUTO_RECYCLE") ? 0.35f : 0.20f);

            float crewBonus = 1.0f + Mathf.Max(0, pe.crewIds.Count - 1) * 0.08f + engineers * 0.05f;
            float policyBonus = s.policy == B2Policy.StrictElite ? 1.15f : 1.0f;
            float cargoBonus = FacilitySystem.HasEquippedModule(s, MotorcarModule.CargoBay) ? 1.40f : 1.0f;
            float motorBonus = 1.0f + (s.motorcarLv - 1) * 0.10f;
            float floodMult = pe.missingDrainPenalty ? (FacilitySystem.HasChip(s, "CHIP_FLOOD_BYPASS") ? 0.75f : 0.50f) : 1.0f;
            float manualMult = pe.isManualSalvage ? BalanceConfig.ManualSalvageLootScale : 1.0f;

            if (pe.missingDrainPenalty)
            {
                s.contamination = Mathf.Min(100f, s.contamination + 6f);
                crewExposed = true;
            }

            float mult = dim * rewardScale * crewBonus * policyBonus * floodMult * manualMult;
            int gFuel = Mathf.RoundToInt(so.baseFuel * mult * (so.nodeType == StationNodeType.Major ? cargoBonus * motorBonus : 1.0f)) + bonusFuel;
            int gParts = Mathf.RoundToInt(so.baseParts * mult * (FacilitySystem.HasEquippedModule(s, MotorcarModule.CargoBay) ? 1.25f : 1.0f)) + bonusParts;
            int gFood = Mathf.RoundToInt(so.baseFood * mult);
            int gMeds = (visits == 0 && choiceIndex != 2) ? so.baseMeds : 0;

            if (rt != null && rt.hasRegenIncident && choiceIndex != 2)
            {
                gFuel += rt.regenFuel;
                gParts += rt.regenParts;
                rt.hasRegenIncident = false;
            }

            string rescueTextKo = "";
            string rescueTextEn = "";
            if (rt != null && rt.trappedSpecialist != SpecialistRole.None && !rt.specialistRescued && rt.floodTimer != 0 && choiceIndex != 2 && !pe.missingDrainPenalty)
            {
                rt.specialistRescued = true;
                var rescued = new ResidentData
                {
                    id = $"RES_RESC_{s.day}_{rng.Next(999)}",
                    nameKo = $"구출된 {FacilitySystem.GetRoleName(rt.trappedSpecialist, true)}",
                    nameEn = $"Rescued {FacilitySystem.GetRoleName(rt.trappedSpecialist, false)}",
                    tier = PassTier.Blue,
                    role = rt.trappedSpecialist
                };
                FacilitySystem.AssignNamedSpecialistIfNeeded(s, rescued);
                s.residents.Add(rescued);
                FacilitySystem.AutoAssignSpecialistIfEmpty(s, rescued);
                rescueTextKo = $" / {rescued.nameKo}({FacilitySystem.GetRoleName(rescued.role, true)}) 구출 합류!";
                rescueTextEn = $" / Rescued {rescued.nameEn} ({FacilitySystem.GetRoleName(rescued.role, false)})!";
            }

            s.fuel = Mathf.Min(s.maxFuel, s.fuel + gFuel);
            s.parts += gParts;
            s.food += gFood;
            s.meds += gMeds;

            if (crewExposed && pe.crewIds.Count > 0)
            {
                string targetCrewId = pe.crewIds[rng.Next(pe.crewIds.Count)];
                var crewRes = FacilitySystem.FindResident(s, targetCrewId);
                if (crewRes != null)
                {
                    crewRes.isInfectedLatent = rng.Next(100) < 55;
                    crewRes.latentDaysLeft = crewRes.isInfectedLatent ? 2 : 0;
                    if (crewRes.isInfectedLatent)
                    {
                        crewRes.sporeStage = SporeStage.Latent;
                        crewRes.infectedByNameKo = "5호선 터널 포자";
                        crewRes.infectedByNameEn = "Line 5 Tunnel Spores";
                        crewRes.infectedDay = s.day;
                    }
                    s.pendingReturningSuspect = true;
                    s.pendingSuspectResidentId = crewRes.id;
                }
            }

            string frostKo = "", frostEn = "";
            if (pe.isManualSalvage && pe.crewIds.Count > 0 && GameRng.NextInt(s, 100) < BalanceConfig.ManualSalvageFrostbiteChancePct)
            {
                string fId = pe.crewIds[GameRng.NextInt(s, pe.crewIds.Count)];
                var fRes = FacilitySystem.FindResident(s, fId);
                if (fRes != null && !fRes.isCommander && fRes.injuryDaysLeft <= 0)
                {
                    FacilitySystem.ClearFloorSlotsFor(s, fRes.id);
                    fRes.injuryDaysLeft = BalanceConfig.ExpeditionPushInjuryDays;
                    frostKo = $" / {fRes.nameKo} 도보 강행 동상 부상!";
                    frostEn = $" / {fRes.nameEn} frostbite injury!";
                }
            }

            string revKo = "", revEn = "";
            if (AmbientInkMemory.NextStationRevisit(s, visits + 1, out string rk, out string re))
            {
                revKo = rk + "\n";
                revEn = re + "\n";
            }
            pe.summaryKo = $"{revKo}{eventNoteKo}\n획득: 경유 +{gFuel}L · 부품 +{gParts} · 식량 +{gFood} · 치료제 +{gMeds}{frostKo}{rescueTextKo}";
            pe.summaryEn = $"{revEn}{eventNoteEn}\nLoot: Fuel +{gFuel}L · Parts +{gParts} · Food +{gFood} · Medkit +{gMeds}{frostEn}{rescueTextEn}";
            pe.eventResolved = true;

            FacilitySystem.AddScadaLog(s,
                $"[새벽 원정 복귀: {so.shortKo}] 경유 +{gFuel}L, 부품 +{gParts}, 식량 +{gFood}{frostKo}{rescueTextKo}",
                $"[DAWN RETURN: {so.shortEn}] Fuel +{gFuel}L, Parts +{gParts}, Food +{gFood}{frostEn}{rescueTextEn}"
            );
            FacilitySystem.CheckGameOver(s);
        }

        public static void ResolveReturningExpeditionFromInk(GameState s, InkOutcomeData outcome)
        {
            var pe = s.pendingExpedition;
            if (pe == null || !pe.active || pe.eventResolved) return;

            var so = ContentDatabase.GetStation(pe.targetStationId);
            var rng = new System.Random(unchecked(s.seed + s.day * 619));

            int engineers = 0;
            for (int i = 0; i < pe.crewIds.Count; i++)
            {
                var r = FacilitySystem.FindResident(s, pe.crewIds[i]);
                if (r == null) continue;
                r.isOnExpedition = false;
                if (!r.isCommander) r.isFatigued = true;
                if (r.role == SpecialistRole.Engineer) engineers++;
            }

            // Apply Ink direct deltas
            s.fuel = Mathf.Clamp(s.fuel + outcome.deltaFuel, 0, s.maxFuel);
            s.parts = Mathf.Max(0, s.parts + outcome.deltaParts);
            s.food = Mathf.Max(0, s.food + outcome.deltaFood);
            s.meds = Mathf.Max(0, s.meds + outcome.deltaMeds);
            s.mist = Mathf.Max(0, s.mist + outcome.deltaMist);
            s.contamination = Mathf.Clamp(s.contamination + outcome.deltaContam, 0f, 100f);
            s.discontent = Mathf.Clamp(s.discontent + outcome.deltaDisc, 0f, 100f);

            bool failedOrRetreated = outcome.isRetreat || outcome.pushFailed;

            if ((pe.eventId == "EVT_LINE0_SIGNAL" || pe.eventId == "EVT_LINE0_ECHO") && !failedOrRetreated)
                s.line0AnomalyCount++;
            if (outcome.deltaLine0 > 0 && !failedOrRetreated)
                s.line0AnomalyCount += outcome.deltaLine0;
            if (!string.IsNullOrEmpty(outcome.setFlag) && !failedOrRetreated)
            {
                FacilitySystem.SetStoryFlag(s, outcome.setFlag);
                if (outcome.setFlag == "saved_captive")
                    EchoSystem.ScheduleEcho(s, 3, "captive_gift", "터널 포로", "Freed Captive");
            }

            string trustKo = "", trustEn = "";
            if (outcome.deltaTrustEng != 0 || outcome.deltaTrustDoc != 0 || outcome.deltaTrustGuard != 0)
            {
                FacilitySystem.ModifyTrust(s, outcome.deltaTrustEng, outcome.deltaTrustDoc, outcome.deltaTrustGuard);
                var tKo = new List<string>();
                var tEn = new List<string>();
                string engKo = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Engineer, true);
                string engEn = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Engineer, false);
                string docKo = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Doctor, true);
                string docEn = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Doctor, false);
                string grdKo = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Guard, true);
                string grdEn = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Guard, false);
                if (outcome.deltaTrustEng != 0) { tKo.Add($"{engKo} {outcome.deltaTrustEng:+#;-#}"); tEn.Add($"{engEn} {outcome.deltaTrustEng:+#;-#}"); }
                if (outcome.deltaTrustDoc != 0) { tKo.Add($"{docKo} {outcome.deltaTrustDoc:+#;-#}"); tEn.Add($"{docEn} {outcome.deltaTrustDoc:+#;-#}"); }
                if (outcome.deltaTrustGuard != 0) { tKo.Add($"{grdKo} {outcome.deltaTrustGuard:+#;-#}"); tEn.Add($"{grdEn} {outcome.deltaTrustGuard:+#;-#}"); }
                trustKo = " · 신뢰 " + string.Join(", ", tKo);
                trustEn = " · Trust " + string.Join(", ", tEn);
            }

            string injuryKo = "";
            string injuryEn = "";
            bool frostbiteHit = pe.isManualSalvage && GameRng.NextInt(s, 100) < BalanceConfig.ManualSalvageFrostbiteChancePct;
            if ((outcome.crewInjured || frostbiteHit) && pe.crewIds.Count > 0)
            {
                string injId = pe.crewIds[GameRng.NextInt(s, pe.crewIds.Count)];
                var injRes = FacilitySystem.FindResident(s, injId);
                if (injRes != null && !injRes.isCommander)
                {
                    FacilitySystem.ClearFloorSlotsFor(s, injRes.id);
                    injRes.injuryDaysLeft = BalanceConfig.ExpeditionPushInjuryDays;
                    string tagKo = outcome.crewInjured ? "부상" : "동상 부상";
                    string tagEn = outcome.crewInjured ? "injured" : "frostbite injury";
                    injuryKo = $" / {injRes.nameKo} {tagKo}";
                    injuryEn = $" / {injRes.nameEn} {tagEn}";
                }
            }

            string narr = string.IsNullOrEmpty(outcome.finalNarrative)
                ? Loc.T("[작전 완료]", "[Operation Complete]")
                : outcome.finalNarrative;

            // Final Target: 528 Mapo (Han River Tunnel Breach!)
            if (pe.targetStationId == "528" && !failedOrRetreated)
            {
                var st528 = FacilitySystem.FindStationRuntime(s, "528");
                if (st528 != null) st528.isOpened = true;
                pe.active = false;
                pe.eventResolved = true;
                pe.summaryKo = narr + "\n44t 방수문 돌파 완료!";
                pe.summaryEn = narr + "\n44t Floodgate breached!";
                AudioManager.PlaySfx(AudioManager.SFX_FLOODGATE_BREACH);

                if (s.residents.Count <= 8)
                {
                    s.phase = DayPhase.Victory;
                    EndingRegistry.Unlock("END_ESCAPE_ALL");
                    s.endTitleKo = "한강 하저터널 돌파 — 강북 생존망 합류!";
                    s.endTitleEn = "HAN RIVER BREACHED — JOINED GANGBUK GRID";
                    s.endDescKo = $"Day {s.day}: 모터카 Lv.3와 배수 펌프로 44톤 방수문을 개방하고 생존자 {s.residents.Count}명 전원이 강북 전력망에 합류했습니다!";
                    s.endDescEn = $"Day {s.day}: Breached the 44t floodgate and evacuated all {s.residents.Count} survivors safely to Gangbuk!";
                    AppendEpilogue(s, "EPILOGUE_ESCAPE_ALL");
                }
                else
                {
                    s.phase = DayPhase.EscapeChoice;
                }
                return;
            }

            bool newlyOpened512 = false, newlyOpened526 = false, newlyOpened234 = false;
            if (!failedOrRetreated && so != null && so.pathFromBase != null)
            {
                foreach (string sid in so.pathFromBase)
                {
                    var pRt = FacilitySystem.FindStationRuntime(s, sid);
                    if (pRt != null && !pRt.isOpened)
                    {
                        pRt.isOpened = true;
                        if (sid == "512") newlyOpened512 = true;
                        if (sid == "526") newlyOpened526 = true;
                        if (sid == "234-3") newlyOpened234 = true;
                    }
                }
            }
            if (newlyOpened512 || newlyOpened526)
            {
                float savePct = (1f - FacilitySystem.GetGridMultiplier(s)) * 100f;
                FacilitySystem.AddScadaLog(s,
                    $"[직결 송전 개통!] 대형 변전 거점 연결 — 본진 발전기 경유 소모 영구 -{savePct:0}% 절감!",
                    $"[GRID LINKED] Substation online—permanent -{savePct:0}% base diesel burn.");
            }
            if (newlyOpened234)
            {
                FacilitySystem.AddScadaLog(s,
                    "[설계도 확보] 234-3 신정차량기지 개통 — B4 [배수 펌프] 모듈 제작 해금!",
                    "[BLUEPRINT UNLOCKED] 234-3 Sinjeong Rail Depot opened—[Drain Pump] crafting unlocked.");
            }

            var rt = FacilitySystem.FindStationRuntime(s, pe.targetStationId);
            int visits = rt != null ? rt.visitCount : 0;
            if (rt != null && !failedOrRetreated) rt.visitCount++;

            float dim = so.nodeType == StationNodeType.Major
                ? (visits == 0 ? 1.0f : (visits == 1 ? 0.65f : 0.45f))
                : (visits == 0 ? 1.0f : (FacilitySystem.HasChip(s, "CHIP_AUTO_RECYCLE") ? 0.35f : 0.20f));

            float crewBonus = 1.0f + Mathf.Max(0, pe.crewIds.Count - 1) * 0.08f + engineers * 0.05f;
            float policyBonus = s.policy == B2Policy.StrictElite ? 1.20f : 1.0f;
            float cargoBonus = FacilitySystem.HasEquippedModule(s, MotorcarModule.CargoBay) ? 1.40f : 1.0f;
            float motorBonus = 1.0f + (s.motorcarLv - 1) * 0.10f;
            float floodMult = pe.missingDrainPenalty ? (FacilitySystem.HasChip(s, "CHIP_FLOOD_BYPASS") ? 0.75f : 0.50f) : 1.0f;
            float manualMult = pe.isManualSalvage ? BalanceConfig.ManualSalvageLootScale : 1.0f;

            bool crewExposed = outcome.crewExposed;
            if (pe.missingDrainPenalty)
            {
                s.contamination = Mathf.Min(100f, s.contamination + 6f);
                crewExposed = true;
            }

            float mult = dim * outcome.rewardScale * crewBonus * policyBonus * floodMult * manualMult;
            int gFuel = outcome.pushFailed ? 0 : Mathf.RoundToInt(so.baseFuel * mult * (so.nodeType == StationNodeType.Major ? cargoBonus * motorBonus : 1.0f));
            int gParts = outcome.pushFailed ? 0 : Mathf.RoundToInt(so.baseParts * mult * (FacilitySystem.HasEquippedModule(s, MotorcarModule.CargoBay) ? 1.25f : 1.0f));
            int gFood = outcome.pushFailed ? 0 : Mathf.RoundToInt(so.baseFood * mult);
            int gMeds = (visits == 0 && !failedOrRetreated) ? so.baseMeds : 0;

            if (rt != null && rt.hasRegenIncident && !failedOrRetreated)
            {
                gFuel += rt.regenFuel;
                gParts += rt.regenParts;
                rt.hasRegenIncident = false;
            }

            string rescueTextKo = "", rescueTextEn = "";
            if (rt != null && rt.trappedSpecialist != SpecialistRole.None && !rt.specialistRescued && rt.floodTimer != 0 && !failedOrRetreated && !pe.missingDrainPenalty)
            {
                rt.specialistRescued = true;
                var rescued = new ResidentData
                {
                    id = $"RES_RESC_{s.day}_{rng.Next(999)}",
                    nameKo = $"구출된 {FacilitySystem.GetRoleName(rt.trappedSpecialist, true)}",
                    nameEn = $"Rescued {FacilitySystem.GetRoleName(rt.trappedSpecialist, false)}",
                    tier = PassTier.Blue,
                    role = rt.trappedSpecialist
                };
                FacilitySystem.AssignNamedSpecialistIfNeeded(s, rescued);
                s.residents.Add(rescued);
                FacilitySystem.AutoAssignSpecialistIfEmpty(s, rescued);
                rescueTextKo = $" / {rescued.nameKo}({FacilitySystem.GetRoleName(rescued.role, true)}) 구출 합류!";
                rescueTextEn = $" / Rescued {rescued.nameEn} ({FacilitySystem.GetRoleName(rescued.role, false)})!";
            }

            s.fuel = Mathf.Min(s.maxFuel, s.fuel + gFuel);
            s.parts += gParts;
            s.food += gFood;
            s.meds += gMeds;

            if (crewExposed && pe.crewIds.Count > 0)
            {
                string targetCrewId = pe.crewIds[GameRng.NextInt(s, pe.crewIds.Count)];
                var crewRes = FacilitySystem.FindResident(s, targetCrewId);
                if (crewRes != null)
                {
                    crewRes.isInfectedLatent = GameRng.NextInt(s, 100) < 55;
                    crewRes.latentDaysLeft = crewRes.isInfectedLatent ? 2 : 0;
                    if (crewRes.isInfectedLatent)
                    {
                        crewRes.sporeStage = SporeStage.Latent;
                        crewRes.infectedByNameKo = "5호선 터널 포자";
                        crewRes.infectedByNameEn = "Line 5 Tunnel Spores";
                        crewRes.infectedDay = s.day;
                    }
                    s.pendingReturningSuspect = true;
                    s.pendingSuspectResidentId = crewRes.id;
                }
            }

            int netFuel = gFuel + outcome.deltaFuel;
            int netParts = gParts + outcome.deltaParts;
            int netFood = gFood + outcome.deltaFood;
            int netMeds = gMeds + outcome.deltaMeds;

            string revKo = "", revEn = "";
            if (AmbientInkMemory.NextStationRevisit(s, visits + 1, out string rk, out string re))
            {
                revKo = rk + "\n";
                revEn = re + "\n";
            }
            pe.summaryKo = $"{revKo}{narr}\n결산: 경유 {netFuel:+#;-#;0}L · 부품 {netParts:+#;-#;0} · 식량 {netFood:+#;-#;0} · 치료제 {netMeds:+#;-#;0}{trustKo}{injuryKo}{rescueTextKo}";
            pe.summaryEn = $"{revEn}{narr}\nNet: Fuel {netFuel:+#;-#;0}L · Parts {netParts:+#;-#;0} · Food {netFood:+#;-#;0} · Medkit {netMeds:+#;-#;0}{trustEn}{injuryEn}{rescueTextEn}";
            pe.eventResolved = true;
            AudioManager.PlaySfx(outcome.crewInjured || outcome.crewExposed ? AudioManager.SFX_EVENT_HAZARD : AudioManager.SFX_EVENT_SUCCESS);

            FacilitySystem.AddScadaLog(s,
                $"[새벽 원정 복귀: {so.shortKo}] 경유 {netFuel:+#;-#;0}L, 부품 {netParts:+#;-#;0}, 식량 {netFood:+#;-#;0}{trustKo}{injuryKo}{rescueTextKo}",
                $"[DAWN RETURN: {so.shortEn}] Fuel {netFuel:+#;-#;0}L, Parts {netParts:+#;-#;0}, Food {netFood:+#;-#;0}{trustEn}{injuryEn}{rescueTextEn}"
            );
            FacilitySystem.CheckGameOver(s);
        }

        public static void ResolveEscapeChoice(GameState s, bool secondTripForAll)
        {
            if (secondTripForAll)
            {
                if (s.fuel < BalanceConfig.SecondTripFuelCost || s.parts < BalanceConfig.SecondTripPartsCost) return;
                s.fuel -= BalanceConfig.SecondTripFuelCost;
                s.parts -= BalanceConfig.SecondTripPartsCost;
                s.phase = DayPhase.Victory;
                EndingRegistry.Unlock("END_ESCAPE_TRUE");
                s.endTitleKo = "진엔딩 — 전원 2차 왕복 구출 성공!";
                s.endTitleEn = "TRUE ENDING — ALL SURVIVORS EVACUATED";
                s.endDescKo = $"Day {s.day}: 추가 경유 {BalanceConfig.SecondTripFuelCost}L와 설비 부품 {BalanceConfig.SecondTripPartsCost}개를 투입해 2차 왕복을 감행, {s.residents.Count}명 전원이 강북으로 생환했습니다!";
                s.endDescEn = $"Day {s.day}: Spent {BalanceConfig.SecondTripFuelCost}L extra fuel and {BalanceConfig.SecondTripPartsCost} Parts for a second shuttle run. All {s.residents.Count} residents reached Gangbuk!";
                AppendEpilogue(s, "EPILOGUE_ESCAPE_TRUE");
            }
            else
            {
                int leftBehind = Mathf.Max(0, s.residents.Count - 8);
                s.phase = DayPhase.Victory;
                EndingRegistry.Unlock("END_ESCAPE_EIGHT");
                s.endTitleKo = "생존 탈출 — 8인 선발대 강북 합류";
                s.endTitleEn = "BITTERSWEET ESCAPE — 8 SURVIVORS EVACUATED";
                s.endDescKo = $"Day {s.day}: 모터카 정원 8명만 태우고 44t 방수문을 돌파했습니다. (잔류 인원 {leftBehind}명)";
                s.endDescEn = $"Day {s.day}: Escaped with 8 aboard the Motorcar. ({leftBehind} left behind at Yanghwa)";
                AppendEpilogue(s, "EPILOGUE_ESCAPE_EIGHT");
            }
            AudioManager.PlaySfx(AudioManager.SFX_FLOODGATE_BREACH);
            SaveSystem.Save(s);
        }

        private static void AppendEpilogue(GameState s, string knotName)
        {
            string epiKo = StationStoryRunner.BuildDynamicEpilogue(s, knotName, true);
            string epiEn = StationStoryRunner.BuildDynamicEpilogue(s, knotName, false);
            if (!string.IsNullOrEmpty(epiKo)) s.endDescKo += "\n\n" + epiKo;
            if (!string.IsNullOrEmpty(epiEn)) s.endDescEn += "\n\n" + epiEn;
        }
    }
}
