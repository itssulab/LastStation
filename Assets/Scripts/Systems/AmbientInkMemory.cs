using System;
using Ink.Runtime;
using Ink.UnityIntegration;
using UnityEngine;

namespace LastStation
{
    /// <summary>
    /// Persistent per-run Ink story using native {stopping:}, {&...}, and {knot > 1}
    /// memory serialized into GameState.ambientInkStateJson.
    /// </summary>
    public static class AmbientInkMemory
    {
        private static Story _story;
        private static int _seedKey = int.MinValue;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            _story = null;
            _seedKey = int.MinValue;
        }

        private static string LoadStoryJson()
        {
            var inkFile = Resources.Load<InkFile>("Ink/AmbientMemory");
            if (inkFile != null && inkFile.isCompiled)
                return inkFile.storyJson;

            var jsonAsset = Resources.Load<TextAsset>("Ink/AmbientMemory");
            if (jsonAsset != null && !string.IsNullOrEmpty(jsonAsset.text))
                return jsonAsset.text;

            return null;
        }

        private static bool EnsureStory(GameState s)
        {
            if (s == null) return false;
            string json = LoadStoryJson();
            if (string.IsNullOrEmpty(json)) return false;

            if (_story != null && _seedKey == s.seed)
                return true;

            try
            {
                _story = new Story(json);
                _seedKey = s.seed;
                if (!string.IsNullOrEmpty(s.ambientInkStateJson))
                    _story.state.LoadJson(s.ambientInkStateJson);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[AmbientInkMemory] Load failed: {ex.Message}");
                ClearSession();
                return false;
            }
        }

        private static bool RunPair(GameState s, string knot, out string ko, out string en, int visitCount = 0)
        {
            ko = "";
            en = "";
            if (!EnsureStory(s) || _story == null) return false;

            try
            {
                _story.variablesState["line0_anomaly"] = s.line0AnomalyCount;
                _story.variablesState["visit_count"] = visitCount;
                _story.ChoosePathString(knot);
                string raw = _story.ContinueMaximally().Trim();
                s.ambientInkStateJson = _story.state.ToJson();

                int sep = raw.IndexOf(":::", StringComparison.Ordinal);
                if (sep >= 0)
                {
                    ko = raw.Substring(0, sep).Trim();
                    en = raw.Substring(sep + 3).Trim();
                }
                else
                {
                    ko = raw;
                    en = raw;
                }
                return !string.IsNullOrEmpty(ko);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[AmbientInkMemory] Knot {knot} failed: {ex.Message}");
                return false;
            }
        }

        public static bool NextMidnightWhisper(GameState s, out string ko, out string en)
        {
            return RunPair(s, "MIDNIGHT_WHISPER", out ko, out en);
        }

        public static bool NextStationRevisit(GameState s, int visitCount, out string ko, out string en)
        {
            return RunPair(s, "STATION_REVISIT", out ko, out en, visitCount);
        }

        public static bool NextRadioGhost(GameState s, out string ko, out string en)
        {
            return RunPair(s, "RADIO_LINE0_GHOST", out ko, out en);
        }

        public static void ClearSession()
        {
            _story = null;
            _seedKey = int.MinValue;
        }
    }
}
