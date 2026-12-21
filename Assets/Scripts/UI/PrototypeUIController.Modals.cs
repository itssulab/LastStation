using UnityEngine;
using UnityEngine.UI;

namespace LastStation
{
    public partial class PrototypeUIController
    {
        private void BuildMidnightTrainModal(RectTransform root)
        {
            _trainModal = UITheme.CreatePanel(root, "MidnightTrainModal", new Color(0f, 0f, 0f, 0.82f)).gameObject;
            UITheme.SetAnchors(_trainModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);

            var box = UITheme.CreatePanel(_trainModal.transform, "Box", UITheme.PanelDark, true);
            _trainBox = box;
            UITheme.SetAnchors(box, 0.16f, 0.16f, 0.84f, 0.84f);
            UITheme.GetOrAddBorder(box, UITheme.WarmAmber, 2f);

            _trainHeaderText = UITheme.CreateText(box, "Header", "", 20, TextAnchor.UpperLeft, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_trainHeaderText.rectTransform, 0.03f, 0.78f, 0.97f, 0.95f);

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                float xMin = 0.03f + i * 0.32f;
                var card = UITheme.CreatePanel(box, $"Invoice_{i}", UITheme.PanelSlate, true);
                _invoiceCardImgs.Add(card.GetComponent<Image>());
                UITheme.SetAnchors(card, xMin, 0.24f, xMin + 0.30f, 0.74f);
                UITheme.GetOrAddBorder(card, UITheme.BorderLight, 1f);

                var txt = UITheme.CreateText(card, "Txt", "", 15, TextAnchor.UpperLeft, UITheme.TextLight);
                UITheme.SetAnchors(txt.rectTransform, 0.06f, 0.30f, 0.94f, 0.94f);
                _invoiceTexts.Add(txt);

                var btn = UITheme.CreateButton(card, "AcceptBtn", "", UITheme.BtnAmber, 15);
                UITheme.SetAnchors(btn.GetComponent<RectTransform>(), 0.06f, 0.05f, 0.94f, 0.25f, 2f);
                btn.onClick.AddListener(() =>
                {
                    if (MidnightTrainSystem.TryAcceptInvoice(_gm.State, idx))
                        _gm.NotifyChanged();
                });
                _invoiceBtns.Add(btn);
            }

            _trainLine0EndingBtn = UITheme.CreateButton(box, "Line0EndingBtn", "", UITheme.BtnPurple, 15);
            UITheme.SetAnchors(_trainLine0EndingBtn.GetComponent<RectTransform>(), 0.03f, 0.05f, 0.49f, 0.18f, 4f);
            _trainLine0EndingBtn.onClick.AddListener(() =>
            {
                if (MidnightTrainSystem.TryTriggerLine0HiddenEnding(_gm.State))
                    _gm.NotifyChanged();
            });
            _trainLine0EndingBtn.gameObject.SetActive(false);

            _trainNextDayBtn = UITheme.CreateButton(box, "NextDayBtn", "", UITheme.BtnPrimary, 17);
            UITheme.SetAnchors(_trainNextDayBtn.GetComponent<RectTransform>(), 0.25f, 0.05f, 0.75f, 0.18f, 4f);
            _trainNextDayBtn.onClick.AddListener(() => _gm.CloseMidnightTrainAndNextDay());

            _trainModal.SetActive(false);
        }

        private void BuildPolicyModal(RectTransform root)
        {
            _policyModal = UITheme.CreatePanel(root, "PolicyModal", new Color(0f, 0f, 0f, 0.85f)).gameObject;
            UITheme.SetAnchors(_policyModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);

            var box = UITheme.CreatePanel(_policyModal.transform, "Box", UITheme.PanelSlate, true);
            UITheme.SetAnchors(box, 0.20f, 0.26f, 0.80f, 0.74f);
            UITheme.GetOrAddBorder(box, UITheme.WarmAmber, 2f);

            _policyTitleText = UITheme.CreateText(box, "Title", "", 22, TextAnchor.MiddleCenter, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_policyTitleText.rectTransform, 0.05f, 0.70f, 0.95f, 0.92f);

            _policyEliteBtn = UITheme.CreateButton(box, "StrictBtn", "", UITheme.BtnPurple, 16);
            UITheme.SetAnchors(_policyEliteBtn.GetComponent<RectTransform>(), 0.05f, 0.12f, 0.48f, 0.62f, 6f);
            _policyEliteBtn.onClick.AddListener(() => _gm.SetDay5Policy(B2Policy.StrictElite));

            _policyOpenBtn = UITheme.CreateButton(box, "OpenBtn", "", UITheme.BtnSuccess, 16);
            UITheme.SetAnchors(_policyOpenBtn.GetComponent<RectTransform>(), 0.52f, 0.12f, 0.95f, 0.62f, 6f);
            _policyOpenBtn.onClick.AddListener(() => _gm.SetDay5Policy(B2Policy.OpenRation));

            _policyModal.SetActive(false);
        }

        private void BuildEscapeModal(RectTransform root)
        {
            _escapeModal = UITheme.CreatePanel(root, "EscapeModal", new Color(0f, 0f, 0f, 0.86f)).gameObject;
            UITheme.SetAnchors(_escapeModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);

            var box = UITheme.CreatePanel(_escapeModal.transform, "Box", UITheme.PanelSlate, true);
            UITheme.SetAnchors(box, 0.22f, 0.26f, 0.78f, 0.74f);
            UITheme.GetOrAddBorder(box, UITheme.ColdCyan, 2f);

            _escapeDescText = UITheme.CreateText(box, "Desc", "", 19, TextAnchor.MiddleCenter, UITheme.TextLight);
            UITheme.SetAnchors(_escapeDescText.rectTransform, 0.05f, 0.48f, 0.95f, 0.90f);

            _escapeEightBtn = UITheme.CreateButton(box, "Esc8", "", UITheme.BtnAmber, 15);
            UITheme.SetAnchors(_escapeEightBtn.GetComponent<RectTransform>(), 0.05f, 0.10f, 0.48f, 0.42f, 6f);
            _escapeEightBtn.onClick.AddListener(() =>
            {
                ExpeditionSystem.ResolveEscapeChoice(_gm.State, false);
                _routeModal.SetActive(false);
                _gm.NotifyChanged();
            });

            _escapeAllBtn = UITheme.CreateButton(box, "EscAll", "", UITheme.BtnSuccess, 15);
            UITheme.SetAnchors(_escapeAllBtn.GetComponent<RectTransform>(), 0.52f, 0.10f, 0.95f, 0.42f, 6f);
            _escapeAllBtn.onClick.AddListener(() =>
            {
                ExpeditionSystem.ResolveEscapeChoice(_gm.State, true);
                _routeModal.SetActive(false);
                _gm.NotifyChanged();
            });

            _escapeModal.SetActive(false);
        }

        private void BuildStoryModal(RectTransform root)
        {
            _storyModal = UITheme.CreatePanel(root, "StoryModal", new Color(0f, 0f, 0f, 0.86f)).gameObject;
            UITheme.SetAnchors(_storyModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);

            var box = UITheme.CreatePanel(_storyModal.transform, "Box", UITheme.PanelSlate, true);
            _storyBox = box;
            UITheme.SetAnchors(box, 0.16f, 0.14f, 0.84f, 0.86f);
            UITheme.GetOrAddBorder(box, UITheme.ColdCyan, 2f);

            _storyHeaderText = UITheme.CreateText(box, "Header", "", 15, TextAnchor.MiddleLeft, UITheme.ColdCyan, FontStyle.Bold);
            UITheme.SetAnchors(_storyHeaderText.rectTransform, 0.04f, 0.89f, 0.96f, 0.96f);

            _storyTitleText = UITheme.CreateText(box, "Title", "", 22, TextAnchor.MiddleLeft, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_storyTitleText.rectTransform, 0.04f, 0.78f, 0.96f, 0.88f);

            _storyBodyText = UITheme.CreateText(box, "Body", "", 16, TextAnchor.UpperLeft, UITheme.TextLight);
            UITheme.SetAnchors(_storyBodyText.rectTransform, 0.04f, 0.42f, 0.96f, 0.76f);

            _storyChoiceBtns.Clear();
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                float yTop = 0.39f - i * 0.115f;
                float yBot = yTop - 0.10f;
                var btn = UITheme.CreateButton(box, $"StoryChoice_{i}", "", UITheme.BtnNormal, 15);
                UITheme.SetAnchors(btn.GetComponent<RectTransform>(), 0.04f, yBot, 0.96f, yTop, 2f);
                btn.onClick.AddListener(() =>
                {
                    if (_gm.ChooseStationStory(idx, out bool done, out string summary))
                    {
                        if (done && _gm.State.phase != DayPhase.Victory && _gm.State.phase != DayPhase.GameOver)
                        {
                            _storyResultText = summary;
                            Refresh();
                        }
                    }
                });
                _storyChoiceBtns.Add(btn);
            }

            _storyContinueBtn = UITheme.CreateButton(box, "StoryContinueBtn", "", UITheme.BtnPrimary, 17);
            UITheme.SetAnchors(_storyContinueBtn.GetComponent<RectTransform>(), 0.28f, 0.06f, 0.72f, 0.18f, 4f);
            _storyContinueBtn.onClick.AddListener(() =>
            {
                _storyResultText = "";
                Refresh();
            });
            _storyContinueBtn.gameObject.SetActive(false);

            _storyModal.SetActive(false);
        }

        private void RefreshStoryModal(GameState s)
        {
            _storyHeaderText.text = Loc.T(
                $"[DAY {s.day} — 역사 기록 · 분기 서사]",
                $"[DAY {s.day} — STATION LOG · INTERACTIVE STORY]");

            bool showingResult = !string.IsNullOrEmpty(_storyResultText);
            if (showingResult)
            {
                _storyTitleText.text = Loc.T("지시 이행 완료", "Directive Logged");
                _storyBodyText.text = _storyResultText;
                for (int i = 0; i < _storyChoiceBtns.Count; i++)
                    _storyChoiceBtns[i].gameObject.SetActive(false);
                _storyContinueBtn.gameObject.SetActive(true);
                _storyContinueBtn.GetComponentInChildren<Text>().text = Loc.T("관제 화면으로 복귀", "Return to Operations");
                UITheme.StyleButton(_storyContinueBtn, true, UITheme.BtnPrimary, UITheme.ColdCyan);
                return;
            }

            _storyContinueBtn.gameObject.SetActive(false);
            if (StationStoryRunner.GetCurrentStep(s, out string inkBody, out var choices) && choices.Count > 0)
            {
                string[] lines = inkBody.Split(new[] { '\n' }, 2);
                _storyTitleText.text = lines.Length > 0 ? lines[0].Trim() : "";
                _storyBodyText.text = lines.Length > 1 ? lines[1].Trim() : inkBody;

                Color[] bgCols = { UITheme.BtnPrimary, UITheme.BtnAmber, UITheme.BtnNormal };
                Color?[] borderCols = { UITheme.ColdCyan, UITheme.WarmAmber, UITheme.BorderLight };

                for (int i = 0; i < _storyChoiceBtns.Count; i++)
                {
                    bool active = i < choices.Count;
                    _storyChoiceBtns[i].gameObject.SetActive(active);
                    if (active)
                    {
                        _storyChoiceBtns[i].GetComponentInChildren<Text>().text = ChoiceTextFormatter.Format(choices[i]);
                        UITheme.StyleButton(_storyChoiceBtns[i], true, bgCols[i], borderCols[i]);
                    }
                }
            }
            else
            {
                _storyModal.SetActive(false);
            }
        }

        private void BuildEndModal(RectTransform root)
        {
            _endModal = UITheme.CreatePanel(root, "EndModal", new Color(0f, 0f, 0f, 0.90f)).gameObject;
            UITheme.SetAnchors(_endModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);

            var box = UITheme.CreatePanel(_endModal.transform, "Box", UITheme.PanelDark, true);
            UITheme.SetAnchors(box, 0.17f, 0.17f, 0.83f, 0.83f);
            UITheme.GetOrAddBorder(box, UITheme.WarmAmber, 2f);

            _endTitleText = UITheme.CreateText(box, "Title", "", 28, TextAnchor.MiddleCenter, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_endTitleText.rectTransform, 0.05f, 0.72f, 0.95f, 0.93f);

            _endDescText = UITheme.CreateText(box, "Desc", "", 16, TextAnchor.MiddleCenter, UITheme.TextLight);
            UITheme.SetAnchors(_endDescText.rectTransform, 0.05f, 0.23f, 0.95f, 0.69f);

            _endDiffBtn = UITheme.CreateButton(box, "EndDiffBtn", "", UITheme.BtnNormal, 15);
            UITheme.SetAnchors(_endDiffBtn.GetComponent<RectTransform>(), 0.05f, 0.08f, 0.34f, 0.22f, 4f);
            _endDiffBtn.onClick.AddListener(() =>
            {
                _selectedNextDifficulty = BalanceConfig.NextDifficulty(_selectedNextDifficulty);
                Refresh();
            });

            _endTitleBtn = UITheme.CreateButton(box, "EndTitleBtn", "", UITheme.BtnNormal, 16);
            UITheme.SetAnchors(_endTitleBtn.GetComponent<RectTransform>(), 0.36f, 0.08f, 0.64f, 0.22f, 4f);
            _endTitleBtn.onClick.AddListener(() =>
            {
                AudioManager.PlaySfx(AudioManager.SFX_UI_MODAL_OPEN);
                OpenTitleScreen();
            });

            _endRestartBtn = UITheme.CreateButton(box, "RestartBtn", "", UITheme.BtnPrimary, 17);
            UITheme.SetAnchors(_endRestartBtn.GetComponent<RectTransform>(), 0.66f, 0.08f, 0.95f, 0.22f, 4f);
            _endRestartBtn.onClick.AddListener(() =>
            {
                ClearTransientUIState();
                SaveSystem.DeleteSave();
                _gm.StartNewRun(null, _selectedNextDifficulty);
            });

            _endModal.SetActive(false);
        }

        private void RefreshMidnightTrainModal(GameState s)
        {
            string whisperLine = !string.IsNullOrEmpty(s.tonightTrainWhisperKo)
                ? "\n" + Loc.T(s.tonightTrainWhisperKo, s.tonightTrainWhisperEn)
                : "";
            _trainHeaderText.fontSize = 17;
            _trainHeaderText.text = Loc.T(
                $"[00:00 제0노선 무인 화차 정차] — 오늘 밤 적재 시 내일 00:00 반송{whisperLine}\n보유: 경유 {s.fuel:N0}L | 식량 {s.food} | 치료제 {s.meds} | 부품 {s.parts} | 미스트 {s.mist}",
                $"[00:00 UNLISTED LINE-0] — Load tonight for tomorrow 00:00 delivery{whisperLine}\nStock: Fuel {s.fuel:N0}L | Food {s.food} | Meds {s.meds} | Parts {s.parts} | Mist {s.mist}");

            for (int i = 0; i < 3; i++)
            {
                if (i >= s.tonightInvoices.Count)
                {
                    _invoiceTexts[i].text = "";
                    UITheme.StyleButton(_invoiceBtns[i], false, UITheme.BtnNormal);
                    continue;
                }
                var inv = s.tonightInvoices[i];
                string costStr = FacilitySystem.GetResourceLabel(inv.costType, inv.costAmount);
                string retStr = inv.isAnomalyMystery
                    ? Loc.T("익일 00:00 [미확인 화물] 반송\n(관제 칩 / 대량 보급 / 이상현상 중 1)", "Returns [UNKNOWN CARGO] tomorrow 00:00\n(Chip / Bulk Drop / Anomaly)")
                    : Loc.T(
                        "익일 00:00 반송:\n" + (inv.rewardFuel > 0 ? $"경유 +{inv.rewardFuel}L, " : "") + $"식량 +{inv.rewardFood}, 미스트 +{inv.rewardMist}, 부품 +{inv.rewardParts}" + (inv.grantsChip ? ", 관제 칩 1" : ""),
                        "Returns tomorrow 00:00:\n" + (inv.rewardFuel > 0 ? $"Fuel +{inv.rewardFuel}L, " : "") + $"Food +{inv.rewardFood}, Mist +{inv.rewardMist}, Parts +{inv.rewardParts}" + (inv.grantsChip ? ", Protocol Chip" : ""));

                _invoiceTexts[i].text = (inv.isAnomalyMystery ? Loc.T("[규격 외 요청]\n", "[ANOMALY REQUEST]\n") : Loc.T($"[청구 송장 {inv.slotCode}]\n", $"[Invoice {inv.slotCode}]\n")) +
                                        Loc.T($"적재 비용: -{costStr}\n\n{retStr}", $"Load Cost: -{costStr}\n\n{retStr}");

                if (i < _invoiceCardImgs.Count)
                    UIVisualPolish.ApplyLine0Glitch(_invoiceCardImgs[i], inv.isAnomalyMystery);

                bool canPay = !inv.acceptedTonight && QuarantineSystem.HasResource(s, inv.costType, inv.costAmount);
                _invoiceBtns[i].GetComponentInChildren<Text>().text = inv.acceptedTonight
                    ? Loc.T("적재 완료 (내일 도착)", "Loaded (Due Tomorrow)")
                    : (canPay ? Loc.T("화차 적재 승인", "Load Cargo") : Loc.T("자원 부족", "Insufficient"));
                UITheme.StyleButton(_invoiceBtns[i], canPay, UITheme.BtnAmber, UITheme.WarmAmber);
            }

            bool showLine0 = MidnightTrainSystem.IsLine0EndingUnlocked(s);
            _trainLine0EndingBtn.gameObject.SetActive(showLine0);
            UIVisualPolish.ApplyLine0Glitch(_trainLine0EndingBtn.GetComponent<Image>(), showLine0);
            if (showLine0)
            {
                int line0Cost = MidnightTrainSystem.GetLine0EndingFuelCost(s);
                bool canBoard = s.fuel >= line0Cost;
                _trainLine0EndingBtn.GetComponentInChildren<Text>().text = Loc.T(
                    $"[제0노선 호출] 전원 무인 화차 탑승 ({line0Cost}L) -> 히든 엔딩",
                    $"[HAIL LINE 0] Board Ghost Train ({line0Cost}L) -> Hidden Ending");
                UITheme.StyleButton(_trainLine0EndingBtn, canBoard, UITheme.BtnPurple, UITheme.Line5Purple);
                UITheme.SetAnchors(_trainNextDayBtn.GetComponent<RectTransform>(), 0.51f, 0.05f, 0.97f, 0.18f, 4f);
            }
            else
            {
                UITheme.SetAnchors(_trainNextDayBtn.GetComponent<RectTransform>(), 0.25f, 0.05f, 0.75f, 0.18f, 4f);
            }

            _trainNextDayBtn.GetComponentInChildren<Text>().text = Loc.T("화차 회차 -> 다음 날 진행", "Dispatch Train -> Next Day");
            UITheme.StyleButton(_trainNextDayBtn, true, UITheme.BtnPrimary, UITheme.ColdCyan);
        }

        private void RefreshPolicyModal()
        {
            _policyTitleText.text = Loc.T("B2 거주 구역 영구 운영 방침 선택", "Choose Permanent B2 Operating Policy");
            _policyEliteBtn.GetComponentInChildren<Text>().text = Loc.T(
                "[엄격 배급 · 정예 통제]\n• 권장 정원 10명\n• 야간 발전기 경유 -15% 절감\n• 원정 보상 +20%\n• 자정 열차 제독 미스트 +1\n• 단, 매일 불만도 +2%",
                "[Strict Ration Protocol]\n• Recommended Cap: 10\n• -15% Nightly Generator Fuel\n• +20% Expedition Haul\n• +1 Extra Decon Mist on Train\n• +2% Daily Unrest");
            UITheme.StyleButton(_policyEliteBtn, true, UITheme.BtnPurple, UITheme.Line5Purple);

            string normalFoodStr = BalanceConfig.FoodPerPersonNormal.ToString("0.##");
            string openFoodStr = BalanceConfig.FoodPerPersonOpenRation.ToString("0.##");
            _policyOpenBtn.GetComponentInChildren<Text>().text = Loc.T(
                $"[개방 구호 · 자치 배급]\n• 권장 정원 14명 확장\n• 1인당 식량 소모 절감 ({normalFoodStr} -> {openFoodStr})\n• 매일 불만도 -3% 자연 회복\n• 단, 난방·환기 경유 +10% 증가",
                $"[Open Shelter Charter]\n• Recommended Cap: 14\n• Reduced Food ({normalFoodStr} → {openFoodStr}/person)\n• -3% Daily Unrest\n• +10% Nightly Generator Fuel");
            UITheme.StyleButton(_policyOpenBtn, true, UITheme.BtnSuccess, UITheme.SporeGreen);
        }

        private void RefreshEscapeModal(GameState s)
        {
            _escapeDescText.text = Loc.T(
                $"한강 하저터널 44톤 방수문 개방 완료!\n모터카 Lv.3 정원은 8명이나, 현재 역내 인원은 {s.residents.Count}명입니다.",
                $"Han River 44t Floodgate Breached!\nMotorcar Lv.3 holds 8, but {s.residents.Count} survivors are in the station.");
            _escapeEightBtn.GetComponentInChildren<Text>().text = Loc.T(
                "선발대 8명만 즉시 탈출\n(잔류 인원 유기 엔딩)",
                "Evacuate 8 Immediately\n(Leave remaining behind)");
            UITheme.StyleButton(_escapeEightBtn, true, UITheme.BtnAmber, UITheme.WarmAmber);

            bool canSecondTrip = s.fuel >= BalanceConfig.SecondTripFuelCost && s.parts >= BalanceConfig.SecondTripPartsCost;
            _escapeAllBtn.GetComponentInChildren<Text>().text = canSecondTrip
                ? Loc.T(
                    $"경유 {BalanceConfig.SecondTripFuelCost}L + 부품 {BalanceConfig.SecondTripPartsCost} 소모 -> 2차 왕복 전원 구출\n(진엔딩)",
                    $"Spend {BalanceConfig.SecondTripFuelCost}L + {BalanceConfig.SecondTripPartsCost} Parts -> 2nd Shuttle ALL\n(True Ending)")
                : Loc.T(
                    $"경유 {BalanceConfig.SecondTripFuelCost}L + 부품 {BalanceConfig.SecondTripPartsCost} 필요 (보유: {s.fuel}L / {s.parts}P)",
                    $"Need {BalanceConfig.SecondTripFuelCost}L + {BalanceConfig.SecondTripPartsCost} Parts (Have {s.fuel}L / {s.parts} Pt)");
            UITheme.StyleButton(_escapeAllBtn, canSecondTrip, UITheme.BtnSuccess, UITheme.SporeGreen);
        }

        private string GetPhaseLabel(DayPhase p)
        {
            switch (p)
            {
                case DayPhase.MorningGate:         return Loc.T("오전: B1 관문·검역", "Morning: B1 Gate");
                case DayPhase.AfternoonExpedition: return Loc.T("오후: 5호선 원정", "Afternoon: Line 5");
                case DayPhase.NightPlant:          return Loc.T("밤: B3 전력 배분", "Night: Plant Ops");
                case DayPhase.MidnightTrain:       return Loc.T("00:00 자정 보급 열차", "00:00 Midnight Train");
                case DayPhase.Day5PolicyChoice:    return Loc.T("B2 운영 방침", "B2 Policy");
                case DayPhase.ExpeditionReturn:    return Loc.T("새벽: 원정대 복귀", "Dawn: Crew Return");
                case DayPhase.EscapeChoice:        return Loc.T("한강 돌파 분기", "Escape Choice");
                case DayPhase.Victory:             return Loc.T("탈출 성공!", "VICTORY");
                case DayPhase.GameOver:            return Loc.T("역사 정지", "GAME OVER");
                default:                           return p.ToString();
            }
        }
    }
}
