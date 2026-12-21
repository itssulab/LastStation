using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LastStation
{
    public partial class PrototypeUIController
    {
        // Morning Survival Journal Modal (60 Seconds!-style Dawn Briefing)
        private GameObject _journalModal;
        private RectTransform _journalBox;
        private Text _journalHeaderText;
        private Text _journalBodyText;
        private Text _journalStatusHdr;
        private readonly List<GameObject> _journalSlotObjs = new List<GameObject>();
        private readonly List<Image> _journalSlotImgs = new List<Image>();
        private readonly List<Text> _journalSlotLabels = new List<Text>();
        private Button _journalCloseBtn;

        // Ending Archive Gallery Modal (Title Screen -> 17 Endings: 7 Victory + 10 Bad)
        private GameObject _endingGalleryModal;
        private RectTransform _endingGalleryBox;
        private Text _endingGalleryTitle;
        private Text _endingGalleryLeftCol;
        private Text _endingGalleryRightCol;
        private Button _endingGalleryCloseBtn;

        private void BuildDailyJournalModal(RectTransform root)
        {
            _journalModal = UITheme.CreatePanel(root, "DailyJournalModal", new Color(0f, 0f, 0f, 0.88f), true).gameObject;
            UITheme.SetAnchors(_journalModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f, 0f);

            var box = UITheme.CreatePanel(_journalModal.transform, "Box", UITheme.PanelDark, true);
            _journalBox = box;
            UITheme.SetAnchors(box, 0.14f, 0.08f, 0.86f, 0.92f, 0f);
            UITheme.GetOrAddBorder(box, UITheme.WarmAmber, 2f);

            _journalHeaderText = UITheme.CreateText(box, "Header", "", 22, TextAnchor.MiddleLeft, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_journalHeaderText.rectTransform, 0.04f, 0.87f, 0.96f, 0.96f);

            var div1 = UITheme.CreatePanel(box, "Div1", UITheme.BorderLight, false);
            UITheme.SetAnchors(div1, 0.04f, 0.858f, 0.96f, 0.862f, 0f);

            var logBg = UITheme.CreatePanel(box, "JournalLogBg", UITheme.PanelSlate, true);
            UITheme.SetAnchors(logBg, 0.04f, 0.45f, 0.96f, 0.84f, 0f);
            UITheme.GetOrAddBorder(logBg, UITheme.BorderLight, 1f);

            _journalBodyText = UITheme.CreateText(logBg, "JournalBody", "", 16, TextAnchor.UpperLeft, UITheme.TextLight, FontStyle.Normal, true);
            UITheme.SetAnchors(_journalBodyText.rectTransform, 0.03f, 0.06f, 0.97f, 0.94f);

            _journalStatusHdr = UITheme.CreateText(box, "StatusHdr", "", 15, TextAnchor.MiddleLeft, UITheme.ColdCyan, FontStyle.Bold);
            UITheme.SetAnchors(_journalStatusHdr.rectTransform, 0.04f, 0.37f, 0.96f, 0.435f);

            var statusBoard = UITheme.CreatePanel(box, "StatusBoard", UITheme.Hex("#181E27"), true);
            UITheme.SetAnchors(statusBoard, 0.04f, 0.15f, 0.96f, 0.365f, 0f);
            UITheme.GetOrAddBorder(statusBoard, UITheme.BorderLight, 1f);

            _journalSlotObjs.Clear();
            _journalSlotImgs.Clear();
            _journalSlotLabels.Clear();
            const int maxSlots = 8;
            for (int i = 0; i < maxSlots; i++)
            {
                float x0 = 0.015f + i * 0.121f;
                var slot = UITheme.CreatePanel(statusBoard, $"JSlot_{i}", UITheme.PanelDark, true);
                UITheme.SetAnchors(slot, x0, 0.08f, x0 + 0.114f, 0.92f, 0f);
                UITheme.GetOrAddBorder(slot, UITheme.BorderLight, 1f);

                var imgGo = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
                imgGo.transform.SetParent(slot, false);
                var img = imgGo.GetComponent<Image>();
                img.preserveAspect = true;
                img.raycastTarget = false;
                UITheme.SetAnchors(img.rectTransform, 0.12f, 0.34f, 0.88f, 0.94f);

                var lbl = UITheme.CreateText(slot, "Tag", "", 11, TextAnchor.MiddleCenter, UITheme.TextLight, FontStyle.Bold, true);
                UITheme.SetAnchors(lbl.rectTransform, 0.03f, 0.03f, 0.97f, 0.34f);

                slot.gameObject.SetActive(false);
                _journalSlotObjs.Add(slot.gameObject);
                _journalSlotImgs.Add(img);
                _journalSlotLabels.Add(lbl);
            }

            _journalCloseBtn = UITheme.CreateButton(box, "CloseJournalBtn", "", UITheme.BtnPrimary, 17);
            UITheme.SetAnchors(_journalCloseBtn.GetComponent<RectTransform>(), 0.24f, 0.035f, 0.76f, 0.125f, 3f);
            _journalCloseBtn.onClick.AddListener(() =>
            {
                if (_gm != null && _gm.State != null)
                {
                    _gm.State.pendingMorningJournal = false;
                    SaveSystem.Save(_gm.State);
                }
                AudioManager.PlaySfx(AudioManager.SFX_UI_CONFIRM);
                _journalModal.SetActive(false);
                Refresh();
            });

            _journalModal.SetActive(false);
        }

        private void RefreshDailyJournalModal(GameState s)
        {
            if (_journalModal == null || s == null) return;

            _journalHeaderText.text = Loc.T(
                $"[DAY {s.day} 아침 보고 — 제521-X 양화나루 역장 일지]",
                $"[DAY {s.day} DAWN BRIEFING — STATIONMASTER'S JOURNAL]");

            // Pick top 4 highest-priority causal entries
            var sorted = new List<JournalEntry>();
            if (s.morningJournal != null)
            {
                for (int i = 0; i < s.morningJournal.Count; i++)
                {
                    if (s.morningJournal[i] != null) sorted.Add(s.morningJournal[i]);
                }
            }
            sorted.Sort((a, b) => b.priority.CompareTo(a.priority));

            var lines = new List<string>();
            int shown = Mathf.Min(4, sorted.Count);
            for (int i = 0; i < shown; i++)
            {
                var e = sorted[i];
                string txt = Loc.T(e.textKo, e.textEn);
                if (e.severity >= 2)
                    lines.Add($"<color=#EF4444>■ {txt}</color>");
                else if (e.severity == 1)
                    lines.Add($"<color=#F59E0B>▸ {txt}</color>");
                else
                    lines.Add($"• {txt}");
            }
            if (lines.Count == 0)
            {
                lines.Add(Loc.T("• 밤사이 특이 사항 없이 비상 발전기가 가동됐다.", "• Night passed quietly under auxiliary generator power."));
            }
            _journalBodyText.text = string.Join("\n\n", lines);

            int sickCount = 0;
            int severeCount = 0;
            for (int i = 0; i < s.residents.Count; i++)
            {
                if (s.residents[i].sporeStage == SporeStage.Severe) severeCount++;
                else if (s.residents[i].sporeStage == SporeStage.Symptomatic || s.residents[i].isConfirmedInfected) sickCount++;
            }
            _journalStatusHdr.text = Loc.T(
                $"생존자 현황 보드 — 생존 {s.residents.Count}명 · 확진 {sickCount} · 위독 {severeCount} · 누적 사망 {s.totalDeaths}명",
                $"SURVIVOR STATUS BOARD — Alive {s.residents.Count} · Infected {sickCount} · Critical {severeCount} · Dead {s.totalDeaths}");

            // Prioritize showing sick/severe/injured/named residents first so drama is immediately visible
            var displayList = new List<ResidentData>(s.residents);
            displayList.Sort((a, b) => GetResidentUrgencyScore(b).CompareTo(GetResidentUrgencyScore(a)));

            for (int i = 0; i < _journalSlotObjs.Count; i++)
            {
                if (i < displayList.Count)
                {
                    var r = displayList[i];
                    _journalSlotObjs[i].SetActive(true);
                    bool isSev = r.sporeStage == SporeStage.Severe;
                    bool isSick = r.sporeStage == SporeStage.Symptomatic || r.isConfirmedInfected;
                    _journalSlotImgs[i].sprite = r.isMystery
                        ? ProceduralSprites.GetMysteryCharacterSprite(r.mysteryVisualType)
                        : ProceduralSprites.GetCharacterSprite(r.role, r.isCommander, false, isSick, isSev);
                    _journalSlotImgs[i].color = r.isQuarantined ? new Color(0.75f, 0.95f, 1f, 1f) : Color.white;

                    string name = Loc.Current == GameLang.KO ? r.nameKo : r.nameEn;
                    string tag;
                    Color tagCol;
                    if (isSev)
                    {
                        tag = Loc.T("위독!", "CRIT!");
                        tagCol = UITheme.AlertRed;
                    }
                    else if (r.sanity == SanityState.Feral)
                    {
                        tag = Loc.T("포자 광기", "FERAL");
                        tagCol = UITheme.SporeGreen;
                    }
                    else if (isSick)
                    {
                        tag = r.isQuarantined ? Loc.T("격리·양성", "ISO+") : Loc.T("포자 감염!", "SPORE!");
                        tagCol = r.isQuarantined ? UITheme.ColdCyan : UITheme.AlertRed;
                    }
                    else if (r.isQuarantined)
                    {
                        tag = Loc.T("격리 관찰", "OBS");
                        tagCol = UITheme.ColdCyan;
                    }
                    else if (r.injuryDaysLeft > 0)
                    {
                        tag = Loc.T("부상", "INJURED");
                        tagCol = UITheme.WarmAmber;
                    }
                    else if (r.sanity == SanityState.Broken)
                    {
                        tag = Loc.T("붕괴 직전", "BROKEN");
                        tagCol = UITheme.WarmAmber;
                    }
                    else
                    {
                        tag = Loc.T("정상", "OK");
                        tagCol = UITheme.TextMuted;
                    }

                    _journalSlotLabels[i].color = tagCol;
                    _journalSlotLabels[i].text = $"{name}\n[{tag}]";
                }
                else
                {
                    _journalSlotObjs[i].SetActive(false);
                }
            }

            _journalCloseBtn.GetComponentInChildren<Text>().text = Loc.T(
                "일지 덮고 오전 업무 개시",
                "Close Journal → Begin Morning Ops");
            UITheme.StyleButton(_journalCloseBtn, true, UITheme.BtnPrimary, UITheme.ColdCyan);
        }

        private static int GetResidentUrgencyScore(ResidentData r)
        {
            if (r == null) return -1;
            int score = 0;
            if (r.sporeStage == SporeStage.Severe) score += 100;
            else if (r.sporeStage == SporeStage.Symptomatic || r.isConfirmedInfected) score += 70;
            if (r.sanity == SanityState.Feral) score += 60;
            else if (r.sanity == SanityState.Broken) score += 30;
            if (r.injuryDaysLeft > 0) score += 25;
            if (r.isQuarantined) score += 20;
            if (r.isCommander) score += 15;
            if (r.role != SpecialistRole.None) score += 10;
            return score;
        }

        private void BuildEndingGalleryModal(RectTransform root)
        {
            _endingGalleryModal = UITheme.CreatePanel(root, "EndingGalleryModal", new Color(0f, 0f, 0f, 0.88f), true).gameObject;
            UITheme.SetAnchors(_endingGalleryModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f, 0f);

            var box = UITheme.CreatePanel(_endingGalleryModal.transform, "Box", UITheme.PanelDark, true);
            _endingGalleryBox = box;
            UITheme.SetAnchors(box, 0.10f, 0.07f, 0.90f, 0.93f, 0f);
            UITheme.GetOrAddBorder(box, UITheme.WarmAmber, 2f);

            _endingGalleryTitle = UITheme.CreateText(box, "Title", "", 22, TextAnchor.MiddleCenter, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_endingGalleryTitle.rectTransform, 0.04f, 0.88f, 0.96f, 0.96f);

            var leftPanel = UITheme.CreatePanel(box, "VictoryCol", UITheme.PanelSlate, true);
            UITheme.SetAnchors(leftPanel, 0.03f, 0.15f, 0.49f, 0.86f, 0f);
            UITheme.GetOrAddBorder(leftPanel, UITheme.SporeGreen, 1f);
            _endingGalleryLeftCol = UITheme.CreateText(leftPanel, "LeftTxt", "", 13, TextAnchor.UpperLeft, UITheme.TextLight, FontStyle.Normal, true);
            UITheme.SetAnchors(_endingGalleryLeftCol.rectTransform, 0.04f, 0.04f, 0.96f, 0.96f);

            var rightPanel = UITheme.CreatePanel(box, "BadCol", UITheme.PanelSlate, true);
            UITheme.SetAnchors(rightPanel, 0.51f, 0.15f, 0.97f, 0.86f, 0f);
            UITheme.GetOrAddBorder(rightPanel, UITheme.AlertRed, 1f);
            _endingGalleryRightCol = UITheme.CreateText(rightPanel, "RightTxt", "", 13, TextAnchor.UpperLeft, UITheme.TextLight, FontStyle.Normal, true);
            UITheme.SetAnchors(_endingGalleryRightCol.rectTransform, 0.04f, 0.04f, 0.96f, 0.96f);

            _endingGalleryCloseBtn = UITheme.CreateButton(box, "CloseBtn", "", UITheme.BtnPrimary, 16);
            UITheme.SetAnchors(_endingGalleryCloseBtn.GetComponent<RectTransform>(), 0.32f, 0.04f, 0.68f, 0.12f, 3f);
            _endingGalleryCloseBtn.onClick.AddListener(() =>
            {
                AudioManager.PlaySfx(AudioManager.SFX_UI_MODAL_CLOSE);
                _endingGalleryModal.SetActive(false);
            });

            _endingGalleryModal.SetActive(false);
        }

        private void OpenEndingGalleryModal()
        {
            if (_endingGalleryModal == null) return;
            AudioManager.PlaySfx(AudioManager.SFX_UI_MODAL_OPEN);
            _endingGalleryModal.SetActive(true);
            UIVisualPolish.AnimateModalPopIn(_endingGalleryBox);
            RefreshEndingGalleryModal();
        }

        private void RefreshEndingGalleryModal()
        {
            if (_endingGalleryModal == null) return;

            int unlocked = EndingRegistry.GetUnlockedCount();
            int total = EndingRegistry.AllEndings.Length;
            _endingGalleryTitle.text = Loc.T(
                $"엔딩 기록 보관소 ({unlocked} / {total} 해금)",
                $"ENDING ARCHIVE ({unlocked} / {total} UNLOCKED)");

            var winLines = new List<string>
            {
                Loc.T("<color=#A3E635><b>[생존 · 히든 엔딩 7종]</b></color>\n", "<color=#A3E635><b>[7 VICTORY & HIDDEN ENDINGS]</b></color>\n")
            };
            var badLines = new List<string>
            {
                Loc.T("<color=#EF4444><b>[배드 엔딩 10종]</b></color>\n", "<color=#EF4444><b>[10 BAD ENDINGS]</b></color>\n")
            };

            for (int i = 0; i < EndingRegistry.AllEndings.Length; i++)
            {
                var meta = EndingRegistry.AllEndings[i];
                bool got = EndingRegistry.IsUnlocked(meta.id);
                string title = got ? Loc.T(meta.titleKo, meta.titleEn) : "???";
                string hint = Loc.T(meta.hintKo, meta.hintEn);
                string line = got
                    ? $"<color=#F1F5F9>✓ {title}</color>\n   <color=#94A3B8>{hint}</color>"
                    : $"<color=#64748B>□ {title}  —  {hint}</color>";
                if (meta.isVictory) winLines.Add(line);
                else badLines.Add(line);
            }

            _endingGalleryLeftCol.text = string.Join("\n", winLines);
            _endingGalleryRightCol.text = string.Join("\n", badLines);
            _endingGalleryCloseBtn.GetComponentInChildren<Text>().text = Loc.T("닫기", "Close");
            UITheme.StyleButton(_endingGalleryCloseBtn, true, UITheme.BtnPrimary, UITheme.ColdCyan);
        }
    }
}
