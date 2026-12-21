using System;
using System.Collections.Generic;
using Ink.Runtime;
using Ink.UnityIntegration;
using UnityEngine;

namespace LastStation
{
    public struct InkOutcomeData
    {
        public int deltaFuel;
        public int deltaParts;
        public int deltaFood;
        public int deltaMeds;
        public int deltaMist;
        public float deltaContam;
        public float deltaDisc;
        public float rewardScale;
        public bool crewExposed;
        public bool crewInjured;
        public bool isRetreat;
        public bool pushFailed;
        public string setFlag;
        public int deltaLine0;
        public int deltaTrustEng;
        public int deltaTrustDoc;
        public int deltaTrustGuard;
        public string finalNarrative;
    }

    /// <summary>
    /// Runs multi-step branching Ink stories for Line 5 tunnel expeditions.
    /// Automatically uses compiled Resources/Ink/TunnelEvents.json when present,
    /// and gracefully reports unavailable so the classic TunnelEventSO fallback works seamlessly.
    /// </summary>
    public static class InkTunnelStoryRunner
    {
        private static Story _activeStory;
        private static string _activeEventKey;
        private static string _lastText = "";
        private static string _step2SnapshotJson;
        private static InkOutcomeData _preStep2BaseOutcome;
        private static int _cargoFirstChoiceIdx = -1;
        private static InkOutcomeData _cargoFirstOutcome;
        private static string _cargoFirstText = "";
        private static int _stepDepth;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            ClearSession();
        }

        private static string LoadStoryJson()
        {
            var inkFile = Resources.Load<InkFile>("Ink/TunnelEvents");
            if (inkFile != null && inkFile.isCompiled)
                return inkFile.storyJson;

            var jsonAsset = Resources.Load<TextAsset>("Ink/TunnelEvents");
            if (jsonAsset != null && !string.IsNullOrEmpty(jsonAsset.text))
                return jsonAsset.text;

            return null;
        }

        public static bool HasCompiledStory()
        {
            return !string.IsNullOrEmpty(LoadStoryJson());
        }

        public static bool EnsureSession(GameState s)
        {
            if (s == null || s.pendingExpedition == null || !s.pendingExpedition.active || s.pendingExpedition.eventResolved)
                return false;

            string storyJson = LoadStoryJson();
            if (string.IsNullOrEmpty(storyJson))
                return false;

            var pe = s.pendingExpedition;
            string sessionKey = $"{s.day}_{pe.targetStationId}_{pe.eventId}";

            if (_activeStory != null && _activeEventKey == sessionKey)
                return true;

            try
            {
                ClearCargoState();
                _activeStory = new Story(storyJson);
                _activeEventKey = sessionKey;

                if (!string.IsNullOrEmpty(pe.inkStateJson))
                {
                    _activeStory.state.LoadJson(pe.inkStateJson);
                    _activeStory.variablesState["lang_ko"] = Loc.Current == GameLang.KO;
                    _lastText = _activeStory.currentText ?? "";
                    return true;
                }

                InjectContextVariables(_activeStory, s, pe);

                string knot = string.IsNullOrEmpty(pe.eventId) ? "EVT_H2S" : pe.eventId;
                _activeStory.ChoosePathString(knot);
                _lastText = _activeStory.ContinueMaximally().Trim();
                pe.inkStateJson = _activeStory.state.ToJson();
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[InkTunnelStoryRunner] Falling back to TunnelEventSO: {ex.Message}");
                _activeStory = null;
                _activeEventKey = null;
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

        public static bool IsCargoSecondPickActive(out int firstPickedChoiceIdx)
        {
            firstPickedChoiceIdx = _cargoFirstChoiceIdx;
            return !string.IsNullOrEmpty(_step2SnapshotJson) && _cargoFirstChoiceIdx >= 0;
        }

        private static void ClearCargoState()
        {
            _step2SnapshotJson = null;
            _preStep2BaseOutcome = default;
            _cargoFirstChoiceIdx = -1;
            _cargoFirstOutcome = default;
            _cargoFirstText = "";
            _stepDepth = 0;
        }

        public static bool TryChoose(GameState s, int choiceIndex, out bool finished, out InkOutcomeData outcome)
        {
            finished = false;
            outcome = new InkOutcomeData { rewardScale = 1f };

            if (!EnsureSession(s) || _activeStory == null) return false;
            if (choiceIndex < 0 || choiceIndex >= _activeStory.currentChoices.Count) return false;

            var pe = s.pendingExpedition;

            // Cargo Bay 2nd-pick resolution
            if (IsCargoSecondPickActive(out int firstIdx))
            {
                if (choiceIndex == firstIdx) return false;

                _activeStory.variablesState["lang_ko"] = Loc.Current == GameLang.KO;
                _activeStory.variablesState["roll"] = GameRng.NextInt(s, 100);
                _activeStory.ChooseChoiceIndex(choiceIndex);
                _lastText = _activeStory.ContinueMaximally().Trim();

                var cur = ReadOutcome(_activeStory, _lastText);
                outcome = _cargoFirstOutcome;
                outcome.deltaFuel += cur.deltaFuel - _preStep2BaseOutcome.deltaFuel;
                outcome.deltaParts += cur.deltaParts - _preStep2BaseOutcome.deltaParts;
                outcome.deltaFood += cur.deltaFood - _preStep2BaseOutcome.deltaFood;
                outcome.deltaMeds += cur.deltaMeds - _preStep2BaseOutcome.deltaMeds;
                outcome.deltaMist += cur.deltaMist - _preStep2BaseOutcome.deltaMist;
                outcome.deltaContam += cur.deltaContam - _preStep2BaseOutcome.deltaContam;
                outcome.deltaDisc += cur.deltaDisc - _preStep2BaseOutcome.deltaDisc;
                outcome.deltaLine0 += cur.deltaLine0 - _preStep2BaseOutcome.deltaLine0;
                outcome.deltaTrustEng += cur.deltaTrustEng - _preStep2BaseOutcome.deltaTrustEng;
                outcome.deltaTrustDoc += cur.deltaTrustDoc - _preStep2BaseOutcome.deltaTrustDoc;
                outcome.deltaTrustGuard += cur.deltaTrustGuard - _preStep2BaseOutcome.deltaTrustGuard;
                outcome.crewExposed = _cargoFirstOutcome.crewExposed || cur.crewExposed;
                outcome.crewInjured = _cargoFirstOutcome.crewInjured || cur.crewInjured;
                outcome.pushFailed = _cargoFirstOutcome.pushFailed || cur.pushFailed;
                outcome.rewardScale = Mathf.Max(_cargoFirstOutcome.rewardScale, cur.rewardScale);
                if (string.IsNullOrEmpty(outcome.setFlag) && !string.IsNullOrEmpty(cur.setFlag))
                    outcome.setFlag = cur.setFlag;
                outcome.finalNarrative = $"{_cargoFirstText}\n{Loc.T("[화물 적재함 추가 회수] ", "[Cargo Bay Extra Pick] ")}{_lastText}";

                pe.inkStateJson = _activeStory.state.ToJson();
                finished = true;
                ClearSession();
                SaveSystem.Save(s);
                return true;
            }

            string preJson = _activeStory.state.ToJson();
            int preChoiceCount = _activeStory.currentChoices.Count;
            var preBase = ReadOutcome(_activeStory, "");

            // Refresh deterministic roll for the next branch step
            _activeStory.variablesState["lang_ko"] = Loc.Current == GameLang.KO;
            _activeStory.variablesState["roll"] = GameRng.NextInt(s, 100);
            _activeStory.ChooseChoiceIndex(choiceIndex);
            _lastText = _activeStory.ContinueMaximally().Trim();

            if (_activeStory.currentChoices.Count == 0)
            {
                var curOutcome = ReadOutcome(_activeStory, _lastText);
                bool hasCargo = FacilitySystem.HasEquippedModule(s, MotorcarModule.CargoBay);
                bool positiveLootDelta =
                    (curOutcome.deltaFuel - preBase.deltaFuel) > 0 ||
                    (curOutcome.deltaParts - preBase.deltaParts) > 0 ||
                    (curOutcome.deltaFood - preBase.deltaFood) > 0 ||
                    (curOutcome.deltaMeds - preBase.deltaMeds) > 0 ||
                    (curOutcome.deltaMist - preBase.deltaMist) > 0;

                if (hasCargo && _stepDepth >= 1 && preChoiceCount >= 2 && !curOutcome.isRetreat && !curOutcome.pushFailed && positiveLootDelta)
                {
                    _step2SnapshotJson = preJson;
                    _preStep2BaseOutcome = preBase;
                    _cargoFirstChoiceIdx = choiceIndex;
                    _cargoFirstOutcome = curOutcome;
                    _cargoFirstText = _lastText;

                    _activeStory.state.LoadJson(_step2SnapshotJson);
                    _activeStory.variablesState["lang_ko"] = Loc.Current == GameLang.KO;
                    string banner = Loc.T(
                        "[화물 적재함 가동] 적재 공간 여유! 1개 더 챙길 물자를 선택하세요.",
                        "[Cargo Bay Active] Extra rack open! Pick 1 more item to load.");
                    _lastText = $"{banner}\n{_cargoFirstText}";
                    pe.inkStateJson = _step2SnapshotJson;
                    SaveSystem.Save(s);
                    return true;
                }

                pe.inkStateJson = _activeStory.state.ToJson();
                finished = true;
                outcome = curOutcome;
                ClearSession();
            }
            else
            {
                _stepDepth++;
                pe.inkStateJson = _activeStory.state.ToJson();
            }

            SaveSystem.Save(s);
            return true;
        }

        public static void ClearSession()
        {
            _activeStory = null;
            _activeEventKey = null;
            _lastText = "";
            ClearCargoState();
        }

        private static void InjectContextVariables(Story story, GameState s, PendingExpeditionData pe)
        {
            bool hasGuard = false, hasDoctor = false, hasEngineer = false;
            for (int i = 0; i < pe.crewIds.Count; i++)
            {
                var r = FacilitySystem.FindResident(s, pe.crewIds[i]);
                if (r == null) continue;
                if (r.role == SpecialistRole.Guard) hasGuard = true;
                else if (r.role == SpecialistRole.Doctor) hasDoctor = true;
                else if (r.role == SpecialistRole.Engineer) hasEngineer = true;
            }

            story.variablesState["lang_ko"] = Loc.Current == GameLang.KO;
            story.variablesState["has_mist"] = s.mist > 0;
            story.variablesState["has_armor"] = FacilitySystem.HasEquippedModule(s, MotorcarModule.SteelArmor);
            story.variablesState["has_drain"] = FacilitySystem.HasEquippedModule(s, MotorcarModule.DrainPump);
            story.variablesState["has_cargo"] = FacilitySystem.HasEquippedModule(s, MotorcarModule.CargoBay);
            story.variablesState["has_uvc"] = FacilitySystem.HasEquippedModule(s, MotorcarModule.UvcTurret);
            story.variablesState["has_guard"] = hasGuard;
            story.variablesState["has_doctor"] = hasDoctor;
            story.variablesState["has_engineer"] = hasEngineer;
            story.variablesState["fuel"] = s.fuel;
            story.variablesState["food"] = s.food;
            story.variablesState["line0_anomaly"] = s.line0AnomalyCount;
            story.variablesState["roll"] = GameRng.NextInt(s, 100);
            story.variablesState["trust_eng"] = s.trustEng;
            story.variablesState["trust_doc"] = s.trustDoc;
            story.variablesState["trust_guard"] = s.trustGuard;
            story.variablesState["policy_strict"] = s.policy == B2Policy.StrictElite;
            story.variablesState["policy_open"] = s.policy == B2Policy.OpenRation;
            story.variablesState["banish_count"] = s.banishCount;
            story.variablesState["flag_saved_captive"] = FacilitySystem.HasStoryFlag(s, "saved_captive");
            story.variablesState["flag_helped_locals"] = FacilitySystem.HasStoryFlag(s, "helped_locals");
            story.variablesState["flag_ghost_note"] = FacilitySystem.HasStoryFlag(s, "ghost_note");
            story.variablesState["flag_line0_key"] = FacilitySystem.HasStoryFlag(s, "line0_key");
            story.variablesState["flag_met_marcus"] = FacilitySystem.HasStoryFlag(s, "met_marcus");
            story.variablesState["flag_has_cat"] = FacilitySystem.HasStoryFlag(s, "has_cat");
            story.variablesState["flag_airlift_signal"] = FacilitySystem.HasStoryFlag(s, "airlift_signal");
            story.variablesState["flag_republic_pact"] = FacilitySystem.HasStoryFlag(s, "republic_pact");
            story.variablesState["flag_spore_sample"] = FacilitySystem.HasStoryFlag(s, "spore_sample");
            story.variablesState["flag_black_market"] = FacilitySystem.HasStoryFlag(s, "black_market");
            story.variablesState["eng_name"] = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Engineer, Loc.Current == GameLang.KO);
            story.variablesState["doc_name"] = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Doctor, Loc.Current == GameLang.KO);
            story.variablesState["guard_name"] = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Guard, Loc.Current == GameLang.KO);
        }

        private static InkOutcomeData ReadOutcome(Story story, string finalNarrative)
        {
            var vars = story.variablesState;
            return new InkOutcomeData
            {
                deltaFuel = GetInt(vars, "delta_fuel"),
                deltaParts = GetInt(vars, "delta_parts"),
                deltaFood = GetInt(vars, "delta_food"),
                deltaMeds = GetInt(vars, "delta_meds"),
                deltaMist = GetInt(vars, "delta_mist"),
                deltaContam = GetInt(vars, "delta_contam"),
                deltaDisc = GetInt(vars, "delta_disc"),
                rewardScale = Mathf.Clamp(GetInt(vars, "reward_pct", 100) / 100f, 0.25f, 2.0f),
                crewExposed = GetBool(vars, "crew_exposed"),
                crewInjured = GetBool(vars, "crew_injured"),
                isRetreat = GetBool(vars, "is_retreat"),
                pushFailed = GetBool(vars, "push_failed"),
                setFlag = GetString(vars, "set_flag"),
                deltaLine0 = GetInt(vars, "delta_line0"),
                deltaTrustEng = GetInt(vars, "delta_trust_eng"),
                deltaTrustDoc = GetInt(vars, "delta_trust_doc"),
                deltaTrustGuard = GetInt(vars, "delta_trust_guard"),
                finalNarrative = finalNarrative
            };
        }

        private static int GetInt(VariablesState vars, string name, int fallback = 0)
        {
            object v = vars[name];
            if (v is int i) return i;
            if (v is float f) return Mathf.RoundToInt(f);
            return fallback;
        }

        private static bool GetBool(VariablesState vars, string name)
        {
            object v = vars[name];
            if (v is bool b) return b;
            if (v is int i) return i != 0;
            return false;
        }

        private static string GetString(VariablesState vars, string name)
        {
            object v = vars[name];
            return v as string ?? "";
        }
    }
}
