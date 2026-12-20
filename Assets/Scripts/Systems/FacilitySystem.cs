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
            float engMult = IsEngineerActiveAtB3(s) ? 0.85f : 1.0f;
            float gridMult = GetGridMultiplier(s);
            float workerMult = GetWorkerFuelMultiplier(s);
            return Mathf.CeilToInt((h + p + v) * 6.1f * gridMult * engMult * workerMult);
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
            s.waterLevel += dWater;
            s.contamination += dContam;
            s.discontent += dDisc;

            if (fuelShort)
            {
                s.blackoutDays++;
                AudioManager.PlaySfx(AudioManager.SFX_BLACKOUT_DOWN);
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

            // Food consumption (integer ceil)
            int foodNeed = CalcDailyFoodNeed(s);
            if (s.food >= foodNeed)
            {
                s.food -= foodNeed;
                if (s.policy == B2Policy.OpenRation) s.discontent -= 3f;
                else if (s.policy == B2Policy.StrictElite) s.discontent += 2f;
                else s.discontent -= 1f;
                if (HasChip(s, "CHIP_MORALE_PA")) s.discontent -= 2f;
            }
            else
            {
                s.food = 0;
                s.discontent += 24f;
                AddScadaLog(s,
                    "[경보] 식량 고갈! 시민 불만도 급등 (+24%)",
                    "[ALERT] Rations exhausted—Unrest spiking (+24%).");
            }

            // Soft population cap overcrowding penalty
            int cap = GetRecommendedCap(s);
            if (s.residents.Count > cap)
            {
                int over = s.residents.Count - cap;
                s.discontent += over * 3f;
            }

            // Medical & Quarantine resolution (Non-forced Antifungals!)
            // 1. Observation Quarantine: frostbite fever clears FREE (0 Meds). Real spores become Confirmed Infected in bed (0% leak).
            // 2. Confirmed Infected in Quarantine Bed: 0% leak! If Doctor is active at B2, recovers naturally in 2 nights without Meds!
            // 3. Unquarantined latent/confirmed: erupts after latentDaysLeft, dealing +8% Spore/night until isolated, cured, or banished.
            bool docActive = IsDoctorActiveAtB2(s);
            for (int i = 0; i < s.residents.Count; i++)
            {
                var r = s.residents[i];
                if (r.isOnExpedition) continue;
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
                if (r.isQuarantined)
                {
                    if (r.isObservationOnly)
                    {
                        int step = docActive ? 2 : 1;
                        r.quarantineDaysLeft = Mathf.Max(0, r.quarantineDaysLeft - step);
                        if (r.quarantineDaysLeft == 0)
                        {
                            r.isObservationOnly = false;
                            if (!r.isInfectedLatent && !r.isConfirmedInfected)
                            {
                                // Harmless frostbite fever! Cleared for 0 Meds!
                                r.isQuarantined = false;
                                AutoAssignSpecialistIfEmpty(s, r);
                                AddScadaLog(s,
                                    $"[의무실] {r.nameKo} 단순 동상 발열 판명 — 약 소모 없이 완치 복귀!",
                                    $"[INFIRMARY] {r.nameEn} confirmed frostbite fever—cleared (0 Meds).");
                            }
                            else
                            {
                                // Confirmed spore carrier, safely contained in negative-pressure bed!
                                r.isConfirmedInfected = true;
                                r.isInfectedLatent = false;
                                r.quarantineDaysLeft = 2;
                                AddScadaLog(s,
                                    $"[의무실] {r.nameKo} 포자 양성 확진! 음압 병상이 오염 확산을 차단 중입니다. (약 투여/의사 요양/추방 가능)",
                                    $"[INFIRMARY] {r.nameEn} confirmed Spore+. Contained in Isolation Bed (Cure / Doctor care / Expel).");
                            }
                        }
                    }
                    else if (r.isConfirmedInfected)
                    {
                        // Safely contained (0% spore leak). Active Doctor heals naturally over 2 nights without Meds!
                        if (docActive)
                        {
                            r.quarantineDaysLeft = Mathf.Max(0, r.quarantineDaysLeft - 1);
                            if (r.quarantineDaysLeft == 0)
                            {
                                r.isQuarantined = false;
                                r.isConfirmedInfected = false;
                                AutoAssignSpecialistIfEmpty(s, r);
                                AddScadaLog(s,
                                    $"[의무실] 전담 의사 집중 케어로 {r.nameKo} 항진균제 없이 자연 회복!",
                                    $"[INFIRMARY] Attending Doctor stabilized {r.nameEn}—full recovery achieved (0 Meds).");
                            }
                        }
                    }
                    else
                    {
                        r.isQuarantined = false;
                    }
                }
                else if (r.isConfirmedInfected)
                {
                    s.contamination += 8f;
                    AudioManager.PlaySfx(AudioManager.SFX_BIO_ALERT);
                    AddScadaLog(s,
                        $"[생체 경보] 미격리 감염자 {r.nameKo} 포자 확산 중 (+8%)! 병상 격리·약 투여·추방 필요!",
                        $"[BIO-ALERT] Unisolated {r.nameEn} spreading spores (+8%)! Isolate, Cure, or Expel!");
                }
                else if (r.isInfectedLatent)
                {
                    r.latentDaysLeft--;
                    if (r.latentDaysLeft <= 0)
                    {
                        r.isInfectedLatent = false;
                        r.isConfirmedInfected = true;
                        s.contamination += 8f;
                        AddScadaLog(s,
                            $"[생체 경보] {r.nameKo} 잠복 포자 발현 (+8%)! B2에서 [병상 격리/약 투여/추방] 조치하세요!",
                            $"[BIO-ALERT] {r.nameEn} latent spores erupted (+8%)! Isolate, Cure, or Expel in B2!");
                    }
                }
            }

            s.waterLevel = Mathf.Clamp(s.waterLevel, 0f, 100f);
            s.contamination = Mathf.Clamp(s.contamination, 0f, 100f);
            s.discontent = Mathf.Clamp(s.discontent, 0f, 100f);

            AddScadaLog(s,
                $"[야간 정산] 경유 -{projectedFuel}L, 식량 -{foodNeed}. 수위 {s.waterLevel:0}% / 포자 {s.contamination:0}% / 불만 {s.discontent:0}%.",
                $"[NIGHT LOG] Fuel -{projectedFuel}L, Food -{foodNeed} | Water {s.waterLevel:0}% · Spore {s.contamination:0}% · Unrest {s.discontent:0}%."
            );

            CheckGameOver(s);
            SaveSystem.Save(s);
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
                $"[의무실] {r.nameKo} 음압 병상 긴급 격리 수용 (약 소모 0, 역내 오염 확산 차단!).",
                $"[INFIRMARY] {r.nameEn} placed in Isolation Bed (0 Meds, spore leak stopped).");
            SaveSystem.Save(s);
            return true;
        }

        // Option 2: Spend 1 Antifungal Meds for instant full cure
        public static bool TryAdministerMeds(GameState s, string residentId)
        {
            if (s.meds <= 0) return false;
            var r = FindResident(s, residentId);
            if (r == null || r.isOnExpedition || (!r.isQuarantined && !r.isConfirmedInfected && !r.isInfectedLatent && r.injuryDaysLeft <= 0)) return false;

            s.meds--;
            r.isQuarantined = false;
            r.isObservationOnly = false;
            r.quarantineDaysLeft = 0;
            r.isInfectedLatent = false;
            r.isConfirmedInfected = false;
            r.latentDaysLeft = 0;
            r.injuryDaysLeft = 0;
            s.contamination = Mathf.Max(0f, s.contamination - 4f);
            AutoAssignSpecialistIfEmpty(s, r);
            AudioManager.PlaySfx(AudioManager.SFX_MED_INJECT);
            AddScadaLog(s,
                $"[의무실] {r.nameKo} 항진균제 투여 즉시 완치 (약 -1).",
                $"[INFIRMARY] {r.nameEn} cured immediately (-1 Med).");
            SaveSystem.Save(s);
            return true;
        }

        // Option 3: Emergency Banishment of sick/quarantined resident (0 Meds, frees bed, +12% Unrest)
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
                $"[강제 추방] 감염/의심자 {r.nameKo} 카드 정지 추방 (약 소모 0, 불만 +{pen:0}%).",
                $"[EXPELLED] {r.nameEn} revoked from station (0 Meds, +{pen:0}% Unrest).");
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

        public static bool TryUpgradeB1Door(GameState s)
        {
            if (s.b1DoorLv >= 3) return false;
            int cost = GetUpgradeCost(s.b1DoorLv, true);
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
            int cost = GetUpgradeCost(s.b3PlantLv, false);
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
            int cost = GetUpgradeCost(s.motorcarLv, false);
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
            return s.parts >= 4;
        }

        public static bool TryCraftModule(GameState s, MotorcarModule mod)
        {
            if (!CanCraftModule(s, mod, out _, out _)) return false;
            s.parts -= 4;
            s.unlockedModules.Add(mod);
            if (s.moduleSlotA == MotorcarModule.None) s.moduleSlotA = mod;
            else if (s.moduleSlotB == MotorcarModule.None) s.moduleSlotB = mod;
            AudioManager.PlaySfx(AudioManager.SFX_BUILD_UPGRADE);
            AddScadaLog(s,
                $"[모듈 제작] {GetModuleName(mod, true)} 제작 완료 (부품 -4).",
                $"[MODULE] Crafted {GetModuleName(mod, false)} (-4 Pt).");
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
                case ResourceType.Meds:  return Loc.T($"항진균제 {amt}", $"Meds {amt}");
                case ResourceType.Parts: return Loc.T($"설비 부품 {amt}", $"Parts {amt}");
                case ResourceType.Mist:  return Loc.T($"제독 미스트 {amt}", $"Mist {amt}");
                default:                 return $"{t} {amt}";
            }
        }

        public static void CheckGameOver(GameState s)
        {
            if (s.phase == DayPhase.GameOver || s.phase == DayPhase.Victory) return;

            if (s.blackoutDays >= BalanceConfig.MaxBlackoutDays)
            {
                s.phase = DayPhase.GameOver;
                s.endTitleKo = "전력 완전 상실 — 암흑 동결";
                s.endTitleEn = "TOTAL BLACKOUT — FROZEN IN THE DARK";
                s.endDescKo = $"Day {s.day}: 경유 고갈로 {BalanceConfig.MaxBlackoutDays}일 연속 정전이 지속되어 비상 배터리마저 방전됐습니다.";
                s.endDescEn = $"Day {s.day}: {BalanceConfig.MaxBlackoutDays} consecutive blackout nights drained emergency batteries in the -60°C dark.";
            }
            else if (s.waterLevel >= 100f)
            {
                s.phase = DayPhase.GameOver;
                s.endTitleKo = "지하수 수몰 — 역 전체 침수";
                s.endTitleEn = "STATION FLOODED — SUBMERGED";
                s.endDescKo = $"Day {s.day}: 배수펌프 출력 부족으로 집수정이 범람해 승강장과 플랜트가 수몰됐습니다.";
                s.endDescEn = $"Day {s.day}: Sump overflowed due to pump under-powering, drowning the station.";
            }
            else if (s.contamination >= 100f)
            {
                s.phase = DayPhase.GameOver;
                s.endTitleKo = "심부 포자 전멸 — 방역 붕괴";
                s.endTitleEn = "BIO-CONTAINMENT FAILURE — STATION OVERRUN";
                s.endDescKo = $"Day {s.day}: 역사 내 포자 농도가 임계치를 돌파해 모든 생존자가 잠식됐습니다.";
                s.endDescEn = $"Day {s.day}: Spore saturation crossed lethal limits across all levels.";
            }
            else if (s.discontent >= 100f)
            {
                s.phase = DayPhase.GameOver;
                s.endTitleKo = "역장 축출 — 내부 폭동";
                s.endTitleEn = "MUTINY — CONTROL DECK BREACHED";
                s.endDescKo = $"Day {s.day}: 굶주림과 추위, 불신 끝에 생존자들이 관제실 방폭문을 강제 개방했습니다.";
                s.endDescEn = $"Day {s.day}: Starving and freezing residents stormed the control deck.";
            }
        }
    }
}
