namespace LastStation
{
    /// <summary>
    /// Centralized gameplay balance constants, difficulty presets, and deterministic hash utilities.
    /// Runtime Standard values can be overridden by BakingSheet CSV/JSON sheets when baked.
    /// </summary>
    public static class BalanceConfig
    {
        // Blackout grace & desperate foot-march recovery (Option A)
        public static int MaxBlackoutDays = 2;
        public static int ManualSalvageMaxHops = 2;
        public static float ManualSalvageLootScale = 0.40f;
        public static float ManualSalvageDiscontentPenalty = 10f;
        public static int ManualSalvageFrostbiteChancePct = 50;

        // Food economy
        public static float FoodPerPersonNormal = 1.5f;
        public static float FoodPerPersonOpenRation = 1.2f;
        public static float MidnightBaseFoodRatio = 0.65f;
        public static int MidnightBaseFoodMin = 3;
        public static int MidnightBaseFoodMax = 8;

        // Active citizen base labor contribution (distinct from B3 Engineer -15%)
        public static float WorkerFuelReductionPerPerson = 0.015f;
        public static float MaxWorkerFuelReduction = 0.12f;
        public static int WorkerDefenseBonusPerPerson = 4;
        public static int MaxWorkerDefenseBonus = 32;
        public static int WorkersPerFoodProduced = 3;

        // Power eco band threshold (75% - 99% mild penalty, <75% steep penalty)
        public static float PowerEcoThreshold = 0.75f;

        // Raider scaling & tactical choices
        public static int RaiderBaseThreatMid = 65;
        public static int RaiderBaseThreatLate = 90;
        public static int RaiderPopThreatThreshold = 4;
        public static int RaiderThreatPerExtraPop = 5;
        public static int RaiderBribeFuel = 160;
        public static int RaiderBribeFood = 8;
        public static float RaiderBribeDiscontent = 4f;
        public static int RaiderSortieDefenseBonus = 30;
        public static int RaiderSortieWinInjuryChancePct = 35;
        public static int RaiderSortieSalvageParts = 1;

        // Escape 2nd-trip cost
        public static int SecondTripFuelCost = 600;
        public static int SecondTripPartsCost = 2;

        // Injury durations (in days)
        public static int ExpeditionPushInjuryDays = 2;
        public static int RaiderSortieInjuryDays = 2;

        // Captured Standard snapshot (populated from built-in defaults or BakingSheet Balance.csv)
        private static bool _hasSnapshot;
        private static int _stdMaxBlackoutDays = 2;
        private static int _stdManualSalvageMaxHops = 2;
        private static float _stdManualSalvageLootScale = 0.40f;
        private static float _stdManualSalvageDiscontentPenalty = 10f;
        private static int _stdManualSalvageFrostbiteChancePct = 50;
        private static float _stdFoodPerPersonNormal = 1.5f;
        private static float _stdFoodPerPersonOpenRation = 1.2f;
        private static float _stdMidnightBaseFoodRatio = 0.65f;
        private static int _stdMidnightBaseFoodMin = 3;
        private static int _stdMidnightBaseFoodMax = 8;
        private static float _stdWorkerFuelReductionPerPerson = 0.015f;
        private static float _stdMaxWorkerFuelReduction = 0.12f;
        private static int _stdWorkerDefenseBonusPerPerson = 4;
        private static int _stdMaxWorkerDefenseBonus = 32;
        private static int _stdWorkersPerFoodProduced = 3;
        private static float _stdPowerEcoThreshold = 0.75f;
        private static int _stdRaiderBaseThreatMid = 65;
        private static int _stdRaiderBaseThreatLate = 90;
        private static int _stdRaiderPopThreatThreshold = 4;
        private static int _stdRaiderThreatPerExtraPop = 5;
        private static int _stdRaiderBribeFuel = 160;
        private static int _stdRaiderBribeFood = 8;
        private static float _stdRaiderBribeDiscontent = 4f;
        private static int _stdRaiderSortieDefenseBonus = 30;
        private static int _stdRaiderSortieWinInjuryChancePct = 35;
        private static int _stdRaiderSortieSalvageParts = 1;
        private static int _stdSecondTripFuelCost = 600;
        private static int _stdSecondTripPartsCost = 2;
        private static int _stdExpeditionPushInjuryDays = 2;
        private static int _stdRaiderSortieInjuryDays = 2;

        public static void CaptureStandardSnapshot()
        {
            _hasSnapshot = true;
            _stdMaxBlackoutDays = MaxBlackoutDays;
            _stdManualSalvageMaxHops = ManualSalvageMaxHops;
            _stdManualSalvageLootScale = ManualSalvageLootScale;
            _stdManualSalvageDiscontentPenalty = ManualSalvageDiscontentPenalty;
            _stdManualSalvageFrostbiteChancePct = ManualSalvageFrostbiteChancePct;
            _stdFoodPerPersonNormal = FoodPerPersonNormal;
            _stdFoodPerPersonOpenRation = FoodPerPersonOpenRation;
            _stdMidnightBaseFoodRatio = MidnightBaseFoodRatio;
            _stdMidnightBaseFoodMin = MidnightBaseFoodMin;
            _stdMidnightBaseFoodMax = MidnightBaseFoodMax;
            _stdWorkerFuelReductionPerPerson = WorkerFuelReductionPerPerson;
            _stdMaxWorkerFuelReduction = MaxWorkerFuelReduction;
            _stdWorkerDefenseBonusPerPerson = WorkerDefenseBonusPerPerson;
            _stdMaxWorkerDefenseBonus = MaxWorkerDefenseBonus;
            _stdWorkersPerFoodProduced = WorkersPerFoodProduced;
            _stdPowerEcoThreshold = PowerEcoThreshold;
            _stdRaiderBaseThreatMid = RaiderBaseThreatMid;
            _stdRaiderBaseThreatLate = RaiderBaseThreatLate;
            _stdRaiderPopThreatThreshold = RaiderPopThreatThreshold;
            _stdRaiderThreatPerExtraPop = RaiderThreatPerExtraPop;
            _stdRaiderBribeFuel = RaiderBribeFuel;
            _stdRaiderBribeFood = RaiderBribeFood;
            _stdRaiderBribeDiscontent = RaiderBribeDiscontent;
            _stdRaiderSortieDefenseBonus = RaiderSortieDefenseBonus;
            _stdRaiderSortieWinInjuryChancePct = RaiderSortieWinInjuryChancePct;
            _stdRaiderSortieSalvageParts = RaiderSortieSalvageParts;
            _stdSecondTripFuelCost = SecondTripFuelCost;
            _stdSecondTripPartsCost = SecondTripPartsCost;
            _stdExpeditionPushInjuryDays = ExpeditionPushInjuryDays;
            _stdRaiderSortieInjuryDays = RaiderSortieInjuryDays;
        }

        public static void ApplyStandardDefaults()
        {
            if (!_hasSnapshot) CaptureStandardSnapshot();
            MaxBlackoutDays = _stdMaxBlackoutDays;
            ManualSalvageMaxHops = _stdManualSalvageMaxHops;
            ManualSalvageLootScale = _stdManualSalvageLootScale;
            ManualSalvageDiscontentPenalty = _stdManualSalvageDiscontentPenalty;
            ManualSalvageFrostbiteChancePct = _stdManualSalvageFrostbiteChancePct;
            FoodPerPersonNormal = _stdFoodPerPersonNormal;
            FoodPerPersonOpenRation = _stdFoodPerPersonOpenRation;
            MidnightBaseFoodRatio = _stdMidnightBaseFoodRatio;
            MidnightBaseFoodMin = _stdMidnightBaseFoodMin;
            MidnightBaseFoodMax = _stdMidnightBaseFoodMax;
            WorkerFuelReductionPerPerson = _stdWorkerFuelReductionPerPerson;
            MaxWorkerFuelReduction = _stdMaxWorkerFuelReduction;
            WorkerDefenseBonusPerPerson = _stdWorkerDefenseBonusPerPerson;
            MaxWorkerDefenseBonus = _stdMaxWorkerDefenseBonus;
            WorkersPerFoodProduced = _stdWorkersPerFoodProduced;
            PowerEcoThreshold = _stdPowerEcoThreshold;
            RaiderBaseThreatMid = _stdRaiderBaseThreatMid;
            RaiderBaseThreatLate = _stdRaiderBaseThreatLate;
            RaiderPopThreatThreshold = _stdRaiderPopThreatThreshold;
            RaiderThreatPerExtraPop = _stdRaiderThreatPerExtraPop;
            RaiderBribeFuel = _stdRaiderBribeFuel;
            RaiderBribeFood = _stdRaiderBribeFood;
            RaiderBribeDiscontent = _stdRaiderBribeDiscontent;
            RaiderSortieDefenseBonus = _stdRaiderSortieDefenseBonus;
            RaiderSortieWinInjuryChancePct = _stdRaiderSortieWinInjuryChancePct;
            RaiderSortieSalvageParts = _stdRaiderSortieSalvageParts;
            SecondTripFuelCost = _stdSecondTripFuelCost;
            SecondTripPartsCost = _stdSecondTripPartsCost;
            ExpeditionPushInjuryDays = _stdExpeditionPushInjuryDays;
            RaiderSortieInjuryDays = _stdRaiderSortieInjuryDays;
        }

        public static void ApplyDifficulty(GameDifficulty diff)
        {
            ApplyStandardDefaults();
            if (diff == GameDifficulty.Relief)
            {
                MaxBlackoutDays = 3;
                ManualSalvageLootScale = 0.55f;
                ManualSalvageDiscontentPenalty = 6f;
                ManualSalvageFrostbiteChancePct = 30;
                FoodPerPersonNormal = 1.3f;
                FoodPerPersonOpenRation = 1.0f;
                MidnightBaseFoodRatio = 0.75f;
                MidnightBaseFoodMax = 10;
                WorkerFuelReductionPerPerson = 0.02f;
                MaxWorkerFuelReduction = 0.16f;
                PowerEcoThreshold = 0.70f;
                RaiderBaseThreatMid = 55;
                RaiderBaseThreatLate = 75;
                RaiderBribeFuel = 120;
                RaiderBribeFood = 6;
                RaiderSortieWinInjuryChancePct = 20;
                SecondTripFuelCost = 450;
                SecondTripPartsCost = 1;
                ExpeditionPushInjuryDays = 1;
                RaiderSortieInjuryDays = 1;
            }
            else if (diff == GameDifficulty.Hardcore)
            {
                MaxBlackoutDays = 1;
                ManualSalvageLootScale = 0.30f;
                ManualSalvageDiscontentPenalty = 15f;
                ManualSalvageFrostbiteChancePct = 70;
                FoodPerPersonNormal = 1.7f;
                FoodPerPersonOpenRation = 1.35f;
                MidnightBaseFoodRatio = 0.55f;
                MidnightBaseFoodMax = 6;
                WorkerFuelReductionPerPerson = 0.012f;
                MaxWorkerFuelReduction = 0.10f;
                PowerEcoThreshold = 0.82f;
                RaiderBaseThreatMid = 78;
                RaiderBaseThreatLate = 110;
                RaiderBribeFuel = 220;
                RaiderBribeFood = 11;
                RaiderSortieWinInjuryChancePct = 50;
                SecondTripFuelCost = 850;
                SecondTripPartsCost = 3;
                ExpeditionPushInjuryDays = 3;
                RaiderSortieInjuryDays = 3;
            }
        }

        public static void GetStartingResources(GameDifficulty diff, out int fuel, out int food, out int meds, out int parts, out int mist)
        {
            switch (diff)
            {
                case GameDifficulty.Relief:
                    fuel = 3600; food = 40; meds = 3; parts = 3; mist = 3;
                    break;
                case GameDifficulty.Hardcore:
                    fuel = 2400; food = 26; meds = 1; parts = 2; mist = 1;
                    break;
                default:
                    fuel = 3000; food = 32; meds = 2; parts = 2; mist = 2;
                    break;
            }
        }

        public static string GetDifficultyLabel(GameDifficulty diff)
        {
            return GetDifficultyLabel(diff, Loc.Current == GameLang.KO);
        }

        public static string GetDifficultyLabel(GameDifficulty diff, bool isKo)
        {
            switch (diff)
            {
                case GameDifficulty.Relief:   return isKo ? "입문" : "Relief";
                case GameDifficulty.Hardcore: return isKo ? "극한" : "Hardcore";
                default:                      return isKo ? "표준" : "Standard";
            }
        }

        public static GameDifficulty NextDifficulty(GameDifficulty current)
        {
            switch (current)
            {
                case GameDifficulty.Relief:   return GameDifficulty.Standard;
                case GameDifficulty.Standard: return GameDifficulty.Hardcore;
                default:                      return GameDifficulty.Relief;
            }
        }

        /// <summary>
        /// FNV-1a 32-bit deterministic string hash (cross-platform stable unlike string.GetHashCode).
        /// </summary>
        public static int StableHash(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            unchecked
            {
                uint hash = 2166136261u;
                for (int i = 0; i < text.Length; i++)
                {
                    hash ^= text[i];
                    hash *= 16777619u;
                }
                return (int)hash;
            }
        }
    }
}
