using System;
using System.Collections.Generic;
using Ink.Runtime;
using Ink.UnityIntegration;
using UnityEngine;

namespace LastStation
{
    /// <summary>
    /// Runs B1 airlock once-only (*) interrogation loops powered by GateInterrogation.ink.
    /// </summary>
    public static class GateInterrogationRunner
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
            var inkFile = Resources.Load<InkFile>("Ink/GateInterrogation");
            if (inkFile != null && inkFile.isCompiled)
                return inkFile.storyJson;

            var jsonAsset = Resources.Load<TextAsset>("Ink/GateInterrogation");
            if (jsonAsset != null && !string.IsNullOrEmpty(jsonAsset.text))
                return jsonAsset.text;

            return null;
        }

        public static bool HasCompiledStory()
        {
            return !string.IsNullOrEmpty(LoadStoryJson());
        }

        public static bool StartSession(GameState s, GateContactData c)
        {
            if (s == null || c == null) return false;
            string json = LoadStoryJson();
            if (string.IsNullOrEmpty(json)) return false;

            try
            {
                _activeStory = new Story(json);
                _activeKey = $"{s.seed}_{s.day}_{s.currentContactIndex}_{c.titleEn}";

                _activeStory.variablesState["lang_ko"] = Loc.Current == GameLang.KO;
                _activeStory.variablesState["is_infected"] = c.leadActuallyInfected;
                _activeStory.variablesState["is_spy"] = c.isRaiderSpy;
                _activeStory.variablesState["is_group"] = c.isGroup;
                _activeStory.variablesState["has_guard"] = FacilitySystem.IsGuardActiveAtB1(s);
                _activeStory.variablesState["has_doctor"] = FacilitySystem.IsDoctorActiveAtB2(s);
                _activeStory.variablesState["questions_left"] = 2;

                _activeStory.ChoosePathString("GATE_INTERROGATE");
                _lastText = _activeStory.ContinueMaximally().Trim();
                AudioManager.PlaySfx(AudioManager.SFX_CCTV_SCAN);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[GateInterrogationRunner] Start failed: {ex.Message}");
                ClearSession();
                return false;
            }
        }

        public static bool GetCurrentStep(out string bodyText, out List<string> choices)
        {
            bodyText = "";
            choices = new List<string>();
            if (_activeStory == null) return false;

            bodyText = _lastText;
            var cur = _activeStory.currentChoices;
            for (int i = 0; i < cur.Count; i++)
                choices.Add(cur[i].text.Trim());
            return true;
        }

        public static bool TryChoose(GameState s, GateContactData c, int choiceIndex, out bool finished)
        {
            finished = false;
            if (s == null || c == null || _activeStory == null) return false;
            if (choiceIndex < 0 || choiceIndex >= _activeStory.currentChoices.Count) return false;

            _activeStory.variablesState["lang_ko"] = Loc.Current == GameLang.KO;
            _activeStory.ChooseChoiceIndex(choiceIndex);
            _lastText = _activeStory.ContinueMaximally().Trim();

            if (_activeStory.currentChoices.Count == 0)
            {
                finished = true;
                int verdict = 1;
                object raw = _activeStory.variablesState["verdict_code"];
                if (raw is int vi) verdict = vi;
                else if (raw is float vf) verdict = Mathf.RoundToInt(vf);

                c.interrogated = true;
                if (verdict == 3)
                {
                    c.interrogationNoteKo = "[심문 결과] 약탈단 첩자 발각! [카드 정지]로 부품 노획 가능!";
                    c.interrogationNoteEn = "[INTERROGATION] Raider spy exposed! Revoke Pass to seize contraband.";
                    AudioManager.PlaySfx(AudioManager.SFX_BIO_ALERT);
                }
                else if (verdict == 2)
                {
                    c.interrogationNoteKo = "[심문 결과] 포자 은폐 모순 적발 — 음압 격리 강력 권장!";
                    c.interrogationNoteEn = "[INTERROGATION] Spore concealment caught — Isolation Bed advised!";
                    AudioManager.PlaySfx(AudioManager.SFX_BIO_ALERT);
                }
                else
                {
                    c.interrogationNoteKo = "[심문 결과] 진술 일치 — 단순 동상/안전 판정";
                    c.interrogationNoteEn = "[INTERROGATION] Consistent — Frostbite/Clear";
                    AudioManager.PlaySfx(AudioManager.SFX_CCTV_SCAN);
                }

                ClearSession();
                SaveSystem.Save(s);
            }
            return true;
        }

        public static void ClearSession()
        {
            _activeStory = null;
            _activeKey = null;
            _lastText = "";
        }
    }
}
