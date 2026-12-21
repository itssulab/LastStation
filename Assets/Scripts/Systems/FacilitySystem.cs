using UnityEngine;

namespace LastStation
{
    public static class FacilitySystem
    {
        private const char LogLangSep = '\u001F';

        public static void AddScadaLog(GameState s, string msg)
        {
            s.scadaLogs.Insert(0, $"[D{s.day}] {msg}");
            if (s.scadaLogs.Count > 18)
                s.scadaLogs.RemoveAt(s.scadaLogs.Count - 1);
            AudioManager.PlaySfx(AudioManager.SFX_SCADA_LOG);
        }

        public static void AddScadaLog(GameState s, string ko, string en)
        {
            s.scadaLogs.Insert(0, $"[D{s.day}] {ko}{LogLangSep}[D{s.day}] {en}");
            if (s.scadaLogs.Count > 18)
                s.scadaLogs.RemoveAt(s.scadaLogs.Count - 1);
            AudioManager.PlaySfx(AudioManager.SFX_SCADA_LOG);
        }

        public static void AddRadioLog(GameState s, string msg)
        {
            s.radioLogs.Insert(0, $"[D{s.day}] {msg}");
            if (s.radioLogs.Count > 12)
                s.radioLogs.RemoveAt(s.radioLogs.Count - 1);
            AudioManager.PlaySfx(AudioManager.SFX_RADIO_STATIC);
        }

        public static void AddRadioLog(GameState s, string ko, string en)
        {
            s.radioLogs.Insert(0, $"[D{s.day}] {ko}{LogLangSep}[D{s.day}] {en}");
            if (s.radioLogs.Count > 12)
                s.radioLogs.RemoveAt(s.radioLogs.Count - 1);
            AudioManager.PlaySfx(AudioManager.SFX_RADIO_STATIC);
        }

        public static string FormatLogForCurrentLang(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            int sep = raw.IndexOf(LogLangSep);
            if (sep < 0) return raw;
            return Loc.Current == GameLang.KO ? raw.Substring(0, sep) : raw.Substring(sep + 1);
        }

        public static string GetCrisisLabel(CrisisType c)
        {
            switch (c)
            {
                case CrisisType.ExtremeCold75:    return Loc.T("극한 한파 -75°C", "POLAR VORTEX -75°C");
                case CrisisType.GroundwaterSurge: return Loc.T("지하수 역류", "GROUNDWATER SURGE");
                case CrisisType.HeavyRaiderWave:  return Loc.T("대규모 약탈단", "HEAVY RAIDER WAVE");
                default:                          return "";
            }
        }

        public static bool HasChip(GameState s, string chipId)
        {
            return s.unlockedChips != null && s.unlockedChips.Contains(chipId);
        }

        public static bool HasStoryFlag(GameState s, string flag)
        {
            return s != null && s.storyFlags != null && !string.IsNullOrEmpty(flag) && s.storyFlags.Contains(flag);
        }

        public static void SetStoryFlag(GameState s, string flag)
        {
            if (s == null || string.IsNullOrEmpty(flag)) return;
            if (s.storyFlags == null) s.storyFlags = new System.Collections.Generic.List<string>();
            if (!s.storyFlags.Contains(flag)) s.storyFlags.Add(flag);
        }

        public static void ModifyTrust(GameState s, int dEng, int dDoc, int dGuard)
        {
            if (s == null) return;
            s.trustEng = Mathf.Clamp(s.trustEng + dEng, -3, 3);
            s.trustDoc = Mathf.Clamp(s.trustDoc + dDoc, -3, 3);
            s.trustGuard = Mathf.Clamp(s.trustGuard + dGuard, -3, 3);
        }

        public static void AssignNamedSpecialistIfNeeded(GameState s, ResidentData r)
        {
            if (s == null || r == null || r.role == SpecialistRole.None) return;

            // Replace placeholder rescued names with a unique randomized name per run
            if (string.IsNullOrEmpty(r.nameKo) || r.nameKo.StartsWith("구출된 "))
            {
                var rng = new System.Random((s.seed * 31) ^ (s.day * 997) ^ (s.residents.Count * 17));
                QuarantineSystem.PickUniqueName(s, rng, out string nKo, out string nEn);
                r.nameKo = nKo;
                r.nameEn = nEn;
            }

            if (r.role == SpecialistRole.Engineer && string.IsNullOrEmpty(s.namedEngId))
                s.namedEngId = r.id;
            else if (r.role == SpecialistRole.Doctor && string.IsNullOrEmpty(s.namedDocId))
                s.namedDocId = r.id;
            else if (r.role == SpecialistRole.Guard && string.IsNullOrEmpty(s.namedGuardId))
                s.namedGuardId = r.id;
        }

        public static string GetSpecialistDisplayName(GameState s, SpecialistRole role, bool isKo)
        {
            if (s != null)
            {
                string id = role == SpecialistRole.Engineer ? s.namedEngId
                    : (role == SpecialistRole.Doctor ? s.namedDocId
                    : (role == SpecialistRole.Guard ? s.namedGuardId : ""));
                var named = FindResident(s, id);
                if (named != null)
                    return isKo ? named.nameKo : named.nameEn;

                if (s.residents != null)
                {
                    for (int i = 0; i < s.residents.Count; i++)
                    {
                        var r = s.residents[i];
                        if (r != null && !r.isCommander && r.role == role)
                            return isKo ? r.nameKo : r.nameEn;
                    }
                }
            }
            return GetRoleName(role, isKo);
        }

        public static int GetSpecialistTrust(GameState s, SpecialistRole role)
        {
            if (s == null) return 0;
            switch (role)
            {
                case SpecialistRole.Engineer: return s.trustEng;
                case SpecialistRole.Doctor:   return s.trustDoc;
                case SpecialistRole.Guard:    return s.trustGuard;
                default:                      return 0;
            }
        }

        public static string FormatTrustBadge(int trust, bool isKo)
        {
            if (trust == 0) return "";
            return isKo ? $" · 신뢰{trust:+#;-#}" : $" · Trust{trust:+#;-#}";
        }

        public static bool HasEquippedModule(GameState s, MotorcarModule mod)
        {
            return mod != MotorcarModule.None && (s.moduleSlotA == mod || s.moduleSlotB == mod);
        }

        public static int GetSurfaceTemp(GameState s)
        {
            if (s.activeCrisis == CrisisType.ExtremeCold75)
                return -75;

            int d = s.day;
            if (d <= 3) return -15 - (d - 1) * 3;          // -15, -18, -21
            if (d <= 7) return -25 - (d - 4) * 5;          // -25, -30, -35, -40
            if (d <= 14) return -43 - (d - 8) * 2;         // -43 .. -55
            return Mathf.Max(-60, -56 - (d - 15) * 2);     // -56, -58, -60
        }

        public static ResidentData FindResident(GameState s, string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < s.residents.Count; i++)
            {
                if (s.residents[i].id == id) return s.residents[i];
            }
            return null;
        }

        public static StationRuntimeState FindStationRuntime(GameState s, string stationId)
        {
            for (int i = 0; i < s.stations.Count; i++)
            {
                if (s.stations[i].stationId == stationId) return s.stations[i];
            }
            return null;
        }

        public static bool IsStationOpened(GameState s, string stationId)
        {
            var rt = FindStationRuntime(s, stationId);
            return rt != null && rt.isOpened;
        }

        public static bool IsResidentActiveForSlot(ResidentData r, SpecialistRole requiredRole)
        {
            return r != null && r.role == requiredRole && !r.isQuarantined && !r.isFatigued && !r.isOnExpedition && r.injuryDaysLeft <= 0;
        }

        public static int GetActiveBaseWorkers(GameState s)
        {
            if (s == null || s.residents == null) return 0;
            int count = 0;
            for (int i = 0; i < s.residents.Count; i++)
            {
                var r = s.residents[i];
                if (!r.isCommander && !r.isQuarantined && !r.isOnExpedition && !r.isConfirmedInfected && r.injuryDaysLeft <= 0)
                    count++;
            }
            return count;
        }

        public static float GetWorkerFuelMultiplier(GameState s)
        {
            float reduction = Mathf.Min(BalanceConfig.MaxWorkerFuelReduction, GetActiveBaseWorkers(s) * BalanceConfig.WorkerFuelReductionPerPerson);
            return 1f - reduction;
        }

        public static int GetBaseWorkerFoodProduction(GameState s)
        {
            int workers = GetActiveBaseWorkers(s);
            int per = HasChip(s, "CHIP_HYDRO_LED")
                ? Mathf.Max(1, BalanceConfig.WorkersPerFoodProduced - 1)
                : BalanceConfig.WorkersPerFoodProduced;
            return per > 0 ? workers / per : 0;
        }

        public static bool IsGuardActiveAtB1(GameState s)
        {
            return IsResidentActiveForSlot(FindResident(s, s.b1GuardId), SpecialistRole.Guard);
        }

        public static bool IsDoctorActiveAtB2(GameState s)
        {
            return IsResidentActiveForSlot(FindResident(s, s.b2DoctorId), SpecialistRole.Doctor);
        }

        public static bool IsEngineerActiveAtB3(GameState s)
        {
            return IsResidentActiveForSlot(FindResident(s, s.b3EngineerId), SpecialistRole.Engineer);
        }

        public static void AutoAssignSpecialistIfEmpty(GameState s, ResidentData r)
        {
            if (r == null || r.isQuarantined || r.role == SpecialistRole.None) return;
            if (r.role == SpecialistRole.Guard && string.IsNullOrEmpty(s.b1GuardId)) s.b1GuardId = r.id;
            else if (r.role == SpecialistRole.Doctor && string.IsNullOrEmpty(s.b2DoctorId)) s.b2DoctorId = r.id;
            else if (r.role == SpecialistRole.Engineer && string.IsNullOrEmpty(s.b3EngineerId)) s.b3EngineerId = r.id;
        }

        public static void ClearFloorSlotsFor(GameState s, string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            if (s.b1GuardId == id) s.b1GuardId = "";
            if (s.b2DoctorId == id) s.b2DoctorId = "";
            if (s.b3EngineerId == id) s.b3EngineerId = "";
        }

        public static int GetMaxInfirmaryBeds(GameState s)
        {
            int beds = 1;
            if (IsDoctorActiveAtB2(s)) beds += 1;
            if (HasChip(s, "CHIP_EXTRA_BED")) beds += 1;
            return beds;
        }

        public static int GetOccupiedInfirmaryBeds(GameState s)
        {
            int count = 0;
            for (int i = 0; i < s.residents.Count; i++)
            {
                if (s.residents[i].isQuarantined) count++;
            }
            return count;
        }

        public static int GetRecommendedCap(GameState s)
        {
            return s.policy == B2Policy.OpenRation ? 14 : 10;
        }

        public static float GetGridMultiplier(GameState s)
        {
            var st512 = FindStationRuntime(s, "512");
            var st526 = FindStationRuntime(s, "526");
            bool g512 = st512 != null && st512.isOpened;
            bool g526 = st526 != null && st526.isOpened;
            if (g512 && g526) return 0.60f;
            if (g512 || g526) return 0.75f;
            return 1.00f;
        }

        public static float GetHeatDemandPU(GameState s)
        {
            int temp = GetSurfaceTemp(s);
            float coldFactor = Mathf.Abs(temp) / 15f;
            float doorFactor = s.b1DoorLv == 1 ? 1.0f : (s.b1DoorLv == 2 ? 0.65f : 0.42f);
            float pu = 19.0f * coldFactor * doorFactor + s.residents.Count * 1.5f;
            if (HasChip(s, "CHIP_NIGHT_ECO")) pu *= 0.80f;
            return pu;
        }

        public static float GetPumpDemandPU(GameState s)
        {
            int cappedDay = Mathf.Min(s.day, 20);
            float plantFactor = s.b3PlantLv == 1 ? 1.0f : (s.b3PlantLv == 2 ? 0.78f : 0.60f);
            float pu = (23.0f + cappedDay * 0.45f) * plantFactor;
            if (s.activeCrisis == CrisisType.GroundwaterSurge) pu *= 1.55f;
            if (HasChip(s, "CHIP_SUMP_INVERTER")) pu *= 0.80f;
            return pu;
        }

        public static float GetVentDemandPU(GameState s)
        {
            int cappedDay = Mathf.Min(s.day, 20);
            float plantFactor = s.b3PlantLv == 1 ? 1.0f : (s.b3PlantLv == 2 ? 0.78f : 0.60f);
            return (15.0f + s.residents.Count * 1.7f + cappedDay * 0.5f) * plantFactor;
        }

        public static int CalcProjectedFuelCost(GameState s)
        {
            float h = GetHeatDemandPU(s) * Mathf.Clamp(s.heatRatio, 0f, 1.2f);
            float p = GetPumpDemandPU(s) * Mathf.Clamp(s.pumpRatio, 0f, 1.2f);
            float v = GetVentDemandPU(s) * Mathf.Clamp(s.ventRatio, 0f, 1.2f);
            float engMult = IsEngineerActiveAtB3(s) ? 0.80f : 1.0f;
            float policyFuelMult = s.policy == B2Policy.StrictElite ? 0.85f
                : (s.policy == B2Policy.OpenRation ? 1.10f : 1.0f);
            float gridMult = GetGridMultiplier(s);
            float workerMult = GetWorkerFuelMultiplier(s);
            return Mathf.CeilToInt((h + p + v) * 6.1f * gridMult * engMult * policyFuelMult * workerMult);
        }

        public static int CalcDailyFoodNeed(GameState s)
        {
            float perPerson = s.policy == B2Policy.OpenRation
                ? BalanceConfig.FoodPerPersonOpenRation
                : BalanceConfig.FoodPerPersonNormal;
            return Mathf.CeilToInt(s.residents.Count * perPerson);
        }

        private static void CalcPowerSystemDeltas(float effPump, float effVent, float effHeat, bool hasStrictGate, out float dWater, out float dContam, out float dDisc)
        {
            if (effPump >= 1.05f) dWater = -5.5f;
            else if (effPump >= 0.99f) dWater = -3.5f;
            else if (effPump >= BalanceConfig.PowerEcoThreshold) dWater = 18f * (1f - effPump);
            else dWater = 4.5f + 65f * (BalanceConfig.PowerEcoThreshold - effPump);

            float extraPurge = hasStrictGate ? 2.0f : 0f;
            if (effVent >= 0.99f)
            {
                float over = Mathf.Clamp01((effVent - 1.0f) / 0.2f);
                dContam = -(Mathf.Lerp(6.0f, 14.0f, over) + extraPurge);
            }
            else if (effVent >= BalanceConfig.PowerEcoThreshold)
            {
                dContam = 14f * (1f - effVent);
            }
            else
            {
                dContam = 3.5f + 42f * (BalanceConfig.PowerEcoThreshold - effVent);
            }

            if (effHeat >= 0.99f) dDisc = 0f;
            else if (effHeat >= BalanceConfig.PowerEcoThreshold) dDisc = 18f * (1f - effHeat);
            else dDisc = 4.5f + 50f * (BalanceConfig.PowerEcoThreshold - effHeat);
        }

        public static void CalcNightGaugeDeltas(GameState s, out float dWater, out float dContam, out float dDisc)
        {
            int projFuel = CalcProjectedFuelCost(s);
            float scale = (projFuel > 0 && s.fuel < projFuel) ? Mathf.Clamp01((float)s.fuel / projFuel) : 1f;

            float effPump = Mathf.Clamp(s.pumpRatio * scale, 0f, 1.2f);
            float effVent = Mathf.Clamp(s.ventRatio * scale, 0f, 1.2f);
            float effHeat = Mathf.Clamp(s.heatRatio * scale, 0f, 1.2f);

            CalcPowerSystemDeltas(effPump, effVent, effHeat, HasChip(s, "CHIP_STRICT_GATE"), out dWater, out dContam, out dDisc);
            if (HasChip(s, "CHIP_SUMP_INVERTER")) dWater -= 1.5f;
            if (IsEngineerActiveAtB3(s)) dWater -= 2.0f;

            int foodNeed = CalcDailyFoodNeed(s);
            int availableFood = s.food + GetBaseWorkerFoodProduction(s);
            if (availableFood >= foodNeed)
            {
                if (s.policy == B2Policy.OpenRation) dDisc -= 3f;
                else if (s.policy == B2Policy.StrictElite) dDisc += 2f;
                else dDisc -= 1f;
                if (HasChip(s, "CHIP_MORALE_PA")) dDisc -= 2f;
            }
            else
            {
                dDisc += 24f;
            }

            int cap = GetRecommendedCap(s);
            if (s.residents.Count > cap)
                dDisc += (s.residents.Count - cap) * 3f;

            // Unquarantined confirmed infected leak spores (skip crew currently out on tunnel expedition)
            for (int i = 0; i < s.residents.Count; i++)
            {
                var r = s.residents[i];
                if (!r.isOnExpedition && !r.isQuarantined && r.isConfirmedInfected)
                    dContam += 8f;
            }
        }

        public static void ResolveNightPlant(GameState s)
        {
            // Clear yesterday's morning journal and record tonight's causal events
            if (s.morningJournal == null) s.morningJournal = new System.Collections.Generic.List<JournalEntry>();
            s.morningJournal.Clear();

            int projectedFuel = CalcProjectedFuelCost(s);
            bool fuelShort = (projectedFuel > 0 && s.fuel < projectedFuel) || (s.fuel <= 0 && projectedFuel == 0);
            float scale = 1f;
            if (projectedFuel > 0 && s.fuel < projectedFuel)
            {
                scale = Mathf.Clamp01((float)s.fuel / projectedFuel);
                s.fuel = 0;
            }
            else
            {
                s.fuel = Mathf.Max(0, s.fuel - projectedFuel);
            }

            float effPump = Mathf.Clamp(s.pumpRatio * scale, 0f, 1.2f);
            float effVent = Mathf.Clamp(s.ventRatio * scale, 0f, 1.2f);
            float effHeat = Mathf.Clamp(s.heatRatio * scale, 0f, 1.2f);

            CalcPowerSystemDeltas(effPump, effVent, effHeat, HasChip(s, "CHIP_STRICT_GATE"), out float dWater, out float dContam, out float dDisc);
            if (HasChip(s, "CHIP_SUMP_INVERTER")) dWater -= 1.5f;
            if (IsEngineerActiveAtB3(s)) dWater -= 2.0f;
            s.waterLevel += dWater;
            s.contamination += dContam;
            s.discontent += dDisc;

            if (fuelShort)
            {
                s.blackoutDays++;
                AudioManager.PlaySfx(AudioManager.SFX_BLACKOUT_DOWN);
                EchoSystem.AddJournalEntry(s, 92,
                    $"비상 정전 {s.blackoutDays}/{BalanceConfig.MaxBlackoutDays}일차! 경유가 바닥나 B2 객실이 영하로 곤두박질쳤다.",
                    $"Blackout {s.blackoutDays}/{BalanceConfig.MaxBlackoutDays}! With diesel dry, B2 temperatures plunged below freezing.", 2);
                AddScadaLog(s,
                    $"[비상 정전 {s.blackoutDays}/{BalanceConfig.MaxBlackoutDays}일] 경유 부족! 비상 배터리로 버티는 중 — 내일 경유 미확보 시 역사 동결!",
                    $"[BLACKOUT {s.blackoutDays}/{BalanceConfig.MaxBlackoutDays}] Diesel depleted. Running on backup cells—secure fuel before next nightfall or freeze.");
            }
            else
            {
                s.blackoutDays = 0;
            }

            // Active citizen hydroponic / ration stretching bonus
            int workerFood = GetBaseWorkerFoodProduction(s);
            if (workerFood > 0)
            {
                s.food += workerFood;
                AddScadaLog(s,
                    $"[B2 자급 작업] 가동 인력 배급 정비·수경 재배로 식량 +{workerFood} 확보.",
                    $"[B2 UPKEEP] Active crew tended hydroponics & ration prep: +{workerFood} Food.");
            }

            // Food consumption (integer ceil) & famine counter
            int foodNeed = CalcDailyFoodNeed(s);
            if (s.food >= foodNeed)
            {
                s.food -= foodNeed;
                s.famineDays = 0;
                if (s.policy == B2Policy.OpenRation) s.discontent -= 3f;
                else if (s.policy == B2Policy.StrictElite) s.discontent += 2f;
                else s.discontent -= 1f;
                if (HasChip(s, "CHIP_MORALE_PA")) s.discontent -= 2f;
            }
            else
            {
                s.food = 0;
                s.famineDays++;
                s.discontent += 24f;
                EchoSystem.AddJournalEntry(s, 90,
                    $"식량 완전 고갈 ({s.famineDays}일째)! 빈 배식판 앞에서 주민들의 눈빛이 거칠어졌다.",
                    $"Zero rations ({s.famineDays}d straight)! Empty trays leave residents glaring across the dark platform.", 2);
                AddScadaLog(s,
                    $"[경보] 식량 고갈 ({s.famineDays}/3일)! 시민 불만도 급등 (+24%)",
                    $"[ALERT] Rations exhausted ({s.famineDays}/3d)—Unrest spiking (+24%).");
            }

            // Soft population cap overcrowding penalty
            int cap = GetRecommendedCap(s);
            if (s.residents.Count > cap)
            {
                int over = s.residents.Count - cap;
                s.discontent += over * 3f;
            }

            // Medical, Real Person-to-Person Contagion, Escalation, Sanity & Mortality
            ProcessNightContagionAndMedical(s, effVent);

            // Track loneliness counter (Commander left completely alone)
            if (s.residents.Count <= 1)
            {
                s.aloneDays++;
                EchoSystem.AddJournalEntry(s, 88,
                    $"역사에 아무도 남지 않았다({s.aloneDays}/3일). 텅 빈 승강장에 발전기 소음만 울린다.",
                    $"Completely alone in 521-X ({s.aloneDays}/3d). Only the generator hums across empty concrete.", 2);
            }
            else
            {
                s.aloneDays = 0;
            }

            s.waterLevel = Mathf.Clamp(s.waterLevel, 0f, 100f);
            s.contamination = Mathf.Clamp(s.contamination, 0f, 100f);
            s.discontent = Mathf.Clamp(s.discontent, 0f, 100f);

            // Always include a concise night operational summary as low-priority fallback entry
            EchoSystem.AddJournalEntry(s, 10,
                $"야간 정산: 경유 -{projectedFuel}L · 식량 -{foodNeed} | 수위 {s.waterLevel:0}% · 포자 {s.contamination:0}% · 불만 {s.discontent:0}%",
                $"Night Ops: Fuel -{projectedFuel}L · Food -{foodNeed} | Water {s.waterLevel:0}% · Spore {s.contamination:0}% · Unrest {s.discontent:0}%", 0);

            AddScadaLog(s,
                $"[야간 정산] 경유 -{projectedFuel}L, 식량 -{foodNeed}. 수위 {s.waterLevel:0}% / 포자 {s.contamination:0}% / 불만 {s.discontent:0}%.",
                $"[NIGHT LOG] Fuel -{projectedFuel}L, Food -{foodNeed} | Water {s.waterLevel:0}% · Spore {s.contamination:0}% · Unrest {s.discontent:0}%."
            );

            CheckGameOver(s);
            SaveSystem.Save(s);
        }

        private static void SyncLegacySporeFlags(ResidentData r)
        {
            if (r == null) return;
            if (r.sporeStage == SporeStage.Clean)
            {
                if (r.isConfirmedInfected) r.sporeStage = SporeStage.Symptomatic;
                else if (r.isInfectedLatent) r.sporeStage = SporeStage.Latent;
            }
            r.isInfectedLatent = r.sporeStage == SporeStage.Latent;
            r.isConfirmedInfected = r.sporeStage >= SporeStage.Symptomatic;
        }

        private static void ProcessNightContagionAndMedical(GameState s, float effVent)
        {
            bool docActive = IsDoctorActiveAtB2(s);

            // 1. Sync legacy infection flags -> SporeStage and collect active unquarantined spreaders
            var carriers = new System.Collections.Generic.List<ResidentData>();
            int activeInfectedCount = 0;
            for (int i = 0; i < s.residents.Count; i++)
            {
                var r = s.residents[i];
                SyncLegacySporeFlags(r);
                if (r.isOnExpedition) continue;
                if (!r.isQuarantined && r.sporeStage >= SporeStage.Latent)
                {
                    carriers.Add(r);
                    activeInfectedCount++;
                }
            }

            // 2. Real Person-to-Person Contagion in B2 (even asymptomatic Latent carriers can spread!)
            if (carriers.Count > 0)
            {
                int ventPenalty = effVent < BalanceConfig.PowerEcoThreshold ? 25 : 0;
                int envPenalty = s.contamination >= 50f ? 15 : 0;
                int nonCmdTotal = Mathf.Max(1, s.residents.Count - 1);
                bool commanderExposed = activeInfectedCount * 2 >= nonCmdTotal || carriers.Exists(c => c.sporeStage == SporeStage.Severe);

                for (int cIdx = 0; cIdx < carriers.Count; cIdx++)
                {
                    var carrier = carriers[cIdx];
                    int baseChance = carrier.sporeStage == SporeStage.Severe ? 55
                        : (carrier.sporeStage == SporeStage.Symptomatic ? 35 : 15);
                    int chance = Mathf.Clamp(baseChance + ventPenalty + envPenalty, 5, 85);

                    for (int tIdx = 0; tIdx < s.residents.Count; tIdx++)
                    {
                        var target = s.residents[tIdx];
                        if (target == carrier || target.isOnExpedition || target.isQuarantined) continue;
                        if (target.sporeStage != SporeStage.Clean) continue;
                        if (target.isCommander && !commanderExposed) continue;

                        if (GameRng.NextInt(s, 100) < chance)
                        {
                            target.sporeStage = SporeStage.Latent;
                            target.isInfectedLatent = true;
                            target.latentDaysLeft = 2;
                            target.sporeStageDays = 0;
                            target.infectedByNameKo = string.IsNullOrEmpty(carrier.nameKo) ? "외부 유입자" : carrier.nameKo;
                            target.infectedByNameEn = string.IsNullOrEmpty(carrier.nameEn) ? "an outsider" : carrier.nameEn;
                            target.infectedDay = s.day;
                            if (string.IsNullOrEmpty(s.lastPlagueSourceKo))
                            {
                                s.lastPlagueSourceKo = target.infectedByNameKo;
                                s.lastPlagueSourceEn = target.infectedByNameEn;
                            }
                            // Cap to 1 new victim per carrier per night so spread feels tense & observable, not instant 1-turn wipe
                            break;
                        }
                    }
                }
            }

            // 3. Individual Progression, Recovery, Sanity, and Mortality
            var deadList = new System.Collections.Generic.List<ResidentData>();
            for (int i = 0; i < s.residents.Count; i++)
            {
                var r = s.residents[i];
                if (r.isOnExpedition) continue;

                // Injury healing
                if (r.injuryDaysLeft > 0)
                {
                    int healStep = (docActive ? 2 : 1) + (HasChip(s, "CHIP_TRAUMA_KIT") ? 1 : 0);
                    r.injuryDaysLeft = Mathf.Max(0, r.injuryDaysLeft - healStep);
                    if (r.injuryDaysLeft == 0)
                    {
                        AutoAssignSpecialistIfEmpty(s, r);
                        AddScadaLog(s,
                            $"[의무실] 부상자 {r.nameKo} 회복 완료 — 정상 임무 복귀.",
                            $"[INFIRMARY] {r.nameEn} cleared medical recovery—back on active duty.");
                    }
                }

                // Sanity drift from starvation, high contamination, or untreated infection
                if (!r.isCommander)
                {
                    if (r.sporeStage == SporeStage.Severe || (r.sporeStage == SporeStage.Symptomatic && s.contamination >= 55f))
                    {
                        if (r.sanity < SanityState.Feral) r.sanity = (SanityState)((int)r.sanity + 1);
                    }
                    else if (s.famineDays >= 2 || s.discontent >= 75f)
                    {
                        if (r.sanity < SanityState.Broken) r.sanity = (SanityState)((int)r.sanity + 1);
                    }
                    else if (s.famineDays == 0 && s.discontent < 40f && r.sporeStage == SporeStage.Clean && r.sanity > SanityState.Stable && r.sanity < SanityState.Feral)
                    {
                        r.sanity = (SanityState)((int)r.sanity - 1);
                    }
                }

                // Quarantine vs Unquarantined progression
                if (r.isQuarantined)
                {
                    if (r.isObservationOnly)
                    {
                        int step = docActive ? 2 : 1;
                        r.quarantineDaysLeft = Mathf.Max(0, r.quarantineDaysLeft - step);
                        if (r.quarantineDaysLeft == 0)
                        {
                            r.isObservationOnly = false;
                            if (r.sporeStage == SporeStage.Clean)
                            {
                                r.isQuarantined = false;
                                AutoAssignSpecialistIfEmpty(s, r);
                                EchoSystem.AddJournalEntry(s, 40,
                                    $"{r.nameKo}은(는) 단순 동상 발열로 판명되어 격리 해제됐다.",
                                    $"{r.nameEn} tested clear—just frostbite chills, released from isolation.", 0);
                                AddScadaLog(s,
                                    $"[의무실] {r.nameKo} 단순 동상 발열 판명 — 치료제 소모 없이 완치 복귀!",
                                    $"[INFIRMARY] {r.nameEn} confirmed frostbite fever—cleared (0 Medkits).");
                            }
                            else
                            {
                                r.sporeStage = SporeStage.Symptomatic;
                                r.isConfirmedInfected = true;
                                r.isInfectedLatent = false;
                                r.sporeStageDays = 0;
                                r.quarantineDaysLeft = 2;
                                EchoSystem.AddJournalEntry(s, 78,
                                    $"격리 관찰 중이던 {r.nameKo}이(가) 심부 포자 양성 확진! 음압 병상이 전염을 막고 있다.",
                                    $"{r.nameEn} tested Spore-Positive inside isolation! Negative pressure holds the spread.", 1);
                                AddScadaLog(s,
                                    $"[의무실] {r.nameKo} 포자 양성 확진! 음압 병상이 전염 확산을 차단 중입니다. (치료제 투여/의사 요양/추방 가능)",
                                    $"[INFIRMARY] {r.nameEn} confirmed Spore+. Contained in Isolation Bed (Cure / Doctor care / Expel).");
                            }
                        }
                    }
                    else if (r.sporeStage >= SporeStage.Symptomatic)
                    {
                        if (docActive)
                        {
                            r.quarantineDaysLeft = Mathf.Max(0, r.quarantineDaysLeft - 1);
                            if (r.quarantineDaysLeft == 0)
                            {
                                r.isQuarantined = false;
                                r.sporeStage = SporeStage.Clean;
                                r.isConfirmedInfected = false;
                                r.isInfectedLatent = false;
                                r.sporeStageDays = 0;
                                if (r.sanity == SanityState.Feral) r.sanity = SanityState.Anxious;
                                AutoAssignSpecialistIfEmpty(s, r);
                                string docKo = GetSpecialistDisplayName(s, SpecialistRole.Doctor, true);
                                string docEn = GetSpecialistDisplayName(s, SpecialistRole.Doctor, false);
                                EchoSystem.AddJournalEntry(s, 55,
                                    $"{docKo}의 집중 케어로 격리실의 {r.nameKo}이(가) 치료제 없이 완치됐다!",
                                    $"Under {docEn}'s dedicated care in isolation, {r.nameEn} recovered without Medkits!", 0);
                                AddScadaLog(s,
                                    $"[의무실] 전담 의사 집중 케어로 {r.nameKo} 치료제 없이 자연 회복!",
                                    $"[INFIRMARY] Attending Doctor stabilized {r.nameEn}—full recovery achieved (0 Medkits).");
                            }
                        }
                        else if (r.sporeStage == SporeStage.Severe)
                        {
                            r.sporeStageDays++;
                            if (r.sporeStageDays >= 3) deadList.Add(r);
                        }
                    }
                    else
                    {
                        r.isQuarantined = false;
                    }
                }
                else if (r.sporeStage == SporeStage.Severe)
                {
                    r.sporeStageDays++;
                    s.contamination += 12f;
                    AudioManager.PlaySfx(AudioManager.SFX_BIO_ALERT);
                    if (r.sporeStageDays >= 2)
                    {
                        deadList.Add(r);
                    }
                    else
                    {
                        EchoSystem.AddJournalEntry(s, 95,
                            $"[위독] {r.nameKo}의 포자 감염이 중증 말기로 악화됐다! 오늘 치료하지 않으면 사망한다!",
                            $"[CRITICAL] {r.nameEn}'s spore infection hit terminal stage! Cure or isolate today or lose them!", 2);
                        AddScadaLog(s,
                            $"[생체 위독] {r.nameKo} 중증 포자 말기 (+12% · 내일 사망 위험)!",
                            $"[BIO-CRITICAL] {r.nameEn} terminal spore stage (+12% · lethal tomorrow)!");
                    }
                }
                else if (r.sporeStage == SporeStage.Symptomatic)
                {
                    r.sporeStageDays++;
                    s.contamination += 8f;
                    AudioManager.PlaySfx(AudioManager.SFX_BIO_ALERT);
                    if (r.sporeStageDays >= 2)
                    {
                        r.sporeStage = SporeStage.Severe;
                        r.sporeStageDays = 0;
                        EchoSystem.AddJournalEntry(s, 90,
                            $"방치된 감염자 {r.nameKo}이(가) 피를 토하며 중증(Severe)으로 악화됐다! B2 전염 위험이 폭증한다.",
                            $"Untreated {r.nameEn} escalated to Severe stage, coughing pale spores across B2!", 2);
                        AddScadaLog(s,
                            $"[생체 경보] {r.nameKo} 중증 악화! B2에서 즉시 격리·투약·추방하세요!",
                            $"[BIO-ALERT] {r.nameEn} worsened to Severe! Isolate, Cure, or Expel in B2!");
                    }
                    else
                    {
                        AddScadaLog(s,
                            $"[생체 경보] 미격리 감염자 {r.nameKo} 포자 전염 확산 중 (+8%)! 병상 격리·치료제 투여·추방 필요!",
                            $"[BIO-ALERT] Unisolated {r.nameEn} spreading spores (+8%)! Isolate, Cure, or Expel!");
                    }
                }
                else if (r.sporeStage == SporeStage.Latent)
                {
                    r.latentDaysLeft--;
                    if (r.latentDaysLeft <= 0)
                    {
                        r.sporeStage = SporeStage.Symptomatic;
                        r.isInfectedLatent = false;
                        r.isConfirmedInfected = true;
                        r.sporeStageDays = 0;
                        s.contamination += 8f;
                        string srcKo = !string.IsNullOrEmpty(r.infectedByNameKo)
                            ? $"{Mathf.Max(1, s.day - r.infectedDay)}일 전 [{r.infectedByNameKo}]에게서 옮은 포자가 "
                            : "숨어 있던 잠복 포자가 ";
                        string srcEn = !string.IsNullOrEmpty(r.infectedByNameEn)
                            ? $"Spores caught from [{r.infectedByNameEn}] ({Mathf.Max(1, s.day - r.infectedDay)}d ago) erupted in "
                            : "Latent spores erupted in ";
                        EchoSystem.AddJournalEntry(s, 86,
                            $"{srcKo}{r.nameKo}에게 발현했다! 즉시 격리하지 않으면 옆 사람에게 번진다.",
                            $"{srcEn}{r.nameEn}! Isolate immediately before contagion spreads across B2.", 2);
                        AddScadaLog(s,
                            $"[생체 경보] {r.nameKo} 잠복 포자 발현 (+8%)! B2에서 [병상 격리/치료제 투여/추방] 조치하세요!",
                            $"[BIO-ALERT] {r.nameEn} latent spores erupted (+8%)! Isolate, Cure, or Expel in B2!");
                    }
                }
            }

            // 4. Process Plague Deaths!
            for (int d = 0; d < deadList.Count; d++)
            {
                var victim = deadList[d];
                s.totalDeaths++;
                s.plagueDeaths++;
                if (victim.isCommander)
                {
                    // Commander succumbed to terminal contagion -> White Silence Bad Ending!
                    TriggerPlagueGameOver(s);
                    return;
                }

                ClearFloorSlotsFor(s, victim.id);
                s.residents.Remove(victim);
                if (s.deadResidentNamesKo == null) s.deadResidentNamesKo = new System.Collections.Generic.List<string>();
                if (s.deadResidentNamesEn == null) s.deadResidentNamesEn = new System.Collections.Generic.List<string>();
                s.deadResidentNamesKo.Add(victim.nameKo);
                s.deadResidentNamesEn.Add(victim.nameEn);
                s.discontent = Mathf.Min(100f, s.discontent + 15f);
                s.contamination = Mathf.Min(100f, s.contamination + 10f);

                string originKo = !string.IsNullOrEmpty(victim.infectedByNameKo) ? $" ({victim.infectedByNameKo}발 전염)" : "";
                string originEn = !string.IsNullOrEmpty(victim.infectedByNameEn) ? $" (from {victim.infectedByNameEn})" : "";
                EchoSystem.AddJournalEntry(s, 100,
                    $"[사망] {victim.nameKo}이(가) 심부 포자 말기 증세로 숨을 거두었다{originKo}. 역내가 얼어붙은 침묵에 잠겼다.",
                    $"[DECEASED] {victim.nameEn} succumbed to terminal deep spores{originEn}. Cold silence falls over B2.", 2);
                AddScadaLog(s,
                    $"[사망 보고] {victim.nameKo} 포자 감염 사망{originKo}! (불만 +15% · 포자 +10%)",
                    $"[CASUALTY] {victim.nameEn} died of spore contagion{originEn}! (+15% Unrest · +10% Spore)");
            }
        }

        public static bool TrySprayStationMist(GameState s)
        {
            if (s == null || s.mist <= 0 || s.contamination <= 0.05f) return false;
            s.mist--;
            s.contamination = Mathf.Max(0f, s.contamination - 20f);
            AudioManager.PlaySfx(AudioManager.SFX_MIST_SPRAY);
            AddScadaLog(s,
                "[긴급 방역] 공조 덕트에 제독 미스트 1통 분사 — 역사 포자 오염도 -20% 즉시 정화!",
                "[EMERGENCY PURGE] Released 1 Decon Mist into HVAC—Station Spore -20%.");
            SaveSystem.Save(s);
            return true;
        }

        // Option 1: Move symptomatic unquarantined resident into an empty B2 bed (0 Meds!)
        public static bool TryIsolateResidentToBed(GameState s, string residentId)
        {
            if (GetOccupiedInfirmaryBeds(s) >= GetMaxInfirmaryBeds(s)) return false;
            var r = FindResident(s, residentId);
            if (r == null || r.isCommander || r.isOnExpedition || r.isQuarantined || !r.isConfirmedInfected) return false;

            ClearFloorSlotsFor(s, r.id);
            r.isQuarantined = true;
            r.isObservationOnly = false;
            r.quarantineDaysLeft = 2;
            AudioManager.PlaySfx(AudioManager.SFX_AIRLOCK_HISS);
            AddScadaLog(s,
                $"[의무실] {r.nameKo} 음압 병상 긴급 격리 수용 (치료제 소모 0, 역내 오염 확산 차단!).",
                $"[INFIRMARY] {r.nameEn} placed in Isolation Bed (0 Medkits, spore leak stopped).");
            SaveSystem.Save(s);
            return true;
        }

        // Option 2: Spend 1 Medkit for instant full cure (infection or injury)
        public static bool TryAdministerMeds(GameState s, string residentId)
        {
            if (s.meds <= 0) return false;
            var r = FindResident(s, residentId);
            if (r == null || r.isOnExpedition || (!r.isQuarantined && !r.isConfirmedInfected && !r.isInfectedLatent && r.injuryDaysLeft <= 0)) return false;

            s.meds--;
            r.isQuarantined = false;
            r.isObservationOnly = false;
            r.quarantineDaysLeft = 0;
            r.sporeStage = SporeStage.Clean;
            r.sporeStageDays = 0;
            r.isInfectedLatent = false;
            r.isConfirmedInfected = false;
            r.latentDaysLeft = 0;
            r.injuryDaysLeft = 0;
            if (r.sanity == SanityState.Feral) r.sanity = SanityState.Anxious;
            s.contamination = Mathf.Max(0f, s.contamination - 4f);
            AutoAssignSpecialistIfEmpty(s, r);
            AudioManager.PlaySfx(AudioManager.SFX_MED_INJECT);
            AddScadaLog(s,
                $"[의무실] {r.nameKo} 종합 치료제 투여 — 감염·부상 즉시 치료 (치료제 -1).",
                $"[INFIRMARY] {r.nameEn} treated with full Medkit — infection/injury cured (-1 Medkit).");
            SaveSystem.Save(s);
            return true;
        }

        // Option 3: Emergency Banishment of sick/quarantined resident (0 Medkits, frees bed, +12% Unrest)
        public static bool TryBanishSickResident(GameState s, string residentId)
        {
            var r = FindResident(s, residentId);
            if (r == null || r.isCommander || r.isOnExpedition || (!r.isQuarantined && !r.isConfirmedInfected)) return false;

            ClearFloorSlotsFor(s, r.id);
            s.residents.Remove(r);
            s.banishCount++;
            float pen = HasChip(s, "CHIP_MORALE_PA") ? 8f : 12f;
            s.discontent = Mathf.Min(100f, s.discontent + pen);
            AudioManager.PlaySfx(AudioManager.SFX_SHUTTER_SLAM);
            AddScadaLog(s,
                $"[강제 추방] 감염/의심자 {r.nameKo} 카드 정지 추방 (치료제 소모 0, 불만 +{pen:0}%).",
                $"[EXPELLED] {r.nameEn} revoked from station (0 Medkits, +{pen:0}% Unrest).");
            CheckGameOver(s);
            SaveSystem.Save(s);
            return true;
        }

        public static int GetUpgradeCost(int currentLv, bool isB1Door)
        {
            if (currentLv == 1) return isB1Door ? 3 : 4;
            if (currentLv == 2) return isB1Door ? 5 : 6;
            return 999;
        }

        public static int GetUpgradeCost(GameState s, int currentLv, bool isB1Door)
        {
            int baseCost = GetUpgradeCost(currentLv, isB1Door);
            if (baseCost >= 999) return baseCost;
            return (s != null && IsEngineerActiveAtB3(s)) ? Mathf.Max(1, baseCost - 1) : baseCost;
        }

        public static int GetModuleCraftCost(GameState s)
        {
            return (s != null && IsEngineerActiveAtB3(s)) ? 3 : 4;
        }

        public static bool TryUpgradeB1Door(GameState s)
        {
            if (s.b1DoorLv >= 3) return false;
            int cost = GetUpgradeCost(s, s.b1DoorLv, true);
            if (s.parts < cost) return false;
            s.parts -= cost;
            s.b1DoorLv++;
            AudioManager.PlaySfx(AudioManager.SFX_BUILD_UPGRADE);
            AddScadaLog(s,
                $"[시공 완료] B1 방폭셔터 Lv.{s.b1DoorLv} 승급 (부품 -{cost}).",
                $"[BUILD] B1 Blast Shutter upgraded to Lv.{s.b1DoorLv} (-{cost} Pt).");
            SaveSystem.Save(s);
            return true;
        }

        public static bool TryUpgradeB3Plant(GameState s)
        {
            if (s.b3PlantLv >= 3) return false;
            int cost = GetUpgradeCost(s, s.b3PlantLv, false);
            if (s.parts < cost) return false;
            s.parts -= cost;
            s.b3PlantLv++;
            AudioManager.PlaySfx(AudioManager.SFX_BUILD_UPGRADE);
            AddScadaLog(s,
                $"[시공 완료] B3 플랜트 Lv.{s.b3PlantLv} 승급 (부품 -{cost}).",
                $"[BUILD] B3 Plant upgraded to Lv.{s.b3PlantLv} (-{cost} Pt).");
            SaveSystem.Save(s);
            return true;
        }

        public static bool TryUpgradeMotorcar(GameState s)
        {
            if (s.motorcarLv >= 3) return false;
            int cost = GetUpgradeCost(s, s.motorcarLv, false);
            if (s.parts < cost) return false;
            s.parts -= cost;
            s.motorcarLv++;
            AudioManager.PlaySfx(AudioManager.SFX_BUILD_UPGRADE);
            AddScadaLog(s,
                $"[시공 완료] B4 원정 모터카 Lv.{s.motorcarLv} 승급 (부품 -{cost}).",
                $"[BUILD] B4 Motorcar upgraded to Lv.{s.motorcarLv} (-{cost} Pt).");
            SaveSystem.Save(s);
            return true;
        }

        public static bool CanCraftModule(GameState s, MotorcarModule mod, out string lockReasonKo, out string lockReasonEn)
        {
            lockReasonKo = "";
            lockReasonEn = "";
            if (mod == MotorcarModule.None || s.unlockedModules.Contains(mod)) return false;
            if (mod == MotorcarModule.DrainPump && !IsStationOpened(s, "234-3"))
            {
                lockReasonKo = "234-3 신정기지 개통 필요";
                lockReasonEn = "Open 234-3 Depot first";
                return false;
            }
            return s.parts >= GetModuleCraftCost(s);
        }

        public static bool TryCraftModule(GameState s, MotorcarModule mod)
        {
            if (!CanCraftModule(s, mod, out _, out _)) return false;
            int cost = GetModuleCraftCost(s);
            s.parts -= cost;
            s.unlockedModules.Add(mod);
            if (s.moduleSlotA == MotorcarModule.None) s.moduleSlotA = mod;
            else if (s.moduleSlotB == MotorcarModule.None) s.moduleSlotB = mod;
            AudioManager.PlaySfx(AudioManager.SFX_BUILD_UPGRADE);
            AddScadaLog(s,
                $"[모듈 제작] {GetModuleName(mod, true)} 제작 완료 (부품 -{cost}).",
                $"[MODULE] Crafted {GetModuleName(mod, false)} (-{cost} Pt).");
            SaveSystem.Save(s);
            return true;
        }

        public static void GetStationStabilizeCost(GameState s, out int fuelCost, out int partsCost)
        {
            if (s != null && s.unlockedModules != null && s.unlockedModules.Contains(MotorcarModule.DrainPump))
            {
                fuelCost = 80;
                partsCost = 0;
            }
            else
            {
                fuelCost = 60;
                partsCost = 1;
            }
        }

        public static bool CanStabilizeStationFlood(GameState s, string stationId)
        {
            if (s == null || string.IsNullOrEmpty(stationId) || stationId == "528") return false;
            var rt = FindStationRuntime(s, stationId);
            if (rt == null || !rt.isOpened || rt.floodTimer < 0) return false;
            GetStationStabilizeCost(s, out int fuelCost, out int partsCost);
            return s.fuel >= fuelCost && s.parts >= partsCost;
        }

        public static bool TryStabilizeStationFlood(GameState s, string stationId)
        {
            if (!CanStabilizeStationFlood(s, stationId)) return false;
            var rt = FindStationRuntime(s, stationId);
            var so = ContentDatabase.GetStation(stationId);
            GetStationStabilizeCost(s, out int fuelCost, out int partsCost);
            s.fuel -= fuelCost;
            s.parts -= partsCost;
            rt.floodTimer = -1;
            AudioManager.PlaySfx(AudioManager.SFX_BUILD_UPGRADE);
            string costKo = partsCost > 0 ? $"경유 -{fuelCost}L, 부품 -{partsCost}" : $"경유 -{fuelCost}L";
            string costEn = partsCost > 0 ? $"-{fuelCost}L, -{partsCost} Pt" : $"-{fuelCost}L";
            AddScadaLog(s,
                $"[배수 보수 완료] {so.shortKo} 비상 배수펌프 복구 — 침수 영구 차단! ({costKo})",
                $"[DRAIN STABILIZED] {so.shortEn} sump pump restored—permanently flood-safe! ({costEn})");
            SaveSystem.Save(s);
            return true;
        }

        public static string GetModuleName(MotorcarModule mod)
        {
            return GetModuleName(mod, Loc.Current == GameLang.KO);
        }

        public static string GetModuleName(MotorcarModule mod, bool isKo)
        {
            switch (mod)
            {
                case MotorcarModule.SteelArmor: return isKo ? "강철 장갑" : "Steel Armor";
                case MotorcarModule.DrainPump:  return isKo ? "배수 펌프" : "Drain Pump";
                case MotorcarModule.CargoBay:   return isKo ? "화물 적재함" : "Cargo Bay";
                case MotorcarModule.UvcTurret:  return isKo ? "UV-C 포탑" : "UV-C Turret";
                default:                        return isKo ? "비어 있음" : "Empty";
            }
        }

        public static string GetRoleName(SpecialistRole role)
        {
            return GetRoleName(role, Loc.Current == GameLang.KO);
        }

        public static string GetRoleName(SpecialistRole role, bool isKo)
        {
            switch (role)
            {
                case SpecialistRole.Guard:    return isKo ? "경호원" : "Guard";
                case SpecialistRole.Doctor:   return isKo ? "의사" : "Doctor";
                case SpecialistRole.Engineer: return isKo ? "기술자" : "Engineer";
                default:                      return isKo ? "시민" : "Citizen";
            }
        }

        public static string GetResourceLabel(ResourceType t, int amt)
        {
            switch (t)
            {
                case ResourceType.Fuel:  return Loc.T($"경유 {amt}L", $"Fuel {amt}L");
                case ResourceType.Food:  return Loc.T($"식량 {amt}", $"Food {amt}");
                case ResourceType.Meds:  return Loc.T($"치료제 {amt}", $"Medkit {amt}");
                case ResourceType.Parts: return Loc.T($"설비 부품 {amt}", $"Parts {amt}");
                case ResourceType.Mist:  return Loc.T($"제독 미스트 {amt}", $"Mist {amt}");
                default:                 return $"{t} {amt}";
            }
        }

        private static void TriggerPlagueGameOver(GameState s)
        {
            s.phase = DayPhase.GameOver;
            EndingRegistry.Unlock("BE_PLAGUE");
            string srcKo = string.IsNullOrEmpty(s.lastPlagueSourceKo) ? "미확인 보균자" : s.lastPlagueSourceKo;
            string srcEn = string.IsNullOrEmpty(s.lastPlagueSourceEn) ? "an unchecked carrier" : s.lastPlagueSourceEn;
            s.endTitleKo = "배드엔딩 — 백색 침묵 (전염병 전멸)";
            s.endTitleEn = "BAD ENDING — WHITE SILENCE (PLAGUE WIPE)";
            s.endDescKo = $"Day {s.day}: [{srcKo}]에게서 시작된 심부 포자 전염이 B2 전체를 집어삼켰습니다.\n누적 전염 사망 {s.plagueDeaths}명 — 마지막으로 역장마저 쓰러지자, 꺼진 환풍구 아래 하얀 균사체만 승강장을 덮었습니다.";
            s.endDescEn = $"Day {s.day}: Deep spore contagion traced back to [{srcEn}] swept through every bunk on B2.\n{s.plagueDeaths} succumbed—and as the Stationmaster fell last, pale mycelia claimed the silent platform.";
        }

        public static void CheckGameOver(GameState s)
        {
            if (s.phase == DayPhase.GameOver || s.phase == DayPhase.Victory) return;

            // Count special resident states for diverse narrative bad endings
            int feralCount = 0;
            int nonCmdCount = 0;
            bool seungheonAlive = false;
            bool commanderInfected = false;
            for (int i = 0; i < s.residents.Count; i++)
            {
                var r = s.residents[i];
                if (r.isCommander)
                {
                    if (r.sporeStage >= SporeStage.Symptomatic) commanderInfected = true;
                    continue;
                }
                nonCmdCount++;
                if (r.sanity == SanityState.Feral) feralCount++;
                if (r.id == s.namedGuardId) seungheonAlive = true;
            }

            // 1. BE_PLAGUE: Everyone wiped out by contagion, or Commander infected alone, or 100% Spore with deaths
            if ((nonCmdCount == 0 && s.plagueDeaths > 0 && (commanderInfected || s.contamination >= 45f))
                || (s.contamination >= 100f))
            {
                TriggerPlagueGameOver(s);
                return;
            }

            // 2. BE_RAID: B1 Blast Shutter breached twice by armed raiders
            if (s.raidFailCount >= 2)
            {
                s.phase = DayPhase.GameOver;
                EndingRegistry.Unlock("BE_RAID");
                s.endTitleKo = "배드엔딩 — 선로 위의 까마귀 (약탈단 함락)";
                s.endTitleEn = "BAD ENDING — CROWS ON THE RAIL (SHUTTER FALLEN)";
                s.endDescKo = $"Day {s.day}: 거듭된 방어 실패로 B1 방폭셔터 경첩이 산소 절단기에 뜯겨 나갔습니다.\n붉은 섬광과 함께 약탈단이 승강장을 점령했고, 521-X 양화나루의 관제 신호는 끊겼습니다.";
                s.endDescEn = $"Day {s.day}: After repeated breaches, raider oxy-torches finally tore through the B1 blast shutter.\nAmid crimson sparks, armed scavengers overran 521-X Yanghwa.";
                return;
            }

            // 3. BE_MADNESS: Feral spore chorus overtakes the station
            if (feralCount >= 3 || (nonCmdCount >= 2 && feralCount * 2 >= nonCmdCount))
            {
                s.phase = DayPhase.GameOver;
                EndingRegistry.Unlock("BE_MADNESS");
                s.endTitleKo = "배드엔딩 — 포자 합창 (집단 광기)";
                s.endTitleEn = "BAD ENDING — SPORE CHORUS (MASS MADNESS)";
                s.endDescKo = $"Day {s.day}: 방치된 포자와 공포에 잠식된 생존자 {feralCount}명이 웃으며 제0노선 터널 어둠 속으로 걸어 들어갔습니다.\n관제실 스피커에서도 어느새 그들과 같은 노랫소리가 울려 퍼졌습니다.";
                s.endDescEn = $"Day {s.day}: {feralCount} residents lost to spore-induced madness walked smiling into the pitch-black bore.\nSoon the control-room speakers echoed the same eerie chorus.";
                return;
            }

            // 4. BE_FAMINE: 3 consecutive nights of zero rations with 2+ people
            if (s.famineDays >= 3 && s.residents.Count >= 2)
            {
                s.phase = DayPhase.GameOver;
                EndingRegistry.Unlock("BE_FAMINE");
                s.endTitleKo = "배드엔딩 — 얼어붙은 식탁 (기아 와해)";
                s.endTitleEn = "BAD ENDING — THE FROZEN TABLE (FAMINE COLLAPSE)";
                s.endDescKo = $"Day {s.day}: 사흘 연속 배급이 끊기자 B2 대합실의 질서가 무너졌습니다.\n마지막 일지에는 떨리는 글씨로 한 줄만 남았습니다 — \"오늘 밤 배식표엔 더 이상 이름이 없다.\"";
                s.endDescEn = $"Day {s.day}: Three straight nights without rations shattered order across B2.\nThe final journal page holds one trembling line: \"No names remain on tonight's ration sheet.\"";
                return;
            }

            // 5. BE_COUP vs BE_RIOT: Guard coup or general anarchy
            if (seungheonAlive && (s.discontent >= 100f || (s.trustGuard <= -3 && s.discontent >= 75f)))
            {
                string grdKo = GetSpecialistDisplayName(s, SpecialistRole.Guard, true);
                string grdEn = GetSpecialistDisplayName(s, SpecialistRole.Guard, false);
                s.phase = DayPhase.GameOver;
                EndingRegistry.Unlock("BE_COUP");
                s.endTitleKo = $"배드엔딩 — 양화나루의 반란 ({grdKo} 쿠데타)";
                s.endTitleEn = $"BAD ENDING — YANGHWA COUP ({grdEn.ToUpperInvariant()}'S TAKEOVER)";
                s.endDescKo = $"Day {s.day}: 다음 날 아침 관제실 방폭문이 밖에서 잠겼습니다.\n문틈으로 밀려 들어온 인수인계서에는 {grdKo}의 냉정한 필체만 적혀 있었습니다 — \"역장님 판단이 역을 죽입니다. 오늘부터 B1이 지휘합니다.\"";
                s.endDescEn = $"Day {s.day}: At dawn the control deck door bolted shut from outside.\nA terse note slid beneath the steel in {grdEn}'s hand: \"Your calls are killing this station. B1 assumes command.\"";
                return;
            }
            if (s.discontent >= 100f)
            {
                s.phase = DayPhase.GameOver;
                EndingRegistry.Unlock("BE_RIOT");
                s.endTitleKo = "배드엔딩 — 무너진 지휘선 (내부 폭동)";
                s.endTitleEn = "BAD ENDING — BROKEN COMMAND (MUTINY)";
                s.endDescKo = $"Day {s.day}: 굶주림과 추위, 불신 끝에 생존자들이 관제실 방폭문을 강제 개방했습니다.\n혼란 속에 찢긴 역장 완장 위로 비상등만 붉게 점멸했습니다.";
                s.endDescEn = $"Day {s.day}: Starving and freezing residents stormed the control deck in open anarchy.\nCrimson emergency lamps blinked over a torn Stationmaster armband.";
                return;
            }

            // 6. BE_SABOTAGE: Engineer trust collapsed during water/power crisis
            if (s.trustEng <= -3 && (s.waterLevel >= 80f || s.blackoutDays >= 1))
            {
                string engKo = GetSpecialistDisplayName(s, SpecialistRole.Engineer, true);
                string engEn = GetSpecialistDisplayName(s, SpecialistRole.Engineer, false);
                s.phase = DayPhase.GameOver;
                EndingRegistry.Unlock("BE_SABOTAGE");
                s.endTitleKo = "배드엔딩 — 멈춘 심장 (B3 설비 태업)";
                s.endTitleEn = "BAD ENDING — STOPPED HEART (B3 SABOTAGE)";
                s.endDescKo = $"Day {s.day}: 끝내 신뢰를 잃은 {engKo}이(가) 핵심 밸브 핀을 뽑은 채 터널로 사라졌습니다.\n\"이 배는 가라앉아.\" — 정비 일지 마지막 줄과 함께 B3 터빈이 영구 정지했습니다.";
                s.endDescEn = $"Day {s.day}: Having lost all faith in your command, {engEn} pulled the main valve pin and vanished down the rail.\n\"This ship is sinking.\"—B3's turbine died for good.";
                return;
            }

            // 7. BE_ALONE: Commander survived 3 days completely alone
            if (s.aloneDays >= 3)
            {
                s.phase = DayPhase.GameOver;
                EndingRegistry.Unlock("BE_ALONE");
                s.endTitleKo = "배드엔딩 — 마지막 역장 (고독사)";
                s.endTitleEn = "BAD ENDING — THE LAST STATIONMASTER";
                s.endDescKo = $"Day {s.day}: 모든 동료가 떠나고 사라진 521-X에서 홀로 사흘을 버텼습니다.\n텅 빈 승강장에 출석부를 부르던 역장은 서서히 꺼져 가는 난로 앞에서 조용히 눈을 감았습니다.";
                s.endDescEn = $"Day {s.day}: Three days completely alone in an empty station after every companion was lost.\nCalling roll to silent concrete, the last Stationmaster drifted asleep beside a dying stove.";
                return;
            }

            // 8. BE_BLACKOUT: Total blackout freeze
            if (s.blackoutDays >= BalanceConfig.MaxBlackoutDays)
            {
                s.phase = DayPhase.GameOver;
                EndingRegistry.Unlock("BE_BLACKOUT");
                s.endTitleKo = "배드엔딩 — 칠흑의 기관실 (암흑 동결)";
                s.endTitleEn = "BAD ENDING — PITCH-BLACK PLANT (FROZEN)";
                s.endDescKo = $"Day {s.day}: 경유 고갈로 {BalanceConfig.MaxBlackoutDays}일 연속 정전이 지속되어 비상 배터리마저 방전됐습니다.\n영하 60도의 냉기가 콘크리트를 뚫고 내려와 모든 시계가 멈췄습니다.";
                s.endDescEn = $"Day {s.day}: {BalanceConfig.MaxBlackoutDays} consecutive blackout nights drained every backup cell.\n-60°C frost seeped through the concrete until every clock stopped.";
                return;
            }

            // 9. BE_FLOOD: Station submerged
            if (s.waterLevel >= 100f)
            {
                s.phase = DayPhase.GameOver;
                EndingRegistry.Unlock("BE_FLOOD");
                s.endTitleKo = "배드엔딩 — 수몰된 승강장 (전면 침수)";
                s.endTitleEn = "BAD ENDING — SUBMERGED PLATFORM (FLOODED)";
                s.endDescKo = $"Day {s.day}: 배수펌프 출력 부족으로 집수정이 범람해 검은 지하수가 승강장 천장까지 차올랐습니다.\n차디찬 물결 너머로 521-X 양화나루의 비상등이 마지막으로 꺼졌습니다.";
                s.endDescEn = $"Day {s.day}: Sump pumps failed against rising groundwater, flooding platforms to the ceiling.\nBeneath black ice-water, 521-X Yanghwa's emergency lights flickered out.";
            }
        }
    }
}
