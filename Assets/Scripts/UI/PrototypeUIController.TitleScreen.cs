using UnityEngine;
using UnityEngine.UI;

namespace LastStation
{
    public partial class PrototypeUIController
    {
        // Title Screen UI
        private GameObject _titleScreen;
        private RectTransform _titleBox;
        private Text _titleSubText;
        private Text _titleLangHeader;
        private Button _titleLangKoBtn;
        private Button _titleLangEnBtn;
        private Text _titleDiffHeader;
        private Button _titleDiffReliefBtn;
        private Button _titleDiffStdBtn;
        private Button _titleDiffHardBtn;
        private Text _titleSaveInfoText;
        private Button _titleContinueBtn;
        private Button _titleNewRunBtn;
        private Button _titleSettingsBtn;
        private Button _titleEndingsBtn;
        private Button _titleQuitBtn;

        // Settings Modal UI
        private GameObject _settingsModal;
        private RectTransform _settingsBox;
        private Text _settingsTitleText;
        private Text _settingsMasterLbl;
        private Slider _settingsMasterSlider;
        private Text _settingsBgmLbl;
        private Slider _settingsBgmSlider;
        private Text _settingsSfxLbl;
        private Slider _settingsSfxSlider;
        private Button _settingsMuteBtn;
        private Button _settingsFullscreenBtn;
        private Button _settingsCloseBtn;
        private bool _suppressSettingsSliderEvents;

        private void BuildTitleScreen(RectTransform root)
        {
            _titleScreen = UITheme.CreatePanel(root, "TitleScreen", UITheme.BgConcrete, true).gameObject;
            UITheme.SetAnchors(_titleScreen.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f, 0f);

            var box = UITheme.CreatePanel(_titleScreen.transform, "Box", UITheme.PanelDark, true);
            _titleBox = box;
            UITheme.SetAnchors(box, 0.16f, 0.06f, 0.84f, 0.94f, 0f);
            UITheme.GetOrAddBorder(box, UITheme.ColdCyan, 2f);

            var badge = UITheme.CreateText(box, "SectorBadge", "SEOUL METRO LINE 5 · SECTOR 521-X", 14, TextAnchor.MiddleCenter, UITheme.ColdCyan, FontStyle.Bold);
            UITheme.SetAnchors(badge.rectTransform, 0.05f, 0.89f, 0.95f, 0.96f);

            var mainTitle = UITheme.CreateText(box, "MainTitle", "LAST STATION -60°C", 44, TextAnchor.MiddleCenter, UITheme.TextLight, FontStyle.Normal, false);
            mainTitle.font = UITheme.DisplayFont;
            UITheme.SetAnchors(mainTitle.rectTransform, 0.05f, 0.77f, 0.95f, 0.90f);

            _titleSubText = UITheme.CreateText(box, "SubTitle", "", 18, TextAnchor.MiddleCenter, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_titleSubText.rectTransform, 0.05f, 0.70f, 0.95f, 0.78f);

            // Divider line
            var div1 = UITheme.CreatePanel(box, "Div1", UITheme.BorderLight, false);
            UITheme.SetAnchors(div1, 0.06f, 0.682f, 0.94f, 0.686f, 0f);

            // Language selector row
            _titleLangHeader = UITheme.CreateText(box, "LangHdr", "", 15, TextAnchor.MiddleLeft, UITheme.TextMuted, FontStyle.Bold);
            UITheme.SetAnchors(_titleLangHeader.rectTransform, 0.06f, 0.59f, 0.34f, 0.665f);

            _titleLangKoBtn = UITheme.CreateButton(box, "LangKoBtn", "한국어 (KO)", UITheme.BtnNormal, 15);
            UITheme.SetAnchors(_titleLangKoBtn.GetComponent<RectTransform>(), 0.35f, 0.595f, 0.635f, 0.662f, 2f);
            _titleLangKoBtn.onClick.AddListener(() =>
            {
                AudioManager.PlayUiClick();
                Loc.SetLanguage(GameLang.KO);
            });

            _titleLangEnBtn = UITheme.CreateButton(box, "LangEnBtn", "English (EN)", UITheme.BtnNormal, 15);
            UITheme.SetAnchors(_titleLangEnBtn.GetComponent<RectTransform>(), 0.655f, 0.595f, 0.94f, 0.662f, 2f);
            _titleLangEnBtn.onClick.AddListener(() =>
            {
                AudioManager.PlayUiClick();
                Loc.SetLanguage(GameLang.EN);
            });

            // Difficulty selector section (3 side-by-side cards)
            _titleDiffHeader = UITheme.CreateText(box, "DiffHdr", "", 15, TextAnchor.MiddleLeft, UITheme.TextMuted, FontStyle.Bold);
            UITheme.SetAnchors(_titleDiffHeader.rectTransform, 0.06f, 0.525f, 0.94f, 0.578f);

            _titleDiffReliefBtn = UITheme.CreateButton(box, "DiffReliefBtn", "", UITheme.BtnNormal, 13);
            UITheme.SetAnchors(_titleDiffReliefBtn.GetComponent<RectTransform>(), 0.06f, 0.335f, 0.34f, 0.52f, 3f);
            _titleDiffReliefBtn.onClick.AddListener(() =>
            {
                _selectedNextDifficulty = GameDifficulty.Relief;
                AudioManager.PlayUiClick();
                RefreshTitleScreen();
            });

            _titleDiffStdBtn = UITheme.CreateButton(box, "DiffStdBtn", "", UITheme.BtnNormal, 13);
            UITheme.SetAnchors(_titleDiffStdBtn.GetComponent<RectTransform>(), 0.36f, 0.335f, 0.64f, 0.52f, 3f);
            _titleDiffStdBtn.onClick.AddListener(() =>
            {
                _selectedNextDifficulty = GameDifficulty.Standard;
                AudioManager.PlayUiClick();
                RefreshTitleScreen();
            });

            _titleDiffHardBtn = UITheme.CreateButton(box, "DiffHardBtn", "", UITheme.BtnNormal, 13);
            UITheme.SetAnchors(_titleDiffHardBtn.GetComponent<RectTransform>(), 0.66f, 0.335f, 0.94f, 0.52f, 3f);
            _titleDiffHardBtn.onClick.AddListener(() =>
            {
                _selectedNextDifficulty = GameDifficulty.Hardcore;
                AudioManager.PlayUiClick();
                RefreshTitleScreen();
            });

            // Save info readout
            _titleSaveInfoText = UITheme.CreateText(box, "SaveInfo", "", 14, TextAnchor.MiddleCenter, UITheme.TextMuted);
            UITheme.SetAnchors(_titleSaveInfoText.rectTransform, 0.06f, 0.255f, 0.94f, 0.32f);

            // Primary action buttons
            _titleContinueBtn = UITheme.CreateButton(box, "ContinueBtn", "", UITheme.BtnSuccess, 18);
            UITheme.SetAnchors(_titleContinueBtn.GetComponent<RectTransform>(), 0.06f, 0.135f, 0.485f, 0.245f, 4f);
            _titleContinueBtn.onClick.AddListener(() =>
            {
                ClearTransientUIState();
                _titleScreen.SetActive(false);
                AudioManager.PlaySfx(AudioManager.SFX_UI_CONFIRM);
                if (!_gm.TryLoadSavedRun())
                {
                    _gm.StartNewRun(null, _selectedNextDifficulty);
                }
            });

            _titleNewRunBtn = UITheme.CreateButton(box, "NewRunBtn", "", UITheme.BtnPrimary, 18);
            UITheme.SetAnchors(_titleNewRunBtn.GetComponent<RectTransform>(), 0.515f, 0.135f, 0.94f, 0.245f, 4f);
            _titleNewRunBtn.onClick.AddListener(() =>
            {
                ClearTransientUIState();
                SaveSystem.DeleteSave();
                _titleScreen.SetActive(false);
                AudioManager.PlaySfx(AudioManager.SFX_UI_CONFIRM);
                _gm.StartNewRun(null, _selectedNextDifficulty);
            });

            // Bottom utility row (Settings / Endings Archive / Quit)
            _titleSettingsBtn = UITheme.CreateButton(box, "SettingsBtn", "", UITheme.BtnNormal, 14);
            UITheme.SetAnchors(_titleSettingsBtn.GetComponent<RectTransform>(), 0.06f, 0.04f, 0.34f, 0.112f, 3f);
            _titleSettingsBtn.onClick.AddListener(() =>
            {
                OpenSettingsModal();
            });

            _titleEndingsBtn = UITheme.CreateButton(box, "EndingsBtn", "", UITheme.BtnNormal, 14);
            UITheme.SetAnchors(_titleEndingsBtn.GetComponent<RectTransform>(), 0.36f, 0.04f, 0.64f, 0.112f, 3f);
            _titleEndingsBtn.onClick.AddListener(() =>
            {
                OpenEndingGalleryModal();
            });

            _titleQuitBtn = UITheme.CreateButton(box, "QuitBtn", "", UITheme.BtnNormal, 14);
            UITheme.SetAnchors(_titleQuitBtn.GetComponent<RectTransform>(), 0.66f, 0.04f, 0.94f, 0.112f, 3f);
            _titleQuitBtn.onClick.AddListener(() =>
            {
                AudioManager.PlayUiClick();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            });

            _titleScreen.SetActive(false);
        }

        private void OpenTitleScreen()
        {
            if (_gm != null && _gm.State != null)
            {
                SaveSystem.Save(_gm.State);
                _selectedNextDifficulty = _gm.State.difficulty;
            }
            else if (_gm != null)
            {
                var saved = _gm.PeekSavedRun();
                if (saved != null) _selectedNextDifficulty = saved.difficulty;
            }

            ClearTransientUIState();
            if (_titleScreen != null)
            {
                _titleScreen.SetActive(true);
                RefreshTitleScreen();
            }
        }

        private void RefreshTitleScreen()
        {
            if (_titleScreen == null) return;

            bool isKo = Loc.Current == GameLang.KO;
            _titleSubText.text = Loc.T(
                "제521-X 양화나루역 지하 생존 관제",
                "521-X Yanghwa Underground Survival Control");

            _titleLangHeader.text = Loc.T("언어 / Language", "Language / 언어");
            UITheme.StyleButton(_titleLangKoBtn, true, isKo ? UITheme.BtnPrimary : UITheme.BtnNormal, isKo ? UITheme.ColdCyan : UITheme.BorderLight);
            UITheme.StyleButton(_titleLangEnBtn, true, !isKo ? UITheme.BtnPrimary : UITheme.BtnNormal, !isKo ? UITheme.ColdCyan : UITheme.BorderLight);

            _titleDiffHeader.text = Loc.T(
                "새 게임 난이도 선택 (시작 시 고정)",
                "New Run Difficulty (Fixed at Start)");

            _titleDiffReliefBtn.GetComponentInChildren<Text>().text = Loc.T(
                "입문 (Relief)\n경유 3,600L · 식량 40\n식량소모 1.3/인 · 정전 3일",
                "Relief\nFuel 3,600L · Food 40\nFood 1.3/p · Blackout 3d");
            bool isRelief = _selectedNextDifficulty == GameDifficulty.Relief;
            UITheme.StyleButton(_titleDiffReliefBtn, true, isRelief ? UITheme.BtnSuccess : UITheme.BtnNormal, isRelief ? UITheme.SporeGreen : UITheme.BorderLight);

            _titleDiffStdBtn.GetComponentInChildren<Text>().text = Loc.T(
                "표준 (Standard)\n경유 3,000L · 식량 32\n식량소모 1.5/인 · 정전 2일",
                "Standard\nFuel 3,000L · Food 32\nFood 1.5/p · Blackout 2d");
            bool isStd = _selectedNextDifficulty == GameDifficulty.Standard;
            UITheme.StyleButton(_titleDiffStdBtn, true, isStd ? UITheme.BtnPrimary : UITheme.BtnNormal, isStd ? UITheme.ColdCyan : UITheme.BorderLight);

            _titleDiffHardBtn.GetComponentInChildren<Text>().text = Loc.T(
                "극한 (Hardcore)\n경유 2,400L · 식량 26\n식량소모 1.7/인 · 정전 1일",
                "Hardcore\nFuel 2,400L · Food 26\nFood 1.7/p · Blackout 1d");
            bool isHard = _selectedNextDifficulty == GameDifficulty.Hardcore;
            UITheme.StyleButton(_titleDiffHardBtn, true, isHard ? UITheme.BtnDanger : UITheme.BtnNormal, isHard ? UITheme.AlertRed : UITheme.BorderLight);

            var saved = _gm != null ? _gm.PeekSavedRun() : null;
            bool canContinue = saved != null && saved.phase != DayPhase.GameOver && saved.phase != DayPhase.Victory;
            if (canContinue)
            {
                string diffLabel = BalanceConfig.GetDifficultyLabel(saved.difficulty, isKo);
                int survivors = saved.residents != null ? saved.residents.Count : 0;
                _titleSaveInfoText.color = UITheme.ColdCyan;
                _titleSaveInfoText.text = Loc.T(
                    $"저장된 진행: Day {saved.day} [{diffLabel}] · 생존자 {survivors}명 · 경유 {saved.fuel:N0}L",
                    $"Saved Run: Day {saved.day} [{diffLabel}] · {survivors} Survivors · Fuel {saved.fuel:N0}L");
            }
            else
            {
                _titleSaveInfoText.color = UITheme.TextMuted;
                _titleSaveInfoText.text = Loc.T("저장된 진행 기록 없음", "No active saved run");
            }

            _titleContinueBtn.GetComponentInChildren<Text>().text = Loc.T("이어하기", "Continue");
            UITheme.StyleButton(_titleContinueBtn, canContinue, UITheme.BtnSuccess, canContinue ? UITheme.SporeGreen : UITheme.BorderDisabled);

            _titleNewRunBtn.GetComponentInChildren<Text>().text = Loc.T(
                $"새 게임 시작 ({BalanceConfig.GetDifficultyLabel(_selectedNextDifficulty, true)})",
                $"Start New Run ({BalanceConfig.GetDifficultyLabel(_selectedNextDifficulty, false)})");
            UITheme.StyleButton(_titleNewRunBtn, true, UITheme.BtnPrimary, UITheme.ColdCyan);

            _titleSettingsBtn.GetComponentInChildren<Text>().text = Loc.T("환경 설정", "Settings");
            UITheme.StyleButton(_titleSettingsBtn, true, UITheme.BtnNormal, UITheme.BorderLight);

            if (_titleEndingsBtn != null)
            {
                int unlocked = EndingRegistry.GetUnlockedCount();
                int total = EndingRegistry.AllEndings.Length;
                _titleEndingsBtn.GetComponentInChildren<Text>().text = Loc.T($"엔딩 도감 ({unlocked}/{total})", $"Endings ({unlocked}/{total})");
                UITheme.StyleButton(_titleEndingsBtn, true, UITheme.BtnNormal, UITheme.WarmAmber);
            }

            _titleQuitBtn.GetComponentInChildren<Text>().text = Loc.T("종료", "Quit");
            UITheme.StyleButton(_titleQuitBtn, true, UITheme.BtnNormal, UITheme.BorderLight);
        }

        private void BuildSettingsModal(RectTransform root)
        {
            _settingsModal = UITheme.CreatePanel(root, "SettingsModal", new Color(0f, 0f, 0f, 0.84f), true).gameObject;
            UITheme.SetAnchors(_settingsModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f, 0f);

            var box = UITheme.CreatePanel(_settingsModal.transform, "Box", UITheme.PanelSlate, true);
            _settingsBox = box;
            UITheme.SetAnchors(box, 0.26f, 0.20f, 0.74f, 0.80f, 0f);
            UITheme.GetOrAddBorder(box, UITheme.ColdCyan, 2f);

            _settingsTitleText = UITheme.CreateText(box, "Title", "", 24, TextAnchor.MiddleCenter, UITheme.ColdCyan, FontStyle.Bold);
            UITheme.SetAnchors(_settingsTitleText.rectTransform, 0.06f, 0.82f, 0.94f, 0.95f);

            _settingsMasterLbl = UITheme.CreateText(box, "MasterLbl", "", 15, TextAnchor.MiddleLeft, UITheme.TextLight, FontStyle.Bold);
            UITheme.SetAnchors(_settingsMasterLbl.rectTransform, 0.07f, 0.67f, 0.38f, 0.77f);
            _settingsMasterSlider = UITheme.CreateSlider(box, "MasterSlider", UITheme.ColdCyan, 0f, 1f, 1f);
            UITheme.SetAnchors(_settingsMasterSlider.GetComponent<RectTransform>(), 0.40f, 0.68f, 0.93f, 0.76f);
            _settingsMasterSlider.onValueChanged.AddListener(_ => OnSettingsVolumeChanged());

            _settingsBgmLbl = UITheme.CreateText(box, "BgmLbl", "", 15, TextAnchor.MiddleLeft, UITheme.TextLight, FontStyle.Bold);
            UITheme.SetAnchors(_settingsBgmLbl.rectTransform, 0.07f, 0.54f, 0.38f, 0.64f);
            _settingsBgmSlider = UITheme.CreateSlider(box, "BgmSlider", UITheme.WarmAmber, 0f, 1f, 0.85f);
            UITheme.SetAnchors(_settingsBgmSlider.GetComponent<RectTransform>(), 0.40f, 0.55f, 0.93f, 0.63f);
            _settingsBgmSlider.onValueChanged.AddListener(_ => OnSettingsVolumeChanged());

            _settingsSfxLbl = UITheme.CreateText(box, "SfxLbl", "", 15, TextAnchor.MiddleLeft, UITheme.TextLight, FontStyle.Bold);
            UITheme.SetAnchors(_settingsSfxLbl.rectTransform, 0.07f, 0.41f, 0.38f, 0.51f);
            _settingsSfxSlider = UITheme.CreateSlider(box, "SfxSlider", UITheme.SporeGreen, 0f, 1f, 0.95f);
            UITheme.SetAnchors(_settingsSfxSlider.GetComponent<RectTransform>(), 0.40f, 0.42f, 0.93f, 0.50f);
            _settingsSfxSlider.onValueChanged.AddListener(_ => OnSettingsVolumeChanged());

            _settingsMuteBtn = UITheme.CreateButton(box, "MuteBtn", "", UITheme.BtnNormal, 15);
            UITheme.SetAnchors(_settingsMuteBtn.GetComponent<RectTransform>(), 0.07f, 0.23f, 0.48f, 0.35f, 3f);
            _settingsMuteBtn.onClick.AddListener(() =>
            {
                AudioManager.ToggleMute();
                Refresh();
            });

            _settingsFullscreenBtn = UITheme.CreateButton(box, "FullscreenBtn", "", UITheme.BtnNormal, 15);
            UITheme.SetAnchors(_settingsFullscreenBtn.GetComponent<RectTransform>(), 0.52f, 0.23f, 0.93f, 0.35f, 3f);
            _settingsFullscreenBtn.onClick.AddListener(() =>
            {
                Screen.fullScreen = !Screen.fullScreen;
                AudioManager.PlayUiClick();
                RefreshSettingsModal();
            });

            _settingsCloseBtn = UITheme.CreateButton(box, "CloseBtn", "", UITheme.BtnPrimary, 16);
            UITheme.SetAnchors(_settingsCloseBtn.GetComponent<RectTransform>(), 0.28f, 0.06f, 0.72f, 0.17f, 3f);
            _settingsCloseBtn.onClick.AddListener(() =>
            {
                AudioManager.PlaySfx(AudioManager.SFX_UI_MODAL_CLOSE);
                _settingsModal.SetActive(false);
            });

            _settingsModal.SetActive(false);
        }

        private void OpenSettingsModal()
        {
            if (_settingsModal == null) return;
            AudioManager.PlaySfx(AudioManager.SFX_UI_MODAL_OPEN);
            _settingsModal.SetActive(true);
            UIVisualPolish.AnimateModalPopIn(_settingsBox);
            RefreshSettingsModal();
        }

        private void OnSettingsVolumeChanged()
        {
            if (_suppressSettingsSliderEvents) return;
            AudioManager.SetVolumes(_settingsMasterSlider.value, _settingsBgmSlider.value, _settingsSfxSlider.value);
            UpdateSettingsVolumeLabels();
        }

        private void UpdateSettingsVolumeLabels()
        {
            int m = Mathf.RoundToInt(_settingsMasterSlider.value * 100f);
            int b = Mathf.RoundToInt(_settingsBgmSlider.value * 100f);
            int s = Mathf.RoundToInt(_settingsSfxSlider.value * 100f);
            _settingsMasterLbl.text = Loc.T($"전체 음량  {m}%", $"Master  {m}%");
            _settingsBgmLbl.text = Loc.T($"배경음(BGM)  {b}%", $"BGM  {b}%");
            _settingsSfxLbl.text = Loc.T($"효과음(SFX)  {s}%", $"SFX  {s}%");
        }

        private void RefreshSettingsModal()
        {
            if (_settingsModal == null) return;

            _settingsTitleText.text = Loc.T("환경 설정", "SETTINGS");

            _suppressSettingsSliderEvents = true;
            _settingsMasterSlider.value = AudioManager.MasterVolume;
            _settingsBgmSlider.value = AudioManager.BgmVolume;
            _settingsSfxSlider.value = AudioManager.SfxVolume;
            _suppressSettingsSliderEvents = false;
            UpdateSettingsVolumeLabels();

            bool muted = AudioManager.IsMuted;
            _settingsMuteBtn.GetComponentInChildren<Text>().text = muted
                ? Loc.T("음소거: ON", "Mute: ON")
                : Loc.T("음소거: OFF", "Mute: OFF");
            UITheme.StyleButton(_settingsMuteBtn, true, muted ? UITheme.BtnDanger : UITheme.BtnNormal, muted ? UITheme.AlertRed : UITheme.BorderLight);

            bool fs = Screen.fullScreen;
            _settingsFullscreenBtn.GetComponentInChildren<Text>().text = fs
                ? Loc.T("화면: 전체화면", "Display: Fullscreen")
                : Loc.T("화면: 창모드", "Display: Windowed");
            UITheme.StyleButton(_settingsFullscreenBtn, true, UITheme.BtnNormal, UITheme.BorderLight);

            _settingsCloseBtn.GetComponentInChildren<Text>().text = Loc.T("닫기", "Close");
            UITheme.StyleButton(_settingsCloseBtn, true, UITheme.BtnPrimary, UITheme.ColdCyan);
        }
    }
}
