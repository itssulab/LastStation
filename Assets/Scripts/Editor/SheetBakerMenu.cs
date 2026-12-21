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
            for (int profile = 0; profile < 3; profile++)
            {
                for (int branchMode = 0; branchMode < 2; branchMode++)
                {
                    foreach (var k in interactiveStationKnots)
                    {
                        stationStory.ResetState();
                        bool rich = profile == 0;
                        bool crisisLowTrust = profile == 1;
                        stationStory.variablesState["lang_ko"] = (profile % 2) == 0;
                        stationStory.variablesState["fuel"] = rich ? 500 : (crisisLowTrust ? 0 : 200);
                        stationStory.variablesState["food"] = rich ? 20 : (crisisLowTrust ? 0 : 8);
                        stationStory.variablesState["parts"] = rich ? 5 : (crisisLowTrust ? 0 : 1);
                        stationStory.variablesState["meds"] = rich ? 3 : (crisisLowTrust ? 0 : 1);
                        stationStory.variablesState["mist"] = rich ? 2 : 0;
                        stationStory.variablesState["water"] = crisisLowTrust ? 45 : 15;
                        stationStory.variablesState["contam"] = crisisLowTrust ? 45 : 10;
                        stationStory.variablesState["disc"] = crisisLowTrust ? 55 : 15;
                        stationStory.variablesState["line0_anomaly"] = rich ? 2 : (crisisLowTrust ? 1 : 0);
                        stationStory.variablesState["has_doctor"] = rich || profile == 2;
                        stationStory.variablesState["has_guard"] = rich || profile == 2;
                        stationStory.variablesState["has_engineer"] = rich || profile == 2;
                        stationStory.variablesState["trust_eng"] = rich ? 2 : (crisisLowTrust ? -2 : 0);
                        stationStory.variablesState["trust_doc"] = rich ? 2 : (crisisLowTrust ? -2 : 0);
                        stationStory.variablesState["trust_guard"] = rich ? 2 : (crisisLowTrust ? -2 : 0);
                        stationStory.variablesState["policy_strict"] = crisisLowTrust;
                        stationStory.variablesState["policy_open"] = rich;
                        stationStory.variablesState["flag_helped_locals"] = rich;
                        stationStory.variablesState["flag_ghost_note"] = rich;
                        stationStory.variablesState["flag_line0_key"] = rich;
                        stationStory.variablesState["flag_met_marcus"] = rich;
                        stationStory.variablesState["flag_has_cat"] = rich;
                        stationStory.variablesState["flag_airlift_signal"] = rich;
                        stationStory.variablesState["flag_airlift_cipher"] = rich;
                        stationStory.variablesState["flag_republic_pact"] = rich;
                        stationStory.variablesState["flag_spore_sample"] = rich;
                        stationStory.variablesState["flag_spore_serum"] = rich;
                        stationStory.variablesState["flag_black_market"] = crisisLowTrust;
                        stationStory.variablesState["flag_thief_spared"] = crisisLowTrust;
                        stationStory.variablesState["flag_cult_tolerated"] = crisisLowTrust;
                        stationStory.variablesState["flag_old_truth_public"] = rich;
                        stationStory.variablesState["flag_envoy_visited"] = rich;
                        stationStory.variablesState["flag_marcus_courier"] = rich;
                        stationStory.variablesState["flag_cult_pilgrim"] = crisisLowTrust;
                        stationStory.variablesState["flag_opened_512"] = rich;
                        stationStory.variablesState["flag_opened_526"] = rich;
                        stationStory.variablesState["banish_count"] = crisisLowTrust ? 3 : 0;
                        stationStory.variablesState["eng_name"] = "Chulsoo";
                        stationStory.variablesState["doc_name"] = "Younghee";
                        stationStory.variablesState["guard_name"] = "Minsu";

                        stationStory.ChoosePathString(k);
                        stationStory.ContinueMaximally();
                        if (stationStory.currentChoices.Count == 0 || stationStory.currentChoices.Count > 3)
                            throw new System.Exception($"[VerifyBatch] StationStories knot {k} (profile={profile}, branch={branchMode}) step 1 has invalid choice count: {stationStory.currentChoices.Count}");

                        int step = 1;
                        while (stationStory.currentChoices.Count > 0 && step <= 4)
                        {
                            int pick = branchMode == 0 ? 0 : (stationStory.currentChoices.Count - 1);
                            stationStory.ChooseChoiceIndex(pick);
                            stationStory.ContinueMaximally();
                            if (stationStory.currentChoices.Count > 3)
                                throw new System.Exception($"[VerifyBatch] StationStories knot {k} (profile={profile}, branch={branchMode}) step {step + 1} has too many choices: {stationStory.currentChoices.Count}");
                            step++;
                        }
                        if (stationStory.currentChoices.Count != 0)
                            throw new System.Exception($"[VerifyBatch] StationStories knot {k} (profile={profile}, branch={branchMode}) did not terminate within 4 steps!");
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
                    stationStory.variablesState["trust_eng"] = 2;
                    stationStory.variablesState["trust_doc"] = 2;
                    stationStory.variablesState["trust_guard"] = 2;
                    stationStory.variablesState["eng_name"] = langIdx == 0 ? "김철수" : "Chulsoo";
                    stationStory.variablesState["doc_name"] = langIdx == 0 ? "이영희" : "Younghee";
                    stationStory.variablesState["guard_name"] = langIdx == 0 ? "박민수" : "Minsu";
                    stationStory.ChoosePathString(k);
                    string txt = stationStory.ContinueMaximally().Trim();
                    if (string.IsNullOrEmpty(txt))
                        throw new System.Exception($"[VerifyBatch] Epilogue {k} (langIdx={langIdx}) returned empty text!");
                    if (langIdx == 1 && System.Text.RegularExpressions.Regex.IsMatch(txt, @"[\uAC00-\uD7A3]"))
                        throw new System.Exception($"[VerifyBatch] Hangul leaked into EN epilogue {k}: {txt}");
                    if (stationStory.currentChoices.Count != 0)
                        throw new System.Exception($"[VerifyBatch] Epilogue {k} should have 0 choices, got {stationStory.currentChoices.Count}");
                }
            }

            // Runtime integration test: exercise real StationStoryRunner.InjectVariables() via GetCurrentStep & BuildDynamicEpilogue
            {
                var storyTestState = new GameState
                {
                    seed = 12345,
                    day = 1,
                    fuel = 3000,
                    food = 32,
                    parts = 2,
                    meds = 2,
                    mist = 2,
                    waterLevel = 10f,
                    contamination = 5f,
                    discontent = 10f,
                    activeStoryKnot = "OPENING_INTRO",
                    activeStoryStateJson = ""
                };
                GameRng.Init(storyTestState, storyTestState.seed);
                StationStoryRunner.ClearSession();
                if (!StationStoryRunner.GetCurrentStep(storyTestState, out string openingBody, out var openingChoices)
                    || string.IsNullOrEmpty(openingBody)
                    || openingChoices == null
                    || openingChoices.Count == 0)
                {
                    throw new System.Exception("[VerifyBatch] StationStoryRunner.GetCurrentStep(OPENING_INTRO) failed — check Ink VAR names vs InjectVariables()!");
                }
                string testEpilogue = StationStoryRunner.BuildDynamicEpilogue(storyTestState, "EPILOGUE_ESCAPE_ALL", true);
                if (string.IsNullOrEmpty(testEpilogue))
                    throw new System.Exception("[VerifyBatch] StationStoryRunner.BuildDynamicEpilogue(EPILOGUE_ESCAPE_ALL) returned empty!");
                StationStoryRunner.ClearSession();

                storyTestState.pendingExpedition = new PendingExpeditionData
                {
                    active = true,
                    targetStationId = "512",
                    eventId = "EVT_512_GIMPO",
                    eventResolved = false
                };
                InkTunnelStoryRunner.ClearSession();
                if (!InkTunnelStoryRunner.GetCurrentStep(storyTestState, out string tunBody, out var tunChoices)
                    || string.IsNullOrEmpty(tunBody)
                    || tunChoices == null
                    || tunChoices.Count == 0)
                {
                    throw new System.Exception("[VerifyBatch] InkTunnelStoryRunner.GetCurrentStep(EVT_512_GIMPO) failed — check TunnelEvents VARs!");
                }
                InkTunnelStoryRunner.ClearSession();

                AmbientInkMemory.ClearSession();
                if (!AmbientInkMemory.NextStationAmbientNote(storyTestState, out string ambKo, out string ambEn)
                    || string.IsNullOrEmpty(ambKo)
                    || string.IsNullOrEmpty(ambEn)
                    || System.Text.RegularExpressions.Regex.IsMatch(ambEn, @"[\uAC00-\uD7A3]"))
                {
                    throw new System.Exception($"[VerifyBatch] AmbientInkMemory.NextStationAmbientNote failed or leaked Hangul: KO={ambKo}, EN={ambEn}");
                }
                AmbientInkMemory.ClearSession();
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
            for (int a = 0; a < 4; a++)
            {
                ambientStory.variablesState["trust_eng"] = a == 0 ? 2 : -1;
                ambientStory.variablesState["trust_doc"] = a == 1 ? 2 : 0;
                ambientStory.variablesState["trust_guard"] = a == 2 ? 2 : 0;
                ambientStory.variablesState["contam"] = a == 1 ? 40 : 10;
                ambientStory.variablesState["flag_has_cat"] = a == 3;
                ambientStory.variablesState["eng_name_ko"] = "김철수";
                ambientStory.variablesState["eng_name_en"] = "Chulsoo";
                ambientStory.variablesState["doc_name_ko"] = "이영희";
                ambientStory.variablesState["doc_name_en"] = "Younghee";
                ambientStory.variablesState["guard_name_ko"] = "박민수";
                ambientStory.variablesState["guard_name_en"] = "Minsu";
                ambientStory.ChoosePathString("STATION_AMBIENT_NOTE");
                string noteTxt = ambientStory.ContinueMaximally().Trim();
                int sepIdx = noteTxt.IndexOf(":::", System.StringComparison.Ordinal);
                if (sepIdx < 0)
                    throw new System.Exception($"[VerifyBatch] STATION_AMBIENT_NOTE step {a} missing ::: delimiter: {noteTxt}");
                string enPart = noteTxt.Substring(sepIdx + 3);
                if (System.Text.RegularExpressions.Regex.IsMatch(enPart, @"[\uAC00-\uD7A3]"))
                    throw new System.Exception($"[VerifyBatch] STATION_AMBIENT_NOTE step {a} leaked Hangul into EN: {enPart}");
            }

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

            // Phase 2-4 assertions: ChoiceTextFormatter, EndingRegistry (17 endings), EchoSystem & Diverse Bad Endings
            string prevEndingsPref = PlayerPrefs.GetString("LS_UnlockedEndings", "");
            try
            {
                if (EndingRegistry.AllEndings.Length != 17)
                    throw new System.Exception($"[VerifyBatch] Expected 17 endings in EndingRegistry, got {EndingRegistry.AllEndings.Length}");

                string fmtCost = ChoiceTextFormatter.Format("부품 교체 완전 보수 (-부품 1 · 수위 -10% · 신뢰 +1)");
                if (!fmtCost.Contains("-부품 1") || fmtCost.Contains("수위") || fmtCost.Contains("신뢰 +1"))
                    throw new System.Exception($"[VerifyBatch] ChoiceTextFormatter failed cost-only check: '{fmtCost}'");

                string fmtMed = ChoiceTextFormatter.Format("정밀 합성 (-치료제 1 · 신뢰 +1)");
                if (!fmtMed.Contains("-치료제 1") || fmtMed.Contains("신뢰"))
                    throw new System.Exception($"[VerifyBatch] ChoiceTextFormatter failed medkit cost check: '{fmtMed}'");

                // Verify TunnelEvents.ink declares push_failed & dynamic specialist names
                var tunnelCheckStory = new Ink.Runtime.Story(tunnelInk.storyJson);
                tunnelCheckStory.variablesState["push_failed"] = false;
                tunnelCheckStory.variablesState["eng_name"] = "김철수";
                tunnelCheckStory.variablesState["doc_name"] = "이영희";
                tunnelCheckStory.variablesState["guard_name"] = "박민수";

                // Verify B3 Engineer discount helpers & policy fuel math
                var engBuffState = new GameState { day = 3, fuel = 2000, parts = 5, b3PlantLv = 1, b3EngineerId = "E1" };
                engBuffState.residents.Add(new ResidentData { id = "CMD_01", isCommander = true });
                engBuffState.residents.Add(new ResidentData { id = "E1", role = SpecialistRole.Engineer, nameKo = "김철수", nameEn = "Chulsoo" });
                int baseDoorCost = FacilitySystem.GetUpgradeCost(1, true);
                int discDoorCost = FacilitySystem.GetUpgradeCost(engBuffState, 1, true);
                if (discDoorCost != baseDoorCost - 1 || FacilitySystem.GetModuleCraftCost(engBuffState) != 3)
                    throw new System.Exception($"[VerifyBatch] B3 Engineer discount mismatch: door={discDoorCost} (base {baseDoorCost}), mod={FacilitySystem.GetModuleCraftCost(engBuffState)}");

                // Verify Fog of War / dynamic names in BE_COUP
                string fmtRisk = ChoiceTextFormatter.Format("강행: 바리케이드 강습 (+경유 260L/+부품 2 · 반격 위험)");
                if (fmtRisk.Contains("260L") || !fmtRisk.Contains("위험"))
                    throw new System.Exception($"[VerifyBatch] ChoiceTextFormatter failed risk-only check: '{fmtRisk}'");

                var echoState = new GameState { day = 2, fuel = 500, food = 10 };
                EchoSystem.ScheduleEcho(echoState, 2, "captive_gift", "포로", "Captive");
                echoState.day = 4;
                EchoSystem.ProcessDueEchoes(echoState);
                if (echoState.fuel != 650 || echoState.morningJournal.Count == 0)
                    throw new System.Exception($"[VerifyBatch] EchoSystem.ProcessDueEchoes failed: fuel={echoState.fuel}, journal={echoState.morningJournal.Count}");

                // Verify Plague Wipe & Coup & Famine bad endings trigger distinctly
                var plagueState = new GameState { day = 8, contamination = 100f, plagueDeaths = 3, lastPlagueSourceKo = "보균자", lastPlagueSourceEn = "Carrier" };
                FacilitySystem.CheckGameOver(plagueState);
                if (plagueState.phase != DayPhase.GameOver || !plagueState.endTitleEn.Contains("WHITE SILENCE"))
                    throw new System.Exception($"[VerifyBatch] BE_PLAGUE did not trigger cleanly: {plagueState.endTitleEn}");

                var coupState = new GameState { day = 9, discontent = 80f, trustGuard = -3, namedGuardId = "G1" };
                coupState.residents.Add(new ResidentData { id = "CMD_01", isCommander = true });
                coupState.residents.Add(new ResidentData { id = "G1", role = SpecialistRole.Guard, nameKo = "박민수", nameEn = "Minsu" });
                FacilitySystem.CheckGameOver(coupState);
                if (coupState.phase != DayPhase.GameOver || !coupState.endTitleEn.Contains("COUP") || !coupState.endTitleEn.Contains("MINSU"))
                    throw new System.Exception($"[VerifyBatch] BE_COUP did not trigger cleanly with dynamic name: {coupState.endTitleEn}");

                var famineState = new GameState { day = 10, famineDays = 3 };
                famineState.residents.Add(new ResidentData { id = "CMD_01", isCommander = true });
                famineState.residents.Add(new ResidentData { id = "R2" });
                FacilitySystem.CheckGameOver(famineState);
                if (famineState.phase != DayPhase.GameOver || !famineState.endTitleEn.Contains("FROZEN TABLE"))
                    throw new System.Exception($"[VerifyBatch] BE_FAMINE did not trigger cleanly: {famineState.endTitleEn}");
            }
            finally
            {
                PlayerPrefs.SetString("LS_UnlockedEndings", prevEndingsPref);
                PlayerPrefs.Save();
            }

            int totalStationKnots = interactiveStationKnots.Length + epilogueKnots.Length;
            Debug.Log($"[VerifyBatch] ALL PASSED! Stations={container.Stations.Count}, Chips={container.Chips.Count}, Balance={container.Balance.Count}, Radio={container.Radio.Count}, Visitors={container.Visitors.Count}, TunnelKnots={expectedTunnelKnots.Length}, StationKnots={totalStationKnots}, GateInterrog=OK, AmbientMem=OK, Endings=17");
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
