using System;
using System.Collections.Generic;
using Ink.Runtime;
using Ink.UnityIntegration;
using UnityEngine;

namespace LastStation
{
    /// <summary>
    /// Runs multi-step station narrative interludes (Day 1 opening, Day 3/10/Line 0 interludes)
    /// and renders dynamic Ink epilogues tailored to persistent story flags and run history.
    /// </summary>
    public static class StationStoryRunner
    {
        private static Story _activeStory;
        private static string _activeKey;
        private static string _lastText = "";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            _activeStory = null;
            _activeKey = null;
            _lastText = "";
        }

        private static string LoadStoryJson()
        {
            var inkFile = Resources.Load<InkFile>("Ink/StationStories");
            if (inkFile != null && inkFile.isCompiled)
                return inkFile.storyJson;

            var jsonAsset = Resources.Load<TextAsset>("Ink/StationStories");
            if (jsonAsset != null && !string.IsNullOrEmpty(jsonAsset.text))
                return jsonAsset.text;

            return null;
        }

        public static bool HasCompiledStory()
        {
            return !string.IsNullOrEmpty(LoadStoryJson());
        }

        public static bool TryQueueMorningStory(GameState s)
        {
            if (s == null || s.phase != DayPhase.MorningGate) return false;
            if (!string.IsNullOrEmpty(s.activeStoryKnot)) return false;
            if (!HasCompiledStory()) return false;

            string nextKnot = "";
            if (s.line0AnomalyCount >= 2 && !FacilitySystem.HasStoryFlag(s, "interlude_line0_truth"))
                nextKnot = "INTERLUDE_LINE0_TRUTH";
            else if (s.day >= 10 && !FacilitySystem.HasStoryFlag(s, "interlude_day10"))
                nextKnot = "INTERLUDE_DAY10_MIDPOINT";
            else if (s.day >= 3 && !FacilitySystem.HasStoryFlag(s, "interlude_day3"))
                nextKnot = "INTERLUDE_DAY3_FREEZE";

            if (string.IsNullOrEmpty(nextKnot)) return false;

            s.activeStoryKnot = nextKnot;
            s.activeStoryStateJson = "";
            ClearSession();
            return true;
        }

        public static bool EnsureSession(GameState s)
        {
            if (s == null || string.IsNullOrEmpty(s.activeStoryKnot)) return false;

            string storyJson = LoadStoryJson();
            if (string.IsNullOrEmpty(storyJson)) return false;

            string key = $"{s.seed}_{s.activeStoryKnot}";
            if (_activeStory != null && _activeKey == key)
            {
                _activeStory.variablesState["lang_ko"] = Loc.Current == GameLang.KO;
                return true;
            }

            try
            {
                _activeStory = new Story(storyJson);
                _activeKey = key;

                if (!string.IsNullOrEmpty(s.activeStoryStateJson))
                {
                    _activeStory.state.LoadJson(s.activeStoryStateJson);
                    _activeStory.variablesState["lang_ko"] = Loc.Current == GameLang.KO;
                    _lastText = (_activeStory.currentText ?? "").Trim();
                    return true;
                }

                InjectVariables(_activeStory, s, Loc.Current == GameLang.KO);
                _activeStory.ChoosePathString(s.activeStoryKnot);
                _lastText = _activeStory.ContinueMaximally().Trim();
                s.activeStoryStateJson = _activeStory.state.ToJson();
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[StationStoryRunner] Failed to run {s.activeStoryKnot}: {ex.Message}");
                _activeStory = null;
                _activeKey = null;
                s.activeStoryKnot = "";
                s.activeStoryStateJson = "";
                return false;
            }
        }

        public static bool GetCurrentStep(GameState s, out string bodyText, out List<string> choices)
        {
            bodyText = "";
            choices = new List<string>();
            if (!EnsureSession(s) || _activeStory == null) return false;

            bodyText = _lastText;
            var cur = _activeStory.currentChoices;
            for (int i = 0; i < cur.Count; i++)
                choices.Add(cur[i].text.Trim());
            return true;
        }

        public static bool TryChoose(GameState s, int choiceIndex, out bool finished, out string summaryText)
        {
            finished = false;
            summaryText = "";

            if (!EnsureSession(s) || _activeStory == null) return false;
            if (choiceIndex < 0 || choiceIndex >= _activeStory.currentChoices.Count) return false;

            _activeStory.variablesState["lang_ko"] = Loc.Current == GameLang.KO;
            _activeStory.ChooseChoiceIndex(choiceIndex);
            _lastText = _activeStory.ContinueMaximally().Trim();
            s.activeStoryStateJson = _activeStory.state.ToJson();

            if (_activeStory.currentChoices.Count == 0)
            {
                finished = true;
                summaryText = ApplyOutcomeAndBuildSummary(s, _activeStory, _lastText);
                // Clear immediately so reloading on the closing card can never double-grant rewards
                s.activeStoryKnot = "";
                s.activeStoryStateJson = "";
                ClearSession();
            }

            SaveSystem.Save(s);
            return true;
        }

        public static string BuildDynamicEpilogue(GameState s, string knotName, bool isKo)
        {
            if (s == null || string.IsNullOrEmpty(knotName)) return "";
            string storyJson = LoadStoryJson();
            if (string.IsNullOrEmpty(storyJson)) return "";

            try
            {
                var story = new Story(storyJson);
                InjectVariables(story, s, isKo);
                story.ChoosePathString(knotName);
                return story.ContinueMaximally().Trim();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[StationStoryRunner] Epilogue {knotName} failed: {ex.Message}");
                return "";
            }
        }

        public static void ClearSession()
        {
            _activeStory = null;
            _activeKey = null;
            _lastText = "";
        }

        private static void InjectVariables(Story story, GameState s, bool isKo)
        {
            story.variablesState["lang_ko"] = isKo;
            story.variablesState["day"] = s.day;
            story.variablesState["survivors"] = s.residents != null ? s.residents.Count : 1;
            story.variablesState["fuel"] = s.fuel;
            story.variablesState["food"] = s.food;
            story.variablesState["banish_count"] = s.banishCount;
            story.variablesState["line0_anomaly"] = s.line0AnomalyCount;
            story.variablesState["policy_strict"] = s.policy == B2Policy.StrictElite;
            story.variablesState["policy_open"] = s.policy == B2Policy.OpenRation;
            story.variablesState["flag_saved_captive"] = FacilitySystem.HasStoryFlag(s, "saved_captive");
            story.variablesState["flag_helped_locals"] = FacilitySystem.HasStoryFlag(s, "helped_locals");
            story.variablesState["flag_ghost_note"] = FacilitySystem.HasStoryFlag(s, "ghost_note");
            story.variablesState["flag_line0_key"] = FacilitySystem.HasStoryFlag(s, "line0_key");
            story.variablesState["flag_met_marcus"] = FacilitySystem.HasStoryFlag(s, "met_marcus");
        }

        private static string ApplyOutcomeAndBuildSummary(GameState s, Story story, string finalNarrative)
        {
            var vars = story.variablesState;
            int dFuel = GetInt(vars, "delta_fuel");
            int dParts = GetInt(vars, "delta_parts");
            int dFood = GetInt(vars, "delta_food");
            int dMeds = GetInt(vars, "delta_meds");
            int dMist = GetInt(vars, "delta_mist");
            int dContam = GetInt(vars, "delta_contam");
            int dDisc = GetInt(vars, "delta_disc");
            int dLine0 = GetInt(vars, "delta_line0");
            string setFlag = GetString(vars, "set_flag");

            s.fuel = Mathf.Clamp(s.fuel + dFuel, 0, s.maxFuel);
            s.parts = Mathf.Max(0, s.parts + dParts);
            s.food = Mathf.Max(0, s.food + dFood);
            s.meds = Mathf.Max(0, s.meds + dMeds);
            s.mist = Mathf.Max(0, s.mist + dMist);
            s.contamination = Mathf.Clamp(s.contamination + dContam, 0f, 100f);
            s.discontent = Mathf.Clamp(s.discontent + dDisc, 0f, 100f);
            if (dLine0 > 0) s.line0AnomalyCount += dLine0;
            if (!string.IsNullOrEmpty(setFlag)) FacilitySystem.SetStoryFlag(s, setFlag);

            var parts = new List<string>();
            if (dFuel != 0) parts.Add(Loc.T($"경유 {dFuel:+#;-#;0}L", $"Fuel {dFuel:+#;-#;0}L"));
            if (dParts != 0) parts.Add(Loc.T($"부품 {dParts:+#;-#;0}", $"Parts {dParts:+#;-#;0}"));
            if (dFood != 0) parts.Add(Loc.T($"식량 {dFood:+#;-#;0}", $"Food {dFood:+#;-#;0}"));
            if (dMeds != 0) parts.Add(Loc.T($"약 {dMeds:+#;-#;0}", $"Meds {dMeds:+#;-#;0}"));
            if (dMist != 0) parts.Add(Loc.T($"미스트 {dMist:+#;-#;0}", $"Mist {dMist:+#;-#;0}"));
            if (dContam != 0) parts.Add(Loc.T($"포자 {dContam:+#;-#;0}%", $"Spore {dContam:+#;-#;0}%"));
            if (dDisc != 0) parts.Add(Loc.T($"불만 {dDisc:+#;-#;0}%", $"Disc {dDisc:+#;-#;0}%"));
            if (dLine0 > 0) parts.Add(Loc.T($"제0노선 공명 +{dLine0}", $"Line 0 +{dLine0}"));

            string deltaLine = parts.Count > 0 ? string.Join(" · ", parts) : Loc.T("변동 없음", "No resource change");
            FacilitySystem.AddScadaLog(s, Loc.T($"[역사 기록] {deltaLine}", $"[Station Log] {deltaLine}"));
            FacilitySystem.CheckGameOver(s);

            return string.IsNullOrEmpty(finalNarrative)
                ? deltaLine
                : $"{finalNarrative}\n\n[{deltaLine}]";
        }

        private static int GetInt(VariablesState vars, string name)
        {
            object v = vars[name];
            if (v is int i) return i;
            if (v is float f) return Mathf.RoundToInt(f);
            return 0;
        }

        private static string GetString(VariablesState vars, string name)
        {
            object v = vars[name];
            return v as string ?? "";
        }
    }
}
