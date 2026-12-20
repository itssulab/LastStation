using System;
using System.IO;
using System.Threading.Tasks;
using Cathei.BakingSheet;
using Cathei.BakingSheet.Unity;
using UnityEngine;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace LastStation
{
    public class StationSheet : Sheet<StationSheet.Row>
    {
        public class Row : SheetRow<string>
        {
            public string ShortKo { get; private set; }
            public string ShortEn { get; private set; }
            public string NameKo { get; private set; }
            public string NameEn { get; private set; }
            public StationNodeType NodeType { get; private set; }
            public string PathCsv { get; private set; }
            public int BaseFuel { get; private set; }
            public int BaseParts { get; private set; }
            public int BaseFood { get; private set; }
            public int BaseMeds { get; private set; }
            public bool NeverFloods { get; private set; }
            public bool StartsFlooded { get; private set; }
            public float MapX { get; private set; }
            public float MapY { get; private set; }
        }
    }

    public class ChipSheet : Sheet<ChipSheet.Row>
    {
        public class Row : SheetRow<string>
        {
            public string NameKo { get; private set; }
            public string NameEn { get; private set; }
            public string DescKo { get; private set; }
            public string DescEn { get; private set; }
        }
    }

    public class BalanceSheet : Sheet<BalanceSheet.Row>
    {
        public class Row : SheetRow<string>
        {
            public float FloatValue { get; private set; }
            public string Note { get; private set; }
        }
    }

    public class RadioSheet : Sheet<RadioSheet.Row>
    {
        public class Row : SheetRow<string>
        {
            public int Day { get; private set; }
            public string TextKo { get; private set; }
            public string TextEn { get; private set; }
        }
    }

    public class VisitorSheet : Sheet<VisitorSheet.Row>
    {
        public class Row : SheetRow<string>
        {
            public string TitleKo { get; private set; }
            public string TitleEn { get; private set; }
            public string DescKo { get; private set; }
            public string DescEn { get; private set; }
            public bool IsGroup { get; private set; }
            public int GroupSize { get; private set; }
            public bool HasSingleFever { get; private set; }
            public SpecialistRole LeadRole { get; private set; }
            public int SuspiciousPct { get; private set; }
            public int InfectPct { get; private set; }
            public int CarryFuelMin { get; private set; }
            public int CarryFuelMax { get; private set; }
            public int CarryFoodMin { get; private set; }
            public int CarryFoodMax { get; private set; }
            public int CarryParts { get; private set; }
            public int CarryMeds { get; private set; }
            public int CarryMist { get; private set; }
        }
    }

    public class GameSheetContainer : SheetContainerBase
    {
        public GameSheetContainer(ILogger logger) : base(logger) { }

        public StationSheet Stations { get; private set; }
        public ChipSheet Chips { get; private set; }
        public BalanceSheet Balance { get; private set; }
        public RadioSheet Radio { get; private set; }
        public VisitorSheet Visitors { get; private set; }
    }

    /// <summary>
    /// Loads BakingSheet data from StreamingAssets/Sheets (baked JSON) or Assets/DataSheets (CSV in Editor)
    /// and applies it to BalanceConfig and ContentDatabase.
    /// </summary>
    public static class GameSheetLoader
    {
        public static GameSheetContainer LoadedSheets { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            LoadedSheets = null;
        }

        public static GameSheetContainer LoadSynchronously()
        {
            if (LoadedSheets != null) return LoadedSheets;

            try
            {
                var container = new GameSheetContainer(UnityLogger.Default);
                string jsonDir = Path.Combine(Application.streamingAssetsPath, "Sheets");
                string csvDir = Path.Combine(Application.dataPath, "DataSheets");

                if (Directory.Exists(jsonDir) && File.Exists(Path.Combine(jsonDir, "Stations.json")))
                {
                    var converter = new JsonSheetConverter(jsonDir);
                    if (Task.Run(() => container.Bake(converter)).GetAwaiter().GetResult())
                    {
                        LoadedSheets = container;
                        ApplyBalanceSheet(container.Balance);
                        return LoadedSheets;
                    }
                }

                if (Directory.Exists(csvDir) && File.Exists(Path.Combine(csvDir, "Stations.csv")))
                {
                    var converter = new CsvSheetConverter(csvDir);
                    if (Task.Run(() => container.Bake(converter)).GetAwaiter().GetResult())
                    {
                        LoadedSheets = container;
                        ApplyBalanceSheet(container.Balance);
                        return LoadedSheets;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[GameSheetLoader] Using built-in defaults (Sheet load skipped): {ex.Message}");
            }

            return null;
        }

        public static void ApplyBalanceSheet(BalanceSheet sheet)
        {
            if (sheet == null) return;

            int GetInt(string key, int fallback)
            {
                var r = sheet.Find(key);
                return r != null ? Mathf.RoundToInt(r.FloatValue) : fallback;
            }
            float GetFloat(string key, float fallback)
            {
                var r = sheet.Find(key);
                return r != null ? r.FloatValue : fallback;
            }

            BalanceConfig.MaxBlackoutDays = GetInt("MaxBlackoutDays", BalanceConfig.MaxBlackoutDays);
            BalanceConfig.ManualSalvageMaxHops = GetInt("ManualSalvageMaxHops", BalanceConfig.ManualSalvageMaxHops);
            BalanceConfig.ManualSalvageLootScale = GetFloat("ManualSalvageLootScale", BalanceConfig.ManualSalvageLootScale);
            BalanceConfig.ManualSalvageDiscontentPenalty = GetFloat("ManualSalvageDiscontentPenalty", BalanceConfig.ManualSalvageDiscontentPenalty);
            BalanceConfig.ManualSalvageFrostbiteChancePct = GetInt("ManualSalvageFrostbiteChancePct", BalanceConfig.ManualSalvageFrostbiteChancePct);
            BalanceConfig.FoodPerPersonNormal = GetFloat("FoodPerPersonNormal", BalanceConfig.FoodPerPersonNormal);
            BalanceConfig.FoodPerPersonOpenRation = GetFloat("FoodPerPersonOpenRation", BalanceConfig.FoodPerPersonOpenRation);
            BalanceConfig.MidnightBaseFoodRatio = GetFloat("MidnightBaseFoodRatio", BalanceConfig.MidnightBaseFoodRatio);
            BalanceConfig.MidnightBaseFoodMin = GetInt("MidnightBaseFoodMin", BalanceConfig.MidnightBaseFoodMin);
            BalanceConfig.MidnightBaseFoodMax = GetInt("MidnightBaseFoodMax", BalanceConfig.MidnightBaseFoodMax);
            BalanceConfig.WorkerFuelReductionPerPerson = GetFloat("WorkerFuelReductionPerPerson", BalanceConfig.WorkerFuelReductionPerPerson);
            BalanceConfig.MaxWorkerFuelReduction = GetFloat("MaxWorkerFuelReduction", BalanceConfig.MaxWorkerFuelReduction);
            BalanceConfig.WorkerDefenseBonusPerPerson = GetInt("WorkerDefenseBonusPerPerson", BalanceConfig.WorkerDefenseBonusPerPerson);
            BalanceConfig.MaxWorkerDefenseBonus = GetInt("MaxWorkerDefenseBonus", BalanceConfig.MaxWorkerDefenseBonus);
            BalanceConfig.WorkersPerFoodProduced = GetInt("WorkersPerFoodProduced", BalanceConfig.WorkersPerFoodProduced);
            BalanceConfig.PowerEcoThreshold = GetFloat("PowerEcoThreshold", BalanceConfig.PowerEcoThreshold);
            BalanceConfig.RaiderBaseThreatMid = GetInt("RaiderBaseThreatMid", BalanceConfig.RaiderBaseThreatMid);
            BalanceConfig.RaiderBaseThreatLate = GetInt("RaiderBaseThreatLate", BalanceConfig.RaiderBaseThreatLate);
            BalanceConfig.RaiderPopThreatThreshold = GetInt("RaiderPopThreatThreshold", BalanceConfig.RaiderPopThreatThreshold);
            BalanceConfig.RaiderThreatPerExtraPop = GetInt("RaiderThreatPerExtraPop", BalanceConfig.RaiderThreatPerExtraPop);
            BalanceConfig.RaiderBribeFuel = GetInt("RaiderBribeFuel", BalanceConfig.RaiderBribeFuel);
            BalanceConfig.RaiderBribeFood = GetInt("RaiderBribeFood", BalanceConfig.RaiderBribeFood);
            BalanceConfig.RaiderBribeDiscontent = GetFloat("RaiderBribeDiscontent", BalanceConfig.RaiderBribeDiscontent);
            BalanceConfig.RaiderSortieDefenseBonus = GetInt("RaiderSortieDefenseBonus", BalanceConfig.RaiderSortieDefenseBonus);
            BalanceConfig.RaiderSortieWinInjuryChancePct = GetInt("RaiderSortieWinInjuryChancePct", BalanceConfig.RaiderSortieWinInjuryChancePct);
            BalanceConfig.RaiderSortieSalvageParts = GetInt("RaiderSortieSalvageParts", BalanceConfig.RaiderSortieSalvageParts);
            BalanceConfig.SecondTripFuelCost = GetInt("SecondTripFuelCost", BalanceConfig.SecondTripFuelCost);
            BalanceConfig.SecondTripPartsCost = GetInt("SecondTripPartsCost", BalanceConfig.SecondTripPartsCost);
            BalanceConfig.ExpeditionPushInjuryDays = GetInt("ExpeditionPushInjuryDays", BalanceConfig.ExpeditionPushInjuryDays);
            BalanceConfig.RaiderSortieInjuryDays = GetInt("RaiderSortieInjuryDays", BalanceConfig.RaiderSortieInjuryDays);
            BalanceConfig.CaptureStandardSnapshot();
        }
    }
}
