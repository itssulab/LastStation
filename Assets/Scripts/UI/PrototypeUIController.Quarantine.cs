using UnityEngine;
using UnityEngine.UI;

namespace LastStation
{
    public partial class PrototypeUIController
    {
        private void BuildQuarantineModal(RectTransform root)
        {
            _quarantineModal = UITheme.CreatePanel(root, "QuarantineModal", new Color(0f, 0f, 0f, 0.80f)).gameObject;
            UITheme.SetAnchors(_quarantineModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);

            var box = UITheme.CreatePanel(_quarantineModal.transform, "Box", UITheme.PanelSlate, true);
            _quarantineBox = box;
            UITheme.SetAnchors(box, 0.14f, 0.16f, 0.86f, 0.84f);
            UITheme.GetOrAddBorder(box, UITheme.ColdCyan, 2f);

            _diorama.BuildCctvMonitor(box);

            _qTitleText = UITheme.CreateText(box, "Title", "", 21, TextAnchor.MiddleLeft, UITheme.ColdCyan, FontStyle.Bold);
            UITheme.SetAnchors(_qTitleText.rectTransform, 0.38f, 0.84f, 0.97f, 0.95f);

            _qDescText = UITheme.CreateText(box, "Desc", "", 16, TextAnchor.UpperLeft, UITheme.TextLight);
            UITheme.SetAnchors(_qDescText.rectTransform, 0.38f, 0.62f, 0.97f, 0.83f);

            _qCargoText = UITheme.CreateText(box, "Cargo", "", 15, TextAnchor.MiddleLeft, UITheme.SporeGreen, FontStyle.Bold);
            UITheme.SetAnchors(_qCargoText.rectTransform, 0.38f, 0.50f, 0.97f, 0.61f);

            _qScanText = UITheme.CreateText(box, "Scan", "", 16, TextAnchor.MiddleLeft, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_qScanText.rectTransform, 0.38f, 0.36f, 0.97f, 0.49f);

            _qBedsText = UITheme.CreateText(box, "Beds", "", 14, TextAnchor.MiddleLeft, UITheme.TextMuted);
            UITheme.SetAnchors(_qBedsText.rectTransform, 0.38f, 0.26f, 0.77f, 0.35f);

            _qBtnInterrogate = UITheme.CreateButton(box, "BtnInterrogate", "", UITheme.BtnAmber, 14);
            UITheme.SetAnchors(_qBtnInterrogate.GetComponent<RectTransform>(), 0.78f, 0.255f, 0.97f, 0.355f, 2f);
            _qBtnInterrogate.onClick.AddListener(() =>
            {
                var s = _gm.State;
                if (s == null || s.currentContactIndex >= s.todayContacts.Count) return;
                var c = s.todayContacts[s.currentContactIndex];
                if (GateInterrogationRunner.StartSession(s, c))
                {
                    _qInterrogatePanel.SetActive(true);
                    RefreshQuarantineModal(s);
                }
            });

            _qBtnAdmit = UITheme.CreateButton(box, "BtnAdmit", "", UITheme.BtnSuccess, 15);
            UITheme.SetAnchors(_qBtnAdmit.GetComponent<RectTransform>(), 0.03f, 0.05f, 0.255f, 0.23f, 4f);
            _qBtnAdmit.onClick.AddListener(() => OnQuarantineSurvivorClick(0));

            _qBtnQuarantine = UITheme.CreateButton(box, "BtnQuar", "", UITheme.BtnPrimary, 14);
            UITheme.SetAnchors(_qBtnQuarantine.GetComponent<RectTransform>(), 0.265f, 0.05f, 0.495f, 0.23f, 4f);
            _qBtnQuarantine.onClick.AddListener(() => OnQuarantineSurvivorClick(1));

            _qBtnSplit = UITheme.CreateButton(box, "BtnSplit", "", UITheme.BtnAmber, 13);
            UITheme.SetAnchors(_qBtnSplit.GetComponent<RectTransform>(), 0.505f, 0.05f, 0.735f, 0.23f, 4f);
            _qBtnSplit.onClick.AddListener(() => OnQuarantineSurvivorClick(2));

            _qBtnReject = UITheme.CreateButton(box, "BtnReject", "", UITheme.BtnDanger, 15);
            UITheme.SetAnchors(_qBtnReject.GetComponent<RectTransform>(), 0.745f, 0.05f, 0.97f, 0.23f, 4f);
            _qBtnReject.onClick.AddListener(() => OnQuarantineSurvivorClick(3));

            _qBtnRaiderDefend = UITheme.CreateButton(box, "BtnRaiderDefend", "", UITheme.BtnPrimary, 14);
            UITheme.SetAnchors(_qBtnRaiderDefend.GetComponent<RectTransform>(), 0.03f, 0.05f, 0.33f, 0.23f, 4f);
            _qBtnRaiderDefend.onClick.AddListener(() =>
            {
                var c = _gm.State.todayContacts[_gm.State.currentContactIndex];
                QuarantineSystem.ResolveRaider(_gm.State, c, 0);
                _diorama.PlayImpactBurst();
                _gm.NotifyChanged();
            });

            _qBtnRaiderBribe = UITheme.CreateButton(box, "BtnRaiderBribe", "", UITheme.BtnAmber, 14);
            UITheme.SetAnchors(_qBtnRaiderBribe.GetComponent<RectTransform>(), 0.35f, 0.05f, 0.65f, 0.23f, 4f);
            _qBtnRaiderBribe.onClick.AddListener(() =>
            {
                var c = _gm.State.todayContacts[_gm.State.currentContactIndex];
                QuarantineSystem.ResolveRaider(_gm.State, c, 1);
                _gm.NotifyChanged();
            });

            _qBtnRaiderSortie = UITheme.CreateButton(box, "BtnRaiderSortie", "", UITheme.BtnDanger, 14);
            UITheme.SetAnchors(_qBtnRaiderSortie.GetComponent<RectTransform>(), 0.67f, 0.05f, 0.97f, 0.23f, 4f);
            _qBtnRaiderSortie.onClick.AddListener(() =>
            {
                var c = _gm.State.todayContacts[_gm.State.currentContactIndex];
                QuarantineSystem.ResolveRaider(_gm.State, c, 2);
                _diorama.PlayImpactBurst();
                _gm.NotifyChanged();
            });

            _qBtnTradeAccept = UITheme.CreateButton(box, "BtnTradeOk", "", UITheme.BtnSuccess, 16);
            UITheme.SetAnchors(_qBtnTradeAccept.GetComponent<RectTransform>(), 0.14f, 0.05f, 0.48f, 0.23f, 4f);
            _qBtnTradeAccept.onClick.AddListener(() =>
            {
                var c = _gm.State.todayContacts[_gm.State.currentContactIndex];
                QuarantineSystem.ResolveTrader(_gm.State, c, true);
                _gm.NotifyChanged();
            });

            _qBtnTradeDecline = UITheme.CreateButton(box, "BtnTradeNo", "", UITheme.BtnNormal, 16);
            UITheme.SetAnchors(_qBtnTradeDecline.GetComponent<RectTransform>(), 0.52f, 0.05f, 0.86f, 0.23f, 4f);
            _qBtnTradeDecline.onClick.AddListener(() =>
            {
                var c = _gm.State.todayContacts[_gm.State.currentContactIndex];
                QuarantineSystem.ResolveTrader(_gm.State, c, false);
                _gm.NotifyChanged();
            });

            // Inline Airlock Interrogation overlay (keeps left CCTV monitor visible!)
            var interRt = UITheme.CreatePanel(box, "InterrogatePanel", UITheme.PanelDark, true);
            UITheme.SetAnchors(interRt, 0.37f, 0.04f, 0.98f, 0.84f);
            UITheme.GetOrAddBorder(interRt, UITheme.WarmAmber, 2f);
            _qInterrogatePanel = interRt.gameObject;

            _qInterrogateText = UITheme.CreateText(interRt, "InterrogateText", "", 15, TextAnchor.UpperLeft, UITheme.TextLight);
            UITheme.SetAnchors(_qInterrogateText.rectTransform, 0.03f, 0.48f, 0.97f, 0.96f);

            _qInterrogateBtns.Clear();
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                float yTop = 0.44f - i * 0.135f;
                float yBot = yTop - 0.12f;
                var btn = UITheme.CreateButton(interRt, $"InterrogateChoice_{i}", "", UITheme.BtnPrimary, 14);
                UITheme.SetAnchors(btn.GetComponent<RectTransform>(), 0.03f, yBot, 0.97f, yTop, 2f);
                btn.onClick.AddListener(() =>
                {
                    var s = _gm.State;
                    if (s == null || s.currentContactIndex >= s.todayContacts.Count) return;
                    var c = s.todayContacts[s.currentContactIndex];
                    if (GateInterrogationRunner.TryChoose(s, c, idx, out bool finished))
                    {
                        if (finished) _qInterrogatePanel.SetActive(false);
                        RefreshQuarantineModal(s);
                    }
                });
                _qInterrogateBtns.Add(btn);
            }
            _qInterrogatePanel.SetActive(false);

            _quarantineModal.SetActive(false);
        }

        private void OnQuarantineSurvivorClick(int choice)
        {
            var s = _gm.State;
            if (s.currentContactIndex >= s.todayContacts.Count) return;
            var c = s.todayContacts[s.currentContactIndex];
            QuarantineSystem.ResolveSurvivorChoice(s, c, choice);
            _gm.NotifyChanged();
        }

        private void RefreshQuarantineModal(GameState s)
        {
            var c = s.todayContacts[s.currentContactIndex];
            _diorama.RefreshCctv(c);
            string contactKey = $"{s.day}_{s.currentContactIndex}_{c.titleEn}";
            bool isNewContact = contactKey != _lastCctvContactKey;
            if (isNewContact) _lastCctvContactKey = contactKey;

            _qTitleText.text = Loc.T(c.titleKo, c.titleEn);
            _qDescText.text = Loc.T(c.descKo, c.descEn);

            bool isSur = c.contactType == GateContactType.SurvivorCard || c.contactType == GateContactType.ReturningSuspect;
            bool isRaid = c.contactType == GateContactType.RaiderAssault;
            bool isTrade = c.contactType == GateContactType.TraderCaravan;

            if (isNewContact)
            {
                _qInterrogatePanel.SetActive(false);
                GateInterrogationRunner.ClearSession();
                AudioManager.PlaySfx(isRaid ? AudioManager.SFX_RAIDER_ALARM : AudioManager.SFX_CCTV_SCAN);
            }

            if (isRaid)
            {
                int defNow = QuarantineSystem.GetB1DefensePower(s);
                int sortieDef = defNow + BalanceConfig.RaiderSortieDefenseBonus;
                _qScanText.text = Loc.T(
                    $"현재 B1 방어력: {defNow} (기습 요격 시 {sortieDef})  vs  약탈단 습격력: {c.raidPower}",
                    $"B1 Defense: {defNow} (Sortie {sortieDef})  vs  Raider Threat: {c.raidPower}");
                _qCargoText.text = defNow >= c.raidPower
                    ? Loc.T("전술 선택: 방폭셔터 사수(무피해) / 협상 / 기습 요격(부품 노획·부상 위험)", "Tactics: Hold Shutter (Safe) / Bribe / Counter-Sortie (+1 Part, injury risk)")
                    : Loc.T("경고: 방어력 부족! 기습 요격(+30 방어·부상 위험) 또는 자원 협상 필요", "Warning: Low Defense! Use Counter-Sortie (+30 Def, injury risk) or Bribe");
                UIVisualPolish.ShakeRect(_quarantineBox, 8f, 0.28f);
            }
            else
            {
                _qCargoText.text = Loc.T(c.cargoSummaryKo ?? "", c.cargoSummaryEn ?? "");
                string scanTxt = Loc.T(c.scanClueKo, c.scanClueEn);
                if (c.interrogated && !string.IsNullOrEmpty(c.interrogationNoteKo))
                    scanTxt += "\n" + Loc.T(c.interrogationNoteKo, c.interrogationNoteEn);
                _qScanText.text = scanTxt;
            }

            int used = FacilitySystem.GetOccupiedInfirmaryBeds(s);
            int max = FacilitySystem.GetMaxInfirmaryBeds(s);
            _qBedsText.text = Loc.T(
                $"B2 음압 격리 병상: {used}/{max} 사용 중 (격리 입역 시 치료제 소모 0 · 동상 발열은 1일 뒤 무료 완치)",
                $"B2 Isolation Beds: {used}/{max} used (Isolation requires 0 Medkits · frostbite fever clears free in 1 night)");

            bool interrogating = isSur && _qInterrogatePanel != null && _qInterrogatePanel.activeSelf;
            if (_qInterrogatePanel != null && !isSur) _qInterrogatePanel.SetActive(false);

            _qBtnInterrogate.gameObject.SetActive(isSur && !c.interrogated && !interrogating && GateInterrogationRunner.HasCompiledStory());
            if (_qBtnInterrogate.gameObject.activeSelf)
            {
                _qBtnInterrogate.GetComponentInChildren<Text>().text = Loc.T("심문하기 (질문 2회)", "Interrogate (2 Q)");
                UITheme.StyleButton(_qBtnInterrogate, true, UITheme.BtnAmber, UITheme.WarmAmber);
            }

            bool showSplit = isSur && !interrogating && c.isGroup && c.hasSingleFeverMember;
            _qBtnAdmit.gameObject.SetActive(isSur && !interrogating);
            _qBtnQuarantine.gameObject.SetActive(isSur && !interrogating);
            _qBtnSplit.gameObject.SetActive(showSplit);
            _qBtnReject.gameObject.SetActive(isSur && !interrogating);
            if (isSur && !interrogating)
            {
                if (showSplit)
                {
                    UITheme.SetAnchors(_qBtnAdmit.GetComponent<RectTransform>(), 0.03f, 0.05f, 0.255f, 0.23f, 4f);
                    UITheme.SetAnchors(_qBtnQuarantine.GetComponent<RectTransform>(), 0.265f, 0.05f, 0.495f, 0.23f, 4f);
                    UITheme.SetAnchors(_qBtnSplit.GetComponent<RectTransform>(), 0.505f, 0.05f, 0.735f, 0.23f, 4f);
                    UITheme.SetAnchors(_qBtnReject.GetComponent<RectTransform>(), 0.745f, 0.05f, 0.97f, 0.23f, 4f);
                }
                else
                {
                    UITheme.SetAnchors(_qBtnAdmit.GetComponent<RectTransform>(), 0.03f, 0.05f, 0.33f, 0.23f, 4f);
                    UITheme.SetAnchors(_qBtnQuarantine.GetComponent<RectTransform>(), 0.35f, 0.05f, 0.65f, 0.23f, 4f);
                    UITheme.SetAnchors(_qBtnReject.GetComponent<RectTransform>(), 0.67f, 0.05f, 0.97f, 0.23f, 4f);
                }
            }
            _qBtnRaiderDefend.gameObject.SetActive(isRaid);
            _qBtnRaiderBribe.gameObject.SetActive(isRaid);
            _qBtnRaiderSortie.gameObject.SetActive(isRaid);
            _qBtnTradeAccept.gameObject.SetActive(isTrade);
            _qBtnTradeDecline.gameObject.SetActive(isTrade);

            if (interrogating && GateInterrogationRunner.GetCurrentStep(out string qBody, out var qChoices))
            {
                _qInterrogateText.text = qBody;
                for (int i = 0; i < _qInterrogateBtns.Count; i++)
                {
                    bool active = i < qChoices.Count;
                    _qInterrogateBtns[i].gameObject.SetActive(active);
                    if (active)
                    {
                        _qInterrogateBtns[i].GetComponentInChildren<Text>().text = qChoices[i];
                        bool isEnd = qChoices[i].Contains("종료") || qChoices[i].Contains("End Check");
                        UITheme.StyleButton(_qInterrogateBtns[i], true, isEnd ? UITheme.BtnAmber : UITheme.BtnPrimary, isEnd ? UITheme.WarmAmber : UITheme.ColdCyan);
                    }
                }
            }

            if (isSur)
            {
                _qBtnAdmit.GetComponentInChildren<Text>().text = Loc.T("전원 일반 입역", "Admit All");
                UITheme.StyleButton(_qBtnAdmit, true, UITheme.BtnSuccess, UITheme.SporeGreen);

                bool canQuar = used < max;
                _qBtnQuarantine.GetComponentInChildren<Text>().text = canQuar
                    ? Loc.T("의무실 격리 입역\n(치료제 소모 0)", "Admit & Quarantine\n(0 Medkits)")
                    : Loc.T("격리 병상 만원", "Beds Full");
                UITheme.StyleButton(_qBtnQuarantine, canQuar, UITheme.BtnPrimary, UITheme.ColdCyan);

                _qBtnSplit.GetComponentInChildren<Text>().text = Loc.T("발열자 1명만 추방\n(불만+15/반발25%)", "Expel Fevered Only\n(+15% Unrest)");
                UITheme.StyleButton(_qBtnSplit, true, UITheme.BtnAmber, UITheme.WarmAmber);

                _qBtnReject.GetComponentInChildren<Text>().text = Loc.T("카드 정지 (추방)", "Revoke Pass (Deny)");
                UITheme.StyleButton(_qBtnReject, true, UITheme.BtnDanger, UITheme.AlertRed);
            }
            else if (isRaid)
            {
                int defNow = QuarantineSystem.GetB1DefensePower(s);
                _qBtnRaiderDefend.GetComponentInChildren<Text>().text = defNow >= c.raidPower
                    ? Loc.T("셔터 사수 (승리)\n무피해 격퇴", "Hold Shutter (Win)\nClean Repel")
                    : Loc.T("셔터 사수 (열세)\n패배 시 약탈 위험", "Hold Shutter (Weak)\nRisk Breach Loss");
                UITheme.StyleButton(_qBtnRaiderDefend, true, defNow >= c.raidPower ? UITheme.BtnPrimary : UITheme.BtnNormal, defNow >= c.raidPower ? UITheme.ColdCyan : UITheme.BorderLight);

                bool canBribe = QuarantineSystem.CanBribeRaiders(s);
                int bribeFuel = QuarantineSystem.GetRaiderBribeFuel(s);
                int bribeFood = QuarantineSystem.GetRaiderBribeFood(s);
                string bribeCostKo = s.fuel >= bribeFuel ? $"경유 {bribeFuel}L" : $"식량 {bribeFood}";
                string bribeCostEn = s.fuel >= bribeFuel ? $"{bribeFuel}L Fuel" : $"{bribeFood} Food";
                _qBtnRaiderBribe.GetComponentInChildren<Text>().text = canBribe
                    ? Loc.T($"협상 타결 ({bribeCostKo})\n무혈 철수 · 불만+{BalanceConfig.RaiderBribeDiscontent:0}", $"Bribe ({bribeCostEn})\nSafe · +{BalanceConfig.RaiderBribeDiscontent:0}% Unrest")
                    : Loc.T("협상 불가\n(경유/식량 부족)", "Cannot Bribe\n(Need Fuel/Food)");
                UITheme.StyleButton(_qBtnRaiderBribe, canBribe, UITheme.BtnAmber, UITheme.WarmAmber);

                _qBtnRaiderSortie.GetComponentInChildren<Text>().text = Loc.T(
                    $"기습 요격 (방어+{BalanceConfig.RaiderSortieDefenseBonus})\n부품+{BalanceConfig.RaiderSortieSalvageParts} · 부상 위험",
                    $"Counter-Sortie (+{BalanceConfig.RaiderSortieDefenseBonus} Def)\n+{BalanceConfig.RaiderSortieSalvageParts} Part · Injury Risk");
                UITheme.StyleButton(_qBtnRaiderSortie, true, UITheme.BtnDanger, UITheme.AlertRed);
            }
            else if (isTrade)
            {
                bool canPay = QuarantineSystem.HasResource(s, c.giveType, c.giveAmount);
                _qBtnTradeAccept.GetComponentInChildren<Text>().text = canPay
                    ? Loc.T("교역 수락", "Accept Trade")
                    : Loc.T("자원 부족", "Cannot Afford");
                UITheme.StyleButton(_qBtnTradeAccept, canPay, UITheme.BtnSuccess, UITheme.SporeGreen);

                _qBtnTradeDecline.GetComponentInChildren<Text>().text = Loc.T("거절", "Decline");
                UITheme.StyleButton(_qBtnTradeDecline, true, UITheme.BtnNormal);
            }
        }
    }
}
