using System;
using System.Collections.Generic;
using Ink.Runtime;
using Ink.UnityIntegration;
using UnityEngine;

namespace LastStation
{
    /// <summary>
    /// Smart Story Director running the non-repeating daily event deck (60 Seconds!-style),
    /// 3 multi-stage alternative ending arcs (Airlift / Republic / Symbiosis),
    /// Day 1 seed-varied openings, Line 0 truth, and 7 dynamic Ink epilogues.
    /// </summary>
    public static class StationStoryRunner
    {
        private static Story _activeStory;
        private static string _activeKey;
        private static string _lastText = "";

        private static readonly HashSet<string> RepeatableArcKnots = new HashSet<string>
        {
            "ARC_AIRLIFT_LAUNCH",
            "ARC_REPUBLIC_FOUND",
            "ARC_SPORE_BLOOM_END"
        };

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

        private static bool HasSeenKnot(GameState s, string knot)
        {
            return FacilitySystem.HasStoryFlag(s, "seen_" + knot);
        }

        private static bool HasLivingRole(GameState s, SpecialistRole role)
        {
            if (s == null || s.residents == null) return false;
            for (int i = 0; i < s.residents.Count; i++)
            {
                var r = s.residents[i];
                if (r != null && !r.isCommander && r.role == role) return true;
            }
            return false;
        }

        public static bool TryQueueMorningStory(GameState s)
        {
            if (s == null || s.phase != DayPhase.MorningGate) return false;
            if (!string.IsNullOrEmpty(s.activeStoryKnot)) return false;
            if (!HasCompiledStory()) return false;

            int daysSinceLast = s.day - s.lastStoryDay;
            bool hasLiveDoc = HasLivingRole(s, SpecialistRole.Doctor);
            string nextKnot = "";

            // Priority 1: Stage 3 Arc Climaxes (gated to Day 12+ so endings feel earned)
            if (s.day >= 12 && daysSinceLast >= 2)
            {
                if (FacilitySystem.HasStoryFlag(s, "airlift_cipher") && FacilitySystem.IsStationOpened(s, "512"))
                    nextKnot = "ARC_AIRLIFT_LAUNCH";
                else if (FacilitySystem.HasStoryFlag(s, "republic_pact") && (FacilitySystem.IsStationOpened(s, "512") || FacilitySystem.IsStationOpened(s, "526")))
                    nextKnot = "ARC_REPUBLIC_FOUND";
                else if (FacilitySystem.HasStoryFlag(s, "spore_serum") && !FacilitySystem.HasStoryFlag(s, "spore_rejected") && hasLiveDoc)
                    nextKnot = "ARC_SPORE_BLOOM_END";
            }

            // Priority 2: Line 0 truth (immediate once resonance >= 2)
            if (string.IsNullOrEmpty(nextKnot) && s.line0AnomalyCount >= 2 && !HasSeenKnot(s, "INTERLUDE_LINE0_TRUTH"))
            {
                nextKnot = "INTERLUDE_LINE0_TRUTH";
            }

            // Priority 3: Stage 2 Multi-step Arc Progressions (gated to Day 8+, Spore trial requires Day 9+ & living Doctor)
            if (string.IsNullOrEmpty(nextKnot) && s.day >= 8 && daysSinceLast >= 2)
            {
                if (FacilitySystem.HasStoryFlag(s, "airlift_signal")
                    && !FacilitySystem.HasStoryFlag(s, "airlift_cipher")
                    && !FacilitySystem.HasStoryFlag(s, "airlift_aborted")
                    && !HasSeenKnot(s, "ARC_AIRLIFT_DECODE"))
                {
                    nextKnot = "ARC_AIRLIFT_DECODE";
                }
                else if (FacilitySystem.HasStoryFlag(s, "helped_locals")
                    && !FacilitySystem.HasStoryFlag(s, "republic_pact")
                    && !FacilitySystem.HasStoryFlag(s, "republic_aborted")
                    && !HasSeenKnot(s, "ARC_REPUBLIC_PACT"))
                {
                    nextKnot = "ARC_REPUBLIC_PACT";
                }
                else if (s.day >= 9
                    && hasLiveDoc
                    && FacilitySystem.HasStoryFlag(s, "spore_sample")
                    && !FacilitySystem.HasStoryFlag(s, "spore_serum")
                    && !FacilitySystem.HasStoryFlag(s, "spore_rejected")
                    && !HasSeenKnot(s, "ARC_SPORE_TRIAL"))
                {
                    nextKnot = "ARC_SPORE_TRIAL";
                }
            }

            // Priority 4: 60 Seconds!-style non-repeating Daily Random Event Deck (every 2 days)
            if (string.IsNullOrEmpty(nextKnot) && s.day >= 3 && daysSinceLast >= 2)
            {
                var pool = new List<string>();
                if (s.day <= 8 && !HasSeenKnot(s, "INTERLUDE_DAY3_FREEZE")) pool.Add("INTERLUDE_DAY3_FREEZE");
                if (s.day >= 8 && !HasSeenKnot(s, "INTERLUDE_DAY10_MIDPOINT")) pool.Add("INTERLUDE_DAY10_MIDPOINT");

                if (!FacilitySystem.HasStoryFlag(s, "has_cat") && !HasSeenKnot(s, "DECK_TUNNEL_CAT"))
                    pool.Add("DECK_TUNNEL_CAT");
                if (FacilitySystem.HasStoryFlag(s, "has_cat") && !HasSeenKnot(s, "DECK_CAT_DISCOVERY"))
                    pool.Add("DECK_CAT_DISCOVERY");

                string[] generalDeck =
                {
                    "DECK_FOOD_THIEF",
                    "DECK_SPORE_CULT",
                    "DECK_MIL_RADIO",
                    "DECK_GEN_OVERCLOCK",
                    "DECK_PIPE_CRACK",
                    "DECK_MYSTERY_KNOCK",
                    "DECK_BLACK_MARKET",
                    "DECK_VENDING_JACKPOT",
                    "DECK_CHILD_DRAWING",
                    "DECK_OLD_STATIONMASTER",
                    "DECK_COLD_DREAM"
                };
                for (int i = 0; i < generalDeck.Length; i++)
                {
                    if (!HasSeenKnot(s, generalDeck[i]))
                        pool.Add(generalDeck[i]);
                }

                if ((s.discontent >= 30f || s.banishCount >= 1 || s.trustGuard <= -2 || s.trustEng <= -2) && !HasSeenKnot(s, "DECK_MUTINY_WHISPER"))
                    pool.Add("DECK_MUTINY_WHISPER");

                if (pool.Count > 0)
                    nextKnot = pool[GameRng.NextInt(s, pool.Count)];
            }

            if (string.IsNullOrEmpty(nextKnot)) return false;

            s.activeStoryKnot = nextKnot;
            s.activeStoryStateJson = "";
            s.lastStoryDay = s.day;
            ClearSession();
            return true;
        }

        public static bool EnsureSession(GameState s)
        {
            if (s == null || string.IsNullOrEmpty(s.activeStoryKnot)) return false;

            string storyJson = LoadStoryJson();
            if (string.IsNullOrEmpty(storyJson)) return false;

            string key = $"{s.seed}_{s.day}_{s.activeStoryKnot}";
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
            _activeStory.variablesState["roll"] = GameRng.NextInt(s, 100);
            _activeStory.ChooseChoiceIndex(choiceIndex);
            _lastText = _activeStory.ContinueMaximally().Trim();
            s.activeStoryStateJson = _activeStory.state.ToJson();

            if (_activeStory.currentChoices.Count == 0)
            {
                finished = true;
                string completedKnot = s.activeStoryKnot;
                summaryText = ApplyOutcomeAndBuildSummary(s, _activeStory, completedKnot, _lastText);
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
            bool hasDoc = false, hasGuard = false, hasEng = false;
            if (s.residents != null)
            {
                for (int i = 0; i < s.residents.Count; i++)
                {
                    var r = s.residents[i];
                    if (r == null || r.isOnExpedition || r.isQuarantined || r.injuryDaysLeft > 0) continue;
                    if (r.role == SpecialistRole.Doctor) hasDoc = true;
                    else if (r.role == SpecialistRole.Guard) hasGuard = true;
                    else if (r.role == SpecialistRole.Engineer) hasEng = true;
                }
            }

            story.variablesState["lang_ko"] = isKo;
            story.variablesState["run_theme"] = Math.Abs(s.seed == int.MinValue ? 0 : s.seed) % 3;
            story.variablesState["day"] = s.day;
            story.variablesState["survivors"] = s.residents != null ? s.residents.Count : 1;
            story.variablesState["fuel"] = s.fuel;
            story.variablesState["food"] = s.food;
            story.variablesState["parts"] = s.parts;
            story.variablesState["meds"] = s.meds;
            story.variablesState["mist"] = s.mist;
            story.variablesState["water"] = Mathf.RoundToInt(s.waterLevel);
            story.variablesState["contam"] = Mathf.RoundToInt(s.contamination);
            story.variablesState["disc"] = Mathf.RoundToInt(s.discontent);
            story.variablesState["banish_count"] = s.banishCount;
            story.variablesState["line0_anomaly"] = s.line0AnomalyCount;
            story.variablesState["has_doctor"] = hasDoc;
            story.variablesState["has_guard"] = hasGuard;
            story.variablesState["has_engineer"] = hasEng;
            story.variablesState["roll"] = GameRng.NextInt(s, 100);
            story.variablesState["policy_strict"] = s.policy == B2Policy.StrictElite;
            story.variablesState["policy_open"] = s.policy == B2Policy.OpenRation;
            story.variablesState["trust_eng"] = s.trustEng;
            story.variablesState["trust_doc"] = s.trustDoc;
            story.variablesState["trust_guard"] = s.trustGuard;
            story.variablesState["flag_saved_captive"] = FacilitySystem.HasStoryFlag(s, "saved_captive");
            story.variablesState["flag_helped_locals"] = FacilitySystem.HasStoryFlag(s, "helped_locals");
            story.variablesState["flag_ghost_note"] = FacilitySystem.HasStoryFlag(s, "ghost_note");
            story.variablesState["flag_line0_key"] = FacilitySystem.HasStoryFlag(s, "line0_key");
            story.variablesState["flag_met_marcus"] = FacilitySystem.HasStoryFlag(s, "met_marcus");
            story.variablesState["flag_has_cat"] = FacilitySystem.HasStoryFlag(s, "has_cat");
            story.variablesState["flag_airlift_signal"] = FacilitySystem.HasStoryFlag(s, "airlift_signal");
            story.variablesState["flag_airlift_cipher"] = FacilitySystem.HasStoryFlag(s, "airlift_cipher");
            story.variablesState["flag_republic_pact"] = FacilitySystem.HasStoryFlag(s, "republic_pact");
            story.variablesState["flag_spore_sample"] = FacilitySystem.HasStoryFlag(s, "spore_sample");
            story.variablesState["flag_spore_serum"] = FacilitySystem.HasStoryFlag(s, "spore_serum");
            story.variablesState["flag_black_market"] = FacilitySystem.HasStoryFlag(s, "black_market");
            story.variablesState["flag_thief_spared"] = FacilitySystem.HasStoryFlag(s, "thief_spared");
            story.variablesState["flag_cult_tolerated"] = FacilitySystem.HasStoryFlag(s, "cult_tolerated");
            story.variablesState["flag_old_truth_public"] = FacilitySystem.HasStoryFlag(s, "old_truth_public");
            story.variablesState["flag_envoy_visited"] = FacilitySystem.HasStoryFlag(s, "envoy_visited");
            story.variablesState["flag_marcus_courier"] = FacilitySystem.HasStoryFlag(s, "marcus_courier");
            story.variablesState["flag_cult_pilgrim"] = FacilitySystem.HasStoryFlag(s, "cult_pilgrim");
            story.variablesState["flag_opened_512"] = FacilitySystem.IsStationOpened(s, "512");
            story.variablesState["flag_opened_526"] = FacilitySystem.IsStationOpened(s, "526");
            story.variablesState["eng_name"] = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Engineer, isKo);
            story.variablesState["doc_name"] = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Doctor, isKo);
            story.variablesState["guard_name"] = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Guard, isKo);
        }

        private static string ApplyOutcomeAndBuildSummary(GameState s, Story story, string completedKnot, string finalNarrative)
        {
            var vars = story.variablesState;
            int dFuel = GetInt(vars, "delta_fuel");
            int dParts = GetInt(vars, "delta_parts");
            int dFood = GetInt(vars, "delta_food");
            int dMeds = GetInt(vars, "delta_meds");
            int dMist = GetInt(vars, "delta_mist");
            int dWater = GetInt(vars, "delta_water");
            int dContam = GetInt(vars, "delta_contam");
            int dDisc = GetInt(vars, "delta_disc");
            int dLine0 = GetInt(vars, "delta_line0");
            int dTrustEng = GetInt(vars, "delta_trust_eng");
            int dTrustDoc = GetInt(vars, "delta_trust_doc");
            int dTrustGuard = GetInt(vars, "delta_trust_guard");
            string setFlag = GetString(vars, "set_flag");
            string setFlag2 = GetString(vars, "set_flag_2");
            string triggerEnding = GetString(vars, "trigger_ending");

            s.fuel = Mathf.Clamp(s.fuel + dFuel, 0, s.maxFuel);
            s.parts = Mathf.Max(0, s.parts + dParts);
            s.food = Mathf.Max(0, s.food + dFood);
            s.meds = Mathf.Max(0, s.meds + dMeds);
            s.mist = Mathf.Max(0, s.mist + dMist);
            s.waterLevel = Mathf.Clamp(s.waterLevel + dWater, 0f, 100f);
            s.contamination = Mathf.Clamp(s.contamination + dContam, 0f, 100f);
            s.discontent = Mathf.Clamp(s.discontent + dDisc, 0f, 100f);
            if (dLine0 > 0) s.line0AnomalyCount += dLine0;
            if (dTrustEng != 0 || dTrustDoc != 0 || dTrustGuard != 0)
                FacilitySystem.ModifyTrust(s, dTrustEng, dTrustDoc, dTrustGuard);
            if (!string.IsNullOrEmpty(setFlag)) FacilitySystem.SetStoryFlag(s, setFlag);
            if (!string.IsNullOrEmpty(setFlag2)) FacilitySystem.SetStoryFlag(s, setFlag2);

            // Schedule delayed 60 Seconds!-style Echo consequences
            if (completedKnot == "DECK_GEN_OVERCLOCK" && dFuel >= 100)
                EchoSystem.ScheduleEcho(s, 2, "overclock_crack", "B3 발전기 과출력", "B3 Generator Overclock");
            if (setFlag == "thief_spared")
                EchoSystem.ScheduleEcho(s, 2, "thief_leak", "식량 도난 용의자", "Pardoned Pantry Thief");

            if (!string.IsNullOrEmpty(completedKnot) && !RepeatableArcKnots.Contains(completedKnot))
                FacilitySystem.SetStoryFlag(s, "seen_" + completedKnot);

            if (!string.IsNullOrEmpty(triggerEnding))
            {
                TriggerStoryVictory(s, triggerEnding);
                return finalNarrative;
            }

            var partsKo = new List<string>();
            var partsEn = new List<string>();
            if (dFuel != 0) { partsKo.Add($"경유 {dFuel:+#;-#;0}L"); partsEn.Add($"Fuel {dFuel:+#;-#;0}L"); }
            if (dParts != 0) { partsKo.Add($"부품 {dParts:+#;-#;0}"); partsEn.Add($"Parts {dParts:+#;-#;0}"); }
            if (dFood != 0) { partsKo.Add($"식량 {dFood:+#;-#;0}"); partsEn.Add($"Food {dFood:+#;-#;0}"); }
            if (dMeds != 0) { partsKo.Add($"치료제 {dMeds:+#;-#;0}"); partsEn.Add($"Medkit {dMeds:+#;-#;0}"); }
            if (dMist != 0) { partsKo.Add($"미스트 {dMist:+#;-#;0}"); partsEn.Add($"Mist {dMist:+#;-#;0}"); }
            if (dWater != 0) { partsKo.Add($"수위 {dWater:+#;-#;0}%"); partsEn.Add($"Water {dWater:+#;-#;0}%"); }
            if (dContam != 0) { partsKo.Add($"포자 {dContam:+#;-#;0}%"); partsEn.Add($"Spore {dContam:+#;-#;0}%"); }
            if (dDisc != 0) { partsKo.Add($"불만 {dDisc:+#;-#;0}%"); partsEn.Add($"Unrest {dDisc:+#;-#;0}%"); }
            if (dLine0 > 0) { partsKo.Add($"제0노선 공명 +{dLine0}"); partsEn.Add($"Line 0 +{dLine0}"); }
            string engKo = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Engineer, true);
            string engEn = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Engineer, false);
            string docKo = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Doctor, true);
            string docEn = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Doctor, false);
            string grdKo = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Guard, true);
            string grdEn = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Guard, false);
            if (dTrustEng != 0) { partsKo.Add($"{engKo} {dTrustEng:+#;-#}"); partsEn.Add($"{engEn} {dTrustEng:+#;-#}"); }
            if (dTrustDoc != 0) { partsKo.Add($"{docKo} {dTrustDoc:+#;-#}"); partsEn.Add($"{docEn} {dTrustDoc:+#;-#}"); }
            if (dTrustGuard != 0) { partsKo.Add($"{grdKo} {dTrustGuard:+#;-#}"); partsEn.Add($"{grdEn} {dTrustGuard:+#;-#}"); }

            string deltaKo = partsKo.Count > 0 ? string.Join(" · ", partsKo) : "변동 없음";
            string deltaEn = partsEn.Count > 0 ? string.Join(" · ", partsEn) : "No resource change";
            string deltaLine = Loc.T(deltaKo, deltaEn);
            FacilitySystem.AddScadaLog(s, $"[역사 기록] {deltaKo}", $"[STATION LOG] {deltaEn}");
            FacilitySystem.CheckGameOver(s);

            return string.IsNullOrEmpty(finalNarrative)
                ? deltaLine
                : $"{finalNarrative}\n\n[{deltaLine}]";
        }

        private static void TriggerStoryVictory(GameState s, string endingKey)
        {
            AudioManager.PlaySfx(AudioManager.SFX_FLOODGATE_BREACH);
            s.phase = DayPhase.Victory;
            if (endingKey == "AIRLIFT")
            {
                EndingRegistry.Unlock("END_AIRLIFT");
                s.endTitleKo = "구조기 엔딩 — 김포 83m 극지 수송기 탈출!";
                s.endTitleEn = "AIRLIFT ENDING — GIMPO RUNWAY EVACUATION";
                s.endDescKo = $"Day {s.day}: 군용 암호를 해독하고 김포공항 활주로 유도등을 밝혀 생존자 {s.residents.Count}명 전원이 극지 쇄빙 수송기에 탑승했습니다!";
                s.endDescEn = $"Day {s.day}: Cracked the polar beacon and lit Gimpo's runway — all {s.residents.Count} survivors airlifted to safety!";
                AppendEpilogue(s, "EPILOGUE_AIRLIFT");
            }
            else if (endingKey == "REPUBLIC")
            {
                EndingRegistry.Unlock("END_REPUBLIC");
                s.endTitleKo = "건국 엔딩 — 5호선 서울 지하 자치 공화국!";
                s.endTitleEn = "REPUBLIC ENDING — LINE 5 UNDERGROUND CAPITAL";
                s.endDescKo = $"Day {s.day}: 인근 역 대표단과 손잡고 송전망을 연결해 {s.residents.Count}명의 시민과 함께 서울 지하 재건의 수도를 선포했습니다!";
                s.endDescEn = $"Day {s.day}: United neighboring stations around Yanghwa's power grid, founding the Line 5 Underground Republic with {s.residents.Count} citizens!";
                AppendEpilogue(s, "EPILOGUE_REPUBLIC");
            }
            else if (endingKey == "SYMBIOSIS")
            {
                EndingRegistry.Unlock("END_SYMBIOSIS");
                s.endTitleKo = "공생 엔딩 — 심부 발광 균사체 신인류 정착!";
                s.endTitleEn = "SYMBIOSIS ENDING — LIVING UNDERGROUND STATION";
                s.endDescKo = $"Day {s.day}: 내한성 균사체 공생 혈청을 안정화해 난방 없이도 온기가 흐르는 지하 생태계에 {s.residents.Count}명 전원이 정착했습니다!";
                s.endDescEn = $"Day {s.day}: Stabilized the cold-adapted mycelial serum, settling all {s.residents.Count} survivors inside a warm living station!";
                AppendEpilogue(s, "EPILOGUE_SYMBIOSIS");
            }
            FacilitySystem.AddScadaLog(s, $"[엔딩 달성] {s.endTitleKo}", $"[ENDING] {s.endTitleEn}");
        }

        private static void AppendEpilogue(GameState s, string knotName)
        {
            string epiKo = BuildDynamicEpilogue(s, knotName, true);
            string epiEn = BuildDynamicEpilogue(s, knotName, false);
            if (!string.IsNullOrEmpty(epiKo)) s.endDescKo += "\n\n" + epiKo;
            if (!string.IsNullOrEmpty(epiEn)) s.endDescEn += "\n\n" + epiEn;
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
