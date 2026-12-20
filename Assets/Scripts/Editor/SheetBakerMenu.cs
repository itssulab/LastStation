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
                "EVT_514_MAGOK", "EVT_515_BALSAN_B", "EVT_518_KKACHISAN", "EVT_234_DEPOT",
                "EVT_520_MOKDONG", "EVT_520_MOKDONG_B", "EVT_521_OMOKGYO", "EVT_521_OMOKGYO_B",
                "EVT_522_YANGPYEONG", "EVT_523_YDP_GU", "EVT_523_YDP_GU_B", "EVT_524_GHOST_PLATFORM",
                "EVT_524_MARKET_B", "EVT_525_SINGIL", "EVT_525_SINGIL_B", "EVT_526_YEOUIDO_IFC",
                "EVT_527_FLOODGATE", "EVT_528_HAN_RIVER", "EVT_LINE0_SIGNAL", "EVT_FROZEN_TRAIN",
                "EVT_SPORE_BLOOM", "EVT_RADIO_GHOST"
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
                        tunnelStory.variablesState["food"] = 20;
                    }
                    else
                    {
                        tunnelStory.variablesState["food"] = 0;
                    }
                    tunnelStory.ChoosePathString(k);
                    tunnelStory.ContinueMaximally();
                    if (tunnelStory.currentChoices.Count == 0 || tunnelStory.currentChoices.Count > 5)
                        throw new System.Exception($"[VerifyBatch] TunnelEvents knot {k} (profile {profile}) has invalid choice count: {tunnelStory.currentChoices.Count}");
                    if (profile == 2 && k == "EVT_H2S" && tunnelStory.currentChoices.Count < 4)
                        throw new System.Exception($"[VerifyBatch] EVT_H2S rich profile expected >=4 choices, got {tunnelStory.currentChoices.Count}");
                }
            }

            var stationInk = ConfigureAndVerifyInkMaster("Assets/Resources/Ink/StationStories.ink", "Ink/StationStories");
            var stationStory = new Ink.Runtime.Story(stationInk.storyJson);
            string[] interactiveStationKnots =
            {
                "OPENING_INTRO", "INTERLUDE_DAY3_FREEZE", "INTERLUDE_DAY10_MIDPOINT", "INTERLUDE_LINE0_TRUTH",
                "DECK_TUNNEL_CAT", "DECK_CAT_DISCOVERY", "DECK_FOOD_THIEF", "DECK_SPORE_CULT",
                "DECK_MIL_RADIO", "DECK_GEN_OVERCLOCK", "DECK_PIPE_CRACK", "DECK_MYSTERY_KNOCK",
                "DECK_BLACK_MARKET", "DECK_VENDING_JACKPOT", "DECK_CHILD_DRAWING", "DECK_OLD_STATIONMASTER",
                "DECK_MUTINY_WHISPER", "DECK_COLD_DREAM",
                "ARC_AIRLIFT_DECODE", "ARC_AIRLIFT_LAUNCH", "ARC_REPUBLIC_PACT",
                "ARC_REPUBLIC_FOUND", "ARC_SPORE_TRIAL", "ARC_SPORE_BLOOM_END"
            };
            for (int profile = 0; profile < 2; profile++)
            {
                foreach (var k in interactiveStationKnots)
                {
                    stationStory.ResetState();
                    bool rich = profile == 0;
                    stationStory.variablesState["fuel"] = rich ? 500 : 0;
                    stationStory.variablesState["food"] = rich ? 20 : 0;
                    stationStory.variablesState["parts"] = rich ? 5 : 0;
                    stationStory.variablesState["meds"] = rich ? 3 : 0;
                    stationStory.variablesState["mist"] = rich ? 2 : 0;
                    stationStory.variablesState["has_doctor"] = rich;
                    stationStory.variablesState["has_guard"] = rich;
                    stationStory.variablesState["has_engineer"] = rich;
                    stationStory.variablesState["flag_helped_locals"] = rich;
                    stationStory.variablesState["flag_ghost_note"] = rich;
                    stationStory.variablesState["flag_line0_key"] = rich;
                    stationStory.variablesState["flag_met_marcus"] = rich;
                    stationStory.variablesState["flag_has_cat"] = rich;
                    stationStory.variablesState["banish_count"] = rich ? 2 : 0;
                    stationStory.ChoosePathString(k);
                    stationStory.ContinueMaximally();
                    if (stationStory.currentChoices.Count == 0 || stationStory.currentChoices.Count > 3)
                        throw new System.Exception($"[VerifyBatch] StationStories knot {k} (profile={profile}) step 1 has invalid choice count: {stationStory.currentChoices.Count}");

                    stationStory.ChooseChoiceIndex(0);
                    stationStory.ContinueMaximally();
                    if (stationStory.currentChoices.Count > 3)
                        throw new System.Exception($"[VerifyBatch] StationStories knot {k} (profile={profile}) step 2 has too many choices: {stationStory.currentChoices.Count}");
                    if (stationStory.currentChoices.Count > 0)
                    {
                        stationStory.ChooseChoiceIndex(0);
                        stationStory.ContinueMaximally();
                        if (stationStory.currentChoices.Count != 0)
                            throw new System.Exception($"[VerifyBatch] StationStories knot {k} (profile={profile}) did not terminate after step 2!");
                    }
                }
            }

            string[] epilogueKnots =
            {
                "EPILOGUE_ESCAPE_ALL", "EPILOGUE_ESCAPE_TRUE", "EPILOGUE_ESCAPE_EIGHT",
                "EPILOGUE_LINE0_HIDDEN", "EPILOGUE_AIRLIFT", "EPILOGUE_REPUBLIC", "EPILOGUE_SYMBIOSIS"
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
                    stationStory.variablesState["flag_has_cat"] = true;
                    stationStory.ChoosePathString(k);
                    string txt = stationStory.ContinueMaximally().Trim();
                    if (string.IsNullOrEmpty(txt))
                        throw new System.Exception($"[VerifyBatch] Epilogue {k} (langIdx={langIdx}) returned empty text!");
                    if (stationStory.currentChoices.Count != 0)
                        throw new System.Exception($"[VerifyBatch] Epilogue {k} should have 0 choices, got {stationStory.currentChoices.Count}");
                }
            }

            // LQA assertions (PR 4)
            var shortEnSet = new System.Collections.Generic.HashSet<string>();
            foreach (var st in container.Stations)
            {
                if (!shortEnSet.Add(st.ShortEn))
                    throw new System.Exception($"[VerifyBatch] Duplicate Station ShortEn detected: {st.ShortEn}");
            }
            if (container.Stations["234-3"].ShortEn != "Depot 234-3")
                throw new System.Exception($"[VerifyBatch] 234-3 ShortEn mismatch: {container.Stations["234-3"].ShortEn}");
            if (container.Chips["CHIP_NIGHT_ECO"].NameEn != "Waste-Heat Recovery Chip")
                throw new System.Exception($"[VerifyBatch] CHIP_NIGHT_ECO NameEn mismatch: {container.Chips["CHIP_NIGHT_ECO"].NameEn}");
            if (FacilitySystem.GetCrisisLabel(CrisisType.ExtremeCold75).Contains("ExtremeCold75"))
                throw new System.Exception("[VerifyBatch] GetCrisisLabel returned raw enum name!");

            // Verify GateInterrogation.ink (* once-only loop across 3 suspect profiles & KO/EN)
            var interrogInk = ConfigureAndVerifyInkMaster("Assets/Resources/Ink/GateInterrogation.ink", "Ink/GateInterrogation");
            var interrogStory = new Ink.Runtime.Story(interrogInk.storyJson);
            for (int vProfile = 1; vProfile <= 3; vProfile++)
            {
                for (int langIdx = 0; langIdx < 2; langIdx++)
                {
                    interrogStory.ResetState();
                    interrogStory.variablesState["lang_ko"] = langIdx == 0;
                    interrogStory.variablesState["is_infected"] = vProfile == 2;
                    interrogStory.variablesState["is_spy"] = vProfile == 3;
                    interrogStory.variablesState["questions_left"] = 2;
                    interrogStory.ChoosePathString("GATE_INTERROGATE");
                    interrogStory.ContinueMaximally();
                    if (interrogStory.currentChoices.Count != 3)
                        throw new System.Exception($"[VerifyBatch] GateInterrogation step 1 expected 3 choices, got {interrogStory.currentChoices.Count}");
                    interrogStory.ChooseChoiceIndex(0);
                    interrogStory.ContinueMaximally();
                    if (interrogStory.currentChoices.Count != 3)
                        throw new System.Exception($"[VerifyBatch] GateInterrogation step 2 expected 3 choices (2 * + 1 +), got {interrogStory.currentChoices.Count}");
                    interrogStory.ChooseChoiceIndex(0);
                    interrogStory.ContinueMaximally();
                    if (interrogStory.currentChoices.Count != 1)
                        throw new System.Exception($"[VerifyBatch] GateInterrogation step 3 expected 1 finish choice, got {interrogStory.currentChoices.Count}");
                    interrogStory.ChooseChoiceIndex(0);
                    interrogStory.ContinueMaximally();
                    if (interrogStory.currentChoices.Count != 0)
                        throw new System.Exception("[VerifyBatch] GateInterrogation did not terminate cleanly!");
                    int vc = (int)interrogStory.variablesState["verdict_code"];
                    if (vc != vProfile)
                        throw new System.Exception($"[VerifyBatch] GateInterrogation verdict mismatch: expected {vProfile}, got {vc}");
                }
            }

            // Verify AmbientMemory.ink ({stopping:}, {&...}, {knot > 1})
            var ambientInk = ConfigureAndVerifyInkMaster("Assets/Resources/Ink/AmbientMemory.ink", "Ink/AmbientMemory");
            var ambientStory = new Ink.Runtime.Story(ambientInk.storyJson);
            var seenWhispers = new System.Collections.Generic.HashSet<string>();
            for (int w = 0; w < 4; w++)
            {
                ambientStory.variablesState["line0_anomaly"] = w;
                ambientStory.ChoosePathString("MIDNIGHT_WHISPER");
                string txt = ambientStory.ContinueMaximally().Trim();
                if (!txt.Contains(":::") || !seenWhispers.Add(txt))
                    throw new System.Exception($"[VerifyBatch] MIDNIGHT_WHISPER step {w} invalid or duplicate: {txt}");
            }
            var seenRadio = new System.Collections.Generic.HashSet<string>();
            for (int r = 0; r < 3; r++)
            {
                ambientStory.ChoosePathString("RADIO_LINE0_GHOST");
                string txt = ambientStory.ContinueMaximally().Trim();
                if (!txt.Contains(":::") || !seenRadio.Add(txt))
                    throw new System.Exception($"[VerifyBatch] RADIO_LINE0_GHOST step {r} invalid or duplicate: {txt}");
            }
            ambientStory.variablesState["visit_count"] = 2;
            ambientStory.ChoosePathString("STATION_REVISIT");
            string revTxt = ambientStory.ContinueMaximally().Trim();
            if (!revTxt.Contains(":::"))
                throw new System.Exception($"[VerifyBatch] STATION_REVISIT missing ::: delimiter: {revTxt}");

            // Bilingual log & Hangul-leak check
            var testState = new GameState { day = 1 };
            FacilitySystem.AddScadaLog(testState,
                $"[SCADA 부팅] {BalanceConfig.GetDifficultyLabel(GameDifficulty.Standard, true)}",
                $"[SCADA BOOT] {BalanceConfig.GetDifficultyLabel(GameDifficulty.Standard, false)}");
            var prevLang = Loc.Current;
            Loc.Current = GameLang.EN;
            string enFormatted = FacilitySystem.FormatLogForCurrentLang(testState.scadaLogs[0]);
            Loc.Current = prevLang;
            if (System.Text.RegularExpressions.Regex.IsMatch(enFormatted, @"[\uAC00-\uD7A3]"))
                throw new System.Exception($"[VerifyBatch] Hangul leaked into EN SCADA log: {enFormatted}");

            // Audio headless null-safety assertions (PR 5)
            AudioManager.PlaySfx(AudioManager.SFX_UI_CLICK);
            AudioManager.PlaySliderTick(0.5f);
            AudioManager.PlaySfx("MISSING_CLIP_CHECK");

            int totalStationKnots = interactiveStationKnots.Length + epilogueKnots.Length;
            Debug.Log($"[VerifyBatch] ALL PASSED! Stations={container.Stations.Count}, Chips={container.Chips.Count}, Balance={container.Balance.Count}, Radio={container.Radio.Count}, Visitors={container.Visitors.Count}, TunnelKnots={expectedTunnelKnots.Length}, StationKnots={totalStationKnots}, GateInterrog=OK, AmbientMem=OK");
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
