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

            var tunnelInk = ConfigureAndVerifyInkMaster("Assets/Resources/Ink/TunnelEvents.ink", "Ink/TunnelEvents");
            var tunnelStory = new Ink.Runtime.Story(tunnelInk.storyJson);
            string[] expectedTunnelKnots =
            {
                "EVT_H2S", "EVT_RATS", "EVT_AMBUSH", "EVT_SHELTER", "EVT_SURGE", "EVT_GHOST10",
                "EVT_MEDICAL_VAULT", "EVT_LINE0_ECHO", "EVT_512_GIMPO", "EVT_513_SONGJEONG",
                "EVT_514_MAGOK", "EVT_518_KKACHISAN", "EVT_234_DEPOT", "EVT_520_MOKDONG",
                "EVT_521_OMOKGYO", "EVT_522_YANGPYEONG", "EVT_523_YDP_GU", "EVT_524_GHOST_PLATFORM",
                "EVT_525_SINGIL", "EVT_526_YEOUIDO_IFC", "EVT_527_FLOODGATE", "EVT_528_HAN_RIVER",
                "EVT_LINE0_SIGNAL", "EVT_FROZEN_TRAIN", "EVT_SPORE_BLOOM", "EVT_RADIO_GHOST"
            };
            for (int profile = 0; profile < 3; profile++)
            {
                foreach (var k in expectedTunnelKnots)
                {
                    tunnelStory.ResetState();
                    if (profile == 1)
                    {
                        tunnelStory.variablesState["flag_saved_captive"] = true;
                        tunnelStory.variablesState["fuel"] = 0;
                    }
                    else if (profile == 2)
                    {
                        tunnelStory.variablesState["has_uvc"] = true;
                        tunnelStory.variablesState["has_armor"] = true;
                        tunnelStory.variablesState["has_drain"] = true;
                        tunnelStory.variablesState["has_cargo"] = true;
                        tunnelStory.variablesState["has_guard"] = true;
                        tunnelStory.variablesState["has_doctor"] = true;
                        tunnelStory.variablesState["has_engineer"] = true;
                        tunnelStory.variablesState["has_mist"] = true;
                        tunnelStory.variablesState["fuel"] = 500;
                    }
                    tunnelStory.ChoosePathString(k);
                    tunnelStory.ContinueMaximally();
                    if (tunnelStory.currentChoices.Count == 0 || tunnelStory.currentChoices.Count > 3)
                        throw new System.Exception($"[VerifyBatch] TunnelEvents knot {k} (profile {profile}) has invalid choice count: {tunnelStory.currentChoices.Count}");
                }
            }

            var stationInk = ConfigureAndVerifyInkMaster("Assets/Resources/Ink/StationStories.ink", "Ink/StationStories");
            var stationStory = new Ink.Runtime.Story(stationInk.storyJson);
            string[] interactiveStationKnots =
            {
                "OPENING_INTRO", "INTERLUDE_DAY3_FREEZE", "INTERLUDE_DAY10_MIDPOINT", "INTERLUDE_LINE0_TRUTH"
            };
            foreach (var k in interactiveStationKnots)
            {
                stationStory.ResetState();
                stationStory.variablesState["fuel"] = 500;
                stationStory.variablesState["food"] = 10;
                stationStory.variablesState["flag_helped_locals"] = true;
                stationStory.variablesState["flag_ghost_note"] = true;
                stationStory.variablesState["flag_line0_key"] = true;
                stationStory.variablesState["banish_count"] = 2;
                stationStory.ChoosePathString(k);
                stationStory.ContinueMaximally();
                if (stationStory.currentChoices.Count == 0 || stationStory.currentChoices.Count > 3)
                    throw new System.Exception($"[VerifyBatch] StationStories knot {k} step 1 has invalid choice count: {stationStory.currentChoices.Count}");

                stationStory.ChooseChoiceIndex(0);
                stationStory.ContinueMaximally();
                if (stationStory.currentChoices.Count > 3)
                    throw new System.Exception($"[VerifyBatch] StationStories knot {k} step 2 has too many choices: {stationStory.currentChoices.Count}");
                if (stationStory.currentChoices.Count > 0)
                {
                    stationStory.ChooseChoiceIndex(0);
                    stationStory.ContinueMaximally();
                    if (stationStory.currentChoices.Count != 0)
                        throw new System.Exception($"[VerifyBatch] StationStories knot {k} did not terminate after step 2!");
                }
            }

            string[] epilogueKnots =
            {
                "EPILOGUE_ESCAPE_ALL", "EPILOGUE_ESCAPE_TRUE", "EPILOGUE_ESCAPE_EIGHT", "EPILOGUE_LINE0_HIDDEN"
            };
            foreach (var k in epilogueKnots)
            {
                for (int langIdx = 0; langIdx < 2; langIdx++)
                {
                    stationStory.ResetState();
                    stationStory.variablesState["lang_ko"] = langIdx == 0;
                    stationStory.variablesState["day"] = 14;
                    stationStory.variablesState["survivors"] = 10;
                    stationStory.variablesState["flag_saved_captive"] = true;
                    stationStory.variablesState["flag_helped_locals"] = true;
                    stationStory.variablesState["flag_met_marcus"] = true;
                    stationStory.variablesState["flag_ghost_note"] = true;
                    stationStory.variablesState["flag_line0_key"] = true;
                    stationStory.ChoosePathString(k);
                    string txt = stationStory.ContinueMaximally().Trim();
                    if (string.IsNullOrEmpty(txt))
                        throw new System.Exception($"[VerifyBatch] Epilogue {k} (langIdx={langIdx}) returned empty text!");
                    if (stationStory.currentChoices.Count != 0)
                        throw new System.Exception($"[VerifyBatch] Epilogue {k} should have 0 choices, got {stationStory.currentChoices.Count}");
                }
            }

            int totalStationKnots = interactiveStationKnots.Length + epilogueKnots.Length;
            Debug.Log($"[VerifyBatch] ALL PASSED! Stations={container.Stations.Count}, Chips={container.Chips.Count}, Balance={container.Balance.Count}, Radio={container.Radio.Count}, Visitors={container.Visitors.Count}, TunnelKnots={expectedTunnelKnots.Length}, StationKnots={totalStationKnots}");
        }

        private static Ink.UnityIntegration.InkFile ConfigureAndVerifyInkMaster(string assetPath, string resourcePath)
        {
            var importer = AssetImporter.GetAtPath(assetPath);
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

            var inkFile = Resources.Load<Ink.UnityIntegration.InkFile>(resourcePath);
            if (inkFile == null || !inkFile.isCompiled)
            {
                string errs = inkFile != null ? string.Join(" | ", inkFile.errors) : "InkFile is null";
                throw new System.Exception($"[VerifyBatch] {assetPath} is NOT compiled! ({errs})");
            }
            return inkFile;
        }
    }
}
#endif
