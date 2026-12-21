using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastStation
{
    public static class MidnightTrainSystem
    {
        public static void EnterMidnightTrain(GameState s)
        {
            s.phase = DayPhase.MidnightTrain;
            AudioManager.PlaySfx(AudioManager.SFX_GHOST_TRAIN_HORN);
            AmbientInkMemory.NextMidnightWhisper(s, out s.tonightTrainWhisperKo, out s.tonightTrainWhisperEn);
            FacilitySystem.AddScadaLog(s,
                "[00:00 SCADA] 미등록 편성 '제0노선' B4 막장 인입선 정차. (관제 기록 없음)",
                "[00:00 SCADA] UNLISTED LINE-0 cargo car halted on B4 dead-end siding. (No dispatch record)");

            // 1. Deliver any pending 1-day delayed cargo due today
            for (int i = s.pendingDeliveries.Count - 1; i >= 0; i--)
            {
                var del = s.pendingDeliveries[i];
                if (del.dueDay <= s.day)
                {
                    s.food += del.food;
                    s.mist += del.mist;
                    s.parts += del.parts;
                    s.fuel = Mathf.Min(s.maxFuel, s.fuel + del.fuel);

                    if (del.grantsChip)
                        GrantRandomChip(s);
                    if (del.isAnomalyMystery)
                        s.line0AnomalyCount++;

                    FacilitySystem.AddScadaLog(s,
                        $"[제0노선 반송 도착] {del.noteKo}",
                        $"[LINE-0 RETURN] {del.noteEn}"
                    );
                    s.pendingDeliveries.RemoveAt(i);
                }
            }

            // 2. Minimal base ration drop
            int baseFood = Mathf.Clamp(
                Mathf.CeilToInt(s.residents.Count * BalanceConfig.MidnightBaseFoodRatio),
                BalanceConfig.MidnightBaseFoodMin,
                BalanceConfig.MidnightBaseFoodMax);
            if (FacilitySystem.HasChip(s, "CHIP_LINE0_TRANSPONDER"))
                baseFood += 2;
            s.food += baseFood;
            FacilitySystem.AddScadaLog(s,
                $"[자정 기본 배급] 무인 화차에서 비상 식량 +{baseFood} 하역.",
                $"[MIDNIGHT RATION] Base emergency drop: +{baseFood} Food."
            );

            // 3. Generate 3 tonight-only cargo invoices (1-day delayed return)
            s.tonightInvoices.Clear();
            var rng = new System.Random(s.seed + s.day * 4099);

            // Slot A: Alternates by day parity so Parts aren't taxed every single night
            int mistBonus = s.policy == B2Policy.StrictElite ? 2 : 1;
            if (s.day % 2 == 0)
            {
                s.tonightInvoices.Add(new TrainInvoiceData
                {
                    slotCode = "A",
                    costType = ResourceType.Fuel,
                    costAmount = 260,
                    rewardFood = 22,
                    rewardMist = mistBonus
                });
            }
            else
            {
                s.tonightInvoices.Add(new TrainInvoiceData
                {
                    slotCode = "A",
                    costType = ResourceType.Parts,
                    costAmount = 1,
                    rewardFood = 18,
                    rewardMist = mistBonus
                });
            }

            // Slot B: Meds -> Chip OR Food -> Mist
            if (s.unlockedChips.Count < ContentDatabase.Chips.Count && rng.Next(100) < 55)
            {
                s.tonightInvoices.Add(new TrainInvoiceData
                {
                    slotCode = "B",
                    costType = ResourceType.Meds,
                    costAmount = 1,
                    grantsChip = true
                });
            }
            else
            {
                s.tonightInvoices.Add(new TrainInvoiceData
                {
                    slotCode = "B",
                    costType = ResourceType.Food,
                    costAmount = 10,
                    rewardMist = 2
                });
            }

            // Slot C: Anomaly Gamble (30%), Fuel -> 2 Parts (25%), or Fuel -> Food + Mist (45%)
            int rollC = rng.Next(100);
            if (rollC < 30)
            {
                s.tonightInvoices.Add(new TrainInvoiceData
                {
                    slotCode = "C",
                    isAnomalyMystery = true,
                    costType = ResourceType.Fuel,
                    costAmount = 300
                });
            }
            else if (rollC < 55)
            {
                s.tonightInvoices.Add(new TrainInvoiceData
                {
                    slotCode = "C",
                    costType = ResourceType.Fuel,
                    costAmount = 450,
                    rewardParts = 2
                });
            }
            else
            {
                s.tonightInvoices.Add(new TrainInvoiceData
                {
                    slotCode = "C",
                    costType = ResourceType.Fuel,
                    costAmount = 320,
                    rewardFood = 18,
                    rewardMist = 1
                });
            }

            SaveSystem.Save(s);
        }

        public static bool TryAcceptInvoice(GameState s, int index)
        {
            if (index < 0 || index >= s.tonightInvoices.Count) return false;
            var inv = s.tonightInvoices[index];
            if (inv.acceptedTonight || !QuarantineSystem.HasResource(s, inv.costType, inv.costAmount))
                return false;

            QuarantineSystem.ModifyResource(s, inv.costType, -inv.costAmount);
            inv.acceptedTonight = true;

            var rng = new System.Random(s.seed + s.day * 883 + index);
            var del = new PendingTrainDelivery
            {
                dueDay = s.day + 1,
                isAnomalyMystery = inv.isAnomalyMystery
            };

            if (inv.isAnomalyMystery)
            {
                int roll = rng.Next(3);
                if (roll == 0)
                {
                    del.grantsChip = true;
                    del.mist = 2;
                    del.noteKo = "관제 프로토콜 칩 1 + 제독 미스트 2 (송장 날짜: 20██-██-██)";
                    del.noteEn = "1 Protocol Chip + 2 Decon Mist (Manifest date: 20██-██-██)";
                }
                else if (roll == 1)
                {
                    del.food = 26;
                    del.parts = 2;
                    del.noteKo = "대량 보급품: 식량 +26, 부품 +2 (화차 외벽에 깨끗한 흰 눈)";
                    del.noteEn = "Bulk Drop: +26 Food, +2 Parts (Unblemished white frost coats the hull)";
                }
                else
                {
                    del.fuel = 450;
                    del.noteKo = "산산이 깨진 보온병과 함께 동결 경유 +450L 반송 ([반송 사유: 규격 외])";
                    del.noteEn = "Shattered vacuum flask & +450L sub-zero diesel ([RETURN: OUT-OF-SPEC])";
                }
            }
            else
            {
                del.food = inv.rewardFood;
                del.mist = inv.rewardMist;
                del.parts = inv.rewardParts;
                del.fuel = inv.rewardFuel;
                del.grantsChip = inv.grantsChip;
                del.noteKo = (del.fuel > 0 ? $"경유 +{del.fuel}L, " : "") + $"식량 +{del.food}, 미스트 +{del.mist}, 부품 +{del.parts}" + (del.grantsChip ? " + 관제 칩" : "");
                del.noteEn = (del.fuel > 0 ? $"Fuel +{del.fuel}L, " : "") + $"Food +{del.food}, Mist +{del.mist}, Parts +{del.parts}" + (del.grantsChip ? " + Protocol Chip" : "");
            }

            s.pendingDeliveries.Add(del);
            AudioManager.PlaySfx(AudioManager.SFX_INVOICE_STAMP);
            FacilitySystem.AddScadaLog(s,
                $"[화차 적재 완료] 슬롯 {inv.slotCode} 발송. 익일 00:00 반송 예정.",
                $"[CAR LOADED] Slot {inv.slotCode} dispatched. Return due tomorrow 00:00."
            );
            SaveSystem.Save(s);
            return true;
        }

        private static void GrantRandomChip(GameState s)
        {
            var pool = new List<ProtocolChipSO>();
            for (int i = 0; i < ContentDatabase.Chips.Count; i++)
            {
                var c = ContentDatabase.Chips[i];
                if (!s.unlockedChips.Contains(c.chipId)) pool.Add(c);
            }
            if (pool.Count == 0)
            {
                s.parts += 2;
                return;
            }
            var rng = new System.Random(s.seed + s.day * 131);
            var picked = pool[rng.Next(pool.Count)];
            s.unlockedChips.Add(picked.chipId);
            AudioManager.PlaySfx(AudioManager.SFX_CHIP_UNLOCK);
            FacilitySystem.AddScadaLog(s, $"[프로토콜 칩 해금] {picked.nameKo}", $"[CHIP UNLOCKED] {picked.nameEn}");
        }

        public static int GetLine0EndingFuelCost(GameState s)
        {
            return FacilitySystem.HasChip(s, "CHIP_LINE0_TRANSPONDER") ? 0 : 400;
        }

        public static bool IsLine0EndingUnlocked(GameState s)
        {
            return s != null && s.phase == DayPhase.MidnightTrain && s.day >= 10 && s.line0AnomalyCount >= 3;
        }

        public static bool TryTriggerLine0HiddenEnding(GameState s)
        {
            if (!IsLine0EndingUnlocked(s)) return false;
            int cost = GetLine0EndingFuelCost(s);
            if (s.fuel < cost) return false;

            s.fuel -= cost;
            s.phase = DayPhase.Victory;
            EndingRegistry.Unlock("END_LINE0_HIDDEN");
            s.endTitleKo = "히든 엔딩 — 제0노선 [미등록 종착역]";
            s.endTitleEn = "HIDDEN ENDING — LINE 0 [UNLISTED TERMINUS]";
            s.endDescKo = $"Day {s.day}: 00:00 정각, B4 막장 인입선의 콘크리트 벽이 조용히 열렸다. 생존자 {s.residents.Count}명 전원이 송장 번호 없는 은색 화차에 올라탔다. 창밖엔 화산재 대신 깨끗한 흰 눈이 내리고, SCADA 기록에서 521-X 양화나루의 이름은 영구 삭제되었다.";
            s.endDescEn = $"Day {s.day}: At 00:00 sharp, the concrete dead-end wall at B4 slid open. All {s.residents.Count} survivors boarded the unnumbered silver train. Outside the frost-free glass fell clean white snow — and 521-X Yanghwa vanished from every SCADA log forever.";
            string epiKo = StationStoryRunner.BuildDynamicEpilogue(s, "EPILOGUE_LINE0_HIDDEN", true);
            string epiEn = StationStoryRunner.BuildDynamicEpilogue(s, "EPILOGUE_LINE0_HIDDEN", false);
            if (!string.IsNullOrEmpty(epiKo)) s.endDescKo += "\n\n" + epiKo;
            if (!string.IsNullOrEmpty(epiEn)) s.endDescEn += "\n\n" + epiEn;
            AudioManager.PlaySfx(AudioManager.SFX_FLOODGATE_BREACH);
            SaveSystem.Save(s);
            return true;
        }

        public static void AdvanceToNextDay(GameState s)
        {
            if (s.phase == DayPhase.GameOver || s.phase == DayPhase.Victory) return;

            s.day++;
            s.expeditionDoneToday = false;
            var rng = new System.Random(s.seed + s.day * 2027);

            // 0. Process 60 Seconds!-style delayed Echo consequences due today
            EchoSystem.ProcessDueEchoes(s);
            FacilitySystem.CheckGameOver(s);
            if (s.phase == DayPhase.GameOver)
            {
                SaveSystem.Save(s);
                return;
            }
            s.pendingMorningJournal = s.day >= 2 && s.morningJournal != null && s.morningJournal.Count > 0;

            // 1. Tick station flood timers (0 = flooded, never permanent softlock)
            for (int i = 0; i < s.stations.Count; i++)
            {
                var st = s.stations[i];
                if (st.floodTimer > 0)
                {
                    st.floodTimer--;
                    if (st.floodTimer == 0)
                    {
                        var so = ContentDatabase.GetStation(st.stationId);
                        FacilitySystem.AddScadaLog(s,
                            $"[노선 침수] {so.nameKo} 비상발전기 정지 — 침수 구역 전환!",
                            $"[TRACK FLOODED] {so.nameEn} sump generator failed—now flooded!"
                        );
                    }
                }
            }

            // 2. Spawn periodic regen incidents on already-opened stations (every 3 days)
            if (s.day >= 6 && s.day % 3 == 0)
            {
                var openList = new List<StationRuntimeState>();
                for (int i = 0; i < s.stations.Count; i++)
                {
                    var st = s.stations[i];
                    if (st.isOpened && st.stationId != "521-X" && st.stationId != "528" && !st.hasRegenIncident)
                        openList.Add(st);
                }
                if (openList.Count > 0)
                {
                    var target = openList[rng.Next(openList.Count)];
                    target.hasRegenIncident = true;
                    target.regenFuel = rng.Next(260, 420);
                    target.regenParts = rng.Next(1, 3);
                    target.regenTitleKo = "신규 연료탱크·수송 잔해 발견";
                    target.regenTitleEn = "Salvageable Tank & Debris Spotted";
                    var so = ContentDatabase.GetStation(target.stationId);
                    FacilitySystem.AddScadaLog(s,
                        $"[재탐색 포착] {so.nameKo}에 {target.regenTitleKo} (+{target.regenFuel}L).",
                        $"[SENSOR PING] {so.nameEn}: {target.regenTitleEn} (+{target.regenFuel}L)."
                    );
                }
            }

            // 3. Daily shortwave radio broadcasts (Day 1~20) + escalating Line 0 static + living station ambient note
            RadioBroadcasts.EmitForDay(s);
            if (s.line0AnomalyCount >= 1 && s.day % 2 == 1 && AmbientInkMemory.NextRadioGhost(s, out string rKo, out string rEn))
                FacilitySystem.AddRadioLog(s, $"[제0노선 잔향] {rKo}", $"[LINE-0 STATIC] {rEn}");
            if (s.day >= 2 && s.day % 2 == 0 && AmbientInkMemory.NextStationAmbientNote(s, out string aKo, out string aEn))
                FacilitySystem.AddScadaLog(s, $"[역내 동향] {aKo}", $"[DECK NOTE] {aEn}");

            // 4. Day 15+ random crisis deck with 24~48h SCADA local sensor warnings
            if (s.activeCrisis != CrisisType.None)
            {
                s.activeCrisisDaysLeft--;
                if (s.activeCrisisDaysLeft <= 0)
                {
                    s.activeCrisis = CrisisType.None;
                    FacilitySystem.AddScadaLog(s, "[센서 정상화] 극한 위기 파동이 지나갔습니다.", "[SENSORS] Extreme crisis wave subsided.");
                }
            }
            else if (s.upcomingCrisis != CrisisType.None)
            {
                s.upcomingCrisisEtaDays--;
                if (s.upcomingCrisisEtaDays <= 0)
                {
                    s.activeCrisis = s.upcomingCrisis;
                    s.activeCrisisDaysLeft = s.activeCrisis == CrisisType.HeavyRaiderWave ? 1 : 2;
                    s.upcomingCrisis = CrisisType.None;
                    AudioManager.PlaySfx(AudioManager.SFX_BIO_ALERT);
                    FacilitySystem.AddScadaLog(s, "[위기 발발] 예고된 극한 재난 파동이 시작됐습니다!", "[CRISIS ACTIVE] Predicted extreme wave has hit!");
                }
            }
            else if (s.day >= 15 && rng.Next(100) < 30)
            {
                CrisisType[] pool = { CrisisType.ExtremeCold75, CrisisType.GroundwaterSurge, CrisisType.HeavyRaiderWave };
                s.upcomingCrisis = pool[rng.Next(pool.Length)];
                s.upcomingCrisisEtaDays = rng.Next(1, 3); // 24~48h local sensor warning
                string warnKo = s.upcomingCrisis == CrisisType.ExtremeCold75
                    ? $"[SCADA 기압·온도 경보] {s.upcomingCrisisEtaDays * 24}시간 내 -75°C 극한 한파 접근!"
                    : (s.upcomingCrisis == CrisisType.GroundwaterSurge
                        ? $"[SCADA 여진·유량 경보] {s.upcomingCrisisEtaDays * 24}시간 내 지하수 대량 유입 예상!"
                        : $"[B1 열화상 CCTV] {s.upcomingCrisisEtaDays * 24}시간 내 대규모 약탈단 접근 포착!");
                string warnEn = s.upcomingCrisis == CrisisType.ExtremeCold75
                    ? $"[SCADA PRESSURE ALERT] -75°C polar vortex in {s.upcomingCrisisEtaDays * 24}h."
                    : (s.upcomingCrisis == CrisisType.GroundwaterSurge
                        ? $"[SCADA FLOW ALERT] Groundwater surge predicted in {s.upcomingCrisisEtaDays * 24}h."
                        : $"[B1 THERMAL CCTV] Heavy raider group approaching within {s.upcomingCrisisEtaDays * 24}h.");
                FacilitySystem.AddScadaLog(s, warnKo, warnEn);
            }

            // 5. Next-morning expedition return resolves before Morning Gate
            if (s.pendingExpedition != null && s.pendingExpedition.active)
            {
                s.phase = DayPhase.ExpeditionReturn;
                SaveSystem.Save(s);
                return;
            }

            // 6. Phase transition & Morning contact generation
            if (s.policy == B2Policy.None && ((s.day >= 4 && s.residents.Count >= 6) || s.day >= 6))
            {
                s.phase = DayPhase.Day5PolicyChoice;
            }
            else
            {
                s.phase = DayPhase.MorningGate;
            }

            QuarantineSystem.GenerateMorningContacts(s);
            if (s.phase == DayPhase.MorningGate)
                StationStoryRunner.TryQueueMorningStory(s);
            SaveSystem.Save(s);
        }
    }
}
