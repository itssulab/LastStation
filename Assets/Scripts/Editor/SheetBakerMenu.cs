#if UNITY_EDITOR
using System.IO;
using Cathei.BakingSheet;
using Cathei.BakingSheet.Unity;
using UnityEditor;
using UnityEngine;

namespace LastStation
{
    public static class SheetBakerMenu
    {
        [MenuItem("LastStation/Bake Data Sheets (CSV -> JSON)")]
        public static async void BakeCsvToJson()
        {
            string csvDir = Path.Combine(Application.dataPath, "DataSheets");
            string jsonDir = Path.Combine(Application.streamingAssetsPath, "Sheets");
            Directory.CreateDirectory(jsonDir);

            var container = new GameSheetContainer(UnityLogger.Default);
            var csvConverter = new CsvSheetConverter(csvDir);
            bool ok = await container.Bake(csvConverter);
            if (!ok)
            {
                Debug.LogError($"[SheetBaker] Failed to bake CSV sheets from {csvDir}");
                return;
            }

            var jsonConverter = new JsonSheetConverter(jsonDir);
            bool stored = await container.Store(jsonConverter);
            if (!stored)
            {
                Debug.LogError($"[SheetBaker] Failed to write JSON sheets to {jsonDir}");
                return;
            }

            AssetDatabase.Refresh();
            Debug.Log($"[SheetBaker] Baked Stations ({container.Stations?.Count ?? 0}), Chips ({container.Chips?.Count ?? 0}), Balance ({container.Balance?.Count ?? 0}) -> {jsonDir}");
        }
    }
}
#endif
