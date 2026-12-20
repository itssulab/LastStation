#if UNITY_EDITOR
using System.IO;
using System.Threading.Tasks;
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
            Debug.Log($"[SheetBaker] Baked Stations ({container.Stations?.Count ?? 0}), Chips ({container.Chips?.Count ?? 0}), Balance ({container.Balance?.Count ?? 0}), Radio ({container.Radio?.Count ?? 0}), Visitors ({container.Visitors?.Count ?? 0}) -> {jsonDir}");
        }

        public static void BakeAndVerifyBatch()
        {
            string csvDir = Path.Combine(Application.dataPath, "DataSheets");
            string jsonDir = Path.Combine(Application.streamingAssetsPath, "Sheets");
            Directory.CreateDirectory(jsonDir);

            var container = new GameSheetContainer(UnityLogger.Default);
            bool ok = Task.Run(() => container.Bake(new CsvSheetConverter(csvDir))).GetAwaiter().GetResult();
            if (!ok)
                throw new System.Exception($"[SheetBaker] CSV Bake failed from {csvDir}");

            bool stored = Task.Run(() => container.Store(new JsonSheetConverter(jsonDir))).GetAwaiter().GetResult();
            if (!stored)
                throw new System.Exception($"[SheetBaker] JSON Store failed to {jsonDir}");

            const string inkPath = "Assets/Resources/Ink/TunnelEvents.ink";
            var importer = AssetImporter.GetAtPath(inkPath);
            if (importer != null)
            {
                var so = new SerializedObject(importer);
                var pMaster = so.FindProperty("isMasterFile");
                if (pMaster != null) pMaster.boolValue = true;
                var pOverride = so.FindProperty("compileAsMasterFileOverride");
                if (pOverride != null) pOverride.boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo();
                importer.SaveAndReimport();
            }

            var inkFile = Resources.Load<Ink.UnityIntegration.InkFile>("Ink/TunnelEvents");
            if (inkFile == null || !inkFile.isCompiled)
            {
                string errs = inkFile != null ? string.Join(" | ", inkFile.errors) : "InkFile is null";
                throw new System.Exception($"[VerifyBatch] TunnelEvents.ink is NOT compiled! ({errs})");
            }

            var story = new Ink.Runtime.Story(inkFile.storyJson);
            string[] expectedKnots =
            {
                "EVT_H2S", "EVT_RATS", "EVT_AMBUSH", "EVT_SHELTER", "EVT_SURGE", "EVT_GHOST10",
                "EVT_MEDICAL_VAULT", "EVT_LINE0_ECHO", "EVT_512_GIMPO", "EVT_514_MAGOK",
                "EVT_518_KKACHISAN", "EVT_234_DEPOT", "EVT_522_YANGPYEONG", "EVT_524_GHOST_PLATFORM",
                "EVT_526_YEOUIDO_IFC", "EVT_527_FLOODGATE", "EVT_528_HAN_RIVER", "EVT_LINE0_SIGNAL"
            };
            foreach (var k in expectedKnots)
            {
                story.ChoosePathString(k);
                story.ContinueMaximally();
                if (story.currentChoices.Count == 0 || story.currentChoices.Count > 3)
                    throw new System.Exception($"[VerifyBatch] Knot {k} has invalid choice count: {story.currentChoices.Count}");
            }

            Debug.Log($"[VerifyBatch] ALL PASSED! Stations={container.Stations.Count}, Chips={container.Chips.Count}, Balance={container.Balance.Count}, Radio={container.Radio.Count}, Visitors={container.Visitors.Count}, InkKnots={expectedKnots.Length} (compiled & <=3 choices each)");
        }
    }
}
#endif
