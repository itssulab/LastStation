namespace LastStation
{
    /// <summary>
    /// Centralized gameplay balance constants and deterministic hash utilities.
    /// Runtime values can be overridden by BakingSheet CSV/JSON sheets when baked.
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
        public static int MidnightBaseFoodMax = 7;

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
