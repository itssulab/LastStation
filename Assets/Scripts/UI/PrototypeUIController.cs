using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LastStation
{
    public partial class PrototypeUIController : MonoBehaviour
    {
        private GameManager _gm;
        private StationDioramaController _diorama;
        private bool _built;
        private bool _suppressSliderEvents;

        // 2-Click Reset Safety & Difficulty Selection
        private bool _resetArmed;
        private float _resetConfirmTimer;
        private GameDifficulty _selectedNextDifficulty = GameDifficulty.Standard;

        // Top HUD
        private Text _hudDayPhaseText;
        private Text _hudTempText;
        private Text _hudResText;
        private Text _hudPopText;
        private Button _audioMuteBtn;
        private Button _settingsBtn;
        private Button _titleBtn;
        private Button _resetBtn;
        private string _lastCctvContactKey = "";
        private Image _barWaterFill;
        private Text _barWaterText;
        private Image _barContamFill;
        private Text _barContamText;
        private Image _barDiscFill;
        private Text _barDiscText;

        // Floor Focus Borders & Dim Overlays
        private UIBorder _b1Border;
        private UIBorder _b2Border;
        private UIBorder _b3Border;
        private UIBorder _b4Border;
        private Image _b1DimOverlay;
        private Image _b2DimOverlay;
        private Image _b3DimOverlay;
        private Image _b4DimOverlay;

        // B1..B4 Cross-Section Controls
        private Text _b1InfoText;
        private Button _b1UpgradeBtn;
        private Button _b1GuardBtn;
        private Button _b1PrimaryActionBtn;

        private Text _b2InfoText;
        private Button _b2DoctorBtn;
        private Button _b2IsolateBtn;
        private Button _b2TreatBtn;
        private Button _b2BanishBtn;

        private Text _b3InfoText;
        private Button _b3UpgradeBtn;
        private Button _b3EngineerBtn;
        private Button _b3MistPurgeBtn;
        private Text _pumpLbl;
        private Text _ventLbl;
        private Text _heatLbl;
        private Slider _pumpSlider;
        private Slider _ventSlider;
        private Slider _heatSlider;
        private Text _b3ProjectionText;

        private Text _b4LeftInfoText;
        private Button _b4UpgradeBtn;
        private Button _b4SlotABtn;
        private Button _b4SlotBBtn;
        private readonly Dictionary<MotorcarModule, Button> _craftModuleBtns = new Dictionary<MotorcarModule, Button>();
        private Button _b4OpenMapBtn;
        private Text _b4RightInfoText;
        private Button _b4EndDayBtn;

        // Right Sidebar
        private Text _scadaHdr;
        private Text _radioHdr;
        private Text _chipHdr;
        private Text _scadaLogText;
        private Text _radioLogText;
        private Text _chipsText;

        // Modals
        private GameObject _quarantineModal;
        private RectTransform _quarantineBox;
        private Text _qTitleText;
        private Text _qDescText;
        private Text _qCargoText;
        private Text _qScanText;
        private Text _qBedsText;
        private Button _qBtnAdmit;
        private Button _qBtnQuarantine;
        private Button _qBtnSplit;
        private Button _qBtnReject;
        private Button _qBtnRaiderDefend;
        private Button _qBtnRaiderBribe;
        private Button _qBtnRaiderSortie;
        private Button _qBtnTradeAccept;
        private Button _qBtnTradeDecline;
        private Button _qBtnInterrogate;
        private GameObject _qInterrogatePanel;
        private Text _qInterrogateText;
        private readonly List<Button> _qInterrogateBtns = new List<Button>();

        private GameObject _routeModal;
        private RectTransform _routeBox;
        private Text _mapHeaderText;
        private Button _mapCloseBtn;
        private Text _mapWestText;
        private Text _mapEastText;
        private Text _mapLegendText;
        private Text _crewHdrText;
        private Text _mapLoadoutHdrText;
        private RectTransform _mapArea;
        private readonly Dictionary<string, Button> _stationBtns = new Dictionary<string, Button>();
        private readonly Dictionary<string, Text> _stationBtnLabels = new Dictionary<string, Text>();
        private readonly Dictionary<string, UIBorder> _stationBorders = new Dictionary<string, UIBorder>();
        private readonly List<string> _urgentFloodRedIds = new List<string>();
        private string _selectedStationId = "521";
        private readonly List<string> _selectedCrewIds = new List<string>();
        private RectTransform _crewListRoot;
        private readonly List<Button> _crewToggleBtns = new List<Button>();
        private Text _mapDetailText;
        private Button _mapSlotABtn;
        private Button _mapSlotBBtn;
        private Button _mapStabilizeBtn;
        private Button _mapLaunchBtn;

        private GameObject _expReturnModal;
        private RectTransform _expReturnBox;
        private Text _retHeaderText;
        private Text _retCrewText;
        private Text _retTitleText;
        private Text _retDescText;
        private readonly List<Button> _retChoiceBtns = new List<Button>();
        private readonly List<int> _retChoiceInkIndices = new List<int>();
        private Text _retSummaryText;
        private Button _retConfirmBtn;

        private GameObject _trainModal;
        private RectTransform _trainBox;
        private Text _trainHeaderText;
        private readonly List<Image> _invoiceCardImgs = new List<Image>();
        private readonly List<Text> _invoiceTexts = new List<Text>();
        private readonly List<Button> _invoiceBtns = new List<Button>();
        private Button _trainLine0EndingBtn;
        private Button _trainNextDayBtn;
        private string _lastTopScadaLog = "";

        private GameObject _policyModal;
        private Text _policyTitleText;
        private Button _policyEliteBtn;
        private Button _policyOpenBtn;

        private GameObject _escapeModal;
        private Text _escapeDescText;
        private Button _escapeEightBtn;
        private Button _escapeAllBtn;

        private GameObject _storyModal;
        private RectTransform _storyBox;
        private Text _storyHeaderText;
        private Text _storyTitleText;
        private Text _storyBodyText;
        private readonly List<Button> _storyChoiceBtns = new List<Button>();
        private Button _storyContinueBtn;
        private string _storyResultText = "";

        private GameObject _endModal;
        private Text _endTitleText;
        private Text _endDescText;
        private Button _endDiffBtn;
        private Button _endTitleBtn;
        private Button _endRestartBtn;

        private string _armedUpgradeKey = "";
        private float _armedUpgradeTimer;

        public void Initialize(GameManager gm, bool showTitleScreen = false)
        {
            _gm = gm;
            if (!_built)
            {
                BuildUI();
                _built = true;
            }
            if (showTitleScreen)
            {
                var saved = _gm.PeekSavedRun();
                if (saved != null) _selectedNextDifficulty = saved.difficulty;
            }
            if (_titleScreen != null)
                _titleScreen.SetActive(showTitleScreen);
            _gm.OnStateChanged -= Refresh;
            _gm.OnStateChanged += Refresh;
            Loc.OnLanguageChanged -= Refresh;
            Loc.OnLanguageChanged += Refresh;
            Refresh();
        }

        private void ClearTransientUIState()
        {
            _resetArmed = false;
            _resetConfirmTimer = 0f;
            _armedUpgradeKey = "";
            _armedUpgradeTimer = 0f;
            _storyResultText = "";
            _lastCctvContactKey = "";
            _lastTopScadaLog = "";
            _selectedCrewIds.Clear();

            if (_quarantineModal != null) _quarantineModal.SetActive(false);
            if (_qInterrogatePanel != null) _qInterrogatePanel.SetActive(false);
            if (_routeModal != null) _routeModal.SetActive(false);
            if (_expReturnModal != null) _expReturnModal.SetActive(false);
            if (_trainModal != null) _trainModal.SetActive(false);
            if (_policyModal != null) _policyModal.SetActive(false);
            if (_escapeModal != null) _escapeModal.SetActive(false);
            if (_storyModal != null) _storyModal.SetActive(false);
            if (_journalModal != null) _journalModal.SetActive(false);
            if (_endModal != null) _endModal.SetActive(false);
            if (_endingGalleryModal != null) _endingGalleryModal.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_gm != null) _gm.OnStateChanged -= Refresh;
            Loc.OnLanguageChanged -= Refresh;
        }

        private bool ConfirmOrArmUpgrade(string key)
        {
            if (_armedUpgradeKey == key && _armedUpgradeTimer > 0f)
            {
                _armedUpgradeKey = "";
                _armedUpgradeTimer = 0f;
                return true;
            }
            _armedUpgradeKey = key;
            _armedUpgradeTimer = 3.5f;
            AudioManager.PlaySfx(AudioManager.SFX_UI_CLICK);
            Refresh();
            return false;
        }

        private void Update()
        {
            if (_resetArmed)
            {
                _resetConfirmTimer -= Time.unscaledDeltaTime;
                if (_resetConfirmTimer <= 0f)
                {
                    _resetArmed = false;
                    RefreshResetBtnVisual();
                }
            }

            if (!string.IsNullOrEmpty(_armedUpgradeKey))
            {
                _armedUpgradeTimer -= Time.unscaledDeltaTime;
                if (_armedUpgradeTimer <= 0f)
                {
                    _armedUpgradeKey = "";
                    Refresh();
                }
            }

            if (_routeModal != null && _routeModal.activeSelf && _urgentFloodRedIds.Count > 0)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5.0f);
                Color c = Color.Lerp(UITheme.AlertRed, UITheme.Hex("#FCA5A5"), pulse);
                for (int i = 0; i < _urgentFloodRedIds.Count; i++)
                {
                    if (_stationBorders.TryGetValue(_urgentFloodRedIds[i], out var border) && _urgentFloodRedIds[i] != _selectedStationId)
                        border.SetColor(c);
                }
            }

            if (_gm != null && _gm.State != null)
            {
                var st = _gm.State;
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6.0f);
                Color warnCol = Color.Lerp(UITheme.TextLight, UITheme.AlertRed, pulse);
                if (_barWaterText != null) _barWaterText.color = st.waterLevel >= 75f ? warnCol : UITheme.TextLight;
                if (_barContamText != null) _barContamText.color = st.contamination >= 75f ? warnCol : UITheme.TextLight;
                if (_barDiscText != null) _barDiscText.color = st.discontent >= 75f ? warnCol : UITheme.TextLight;
            }
        }

        private void BuildUI()
        {
            var canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            _diorama = gameObject.GetComponent<StationDioramaController>();
            if (_diorama == null) _diorama = gameObject.AddComponent<StationDioramaController>();

            // Black letterbox backdrop + locked 16:9 stage so Free Aspect never breaks layout
            var backdrop = UITheme.CreatePanel(transform, "LetterboxBackdrop", UITheme.StageBackdrop, false);
            UITheme.SetAnchors(backdrop, 0f, 0f, 1f, 1f, 0f);

            var root = UITheme.CreatePanel(backdrop, "MainStage16x9", UITheme.BgConcrete, true);
            UITheme.SetAnchors(root, 0f, 0f, 1f, 1f, 0f);
            var arf = root.gameObject.AddComponent<AspectRatioFitter>();
            arf.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            arf.aspectRatio = 16f / 9f;

            BuildTopHud(root);
            BuildCrossSection(root);
            BuildSidebar(root);
            BuildQuarantineModal(root);
            BuildRouteMapModal(root);
            BuildExpeditionReturnModal(root);
            BuildMidnightTrainModal(root);
            BuildPolicyModal(root);
            BuildEscapeModal(root);
            BuildStoryModal(root);
            BuildDailyJournalModal(root);
            BuildEndModal(root);
            BuildTitleScreen(root);
            BuildSettingsModal(root);
            BuildEndingGalleryModal(root);
        }

        private void BuildTopHud(RectTransform root)
        {
            var hud = UITheme.CreatePanel(root, "TopHUD", UITheme.PanelDark);
            UITheme.SetAnchors(hud, 0f, 0.90f, 1f, 1f, 4f);
            UITheme.GetOrAddBorder(hud, UITheme.BorderLight, 1.5f);

            _hudDayPhaseText = UITheme.CreateText(hud, "DayPhase", "", 20, TextAnchor.MiddleLeft, UITheme.TextLight, FontStyle.Bold);
            UITheme.SetAnchors(_hudDayPhaseText.rectTransform, 0.01f, 0.48f, 0.21f, 0.95f);

            _hudTempText = UITheme.CreateText(hud, "Temp", "", 18, TextAnchor.MiddleLeft, UITheme.ColdCyan, FontStyle.Bold);
            UITheme.SetAnchors(_hudTempText.rectTransform, 0.01f, 0.05f, 0.21f, 0.48f);

            _hudResText = UITheme.CreateText(hud, "Resources", "", 17, TextAnchor.MiddleLeft, UITheme.TextLight, FontStyle.Bold);
            UITheme.SetAnchors(_hudResText.rectTransform, 0.22f, 0.48f, 0.57f, 0.95f);

            _hudPopText = UITheme.CreateText(hud, "Population", "", 15, TextAnchor.MiddleLeft, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_hudPopText.rectTransform, 0.22f, 0.05f, 0.57f, 0.48f);

            // 3 equal-height, horizontally aligned progress bars
            var wRt = new GameObject("WaterBar", typeof(RectTransform)).GetComponent<RectTransform>();
            wRt.SetParent(hud, false);
            UITheme.SetAnchors(wRt, 0.575f, 0.20f, 0.646f, 0.80f, 0f);
            _barWaterFill = UITheme.CreateFilledBar(wRt, "Fill", UITheme.Hex("#0E131A"), UITheme.FloodBlue, out _barWaterText);

            var cRt = new GameObject("ContamBar", typeof(RectTransform)).GetComponent<RectTransform>();
            cRt.SetParent(hud, false);
            UITheme.SetAnchors(cRt, 0.651f, 0.20f, 0.722f, 0.80f, 0f);
            _barContamFill = UITheme.CreateFilledBar(cRt, "Fill", UITheme.Hex("#0E131A"), UITheme.Hex("#65A30D"), out _barContamText);

            var dRt = new GameObject("DiscBar", typeof(RectTransform)).GetComponent<RectTransform>();
            dRt.SetParent(hud, false);
            UITheme.SetAnchors(dRt, 0.727f, 0.20f, 0.798f, 0.80f, 0f);
            _barDiscFill = UITheme.CreateFilledBar(dRt, "Fill", UITheme.Hex("#0E131A"), UITheme.AlertRed, out _barDiscText);

            _audioMuteBtn = UITheme.CreateButton(hud, "AudioMuteBtn", "", UITheme.BtnNormal, 11);
            UITheme.SetAnchors(_audioMuteBtn.GetComponent<RectTransform>(), 0.804f, 0.20f, 0.848f, 0.80f, 0f);
            _audioMuteBtn.onClick.AddListener(() =>
            {
                AudioManager.ToggleMute();
                Refresh();
            });

            _settingsBtn = UITheme.CreateButton(hud, "SettingsBtn", "", UITheme.BtnNormal, 11);
            UITheme.SetAnchors(_settingsBtn.GetComponent<RectTransform>(), 0.853f, 0.20f, 0.897f, 0.80f, 0f);
            _settingsBtn.onClick.AddListener(() => OpenSettingsModal());

            _titleBtn = UITheme.CreateButton(hud, "TitleBtn", "", UITheme.BtnNormal, 11);
            UITheme.SetAnchors(_titleBtn.GetComponent<RectTransform>(), 0.902f, 0.20f, 0.946f, 0.80f, 0f);
            _titleBtn.onClick.AddListener(() =>
            {
                AudioManager.PlaySfx(AudioManager.SFX_UI_MODAL_OPEN);
                OpenTitleScreen();
            });

            _resetBtn = UITheme.CreateButton(hud, "NewRunBtn", "", UITheme.BtnNormal, 11);
            UITheme.SetAnchors(_resetBtn.GetComponent<RectTransform>(), 0.951f, 0.20f, 0.995f, 0.80f, 0f);
            _resetBtn.onClick.AddListener(() =>
            {
                if (!_resetArmed)
                {
                    _resetArmed = true;
                    _resetConfirmTimer = 3.5f;
                    RefreshResetBtnVisual();
                }
                else
                {
                    var diff = _gm.State != null ? _gm.State.difficulty : _selectedNextDifficulty;
                    ClearTransientUIState();
                    SaveSystem.DeleteSave();
                    _gm.StartNewRun(null, diff);
                }
            });
        }

        private Image CreateFloorDimOverlay(RectTransform floor, string name)
        {
            var ov = UITheme.CreatePanel(floor, name, new Color(0.03f, 0.04f, 0.06f, 0f), false);
            UITheme.SetAnchors(ov, 0f, 0f, 1f, 1f, 0f);
            var img = ov.GetComponent<Image>();
            img.raycastTarget = false;
            return img;
        }

        private void BuildCrossSection(RectTransform root)
        {
            var area = new GameObject("CrossSection", typeof(RectTransform)).GetComponent<RectTransform>();
            area.SetParent(root, false);
            UITheme.SetAnchors(area, 0.005f, 0.01f, 0.715f, 0.895f);

            // B1: Gate & Quarantine (0.76..1.0)
            var b1 = UITheme.CreatePanel(area, "B1_Floor", UITheme.PanelSlate, true);
            UITheme.SetAnchors(b1, 0f, 0.76f, 1f, 1f, 4f);
            _b1Border = UITheme.GetOrAddBorder(b1, UITheme.BorderLight, 2f);
            _b1InfoText = UITheme.CreateText(b1, "Info", "", 16, TextAnchor.UpperLeft);
            UITheme.SetAnchors(_b1InfoText.rectTransform, 0.015f, 0.63f, 0.50f, 0.95f);
            _diorama.BuildB1Diorama(b1);

            _b1UpgradeBtn = UITheme.CreateButton(b1, "UpgradeDoor", "", UITheme.BtnPrimary, 14);
            UITheme.SetAnchors(_b1UpgradeBtn.GetComponent<RectTransform>(), 0.51f, 0.52f, 0.73f, 0.90f, 4f);
            _b1UpgradeBtn.onClick.AddListener(() =>
            {
                if (!ConfirmOrArmUpgrade("b1_door")) return;
                if (FacilitySystem.TryUpgradeB1Door(_gm.State))
                {
                    _diorama.PlayWeldSparkBurst();
                    _gm.NotifyChanged();
                }
            });

            _b1GuardBtn = UITheme.CreateButton(b1, "AssignGuard", "", UITheme.BtnNormal, 14);
            UITheme.SetAnchors(_b1GuardBtn.GetComponent<RectTransform>(), 0.51f, 0.10f, 0.73f, 0.48f, 4f);
            _b1GuardBtn.onClick.AddListener(() => _gm.CycleFloorSpecialist(1));

            _b1PrimaryActionBtn = UITheme.CreateButton(b1, "PrimaryAction", "", UITheme.BtnPrimary, 16);
            UITheme.SetAnchors(_b1PrimaryActionBtn.GetComponent<RectTransform>(), 0.74f, 0.12f, 0.985f, 0.88f, 4f);
            _b1PrimaryActionBtn.onClick.AddListener(() =>
            {
                var s = _gm.State;
                if (s.phase == DayPhase.MorningGate)
                {
                    if (s.currentContactIndex < s.todayContacts.Count)
                    {
                        bool wasClosed = !_quarantineModal.activeSelf;
                        _quarantineModal.SetActive(true);
                        if (wasClosed)
                        {
                            AudioManager.PlaySfx(AudioManager.SFX_GATE_KNOCK);
                            UIVisualPolish.AnimateModalPopIn(_quarantineBox);
                        }
                    }
                    else
                    {
                        AudioManager.PlaySfx(AudioManager.SFX_UI_CONFIRM);
                        _gm.FinishMorningAndGoAfternoon();
                    }
                    Refresh();
                }
            });
            _b1DimOverlay = CreateFloorDimOverlay(b1, "B1_Dim");

            // B2: Residence & Infirmary (0.50..0.75)
            var b2 = UITheme.CreatePanel(area, "B2_Floor", UITheme.PanelSlate, true);
            UITheme.SetAnchors(b2, 0f, 0.50f, 1f, 0.75f, 4f);
            _b2Border = UITheme.GetOrAddBorder(b2, UITheme.BorderLight, 2f);
            _b2InfoText = UITheme.CreateText(b2, "Info", "", 15, TextAnchor.UpperLeft, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_b2InfoText.rectTransform, 0.015f, 0.74f, 0.685f, 0.95f);
            _diorama.BuildB2Diorama(b2);

            _b2DoctorBtn = UITheme.CreateButton(b2, "AssignDoctor", "", UITheme.BtnNormal, 13);
            UITheme.SetAnchors(_b2DoctorBtn.GetComponent<RectTransform>(), 0.70f, 0.72f, 0.985f, 0.95f, 2f);
            _b2DoctorBtn.onClick.AddListener(() => _gm.CycleFloorSpecialist(2));

            _b2IsolateBtn = UITheme.CreateButton(b2, "IsolateBedBtn", "", UITheme.BtnPrimary, 13);
            UITheme.SetAnchors(_b2IsolateBtn.GetComponent<RectTransform>(), 0.70f, 0.50f, 0.985f, 0.71f, 2f);
            _b2IsolateBtn.onClick.AddListener(() => _gm.TryIsolateFirstUnquarantinedSick());

            _b2TreatBtn = UITheme.CreateButton(b2, "AdministerMeds", "", UITheme.BtnSuccess, 13);
            UITheme.SetAnchors(_b2TreatBtn.GetComponent<RectTransform>(), 0.70f, 0.28f, 0.985f, 0.49f, 2f);
            _b2TreatBtn.onClick.AddListener(() => _gm.TryAdministerMedsFirstAvailable());

            _b2BanishBtn = UITheme.CreateButton(b2, "BanishSickBtn", "", UITheme.BtnDanger, 13);
            UITheme.SetAnchors(_b2BanishBtn.GetComponent<RectTransform>(), 0.70f, 0.05f, 0.985f, 0.27f, 2f);
            _b2BanishBtn.onClick.AddListener(() => _gm.TryBanishFirstSick());
            _b2DimOverlay = CreateFloorDimOverlay(b2, "B2_Dim");

            // B3: Plant Floor (0.24..0.49)
            var b3 = UITheme.CreatePanel(area, "B3_Floor", UITheme.PanelSlate, true);
            UITheme.SetAnchors(b3, 0f, 0.24f, 1f, 0.49f, 4f);
            _b3Border = UITheme.GetOrAddBorder(b3, UITheme.BorderLight, 2f);
            _b3InfoText = UITheme.CreateText(b3, "Info", "", 15, TextAnchor.UpperLeft);
            UITheme.SetAnchors(_b3InfoText.rectTransform, 0.015f, 0.76f, 0.43f, 0.96f);
            _diorama.BuildB3Diorama(b3);

            _b3UpgradeBtn = UITheme.CreateButton(b3, "UpgradePlant", "", UITheme.BtnPrimary, 12);
            UITheme.SetAnchors(_b3UpgradeBtn.GetComponent<RectTransform>(), 0.015f, 0.06f, 0.148f, 0.45f, 2f);
            _b3UpgradeBtn.onClick.AddListener(() =>
            {
                if (!ConfirmOrArmUpgrade("b3_plant")) return;
                if (FacilitySystem.TryUpgradeB3Plant(_gm.State))
                {
                    _diorama.PlayWeldSparkBurst();
                    _gm.NotifyChanged();
                }
            });

            _b3EngineerBtn = UITheme.CreateButton(b3, "AssignEngineer", "", UITheme.BtnNormal, 12);
            UITheme.SetAnchors(_b3EngineerBtn.GetComponent<RectTransform>(), 0.153f, 0.06f, 0.288f, 0.45f, 2f);
            _b3EngineerBtn.onClick.AddListener(() => _gm.CycleFloorSpecialist(3));

            _b3MistPurgeBtn = UITheme.CreateButton(b3, "SprayMistBtn", "", UITheme.BtnSuccess, 12);
            UITheme.SetAnchors(_b3MistPurgeBtn.GetComponent<RectTransform>(), 0.293f, 0.06f, 0.430f, 0.45f, 2f);
            _b3MistPurgeBtn.onClick.AddListener(() =>
            {
                if (_gm.TrySprayStationMist())
                    _diorama.PlayMistBurst();
            });

            _pumpLbl = UITheme.CreateText(b3, "PumpLbl", "", 14, TextAnchor.MiddleLeft, UITheme.ColdCyan, FontStyle.Bold);
            UITheme.SetAnchors(_pumpLbl.rectTransform, 0.44f, 0.68f, 0.56f, 0.92f);
            _pumpSlider = UITheme.CreateSlider(b3, "PumpSlider", UITheme.FloodBlue, 0f, 1.2f, 1f);
            UITheme.SetAnchors(_pumpSlider.GetComponent<RectTransform>(), 0.565f, 0.68f, 0.76f, 0.92f);
            _pumpSlider.onValueChanged.AddListener(v => OnSliderChanged(0, v));

            _ventLbl = UITheme.CreateText(b3, "VentLbl", "", 14, TextAnchor.MiddleLeft, UITheme.SporeGreen, FontStyle.Bold);
            UITheme.SetAnchors(_ventLbl.rectTransform, 0.44f, 0.38f, 0.56f, 0.62f);
            _ventSlider = UITheme.CreateSlider(b3, "VentSlider", UITheme.Hex("#65A30D"), 0f, 1.2f, 1f);
            UITheme.SetAnchors(_ventSlider.GetComponent<RectTransform>(), 0.565f, 0.38f, 0.76f, 0.62f);
            _ventSlider.onValueChanged.AddListener(v => OnSliderChanged(1, v));

            _heatLbl = UITheme.CreateText(b3, "HeatLbl", "", 14, TextAnchor.MiddleLeft, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_heatLbl.rectTransform, 0.44f, 0.08f, 0.56f, 0.32f);
            _heatSlider = UITheme.CreateSlider(b3, "HeatSlider", UITheme.WarmAmber, 0f, 1.2f, 1f);
            UITheme.SetAnchors(_heatSlider.GetComponent<RectTransform>(), 0.565f, 0.08f, 0.76f, 0.32f);
            _heatSlider.onValueChanged.AddListener(v => OnSliderChanged(2, v));

            _b3ProjectionText = UITheme.CreateText(b3, "Projection", "", 13, TextAnchor.MiddleLeft, UITheme.TextLight);
            UITheme.SetAnchors(_b3ProjectionText.rectTransform, 0.77f, 0.06f, 0.99f, 0.94f);
            _b3DimOverlay = CreateFloorDimOverlay(b3, "B3_Dim");

            // B4: Platform & Tracks (0.00..0.23)
            var b4 = UITheme.CreatePanel(area, "B4_Floor", UITheme.PanelSlate, true);
            UITheme.SetAnchors(b4, 0f, 0f, 1f, 0.23f, 4f);
            _b4Border = UITheme.GetOrAddBorder(b4, UITheme.BorderLight, 2f);

            _b4LeftInfoText = UITheme.CreateText(b4, "LeftInfo", "", 14, TextAnchor.UpperLeft);
            UITheme.SetAnchors(_b4LeftInfoText.rectTransform, 0.015f, 0.79f, 0.32f, 0.96f);
            _diorama.BuildB4Dioramas(b4);

            _b4UpgradeBtn = UITheme.CreateButton(b4, "UpgradeMotorcar", "", UITheme.BtnPrimary, 12);
            UITheme.SetAnchors(_b4UpgradeBtn.GetComponent<RectTransform>(), 0.015f, 0.06f, 0.16f, 0.50f, 2f);
            _b4UpgradeBtn.onClick.AddListener(() =>
            {
                if (!ConfirmOrArmUpgrade("b4_car")) return;
                if (FacilitySystem.TryUpgradeMotorcar(_gm.State))
                {
                    _diorama.PlayWeldSparkBurst();
                    _gm.NotifyChanged();
                }
            });

            _b4SlotABtn = UITheme.CreateButton(b4, "SlotA", "", UITheme.BtnNormal, 12);
            UITheme.SetAnchors(_b4SlotABtn.GetComponent<RectTransform>(), 0.165f, 0.28f, 0.32f, 0.51f, 2f);
            _b4SlotABtn.onClick.AddListener(() => _gm.CycleEquippedModule(0));

            _b4SlotBBtn = UITheme.CreateButton(b4, "SlotB", "", UITheme.BtnNormal, 12);
            UITheme.SetAnchors(_b4SlotBBtn.GetComponent<RectTransform>(), 0.165f, 0.05f, 0.32f, 0.27f, 2f);
            _b4SlotBBtn.onClick.AddListener(() => _gm.CycleEquippedModule(1));

            MotorcarModule[] craftMods = { MotorcarModule.SteelArmor, MotorcarModule.DrainPump, MotorcarModule.CargoBay, MotorcarModule.UvcTurret };
            for (int i = 0; i < craftMods.Length; i++)
            {
                var m = craftMods[i];
                int col = i % 2;
                int row = i / 2;
                float xMin = 0.325f + col * 0.11f;
                float yMin = row == 0 ? 0.50f : 0.08f;
                var btn = UITheme.CreateButton(b4, $"Craft_{m}", "", UITheme.BtnNormal, 11);
                UITheme.SetAnchors(btn.GetComponent<RectTransform>(), xMin, yMin, xMin + 0.105f, yMin + 0.40f, 2f);
                btn.onClick.AddListener(() =>
                {
                    if (!ConfirmOrArmUpgrade($"mod_{m}")) return;
                    if (_gm.TryCraftModule(m))
                        _diorama.PlayWeldSparkBurst();
                });
                _craftModuleBtns[m] = btn;
            }

            _b4OpenMapBtn = UITheme.CreateButton(b4, "OpenMap", "", UITheme.BtnPurple, 14);
            UITheme.SetAnchors(_b4OpenMapBtn.GetComponent<RectTransform>(), 0.55f, 0.12f, 0.72f, 0.88f, 4f);
            _b4OpenMapBtn.onClick.AddListener(() =>
            {
                EnsureDefaultCrewSelection();
                bool wasClosed = !_routeModal.activeSelf;
                _routeModal.SetActive(true);
                if (wasClosed) UIVisualPolish.AnimateModalPopIn(_routeBox);
                RefreshRouteMap();
            });

            var sep = UITheme.CreatePanel(b4, "Separator", UITheme.BorderLight);
            UITheme.SetAnchors(sep, 0.728f, 0.08f, 0.733f, 0.92f);

            _b4RightInfoText = UITheme.CreateText(b4, "RightInfo", "", 13, TextAnchor.UpperLeft, UITheme.TextLight);
            UITheme.SetAnchors(_b4RightInfoText.rectTransform, 0.745f, 0.76f, 0.985f, 0.96f);

            _b4EndDayBtn = UITheme.CreateButton(b4, "EndDay", "", UITheme.BtnAmber, 14);
            UITheme.SetAnchors(_b4EndDayBtn.GetComponent<RectTransform>(), 0.745f, 0.06f, 0.985f, 0.43f, 3f);
            _b4EndDayBtn.onClick.AddListener(() =>
            {
                AudioManager.PlaySfx(AudioManager.SFX_UI_CONFIRM);
                if (_gm.State.phase == DayPhase.AfternoonExpedition)
                    _gm.ProceedToNightPlant();
                else if (_gm.State.phase == DayPhase.NightPlant)
                    _gm.ConfirmNightAndEnterMidnightTrain();
            });
            _b4DimOverlay = CreateFloorDimOverlay(b4, "B4_Dim");
        }

        private void OnSliderChanged(int idx, float val)
        {
            if (_suppressSliderEvents || _gm.State == null) return;
            AudioManager.PlaySliderTick(val);
            if (idx == 0) _gm.State.pumpRatio = val;
            else if (idx == 1) _gm.State.ventRatio = val;
            else _gm.State.heatRatio = val;
            RefreshB3ProjectionOnly();
        }

        private void BuildSidebar(RectTransform root)
        {
            var side = UITheme.CreatePanel(root, "Sidebar", UITheme.PanelDark, true);
            UITheme.SetAnchors(side, 0.72f, 0.01f, 0.995f, 0.895f, 4f);
            UITheme.GetOrAddBorder(side, UITheme.BorderLight, 1.5f);

            _scadaHdr = UITheme.CreateText(side, "ScadaHdr", "", 15, TextAnchor.MiddleLeft, UITheme.ColdCyan, FontStyle.Bold);
            UITheme.SetAnchors(_scadaHdr.rectTransform, 0.03f, 0.94f, 0.97f, 0.99f);
            _scadaLogText = UITheme.CreateText(side, "ScadaLogs", "", 13, TextAnchor.UpperLeft, UITheme.TextLight, FontStyle.Normal, true, true);
            UITheme.SetAnchors(_scadaLogText.rectTransform, 0.03f, 0.44f, 0.97f, 0.93f);

            _radioHdr = UITheme.CreateText(side, "RadioHdr", "", 15, TextAnchor.MiddleLeft, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_radioHdr.rectTransform, 0.03f, 0.37f, 0.97f, 0.42f);
            _radioLogText = UITheme.CreateText(side, "RadioLogs", "", 13, TextAnchor.UpperLeft, UITheme.TextMuted, FontStyle.Normal, true, true);
            UITheme.SetAnchors(_radioLogText.rectTransform, 0.03f, 0.20f, 0.97f, 0.36f);

            _chipHdr = UITheme.CreateText(side, "ChipHdr", "", 15, TextAnchor.MiddleLeft, UITheme.SporeGreen, FontStyle.Bold);
            UITheme.SetAnchors(_chipHdr.rectTransform, 0.03f, 0.14f, 0.97f, 0.19f);
            _chipsText = UITheme.CreateText(side, "Chips", "", 13, TextAnchor.UpperLeft, UITheme.TextLight);
            UITheme.SetAnchors(_chipsText.rectTransform, 0.03f, 0.02f, 0.97f, 0.13f);
        }

        private void RefreshResetBtnVisual()
        {
            if (_resetBtn == null) return;
            _resetBtn.GetComponentInChildren<Text>().text = _resetArmed
                ? Loc.T("재확인?", "Confirm?")
                : Loc.T("초기화", "Reset");
            UITheme.StyleButton(_resetBtn, true, _resetArmed ? UITheme.BtnDanger : UITheme.BtnNormal, _resetArmed ? UITheme.AlertRed : UITheme.BorderLight);
        }

        public void Refresh()
        {
            if (_titleScreen != null && _titleScreen.activeSelf)
                RefreshTitleScreen();
            if (_settingsModal != null && _settingsModal.activeSelf)
                RefreshSettingsModal();
            if (_endingGalleryModal != null && _endingGalleryModal.activeSelf)
                RefreshEndingGalleryModal();

            if (_gm == null || _gm.State == null) return;
            var s = _gm.State;

            // Top HUD
            int temp = FacilitySystem.GetSurfaceTemp(s);
            string phaseStr = GetPhaseLabel(s.phase);
            string runDiffTag = BalanceConfig.GetDifficultyLabel(s.difficulty);
            _hudDayPhaseText.text = $"DAY {s.day} [{runDiffTag}] | {phaseStr}";
            _hudTempText.color = temp <= -70 ? UITheme.AlertRed : UITheme.ColdCyan;
            _hudTempText.text = Loc.T($"지상 기온: {temp}°C", $"Surface: {temp}°C") +
                                (s.activeCrisis != CrisisType.None ? $"  [{FacilitySystem.GetCrisisLabel(s.activeCrisis)}]" : "");

            string blackoutWarnKo = s.blackoutDays > 0 ? $"  [정전 {s.blackoutDays}/{BalanceConfig.MaxBlackoutDays}]" : "";
            string blackoutWarnEn = s.blackoutDays > 0 ? $"  [BLACKOUT {s.blackoutDays}/{BalanceConfig.MaxBlackoutDays}]" : "";
            _hudResText.color = s.blackoutDays > 0 ? UITheme.AlertRed : UITheme.TextLight;
            _hudResText.text = Loc.T(
                $"경유: {s.fuel:N0}L{blackoutWarnKo}   식량: {s.food}   치료제: {s.meds}   부품: {s.parts}   제독미스트: {s.mist}",
                $"Fuel: {s.fuel:N0}L{blackoutWarnEn}   Food: {s.food}   Medkit: {s.meds}   Parts: {s.parts}   Mist: {s.mist}");

            int cap = FacilitySystem.GetRecommendedCap(s);
            int projFuelNight = Mathf.Max(1, FacilitySystem.CalcProjectedFuelCost(s));
            int fuelDays = s.fuel / projFuelNight;
            int dailyFood = FacilitySystem.CalcDailyFoodNeed(s);
            int workerFood = FacilitySystem.GetBaseWorkerFoodProduction(s);
            int baseDrop = Mathf.Clamp(Mathf.CeilToInt(s.residents.Count * BalanceConfig.MidnightBaseFoodRatio), BalanceConfig.MidnightBaseFoodMin, BalanceConfig.MidnightBaseFoodMax);
            if (FacilitySystem.HasChip(s, "CHIP_LINE0_TRANSPONDER")) baseDrop += 2;
            int netFoodBurn = Mathf.Max(1, dailyFood - workerFood - baseDrop);
            int foodDays = s.food / netFoodBurn;
            bool starveTonight = (s.food + workerFood) < dailyFood;
            string starveKo = starveTonight ? "  (금일 식량 부족!)" : "";
            string starveEn = starveTonight ? "  (Starve tonight!)" : "";

            _hudPopText.color = (s.residents.Count > cap || fuelDays <= 1 || foodDays <= 1 || starveTonight) ? UITheme.AlertRed : UITheme.WarmAmber;
            _hudPopText.text = Loc.T(
                $"인원: {s.residents.Count}/{cap}  |  식량소모: {dailyFood}/일  |  잔여: 경유 ~{fuelDays}일 · 식량 ~{foodDays}일{starveKo}",
                $"Pop: {s.residents.Count}/{cap}  |  Food: {dailyFood}/d  |  Runway: Fuel ~{fuelDays}d · Food ~{foodDays}d{starveEn}");

            UIVisualPolish.AnimateBarFill(_barWaterFill, s.waterLevel / 100f);
            _barWaterText.text = Loc.T($"수위 {s.waterLevel:0}%", $"Water {s.waterLevel:0}%");
            UIVisualPolish.AnimateBarFill(_barContamFill, s.contamination / 100f);
            _barContamText.text = Loc.T($"포자 {s.contamination:0}%", $"Spore {s.contamination:0}%");
            UIVisualPolish.AnimateBarFill(_barDiscFill, s.discontent / 100f);
            _barDiscText.text = Loc.T($"불만 {s.discontent:0}%", $"Unrest {s.discontent:0}%");

            if (_audioMuteBtn != null)
            {
                bool muted = AudioManager.IsMuted;
                _audioMuteBtn.GetComponentInChildren<Text>().text = muted
                    ? Loc.T("음소거", "MUTED")
                    : Loc.T("음향\nON", "SFX\nON");
                UITheme.StyleButton(_audioMuteBtn, true, muted ? UITheme.BtnDanger : UITheme.BtnNormal, muted ? UITheme.AlertRed : (Color?)null);
            }
            if (_settingsBtn != null)
            {
                _settingsBtn.GetComponentInChildren<Text>().text = Loc.T("설정", "Opts");
                UITheme.StyleButton(_settingsBtn, true, UITheme.BtnNormal);
            }
            if (_titleBtn != null)
            {
                _titleBtn.GetComponentInChildren<Text>().text = Loc.T("타이틀", "Title");
                UITheme.StyleButton(_titleBtn, true, UITheme.BtnNormal);
            }
            RefreshResetBtnVisual();

            // Active Phase Focus Borders & Muted Dim Overlays
            bool mGate = s.phase == DayPhase.MorningGate;
            bool aExp = s.phase == DayPhase.AfternoonExpedition;
            bool nPlant = s.phase == DayPhase.NightPlant;

            _b1Border.SetColor(mGate ? UITheme.ColdCyan : UITheme.BorderLight);
            _b2Border.SetColor(UITheme.BorderLight);
            _b3Border.SetColor(nPlant ? UITheme.WarmAmber : UITheme.BorderLight);
            _b4Border.SetColor(aExp ? UITheme.Line5Purple : UITheme.BorderLight);

            _b1DimOverlay.color = (aExp || nPlant) ? new Color(0.03f, 0.04f, 0.06f, 0.30f) : Color.clear;
            _b2DimOverlay.color = Color.clear;
            _b3DimOverlay.color = mGate ? new Color(0.03f, 0.04f, 0.06f, 0.16f) : Color.clear;
            _b4DimOverlay.color = mGate ? new Color(0.03f, 0.04f, 0.06f, 0.18f) : Color.clear;

            // B1 Floor
            int defPower = QuarantineSystem.GetB1DefensePower(s);
            var gRes = FacilitySystem.FindResident(s, s.b1GuardId);
            bool gActive = FacilitySystem.IsGuardActiveAtB1(s);
            _b1InfoText.text = Loc.T(
                $"[B1 관문·검역층] 방폭셔터 Lv.{s.b1DoorLv} | 방어력: {defPower}\n남은 오전 접촉: {Mathf.Max(0, s.todayContacts.Count - s.currentContactIndex)}건",
                $"[B1 Gate & Scan] Blast Shutter Lv.{s.b1DoorLv} | Def: {defPower}\nPending Contacts: {Mathf.Max(0, s.todayContacts.Count - s.currentContactIndex)}");
            int dCost = FacilitySystem.GetUpgradeCost(s, s.b1DoorLv, true);
            bool canB1Up = s.b1DoorLv < 3 && s.parts >= dCost;
            bool b1Armed = canB1Up && _armedUpgradeKey == "b1_door";
            _b1UpgradeBtn.GetComponentInChildren<Text>().text = s.b1DoorLv >= 3
                ? Loc.T("셔터 MAX", "Shutter MAX")
                : (b1Armed
                    ? Loc.T($"시공 확인?\n(-부품 {dCost})", $"Confirm?\n(-{dCost} Pt)")
                    : Loc.T($"셔터 Lv.{s.b1DoorLv + 1} (부품 {dCost})", $"Shutter Lv.{s.b1DoorLv + 1} ({dCost} Pt)"));
            UITheme.StyleButton(_b1UpgradeBtn, canB1Up, b1Armed ? UITheme.BtnAmber : UITheme.BtnPrimary, b1Armed ? UITheme.WarmAmber : UITheme.ColdCyan);

            string gTrustKo = gRes != null && gRes.id == s.namedGuardId ? FacilitySystem.FormatTrustBadge(s.trustGuard, true) : "";
            string gTrustEn = gRes != null && gRes.id == s.namedGuardId ? FacilitySystem.FormatTrustBadge(s.trustGuard, false) : "";
            _b1GuardBtn.GetComponentInChildren<Text>().text = gRes == null
                ? Loc.T("B1 경호원: 미배치", "B1 Guard: None")
                : Loc.T($"B1 경호원: {gRes.nameKo}{gTrustKo}" + (gActive ? "" : (gRes.isOnExpedition ? " (원정중)" : (gRes.injuryDaysLeft > 0 ? " (부상)" : " (피로)"))),
                        $"B1 Guard: {gRes.nameEn}{gTrustEn}" + (gActive ? "" : (gRes.isOnExpedition ? " (Away)" : (gRes.injuryDaysLeft > 0 ? " (Injured)" : " (Fatigued)"))));
            UITheme.StyleButton(_b1GuardBtn, true, UITheme.BtnNormal);

            if (s.phase == DayPhase.MorningGate)
            {
                bool hasContacts = s.currentContactIndex < s.todayContacts.Count;
                _b1PrimaryActionBtn.GetComponentInChildren<Text>().text = hasContacts
                    ? Loc.T($"개찰구 검역 열기 ({s.todayContacts.Count - s.currentContactIndex})", $"Open Gate ({s.todayContacts.Count - s.currentContactIndex})")
                    : Loc.T("오전 완료 -> 오후 원정으로", "Proceed -> Afternoon");
                UITheme.StyleButton(_b1PrimaryActionBtn, true, UITheme.BtnPrimary, UITheme.ColdCyan);
            }
            else
            {
                _b1PrimaryActionBtn.GetComponentInChildren<Text>().text = Loc.T("오전 관문 종료됨", "Gate Sealed");
                UITheme.StyleButton(_b1PrimaryActionBtn, false, UITheme.BtnPrimary);
            }

            // B2 Floor
            string polStr = s.policy == B2Policy.None ? Loc.T("미결정", "Pending")
                : (s.policy == B2Policy.StrictElite ? Loc.T("엄격 정예", "Strict Elite") : Loc.T("자치 배급", "Open Ration"));
            int usedBeds = FacilitySystem.GetOccupiedInfirmaryBeds(s);
            int maxBeds = FacilitySystem.GetMaxInfirmaryBeds(s);
            var docRes = FacilitySystem.FindResident(s, s.b2DoctorId);
            bool docActive = FacilitySystem.IsDoctorActiveAtB2(s);

            int activeWorkers = FacilitySystem.GetActiveBaseWorkers(s);
            float workerSavePct = (1f - FacilitySystem.GetWorkerFuelMultiplier(s)) * 100f;
            int workerDefBonus = Mathf.Min(BalanceConfig.MaxWorkerDefenseBonus, activeWorkers * BalanceConfig.WorkerDefenseBonusPerPerson);
            int workerFoodProd = FacilitySystem.GetBaseWorkerFoodProduction(s);

            _b2InfoText.text = Loc.T(
                $"[B2 거주·의무] {polStr} | 병상 {usedBeds}/{maxBeds} | 인력 {activeWorkers}명 (연료-{workerSavePct:0}% · 방어+{workerDefBonus} · 식량+{workerFoodProd}/일)",
                $"[B2 Living] {polStr} | Beds {usedBeds}/{maxBeds} | Workers {activeWorkers} (-{workerSavePct:0}% Fuel · +{workerDefBonus} Def · +{workerFoodProd} Food/d)");

            string dTrustKo = docRes != null && docRes.id == s.namedDocId ? FacilitySystem.FormatTrustBadge(s.trustDoc, true) : "";
            string dTrustEn = docRes != null && docRes.id == s.namedDocId ? FacilitySystem.FormatTrustBadge(s.trustDoc, false) : "";
            _b2DoctorBtn.GetComponentInChildren<Text>().text = docRes == null
                ? Loc.T("B2 의사: 미배치", "B2 Doctor: None")
                : Loc.T($"B2 의사: {docRes.nameKo}{dTrustKo}" + (docActive ? " (+1병상·자연치유)" : (docRes.isOnExpedition ? " (원정중)" : (docRes.injuryDaysLeft > 0 ? " (부상)" : " (피로)"))),
                        $"B2 Doctor: {docRes.nameEn}{dTrustEn}" + (docActive ? " (+1Bed/Heal)" : (docRes.isOnExpedition ? " (Away)" : (docRes.injuryDaysLeft > 0 ? " (Injured)" : " (Fatigued)"))));
            UITheme.StyleButton(_b2DoctorBtn, true, UITheme.BtnNormal);

            bool hasUnisolatedSick = false;
            bool hasMedsTarget = false;
            bool hasBanishTarget = false;
            for (int i = 0; i < s.residents.Count; i++)
            {
                var r = s.residents[i];
                if (!r.isOnExpedition)
                {
                    if (!r.isQuarantined && r.isConfirmedInfected) hasUnisolatedSick = true;
                    if (r.isQuarantined || r.isConfirmedInfected || r.injuryDaysLeft > 0)
                        hasMedsTarget = true;
                    if ((r.isQuarantined || r.isConfirmedInfected) && !r.isCommander)
                        hasBanishTarget = true;
                }
            }

            bool canIso = hasUnisolatedSick && usedBeds < maxBeds;
            _b2IsolateBtn.GetComponentInChildren<Text>().text = usedBeds >= maxBeds && hasUnisolatedSick
                ? Loc.T("병상 격리 수용 (병상 만원)", "Isolate in Bed (Full)")
                : Loc.T("병상 격리 수용 (치료제 0)", "Isolate in Bed (0 Medkit)");
            UITheme.StyleButton(_b2IsolateBtn, canIso, UITheme.BtnPrimary, UITheme.ColdCyan);

            bool canMeds = hasMedsTarget && s.meds > 0;
            _b2TreatBtn.GetComponentInChildren<Text>().text = Loc.T($"치료제 투여 (감염·부상 / 보유 {s.meds})", $"Use Medkit (Cure / {s.meds})");
            UITheme.StyleButton(_b2TreatBtn, canMeds, UITheme.BtnSuccess, UITheme.SporeGreen);

            float banishPen = FacilitySystem.HasChip(s, "CHIP_MORALE_PA") ? 8f : 12f;
            _b2BanishBtn.GetComponentInChildren<Text>().text = Loc.T(
                $"감염·격리자 추방 (치료제 0 / 불만+{banishPen:0})",
                $"Banish Sick (0 Medkit / +{banishPen:0}% Unrest)");
            UITheme.StyleButton(_b2BanishBtn, hasBanishTarget, UITheme.BtnDanger, UITheme.AlertRed);

            // B3 Floor
            float gridPct = (1f - FacilitySystem.GetGridMultiplier(s)) * 100f;
            _b3InfoText.text = Loc.T(
                $"[B3 플랜트층] 설비 Lv.{s.b3PlantLv} | 송전 절감: -{gridPct:0}%",
                $"[B3 Plant] Facility Lv.{s.b3PlantLv} | Grid Save: -{gridPct:0}%");
            int pCost = FacilitySystem.GetUpgradeCost(s, s.b3PlantLv, false);
            bool canB3Up = s.b3PlantLv < 3 && s.parts >= pCost;
            bool b3Armed = canB3Up && _armedUpgradeKey == "b3_plant";
            _b3UpgradeBtn.GetComponentInChildren<Text>().text = s.b3PlantLv >= 3
                ? Loc.T("플랜트 MAX", "Plant MAX")
                : (b3Armed
                    ? Loc.T($"시공 확인?\n(-부품 {pCost})", $"Confirm?\n(-{pCost} Pt)")
                    : Loc.T($"플랜트 Lv.{s.b3PlantLv + 1}\n(부품 {pCost})", $"Plant Lv.{s.b3PlantLv + 1}\n({pCost} Pt)"));
            UITheme.StyleButton(_b3UpgradeBtn, canB3Up, b3Armed ? UITheme.BtnAmber : UITheme.BtnPrimary, b3Armed ? UITheme.WarmAmber : UITheme.ColdCyan);

            var engRes = FacilitySystem.FindResident(s, s.b3EngineerId);
            bool engActive = FacilitySystem.IsEngineerActiveAtB3(s);
            string eTrustKo = engRes != null && engRes.id == s.namedEngId ? FacilitySystem.FormatTrustBadge(s.trustEng, true) : "";
            string eTrustEn = engRes != null && engRes.id == s.namedEngId ? FacilitySystem.FormatTrustBadge(s.trustEng, false) : "";
            _b3EngineerBtn.GetComponentInChildren<Text>().text = engRes == null
                ? Loc.T("B3 기술자:\n미배치", "B3 Engineer:\nNone")
                : Loc.T($"B3 기술자: {engRes.nameKo}{eTrustKo}\n" + (engActive ? "(-20%연료·수위-2%·시공-1부품)" : (engRes.isOnExpedition ? "(원정중)" : (engRes.injuryDaysLeft > 0 ? "(부상)" : "(피로)"))),
                        $"B3 Eng: {engRes.nameEn}{eTrustEn}\n" + (engActive ? "(-20%Fuel·-2%Water·-1Pt)" : (engRes.isOnExpedition ? "(Away)" : (engRes.injuryDaysLeft > 0 ? "(Injured)" : "(Fatigued)"))));
            UITheme.StyleButton(_b3EngineerBtn, true, UITheme.BtnNormal);

            bool canSpray = s.mist > 0 && s.contamination > 0.05f;
            _b3MistPurgeBtn.GetComponentInChildren<Text>().text = Loc.T(
                $"미스트 정화 (-1)\n포자 -20% (보유 {s.mist})",
                $"Mist Purge (-1)\nSpore -20% ({s.mist})");
            UITheme.StyleButton(_b3MistPurgeBtn, canSpray, UITheme.BtnSuccess, UITheme.SporeGreen);

            _pumpLbl.text = Loc.T("배수", "Pump");
            _ventLbl.text = Loc.T("환기", "Vent");
            _heatLbl.text = Loc.T("난방", "Heat");

            _suppressSliderEvents = true;
            _pumpSlider.value = s.pumpRatio;
            _ventSlider.value = s.ventRatio;
            _heatSlider.value = s.heatRatio;
            _suppressSliderEvents = false;
            RefreshB3ProjectionOnly();

            // B4 Floor
            int seatCap = ExpeditionSystem.GetMotorcarSeatCap(s.motorcarLv);
            int rngCap = ExpeditionSystem.GetMaxUnopenedRange(s.motorcarLv);
            _b4LeftInfoText.text = Loc.T(
                $"[B4 본선] 모터카 Lv.{s.motorcarLv} ({seatCap}인 / 최대 {rngCap}칸)",
                $"[B4 Main] Motorcar Lv.{s.motorcarLv} (Cap {seatCap} / Range {rngCap})");
            int mCost = FacilitySystem.GetUpgradeCost(s, s.motorcarLv, false);
            bool canMUp = s.motorcarLv < 3 && s.parts >= mCost;
            bool b4Armed = canMUp && _armedUpgradeKey == "b4_car";
            _b4UpgradeBtn.GetComponentInChildren<Text>().text = s.motorcarLv >= 3
                ? Loc.T("모터카 MAX", "Car MAX")
                : (b4Armed
                    ? Loc.T($"시공 확인?\n(-부품 {mCost})", $"Confirm?\n(-{mCost} Pt)")
                    : Loc.T($"모터카 Lv.{s.motorcarLv + 1} ({mCost} Pt)", $"Car Lv.{s.motorcarLv + 1} ({mCost} Pt)"));
            UITheme.StyleButton(_b4UpgradeBtn, canMUp, b4Armed ? UITheme.BtnAmber : UITheme.BtnPrimary, b4Armed ? UITheme.WarmAmber : UITheme.ColdCyan);

            _b4SlotABtn.GetComponentInChildren<Text>().text = $"[S1] {FacilitySystem.GetModuleName(s.moduleSlotA)}";
            _b4SlotBBtn.GetComponentInChildren<Text>().text = $"[S2] {FacilitySystem.GetModuleName(s.moduleSlotB)}";
            UITheme.StyleButton(_b4SlotABtn, s.unlockedModules.Count > 0, UITheme.BtnNormal);
            UITheme.StyleButton(_b4SlotBBtn, s.unlockedModules.Count > 0, UITheme.BtnNormal);

            int modCost = FacilitySystem.GetModuleCraftCost(s);
            foreach (var kv in _craftModuleBtns)
            {
                bool owned = s.unlockedModules.Contains(kv.Key);
                bool canCraft = FacilitySystem.CanCraftModule(s, kv.Key, out string lockKo, out string lockEn);
                string mName = FacilitySystem.GetModuleName(kv.Key);
                if (owned)
                {
                    kv.Value.GetComponentInChildren<Text>().text = $"✓ {mName}";
                    UITheme.StyleButton(kv.Value, false, UITheme.BtnSuccess, UITheme.SporeGreen);
                }
                else if (!string.IsNullOrEmpty(lockKo))
                {
                    kv.Value.GetComponentInChildren<Text>().text = Loc.T(lockKo, lockEn);
                    UITheme.StyleButton(kv.Value, false, UITheme.BtnNormal);
                }
                else
                {
                    bool modArmed = canCraft && _armedUpgradeKey == $"mod_{kv.Key}";
                    kv.Value.GetComponentInChildren<Text>().text = modArmed
                        ? Loc.T($"시공 확인?\n(-부품 {modCost})", $"Confirm?\n(-{modCost} Pt)")
                        : $"+ {mName} ({modCost} Pt)";
                    UITheme.StyleButton(kv.Value, canCraft, modArmed ? UITheme.BtnAmber : UITheme.BtnPrimary, modArmed ? UITheme.WarmAmber : UITheme.ColdCyan);
                }
            }

            bool hasPendingExp = s.pendingExpedition != null && s.pendingExpedition.active;
            bool canLaunchNow = s.phase == DayPhase.AfternoonExpedition && !s.expeditionDoneToday && !hasPendingExp && s.waterLevel < 70f;
            if (hasPendingExp)
                _b4OpenMapBtn.GetComponentInChildren<Text>().text = Loc.T($"원정 진행중\n({s.pendingExpedition.targetStationId}·익일복귀)", $"En Route\n({s.pendingExpedition.targetStationId}·Dawn)");
            else if (s.waterLevel >= 70f && s.phase == DayPhase.AfternoonExpedition)
                _b4OpenMapBtn.GetComponentInChildren<Text>().text = Loc.T("노선도 확인\n(70%+ 출격불가)", "Route Map\n(Flooded 70%+)");
            else if (canLaunchNow)
                _b4OpenMapBtn.GetComponentInChildren<Text>().text = Loc.T("5호선 노선도\n원정 출격", "Line 5 Route\nDispatch");
            else
                _b4OpenMapBtn.GetComponentInChildren<Text>().text = Loc.T("5호선 노선도 정찰", "Scout Line 5 Map");
            UITheme.StyleButton(_b4OpenMapBtn, true, canLaunchNow ? UITheme.BtnPurple : UITheme.BtnNormal, canLaunchNow ? UITheme.Line5Purple : UITheme.BorderLight);

            _b4RightInfoText.text = Loc.T(
                $"[B4 막장 보급선] 익일 00:00 반송: {s.pendingDeliveries.Count}건",
                $"[B4 Dead-End Track] 00:00 Due: {s.pendingDeliveries.Count}");

            bool canEnd = s.phase == DayPhase.AfternoonExpedition || s.phase == DayPhase.NightPlant;
            if (s.phase == DayPhase.AfternoonExpedition)
            {
                _b4EndDayBtn.GetComponentInChildren<Text>().text = (s.expeditionDoneToday || hasPendingExp)
                    ? Loc.T("야간 설비로 진행", "Proceed → Night Ops")
                    : Loc.T("원정 생략 -> 야간 설비로", "Skip Expedition → Night Ops");
                UITheme.StyleButton(_b4EndDayBtn, true, UITheme.BtnNormal);
            }
            else if (s.phase == DayPhase.NightPlant)
            {
                _b4EndDayBtn.GetComponentInChildren<Text>().text = Loc.T("하루 마감 -> 00:00 열차", "End Day → 00:00 Train");
                UITheme.StyleButton(_b4EndDayBtn, true, UITheme.BtnAmber, UITheme.WarmAmber);
            }
            else
            {
                _b4EndDayBtn.GetComponentInChildren<Text>().text = Loc.T("현재 단계 진행 중", "Standby");
                UITheme.StyleButton(_b4EndDayBtn, false, UITheme.BtnNormal);
            }

            // Sidebar (100% single language)
            _scadaHdr.text = Loc.T("[SCADA 자동 관제 로그]", "[SCADA CONTROL LOGS]");
            _radioHdr.text = Loc.T("[비상 단파 라디오]", "[EMERGENCY SHORTWAVE RADIO]");
            _chipHdr.text = Loc.T("[관제 프로토콜 칩]", "[CONTROL PROTOCOL CHIPS]");
            var scadaLines = new List<string>(s.scadaLogs.Count);
            for (int i = 0; i < s.scadaLogs.Count; i++)
                scadaLines.Add(FacilitySystem.FormatLogForCurrentLang(s.scadaLogs[i]));
            string joinedScada = string.Join("\n", scadaLines);
            if (scadaLines.Count > 0 && scadaLines[0] != _lastTopScadaLog)
            {
                _lastTopScadaLog = scadaLines[0];
                UIVisualPolish.AnimateTypewriter(_scadaLogText, joinedScada, scadaLines[0].Length);
            }
            else
            {
                _scadaLogText.text = joinedScada;
            }
            var radioLines = new List<string>(s.radioLogs.Count);
            for (int i = 0; i < s.radioLogs.Count; i++)
                radioLines.Add(FacilitySystem.FormatLogForCurrentLang(s.radioLogs[i]));
            _radioLogText.text = string.Join("\n", radioLines);
            var chipLines = new List<string>();
            if (s.unlockedChips.Count <= 4)
            {
                for (int i = 0; i < s.unlockedChips.Count; i++)
                {
                    var c = ContentDatabase.GetChip(s.unlockedChips[i]);
                    if (c != null) chipLines.Add($"• {(Loc.Current == GameLang.KO ? c.nameKo : c.nameEn)}: {(Loc.Current == GameLang.KO ? c.descKo : c.descEn)}");
                }
            }
            else
            {
                for (int i = 0; i < s.unlockedChips.Count; i += 2)
                {
                    var c1 = ContentDatabase.GetChip(s.unlockedChips[i]);
                    var c2 = (i + 1 < s.unlockedChips.Count) ? ContentDatabase.GetChip(s.unlockedChips[i + 1]) : null;
                    string n1 = c1 != null ? $"• {(Loc.Current == GameLang.KO ? c1.nameKo : c1.nameEn)}" : "";
                    string n2 = c2 != null ? $"   • {(Loc.Current == GameLang.KO ? c2.nameKo : c2.nameEn)}" : "";
                    chipLines.Add(n1 + n2);
                }
            }
            _chipsText.text = chipLines.Count > 0 ? string.Join("\n", chipLines) : Loc.T("없음 (자정 열차로 해금)", "None yet (Unlock via Midnight Train)");

            // Update Cross-Section Pixel Dioramas!
            _diorama.RefreshAll(s);

            // Modals visibility
            bool showExpRet = s.phase == DayPhase.ExpeditionReturn;
            bool expRetOpening = showExpRet && !_expReturnModal.activeSelf;
            _expReturnModal.SetActive(showExpRet);
            if (showExpRet)
            {
                if (expRetOpening) UIVisualPolish.AnimateModalPopIn(_expReturnBox);
                RefreshExpeditionReturnModal(s);
            }

            _policyModal.SetActive(s.phase == DayPhase.Day5PolicyChoice);
            if (s.phase == DayPhase.Day5PolicyChoice) RefreshPolicyModal();

            _escapeModal.SetActive(s.phase == DayPhase.EscapeChoice);
            if (s.phase == DayPhase.EscapeChoice) RefreshEscapeModal(s);

            _endModal.SetActive(s.phase == DayPhase.GameOver || s.phase == DayPhase.Victory);
            if (s.phase == DayPhase.GameOver || s.phase == DayPhase.Victory)
            {
                Color diffBg = _selectedNextDifficulty == GameDifficulty.Hardcore
                    ? UITheme.BtnDanger
                    : (_selectedNextDifficulty == GameDifficulty.Relief ? UITheme.BtnSuccess : UITheme.BtnNormal);
                Color? diffBorder = _selectedNextDifficulty == GameDifficulty.Hardcore
                    ? UITheme.AlertRed
                    : (_selectedNextDifficulty == GameDifficulty.Relief ? UITheme.SporeGreen : (Color?)null);

                _endTitleText.color = s.phase == DayPhase.Victory ? UITheme.SporeGreen : UITheme.AlertRed;
                _endTitleText.text = Loc.T(s.endTitleKo, s.endTitleEn);
                _endDescText.text = Loc.T(s.endDescKo, s.endDescEn);
                _endDiffBtn.GetComponentInChildren<Text>().text = Loc.T(
                    $"다음 런 난이도: {BalanceConfig.GetDifficultyLabel(_selectedNextDifficulty)}",
                    $"Next Difficulty: {BalanceConfig.GetDifficultyLabel(_selectedNextDifficulty)}");
                UITheme.StyleButton(_endDiffBtn, true, diffBg, diffBorder);
                _endTitleBtn.GetComponentInChildren<Text>().text = Loc.T("타이틀 화면", "Title Screen");
                UITheme.StyleButton(_endTitleBtn, true, UITheme.BtnNormal, UITheme.BorderLight);
                _endRestartBtn.GetComponentInChildren<Text>().text = Loc.T("새 런 시작", "Start New Run");
                UITheme.StyleButton(_endRestartBtn, true, UITheme.BtnPrimary, UITheme.ColdCyan);
            }

            if (s.phase == DayPhase.MorningGate && s.currentContactIndex < s.todayContacts.Count)
            {
                if (_quarantineModal.activeSelf) RefreshQuarantineModal(s);
            }
            else
            {
                _quarantineModal.SetActive(false);
            }

            bool showTrain = s.phase == DayPhase.MidnightTrain;
            bool trainOpening = showTrain && !_trainModal.activeSelf;
            _trainModal.SetActive(showTrain);
            if (showTrain)
            {
                if (trainOpening) UIVisualPolish.AnimateTrainSlideIn(_trainBox);
                RefreshMidnightTrainModal(s);
            }

            if (_routeModal.activeSelf) RefreshRouteMap();

            if (s.phase == DayPhase.GameOver || s.phase == DayPhase.Victory)
                _storyResultText = "";

            bool showJournal = s.pendingMorningJournal
                               && s.phase != DayPhase.GameOver
                               && s.phase != DayPhase.Victory
                               && s.phase != DayPhase.MidnightTrain
                               && s.phase != DayPhase.NightPlant
                               && (_titleScreen == null || !_titleScreen.activeSelf);
            bool journalOpening = showJournal && _journalModal != null && !_journalModal.activeSelf;
            if (_journalModal != null)
            {
                _journalModal.SetActive(showJournal);
                if (showJournal)
                {
                    if (journalOpening) UIVisualPolish.AnimateModalPopIn(_journalBox);
                    RefreshDailyJournalModal(s);
                }
            }

            bool canOverlayStory = !showJournal
                                   && (s.phase == DayPhase.MorningGate
                                       || s.phase == DayPhase.AfternoonExpedition
                                       || s.phase == DayPhase.NightPlant);
            bool hasActiveStory = canOverlayStory
                                  && (!string.IsNullOrEmpty(_storyResultText)
                                      || (!string.IsNullOrEmpty(s.activeStoryKnot) && StationStoryRunner.HasCompiledStory()));
            bool storyOpening = hasActiveStory && !_storyModal.activeSelf;
            _storyModal.SetActive(hasActiveStory);
            if (hasActiveStory)
            {
                UIVisualPolish.ApplyLine0Glitch(_storyBox.GetComponent<Image>(), s.activeStoryKnot == "INTERLUDE_LINE0_TRUTH");
                if (storyOpening) UIVisualPolish.AnimateModalPopIn(_storyBox);
                RefreshStoryModal(s);
            }
        }

        private void RefreshB3ProjectionOnly()
        {
            var s = _gm.State;
            if (s == null) return;
            int projFuel = FacilitySystem.CalcProjectedFuelCost(s);
            FacilitySystem.CalcNightGaugeDeltas(s, out float dW, out float dC, out float dD);

            _b3ProjectionText.color = projFuel > s.fuel ? UITheme.AlertRed : UITheme.TextLight;
            _b3ProjectionText.text = Loc.T(
                $"오늘 밤 예상: 경유 -{projFuel}L\n배수 {(s.pumpRatio * 100):0}% | 환기 {(s.ventRatio * 100):0}% | 난방 {(s.heatRatio * 100):0}%\n야간 변화: 수위 {dW:+0.0;-0.0;0}% / 포자 {dC:+0.0;-0.0;0}% / 불만 {dD:+0.0;-0.0;0}%",
                $"Tonight: Fuel -{projFuel}L\nPump {(s.pumpRatio * 100):0}% | Vent {(s.ventRatio * 100):0}% | Heat {(s.heatRatio * 100):0}%\nDeltas: Water {dW:+0.0;-0.0;0}% / Spore {dC:+0.0;-0.0;0}% / Unrest {dD:+0.0;-0.0;0}%");
        }
    }
}
