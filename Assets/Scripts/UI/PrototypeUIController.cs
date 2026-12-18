using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LastStation
{
    public class PrototypeUIController : MonoBehaviour
    {
        private GameManager _gm;
        private StationDioramaController _diorama;
        private bool _built;
        private bool _suppressSliderEvents;

        // 2-Click Reset Safety
        private bool _resetArmed;
        private float _resetConfirmTimer;

        // Top HUD
        private Text _hudDayPhaseText;
        private Text _hudTempText;
        private Text _hudResText;
        private Text _hudPopText;
        private Text _langBtnText;
        private Button _resetBtn;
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
        private Text _qTitleText;
        private Text _qDescText;
        private Text _qCargoText;
        private Text _qScanText;
        private Text _qBedsText;
        private Button _qBtnAdmit;
        private Button _qBtnQuarantine;
        private Button _qBtnSplit;
        private Button _qBtnReject;
        private Button _qBtnRaider;
        private Button _qBtnTradeAccept;
        private Button _qBtnTradeDecline;

        private GameObject _routeModal;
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
        private Button _mapLaunchBtn;

        private GameObject _expReturnModal;
        private Text _retHeaderText;
        private Text _retCrewText;
        private Text _retTitleText;
        private Text _retDescText;
        private Button _retSafeBtn;
        private Button _retPushBtn;
        private Button _retRetreatBtn;
        private Text _retSummaryText;
        private Button _retConfirmBtn;

        private GameObject _trainModal;
        private Text _trainHeaderText;
        private readonly List<Text> _invoiceTexts = new List<Text>();
        private readonly List<Button> _invoiceBtns = new List<Button>();
        private Button _trainNextDayBtn;

        private GameObject _policyModal;
        private Text _policyTitleText;
        private Button _policyEliteBtn;
        private Button _policyOpenBtn;

        private GameObject _escapeModal;
        private Text _escapeDescText;
        private Button _escapeEightBtn;
        private Button _escapeAllBtn;

        private GameObject _endModal;
        private Text _endTitleText;
        private Text _endDescText;
        private Button _endRestartBtn;

        public void Initialize(GameManager gm)
        {
            _gm = gm;
            if (!_built)
            {
                BuildUI();
                _built = true;
            }
            _gm.OnStateChanged -= Refresh;
            _gm.OnStateChanged += Refresh;
            Loc.OnLanguageChanged -= Refresh;
            Loc.OnLanguageChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_gm != null) _gm.OnStateChanged -= Refresh;
            Loc.OnLanguageChanged -= Refresh;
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
            BuildEndModal(root);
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
            UITheme.SetAnchors(wRt, 0.580f, 0.20f, 0.672f, 0.80f, 0f);
            _barWaterFill = UITheme.CreateFilledBar(wRt, "Fill", UITheme.Hex("#0E131A"), UITheme.FloodBlue, out _barWaterText);

            var cRt = new GameObject("ContamBar", typeof(RectTransform)).GetComponent<RectTransform>();
            cRt.SetParent(hud, false);
            UITheme.SetAnchors(cRt, 0.679f, 0.20f, 0.771f, 0.80f, 0f);
            _barContamFill = UITheme.CreateFilledBar(cRt, "Fill", UITheme.Hex("#0E131A"), UITheme.Hex("#65A30D"), out _barContamText);

            var dRt = new GameObject("DiscBar", typeof(RectTransform)).GetComponent<RectTransform>();
            dRt.SetParent(hud, false);
            UITheme.SetAnchors(dRt, 0.778f, 0.20f, 0.870f, 0.80f, 0f);
            _barDiscFill = UITheme.CreateFilledBar(dRt, "Fill", UITheme.Hex("#0E131A"), UITheme.AlertRed, out _barDiscText);

            var langBtn = UITheme.CreateButton(hud, "LangBtn", "EN", UITheme.BtnNormal, 14);
            UITheme.SetAnchors(langBtn.GetComponent<RectTransform>(), 0.878f, 0.20f, 0.930f, 0.80f, 0f);
            _langBtnText = langBtn.GetComponentInChildren<Text>();
            langBtn.onClick.AddListener(() => Loc.Toggle());

            _resetBtn = UITheme.CreateButton(hud, "NewRunBtn", "", UITheme.BtnNormal, 13);
            UITheme.SetAnchors(_resetBtn.GetComponent<RectTransform>(), 0.935f, 0.20f, 0.992f, 0.80f, 0f);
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
                    _resetArmed = false;
                    SaveSystem.DeleteSave();
                    _gm.StartNewRun();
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
                if (FacilitySystem.TryUpgradeB1Door(_gm.State)) _gm.NotifyChanged();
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
                        _quarantineModal.SetActive(true);
                    else
                        _gm.FinishMorningAndGoAfternoon();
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
                if (FacilitySystem.TryUpgradeB3Plant(_gm.State)) _gm.NotifyChanged();
            });

            _b3EngineerBtn = UITheme.CreateButton(b3, "AssignEngineer", "", UITheme.BtnNormal, 12);
            UITheme.SetAnchors(_b3EngineerBtn.GetComponent<RectTransform>(), 0.153f, 0.06f, 0.288f, 0.45f, 2f);
            _b3EngineerBtn.onClick.AddListener(() => _gm.CycleFloorSpecialist(3));

            _b3MistPurgeBtn = UITheme.CreateButton(b3, "SprayMistBtn", "", UITheme.BtnSuccess, 12);
            UITheme.SetAnchors(_b3MistPurgeBtn.GetComponent<RectTransform>(), 0.293f, 0.06f, 0.430f, 0.45f, 2f);
            _b3MistPurgeBtn.onClick.AddListener(() => _gm.TrySprayStationMist());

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
                if (FacilitySystem.TryUpgradeMotorcar(_gm.State)) _gm.NotifyChanged();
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
                btn.onClick.AddListener(() => _gm.TryCraftModule(m));
                _craftModuleBtns[m] = btn;
            }

            _b4OpenMapBtn = UITheme.CreateButton(b4, "OpenMap", "", UITheme.BtnPurple, 14);
            UITheme.SetAnchors(_b4OpenMapBtn.GetComponent<RectTransform>(), 0.55f, 0.12f, 0.72f, 0.88f, 4f);
            _b4OpenMapBtn.onClick.AddListener(() =>
            {
                EnsureDefaultCrewSelection();
                _routeModal.SetActive(true);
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
            _scadaLogText = UITheme.CreateText(side, "ScadaLogs", "", 13, TextAnchor.UpperLeft, UITheme.TextLight);
            UITheme.SetAnchors(_scadaLogText.rectTransform, 0.03f, 0.44f, 0.97f, 0.93f);

            _radioHdr = UITheme.CreateText(side, "RadioHdr", "", 15, TextAnchor.MiddleLeft, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_radioHdr.rectTransform, 0.03f, 0.37f, 0.97f, 0.42f);
            _radioLogText = UITheme.CreateText(side, "RadioLogs", "", 13, TextAnchor.UpperLeft, UITheme.TextMuted);
            UITheme.SetAnchors(_radioLogText.rectTransform, 0.03f, 0.20f, 0.97f, 0.36f);

            _chipHdr = UITheme.CreateText(side, "ChipHdr", "", 15, TextAnchor.MiddleLeft, UITheme.SporeGreen, FontStyle.Bold);
            UITheme.SetAnchors(_chipHdr.rectTransform, 0.03f, 0.14f, 0.97f, 0.19f);
            _chipsText = UITheme.CreateText(side, "Chips", "", 13, TextAnchor.UpperLeft, UITheme.TextLight);
            UITheme.SetAnchors(_chipsText.rectTransform, 0.03f, 0.02f, 0.97f, 0.13f);
        }

        private void BuildQuarantineModal(RectTransform root)
        {
            _quarantineModal = UITheme.CreatePanel(root, "QuarantineModal", new Color(0f, 0f, 0f, 0.80f)).gameObject;
            UITheme.SetAnchors(_quarantineModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);

            var box = UITheme.CreatePanel(_quarantineModal.transform, "Box", UITheme.PanelSlate, true);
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
            UITheme.SetAnchors(_qBedsText.rectTransform, 0.38f, 0.26f, 0.97f, 0.35f);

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

            _qBtnRaider = UITheme.CreateButton(box, "BtnRaider", "", UITheme.BtnDanger, 16);
            UITheme.SetAnchors(_qBtnRaider.GetComponent<RectTransform>(), 0.25f, 0.05f, 0.75f, 0.23f, 4f);
            _qBtnRaider.onClick.AddListener(() =>
            {
                var c = _gm.State.todayContacts[_gm.State.currentContactIndex];
                QuarantineSystem.ResolveRaider(_gm.State, c);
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

        private static Vector2 MapPosToArea(Vector2 raw)
        {
            return new Vector2(raw.x, 0.50f + (raw.y - 0.50f) * 0.90f);
        }

        private void BuildRouteMapModal(RectTransform root)
        {
            _routeModal = UITheme.CreatePanel(root, "RouteMapModal", new Color(0f, 0f, 0f, 0.86f)).gameObject;
            UITheme.SetAnchors(_routeModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);

            var box = UITheme.CreatePanel(_routeModal.transform, "Box", UITheme.PanelDark, true);
            UITheme.SetAnchors(box, 0.03f, 0.04f, 0.97f, 0.96f);
            UITheme.GetOrAddBorder(box, UITheme.Line5Purple, 2f);

            _mapHeaderText = UITheme.CreateText(box, "Header", "", 19, TextAnchor.MiddleLeft, UITheme.Line5Purple, FontStyle.Bold);
            UITheme.SetAnchors(_mapHeaderText.rectTransform, 0.02f, 0.92f, 0.84f, 0.98f);

            _mapCloseBtn = UITheme.CreateButton(box, "CloseBtn", "", UITheme.BtnNormal, 15);
            UITheme.SetAnchors(_mapCloseBtn.GetComponent<RectTransform>(), 0.87f, 0.92f, 0.98f, 0.98f, 4f);
            _mapCloseBtn.onClick.AddListener(() => _routeModal.SetActive(false));

            _mapArea = UITheme.CreatePanel(box, "MapArea", UITheme.BgConcrete, true);
            UITheme.SetAnchors(_mapArea, 0.02f, 0.42f, 0.98f, 0.90f);
            UITheme.GetOrAddBorder(_mapArea, UITheme.BorderLight, 1.5f);

            _mapWestText = UITheme.CreateText(_mapArea, "WestLbl", "", 13, TextAnchor.MiddleLeft, UITheme.ColdCyan, FontStyle.Bold);
            UITheme.SetAnchors(_mapWestText.rectTransform, 0.015f, 0.925f, 0.49f, 0.99f);

            _mapEastText = UITheme.CreateText(_mapArea, "EastLbl", "", 13, TextAnchor.MiddleRight, UITheme.SporeGreen, FontStyle.Bold);
            UITheme.SetAnchors(_mapEastText.rectTransform, 0.51f, 0.925f, 0.985f, 0.99f);

            _mapLegendText = UITheme.CreateText(_mapArea, "LegendLbl", "", 12, TextAnchor.MiddleCenter, UITheme.TextMuted, FontStyle.Normal);
            UITheme.SetAnchors(_mapLegendText.rectTransform, 0.015f, 0.01f, 0.985f, 0.08f);

            BuildMapTrackLines();
            BuildMapStationNodes();

            // Bottom Left: Crew Selection & Equipment Loadout Slots
            var crewPanel = UITheme.CreatePanel(box, "CrewPanel", UITheme.PanelSlate, true);
            UITheme.SetAnchors(crewPanel, 0.02f, 0.03f, 0.48f, 0.40f);
            UITheme.GetOrAddBorder(crewPanel, UITheme.BorderLight, 1f);

            _crewHdrText = UITheme.CreateText(crewPanel, "CrewHdr", "", 15, TextAnchor.MiddleLeft, UITheme.ColdCyan, FontStyle.Bold);
            UITheme.SetAnchors(_crewHdrText.rectTransform, 0.02f, 0.85f, 0.98f, 0.97f);

            _crewListRoot = new GameObject("CrewList", typeof(RectTransform)).GetComponent<RectTransform>();
            _crewListRoot.SetParent(crewPanel, false);
            UITheme.SetAnchors(_crewListRoot, 0.02f, 0.31f, 0.98f, 0.84f);

            _mapLoadoutHdrText = UITheme.CreateText(crewPanel, "LoadoutHdr", "", 13, TextAnchor.MiddleLeft, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_mapLoadoutHdrText.rectTransform, 0.02f, 0.20f, 0.98f, 0.29f);

            _mapSlotABtn = UITheme.CreateButton(crewPanel, "MapSlotA", "", UITheme.BtnNormal, 13);
            UITheme.SetAnchors(_mapSlotABtn.GetComponent<RectTransform>(), 0.02f, 0.04f, 0.49f, 0.19f, 2f);
            _mapSlotABtn.onClick.AddListener(() => _gm.CycleEquippedModule(0));

            _mapSlotBBtn = UITheme.CreateButton(crewPanel, "MapSlotB", "", UITheme.BtnNormal, 13);
            UITheme.SetAnchors(_mapSlotBBtn.GetComponent<RectTransform>(), 0.51f, 0.04f, 0.98f, 0.19f, 2f);
            _mapSlotBBtn.onClick.AddListener(() => _gm.CycleEquippedModule(1));

            // Bottom Right: Selected Station Detail & Dispatch Button
            var infoPanel = UITheme.CreatePanel(box, "InfoPanel", UITheme.PanelSlate, true);
            UITheme.SetAnchors(infoPanel, 0.50f, 0.03f, 0.98f, 0.40f);
            UITheme.GetOrAddBorder(infoPanel, UITheme.BorderLight, 1f);

            _mapDetailText = UITheme.CreateText(infoPanel, "Detail", "", 15, TextAnchor.UpperLeft, UITheme.TextLight);
            UITheme.SetAnchors(_mapDetailText.rectTransform, 0.03f, 0.25f, 0.97f, 0.94f);

            _mapLaunchBtn = UITheme.CreateButton(infoPanel, "LaunchBtn", "", UITheme.BtnPurple, 16);
            UITheme.SetAnchors(_mapLaunchBtn.GetComponent<RectTransform>(), 0.03f, 0.04f, 0.97f, 0.23f, 4f);
            _mapLaunchBtn.onClick.AddListener(OnLaunchExpeditionClick);

            _routeModal.SetActive(false);
        }

        private void BuildExpeditionReturnModal(RectTransform root)
        {
            _expReturnModal = UITheme.CreatePanel(root, "ExpeditionReturnModal", new Color(0f, 0f, 0f, 0.85f)).gameObject;
            UITheme.SetAnchors(_expReturnModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);

            var box = UITheme.CreatePanel(_expReturnModal.transform, "Box", UITheme.PanelDark, true);
            UITheme.SetAnchors(box, 0.20f, 0.16f, 0.80f, 0.84f);
            UITheme.GetOrAddBorder(box, UITheme.Line5Purple, 2f);

            _retHeaderText = UITheme.CreateText(box, "Header", "", 21, TextAnchor.MiddleLeft, UITheme.Line5Purple, FontStyle.Bold);
            UITheme.SetAnchors(_retHeaderText.rectTransform, 0.04f, 0.86f, 0.96f, 0.96f);

            _retCrewText = UITheme.CreateText(box, "Crew", "", 15, TextAnchor.MiddleLeft, UITheme.ColdCyan);
            UITheme.SetAnchors(_retCrewText.rectTransform, 0.04f, 0.77f, 0.96f, 0.85f);

            _retTitleText = UITheme.CreateText(box, "EvtTitle", "", 19, TextAnchor.MiddleLeft, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_retTitleText.rectTransform, 0.04f, 0.65f, 0.96f, 0.76f);

            _retDescText = UITheme.CreateText(box, "EvtDesc", "", 16, TextAnchor.UpperLeft, UITheme.TextLight);
            UITheme.SetAnchors(_retDescText.rectTransform, 0.04f, 0.49f, 0.96f, 0.64f);

            _retSafeBtn = UITheme.CreateButton(box, "SafeBtn", "", UITheme.BtnPrimary, 15);
            UITheme.SetAnchors(_retSafeBtn.GetComponent<RectTransform>(), 0.04f, 0.34f, 0.96f, 0.47f, 3f);
            _retSafeBtn.onClick.AddListener(() => _gm.ResolveDawnExpeditionChoice(0));

            _retPushBtn = UITheme.CreateButton(box, "PushBtn", "", UITheme.BtnDanger, 15);
            UITheme.SetAnchors(_retPushBtn.GetComponent<RectTransform>(), 0.04f, 0.19f, 0.96f, 0.32f, 3f);
            _retPushBtn.onClick.AddListener(() => _gm.ResolveDawnExpeditionChoice(1));

            _retRetreatBtn = UITheme.CreateButton(box, "RetreatBtn", "", UITheme.BtnNormal, 15);
            UITheme.SetAnchors(_retRetreatBtn.GetComponent<RectTransform>(), 0.04f, 0.04f, 0.96f, 0.17f, 3f);
            _retRetreatBtn.onClick.AddListener(() => _gm.ResolveDawnExpeditionChoice(2));

            _retSummaryText = UITheme.CreateText(box, "Summary", "", 18, TextAnchor.MiddleLeft, UITheme.SporeGreen);
            UITheme.SetAnchors(_retSummaryText.rectTransform, 0.04f, 0.25f, 0.96f, 0.74f);

            _retConfirmBtn = UITheme.CreateButton(box, "ConfirmBtn", "", UITheme.BtnPrimary, 17);
            UITheme.SetAnchors(_retConfirmBtn.GetComponent<RectTransform>(), 0.15f, 0.05f, 0.85f, 0.20f, 4f);
            _retConfirmBtn.onClick.AddListener(() => _gm.CompleteExpeditionReturn());

            _expReturnModal.SetActive(false);
        }

        private void BuildMapTrackLines()
        {
            string[] mainOrder = { "512", "513", "514", "515", "516", "517", "518", "519", "520", "521", "521-X", "522", "523", "524", "525", "526", "527", "528" };
            for (int i = 0; i < mainOrder.Length - 1; i++)
            {
                var a = ContentDatabase.GetStation(mainOrder[i]);
                var b = ContentDatabase.GetStation(mainOrder[i + 1]);
                if (a == null || b == null) continue;

                Color col = (mainOrder[i] == "527") ? UITheme.FloodBlue : UITheme.Line5Purple;
                bool verticalFirst = (mainOrder[i] == "518");
                CreateTrackConnection(MapPosToArea(a.mapPos), MapPosToArea(b.mapPos), col, verticalFirst);
            }
            var s518 = ContentDatabase.GetStation("518");
            var s234 = ContentDatabase.GetStation("234-3");
            if (s518 != null && s234 != null)
            {
                CreateTrackConnection(MapPosToArea(s518.mapPos), MapPosToArea(s234.mapPos), UITheme.BtnSuccess, false);
            }
        }

        private void CreateTrackConnection(Vector2 posA, Vector2 posB, Color col, bool verticalFirst)
        {
            bool sameY = Mathf.Abs(posA.y - posB.y) < 0.01f;
            bool sameX = Mathf.Abs(posA.x - posB.x) < 0.01f;

            if (sameY || sameX)
            {
                CreateAxisTrackBar(posA, posB, col);
                return;
            }

            Vector2 corner = verticalFirst ? new Vector2(posA.x, posB.y) : new Vector2(posB.x, posA.y);
            CreateAxisTrackBar(posA, corner, col);
            CreateAxisTrackBar(corner, posB, col);
        }

        private void CreateAxisTrackBar(Vector2 p1, Vector2 p2, Color col)
        {
            var go = new GameObject("TrackLine", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(_mapArea, false);
            var img = go.GetComponent<Image>();
            img.sprite = UITheme.WhiteSprite;
            img.color = col;
            img.raycastTarget = false;
            var rt = go.GetComponent<RectTransform>();

            float minX = Mathf.Min(p1.x, p2.x);
            float maxX = Mathf.Max(p1.x, p2.x);
            float minY = Mathf.Min(p1.y, p2.y);
            float maxY = Mathf.Max(p1.y, p2.y);

            if (Mathf.Abs(p1.y - p2.y) < 0.01f)
            {
                rt.anchorMin = new Vector2(minX - 0.002f, p1.y - 0.009f);
                rt.anchorMax = new Vector2(maxX + 0.002f, p1.y + 0.009f);
            }
            else
            {
                rt.anchorMin = new Vector2(p1.x - 0.0025f, minY - 0.009f);
                rt.anchorMax = new Vector2(p1.x + 0.0025f, maxY + 0.009f);
            }
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private void BuildMapStationNodes()
        {
            foreach (var so in ContentDatabase.Stations)
            {
                string id = so.stationId;
                var btn = UITheme.CreateButton(_mapArea, $"Node_{id}", id, UITheme.PanelSlate, 12);
                var rt = btn.GetComponent<RectTransform>();
                Vector2 mPos = MapPosToArea(so.mapPos);
                rt.anchorMin = mPos;
                rt.anchorMax = mPos;
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(130f, 60f);

                btn.onClick.AddListener(() =>
                {
                    _selectedStationId = id;
                    RefreshRouteMap();
                });

                _stationBtns[id] = btn;
                _stationBtnLabels[id] = btn.GetComponentInChildren<Text>();
                _stationBorders[id] = UITheme.GetOrAddBorder(btn.transform, UITheme.BorderLight, 2.5f);
            }
        }

        private void EnsureDefaultCrewSelection()
        {
            _selectedCrewIds.Clear();
            var s = _gm.State;
            if (s == null) return;
            int cap = ExpeditionSystem.GetMotorcarSeatCap(s.motorcarLv);
            for (int i = 0; i < s.residents.Count && _selectedCrewIds.Count < cap; i++)
            {
                var r = s.residents[i];
                if (!r.isCommander && !r.isQuarantined && !r.isFatigued && !r.isConfirmedInfected && !r.isOnExpedition)
                    _selectedCrewIds.Add(r.id);
            }
        }

        private void OnLaunchExpeditionClick()
        {
            var s = _gm.State;
            if (s == null || _selectedCrewIds.Count == 0) return;
            if (_gm.LaunchExpedition(_selectedStationId, _selectedCrewIds))
            {
                _routeModal.SetActive(false);
            }
        }

        private void BuildMidnightTrainModal(RectTransform root)
        {
            _trainModal = UITheme.CreatePanel(root, "MidnightTrainModal", new Color(0f, 0f, 0f, 0.82f)).gameObject;
            UITheme.SetAnchors(_trainModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);

            var box = UITheme.CreatePanel(_trainModal.transform, "Box", UITheme.PanelDark, true);
            UITheme.SetAnchors(box, 0.16f, 0.16f, 0.84f, 0.84f);
            UITheme.GetOrAddBorder(box, UITheme.WarmAmber, 2f);

            _trainHeaderText = UITheme.CreateText(box, "Header", "", 20, TextAnchor.UpperLeft, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_trainHeaderText.rectTransform, 0.03f, 0.78f, 0.97f, 0.95f);

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                float xMin = 0.03f + i * 0.32f;
                var card = UITheme.CreatePanel(box, $"Invoice_{i}", UITheme.PanelSlate, true);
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

        private void BuildEndModal(RectTransform root)
        {
            _endModal = UITheme.CreatePanel(root, "EndModal", new Color(0f, 0f, 0f, 0.90f)).gameObject;
            UITheme.SetAnchors(_endModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);

            var box = UITheme.CreatePanel(_endModal.transform, "Box", UITheme.PanelDark, true);
            UITheme.SetAnchors(box, 0.22f, 0.25f, 0.78f, 0.75f);
            UITheme.GetOrAddBorder(box, UITheme.WarmAmber, 2f);

            _endTitleText = UITheme.CreateText(box, "Title", "", 28, TextAnchor.MiddleCenter, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_endTitleText.rectTransform, 0.05f, 0.65f, 0.95f, 0.90f);

            _endDescText = UITheme.CreateText(box, "Desc", "", 18, TextAnchor.MiddleCenter, UITheme.TextLight);
            UITheme.SetAnchors(_endDescText.rectTransform, 0.06f, 0.30f, 0.94f, 0.62f);

            _endRestartBtn = UITheme.CreateButton(box, "RestartBtn", "", UITheme.BtnPrimary, 18);
            UITheme.SetAnchors(_endRestartBtn.GetComponent<RectTransform>(), 0.25f, 0.08f, 0.75f, 0.24f, 4f);
            _endRestartBtn.onClick.AddListener(() =>
            {
                SaveSystem.DeleteSave();
                _gm.StartNewRun();
            });

            _endModal.SetActive(false);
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
            if (_gm == null || _gm.State == null) return;
            var s = _gm.State;

            // Top HUD
            int temp = FacilitySystem.GetSurfaceTemp(s);
            string phaseStr = GetPhaseLabel(s.phase);
            _hudDayPhaseText.text = $"DAY {s.day}  |  {phaseStr}";
            _hudTempText.color = temp <= -70 ? UITheme.AlertRed : UITheme.ColdCyan;
            _hudTempText.text = Loc.T($"지상 기온: {temp}°C", $"Surface: {temp}C") +
                                (s.activeCrisis != CrisisType.None ? $"  [{s.activeCrisis}]" : "");

            _hudResText.text = Loc.T(
                $"경유: {s.fuel:N0}L   식량: {s.food}   항진균제: {s.meds}   부품: {s.parts}   제독미스트: {s.mist}",
                $"Fuel: {s.fuel:N0}L   Food: {s.food}   Meds: {s.meds}   Parts: {s.parts}   Mist: {s.mist}");

            int cap = FacilitySystem.GetRecommendedCap(s);
            _hudPopText.color = s.residents.Count > cap ? UITheme.AlertRed : UITheme.WarmAmber;
            _hudPopText.text = Loc.T(
                $"인원: {s.residents.Count} / {cap} (권장)   일일 식량소모: {FacilitySystem.CalcDailyFoodNeed(s)}",
                $"Pop: {s.residents.Count} / {cap} (Rec)   Daily Food: {FacilitySystem.CalcDailyFoodNeed(s)}");

            UITheme.SetBarValue(_barWaterFill, s.waterLevel / 100f);
            _barWaterText.text = Loc.T($"수위 {s.waterLevel:0}%", $"Water {s.waterLevel:0}%");
            UITheme.SetBarValue(_barContamFill, s.contamination / 100f);
            _barContamText.text = Loc.T($"포자 {s.contamination:0}%", $"Spore {s.contamination:0}%");
            UITheme.SetBarValue(_barDiscFill, s.discontent / 100f);
            _barDiscText.text = Loc.T($"불만 {s.discontent:0}%", $"Disc {s.discontent:0}%");

            _langBtnText.text = Loc.Current == GameLang.KO ? "EN" : "한국어";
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
                $"[B1 Gate & Scan] Blast Door Lv.{s.b1DoorLv} | Def: {defPower}\nPending Contacts: {Mathf.Max(0, s.todayContacts.Count - s.currentContactIndex)}");
            int dCost = FacilitySystem.GetUpgradeCost(s.b1DoorLv, true);
            bool canB1Up = s.b1DoorLv < 3 && s.parts >= dCost;
            _b1UpgradeBtn.GetComponentInChildren<Text>().text = s.b1DoorLv >= 3
                ? Loc.T("셔터 MAX", "Door MAX")
                : Loc.T($"셔터 Lv.{s.b1DoorLv + 1} (부품 {dCost})", $"Door Lv.{s.b1DoorLv + 1} ({dCost}P)");
            UITheme.StyleButton(_b1UpgradeBtn, canB1Up, UITheme.BtnPrimary, UITheme.ColdCyan);

            _b1GuardBtn.GetComponentInChildren<Text>().text = gRes == null
                ? Loc.T("B1 경호원: 미배치", "B1 Guard: None")
                : Loc.T($"B1 경호원: {gRes.nameKo}" + (gActive ? "" : (gRes.isOnExpedition ? " (원정중)" : " (피로)")),
                        $"B1 Guard: {gRes.nameEn}" + (gActive ? "" : (gRes.isOnExpedition ? " (Away)" : " (Fatigued)")));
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
                _b1PrimaryActionBtn.GetComponentInChildren<Text>().text = Loc.T("오전 관문 종료됨", "Morning Closed");
                UITheme.StyleButton(_b1PrimaryActionBtn, false, UITheme.BtnPrimary);
            }

            // B2 Floor
            string polStr = s.policy == B2Policy.None ? Loc.T("미결정(Day5)", "Pending(D5)")
                : (s.policy == B2Policy.StrictElite ? Loc.T("엄격 정예", "Strict Elite") : Loc.T("자치 배급", "Open Ration"));
            int usedBeds = FacilitySystem.GetOccupiedInfirmaryBeds(s);
            int maxBeds = FacilitySystem.GetMaxInfirmaryBeds(s);
            var docRes = FacilitySystem.FindResident(s, s.b2DoctorId);
            bool docActive = FacilitySystem.IsDoctorActiveAtB2(s);

            _b2InfoText.text = Loc.T(
                $"[B2 거주·의무층] 방침: {polStr} | 음압 병상: {usedBeds}/{maxBeds}" + (docActive ? " (전담의사 자연치유 가동)" : " (격리 시 확산 0%)"),
                $"[B2 Living & Med] Policy: {polStr} | Beds: {usedBeds}/{maxBeds}" + (docActive ? " (Doctor Natural Heal)" : " (Beds block 100% leak)"));

            _b2DoctorBtn.GetComponentInChildren<Text>().text = docRes == null
                ? Loc.T("B2 의사: 미배치", "B2 Doctor: None")
                : Loc.T($"B2 의사: {docRes.nameKo}" + (docActive ? " (+1병상·자연치유)" : (docRes.isOnExpedition ? " (원정중)" : " (피로)")),
                        $"B2 Doctor: {docRes.nameEn}" + (docActive ? " (+1Bed/Heal)" : (docRes.isOnExpedition ? " (Away)" : " (Fatigued)")));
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
                    if (r.isQuarantined || r.isConfirmedInfected)
                    {
                        hasMedsTarget = true;
                        if (!r.isCommander) hasBanishTarget = true;
                    }
                }
            }

            bool canIso = hasUnisolatedSick && usedBeds < maxBeds;
            _b2IsolateBtn.GetComponentInChildren<Text>().text = usedBeds >= maxBeds && hasUnisolatedSick
                ? Loc.T("병상 격리 수용 (병상 만원)", "Isolate in Bed (Full)")
                : Loc.T("병상 격리 수용 (약 소모 0)", "Isolate in Bed (0 Meds)");
            UITheme.StyleButton(_b2IsolateBtn, canIso, UITheme.BtnPrimary, UITheme.ColdCyan);

            bool canMeds = hasMedsTarget && s.meds > 0;
            _b2TreatBtn.GetComponentInChildren<Text>().text = Loc.T($"항진균제 즉시완치 (보유 {s.meds})", $"Instant Cure (-1 Meds / {s.meds})");
            UITheme.StyleButton(_b2TreatBtn, canMeds, UITheme.BtnSuccess, UITheme.SporeGreen);

            _b2BanishBtn.GetComponentInChildren<Text>().text = Loc.T("감염·격리자 추방 (약 0 / 불만+12)", "Banish Sick (0 Meds / +12% Disc)");
            UITheme.StyleButton(_b2BanishBtn, hasBanishTarget, UITheme.BtnDanger, UITheme.AlertRed);

            // B3 Floor
            float gridPct = (1f - FacilitySystem.GetGridMultiplier(s)) * 100f;
            _b3InfoText.text = Loc.T(
                $"[B3 플랜트층] 설비 Lv.{s.b3PlantLv} | 송전 절감: -{gridPct:0}%",
                $"[B3 Plant] Facility Lv.{s.b3PlantLv} | Grid Save: -{gridPct:0}%");
            int pCost = FacilitySystem.GetUpgradeCost(s.b3PlantLv, false);
            bool canB3Up = s.b3PlantLv < 3 && s.parts >= pCost;
            _b3UpgradeBtn.GetComponentInChildren<Text>().text = s.b3PlantLv >= 3
                ? Loc.T("플랜트 MAX", "Plant MAX")
                : Loc.T($"플랜트 Lv.{s.b3PlantLv + 1}\n(부품 {pCost})", $"Plant Lv.{s.b3PlantLv + 1}\n({pCost}P)");
            UITheme.StyleButton(_b3UpgradeBtn, canB3Up, UITheme.BtnPrimary, UITheme.ColdCyan);

            var engRes = FacilitySystem.FindResident(s, s.b3EngineerId);
            bool engActive = FacilitySystem.IsEngineerActiveAtB3(s);
            _b3EngineerBtn.GetComponentInChildren<Text>().text = engRes == null
                ? Loc.T("B3 기술자:\n미배치", "B3 Engineer:\nNone")
                : Loc.T($"B3 기술자: {engRes.nameKo}\n" + (engActive ? "(-15% 연료)" : (engRes.isOnExpedition ? "(원정중)" : "(피로)")),
                        $"B3 Eng: {engRes.nameEn}\n" + (engActive ? "(-15% Fuel)" : (engRes.isOnExpedition ? "(Away)" : "(Fatigued)")));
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
                $"[B4 Main] Motorcar Lv.{s.motorcarLv} ({seatCap}p / Range {rngCap})");
            int mCost = FacilitySystem.GetUpgradeCost(s.motorcarLv, false);
            bool canMUp = s.motorcarLv < 3 && s.parts >= mCost;
            _b4UpgradeBtn.GetComponentInChildren<Text>().text = s.motorcarLv >= 3
                ? Loc.T("모터카 MAX", "Car MAX")
                : Loc.T($"모터카 Lv.{s.motorcarLv + 1} ({mCost}P)", $"Car Lv.{s.motorcarLv + 1} ({mCost}P)");
            UITheme.StyleButton(_b4UpgradeBtn, canMUp, UITheme.BtnPrimary, UITheme.ColdCyan);

            _b4SlotABtn.GetComponentInChildren<Text>().text = $"[S1] {FacilitySystem.GetModuleName(s.moduleSlotA)}";
            _b4SlotBBtn.GetComponentInChildren<Text>().text = $"[S2] {FacilitySystem.GetModuleName(s.moduleSlotB)}";
            UITheme.StyleButton(_b4SlotABtn, s.unlockedModules.Count > 0, UITheme.BtnNormal);
            UITheme.StyleButton(_b4SlotBBtn, s.unlockedModules.Count > 0, UITheme.BtnNormal);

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
                    kv.Value.GetComponentInChildren<Text>().text = $"+ {mName}(4P)";
                    UITheme.StyleButton(kv.Value, canCraft, UITheme.BtnPrimary, UITheme.ColdCyan);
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
                    ? Loc.T("야간 설비로 진행", "Proceed -> Night Plant")
                    : Loc.T("원정 생략 -> 야간 설비로", "Skip Exp -> Night Plant");
                UITheme.StyleButton(_b4EndDayBtn, true, UITheme.BtnNormal);
            }
            else if (s.phase == DayPhase.NightPlant)
            {
                _b4EndDayBtn.GetComponentInChildren<Text>().text = Loc.T("하루 마감 -> 00:00 열차", "End Day -> 00:00 Train");
                UITheme.StyleButton(_b4EndDayBtn, true, UITheme.BtnAmber, UITheme.WarmAmber);
            }
            else
            {
                _b4EndDayBtn.GetComponentInChildren<Text>().text = Loc.T("현재 단계 진행 중", "Wait Phase");
                UITheme.StyleButton(_b4EndDayBtn, false, UITheme.BtnNormal);
            }

            // Sidebar (100% single language)
            _scadaHdr.text = Loc.T("[SCADA 자동 관제 로그]", "[SCADA CONTROL LOGS]");
            _radioHdr.text = Loc.T("[비상 단파 라디오]", "[EMERGENCY SHORTWAVE RADIO]");
            _chipHdr.text = Loc.T("[관제 프로토콜 칩]", "[CONTROL PROTOCOL CHIPS]");
            _scadaLogText.text = string.Join("\n", s.scadaLogs);
            _radioLogText.text = string.Join("\n", s.radioLogs);
            var chipNames = new List<string>();
            for (int i = 0; i < s.unlockedChips.Count; i++)
            {
                var c = ContentDatabase.GetChip(s.unlockedChips[i]);
                if (c != null) chipNames.Add($"• {(Loc.Current == GameLang.KO ? c.nameKo : c.nameEn)}: {(Loc.Current == GameLang.KO ? c.descKo : c.descEn)}");
            }
            _chipsText.text = chipNames.Count > 0 ? string.Join("\n", chipNames) : Loc.T("없음 (자정 열차로 해금)", "None yet (Unlock via Midnight Train)");

            // Update Cross-Section Pixel Dioramas!
            _diorama.RefreshAll(s);

            // Modals visibility
            _expReturnModal.SetActive(s.phase == DayPhase.ExpeditionReturn);
            if (s.phase == DayPhase.ExpeditionReturn) RefreshExpeditionReturnModal(s);

            _policyModal.SetActive(s.phase == DayPhase.Day5PolicyChoice);
            if (s.phase == DayPhase.Day5PolicyChoice) RefreshPolicyModal();

            _escapeModal.SetActive(s.phase == DayPhase.EscapeChoice);
            if (s.phase == DayPhase.EscapeChoice) RefreshEscapeModal(s);

            _endModal.SetActive(s.phase == DayPhase.GameOver || s.phase == DayPhase.Victory);
            if (s.phase == DayPhase.GameOver || s.phase == DayPhase.Victory)
            {
                _endTitleText.color = s.phase == DayPhase.Victory ? UITheme.SporeGreen : UITheme.AlertRed;
                _endTitleText.text = Loc.T(s.endTitleKo, s.endTitleEn);
                _endDescText.text = Loc.T(s.endDescKo, s.endDescEn);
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

            _trainModal.SetActive(s.phase == DayPhase.MidnightTrain);
            if (s.phase == DayPhase.MidnightTrain) RefreshMidnightTrainModal(s);

            if (_routeModal.activeSelf) RefreshRouteMap();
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
                $"Tonight: Fuel -{projFuel}L\nPump {(s.pumpRatio * 100):0}% | Vent {(s.ventRatio * 100):0}% | Heat {(s.heatRatio * 100):0}%\nDeltas: Water {dW:+0.0;-0.0;0}% / Spore {dC:+0.0;-0.0;0}% / Disc {dD:+0.0;-0.0;0}%");
        }

        private void RefreshQuarantineModal(GameState s)
        {
            var c = s.todayContacts[s.currentContactIndex];
            _diorama.RefreshCctv(c);

            _qTitleText.text = Loc.T(c.titleKo, c.titleEn);
            _qDescText.text = Loc.T(c.descKo, c.descEn);

            bool isSur = c.contactType == GateContactType.SurvivorCard || c.contactType == GateContactType.ReturningSuspect;
            bool isRaid = c.contactType == GateContactType.RaiderAssault;
            bool isTrade = c.contactType == GateContactType.TraderCaravan;

            if (isRaid)
            {
                int defNow = QuarantineSystem.GetB1DefensePower(s);
                _qScanText.text = Loc.T(
                    $"현재 B1 방어력: {defNow}  vs  약탈단 습격력: {c.raidPower}",
                    $"Current B1 Defense: {defNow}  vs  Raider Threat: {c.raidPower}");
                _qCargoText.text = defNow >= c.raidPower
                    ? Loc.T("예상 결과: 방폭셔터 무피해 방어 가능!", "Forecast: Blast shutter holds cleanly!")
                    : Loc.T("경고: 방어력 부족 시 경유 300L 또는 식량 10 강탈 위험!", "Warning: Breach loses 300L Fuel or 10 Food!");
            }
            else
            {
                _qCargoText.text = Loc.T(c.cargoSummaryKo ?? "", c.cargoSummaryEn ?? "");
                _qScanText.text = Loc.T(c.scanClueKo, c.scanClueEn);
            }

            int used = FacilitySystem.GetOccupiedInfirmaryBeds(s);
            int max = FacilitySystem.GetMaxInfirmaryBeds(s);
            _qBedsText.text = Loc.T(
                $"B2 음압 격리 병상: {used}/{max} 사용 중 (격리 입역 시 약 소모 0 · 동상 발열은 1일 뒤 무료 완치)",
                $"B2 Quarantine Beds: {used}/{max} used (Quarantine costs 0 Meds; frostbite fever clears free in 1 night)");

            _qBtnAdmit.gameObject.SetActive(isSur);
            _qBtnQuarantine.gameObject.SetActive(isSur);
            _qBtnSplit.gameObject.SetActive(isSur && c.isGroup && c.hasSingleFeverMember);
            _qBtnReject.gameObject.SetActive(isSur);
            _qBtnRaider.gameObject.SetActive(isRaid);
            _qBtnTradeAccept.gameObject.SetActive(isTrade);
            _qBtnTradeDecline.gameObject.SetActive(isTrade);

            if (isSur)
            {
                _qBtnAdmit.GetComponentInChildren<Text>().text = Loc.T("전원 일반 입역", "Admit All");
                UITheme.StyleButton(_qBtnAdmit, true, UITheme.BtnSuccess, UITheme.SporeGreen);

                bool canQuar = used < max;
                _qBtnQuarantine.GetComponentInChildren<Text>().text = canQuar
                    ? Loc.T("의무실 격리 입역\n(약 소모 0)", "Admit & Quarantine\n(0 Meds)")
                    : Loc.T("격리 병상 만원", "Beds Full");
                UITheme.StyleButton(_qBtnQuarantine, canQuar, UITheme.BtnPrimary, UITheme.ColdCyan);

                _qBtnSplit.GetComponentInChildren<Text>().text = Loc.T("발열자 1명만 추방\n(불만+15/반발25%)", "Banish Fever Only\n(+15% Disc)");
                UITheme.StyleButton(_qBtnSplit, true, UITheme.BtnAmber, UITheme.WarmAmber);

                _qBtnReject.GetComponentInChildren<Text>().text = Loc.T("카드 정지 (추방)", "Deny / Banish");
                UITheme.StyleButton(_qBtnReject, true, UITheme.BtnDanger, UITheme.AlertRed);
            }
            else if (isRaid)
            {
                _qBtnRaider.GetComponentInChildren<Text>().text = Loc.T("B1 방어 개시", "Execute B1 Defense");
                UITheme.StyleButton(_qBtnRaider, true, UITheme.BtnDanger, UITheme.AlertRed);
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

        private void RefreshRouteMap()
        {
            var s = _gm.State;
            if (s == null) return;

            bool hasPendingExp = s.pendingExpedition != null && s.pendingExpedition.active;

            // Single-language Route Map headers & 1-line legend
            _mapHeaderText.text = Loc.T(
                "서울 5호선 원정 노선도 (512 김포공항 ~ 528 마포 [탈출] + 234-3 신정기지)",
                "SEOUL LINE 5 EXPEDITION MAP (512 Gimpo ~ 528 Mapo [EXIT] + 234-3 Sinjeong)");
            _mapCloseBtn.GetComponentInChildren<Text>().text = Loc.T("닫기", "Close");
            UITheme.StyleButton(_mapCloseBtn, true, UITheme.BtnNormal);

            _mapWestText.text = Loc.T("◀ 서쪽 (512 김포공항 · 234-3 신정기지)", "◀ WEST (512 Gimpo · 234-3 Depot)");
            _mapEastText.text = Loc.T("동쪽 (526 여의도 · 528 마포 탈출구) ▶", "EAST (526 Yeouido · 528 Mapo EXIT) ▶");
            _mapLegendText.text = Loc.T(
                "범례: [청록 테두리] 개척 가능 인접역  |  [주황/적색] 침수 임박 (D-5/D-3)  |  [+] 고립 전문가  |  ★ 재탐색  |  * 특수역  |  녹색선: 신정지선  |  파란선: 한강 하저터널(44t)",
                "Legend: [Cyan Border] Reachable Frontier  |  [Amber/Red] Flood Risk (D-5/D-3)  |  [+] Specialist  |  ★ Regen  |  * Special  |  Green: Depot Branch  |  Blue: Han River 44t");

            _crewHdrText.text = Loc.T("원정 대원 선택", "Select Expedition Crew");
            _mapLoadoutHdrText.text = Loc.T("모터카 장착 모듈 슬롯 (클릭하여 교체)", "Equipped Motorcar Modules (Click to swap)");

            int rngCap = ExpeditionSystem.GetMaxUnopenedRange(s.motorcarLv);
            bool hasDrain = FacilitySystem.HasEquippedModule(s, MotorcarModule.DrainPump);
            _urgentFloodRedIds.Clear();

            foreach (var so in ContentDatabase.Stations)
            {
                if (!_stationBtns.TryGetValue(so.stationId, out var nodeBtn)) continue;
                var rt = FacilitySystem.FindStationRuntime(s, so.stationId);
                bool isOpen = rt != null && rt.isOpened;
                bool isSel = _selectedStationId == so.stationId;
                bool isFlooded = rt != null && rt.floodTimer == 0;

                // Count unopened segments & check progression lock for frontier highlight
                int unopenedCount = 0;
                if (so.pathFromBase != null)
                {
                    for (int p = 0; p < so.pathFromBase.Length; p++)
                    {
                        if (!FacilitySystem.IsStationOpened(s, so.pathFromBase[p]))
                            unopenedCount++;
                    }
                }
                bool prereqMet = true;
                if (so.stationId == "234-3" && !FacilitySystem.IsStationOpened(s, "518")) prereqMet = false;
                if (so.stationId == "527" && !FacilitySystem.IsStationOpened(s, "526")) prereqMet = false;
                if (so.stationId == "528" && (!FacilitySystem.IsStationOpened(s, "527") || s.motorcarLv < 3 || !hasDrain)) prereqMet = false;

                bool isReachableFront = !isOpen && so.nodeType != StationNodeType.Base && prereqMet && unopenedCount <= rngCap;

                Color bg = UITheme.Hex("#161B23"); // Dim unreachable default
                Color txtCol = UITheme.BtnDisabledText;
                Color borderCol = UITheme.BorderDisabled;

                if (so.nodeType == StationNodeType.Base)
                {
                    bg = UITheme.BtnAmber;
                    txtCol = UITheme.TextLight;
                    borderCol = UITheme.WarmAmber;
                }
                else if (isOpen)
                {
                    bg = UITheme.BtnPurple;
                    txtCol = UITheme.TextLight;
                    borderCol = UITheme.Line5Purple;
                }
                else if (isFlooded)
                {
                    bg = UITheme.Hex("#142C5E");
                    txtCol = UITheme.TextLight;
                    borderCol = UITheme.FloodBlue;
                }
                else if (isReachableFront)
                {
                    bg = UITheme.Hex("#243648");
                    txtCol = UITheme.TextLight;
                    borderCol = UITheme.ColdCyan;
                }
                else if (so.nodeType == StationNodeType.Final)
                {
                    bg = UITheme.Hex("#162B22");
                    txtCol = UITheme.TextMuted;
                    borderCol = UITheme.BtnSuccess;
                }

                // Urgent Flood Timer border & rich text warning on unopened stations
                string timerStr = "";
                if (isFlooded)
                {
                    timerStr = Loc.T(" <color=#93C5FD>[침수]</color>", " <color=#93C5FD>[Flood]</color>");
                }
                else if (rt != null && rt.floodTimer > 0)
                {
                    if (rt.floodTimer <= 3)
                    {
                        timerStr = $" <color=#FCA5A5>[D-{rt.floodTimer}]</color>";
                        borderCol = UITheme.AlertRed;
                        _urgentFloodRedIds.Add(so.stationId);
                    }
                    else if (rt.floodTimer <= 5)
                    {
                        timerStr = $" <color=#FCD34D>[D-{rt.floodTimer}]</color>";
                        if (!isReachableFront) borderCol = UITheme.WarmAmber;
                    }
                    else
                    {
                        timerStr = $" [D-{rt.floodTimer}]";
                    }
                }

                if (isSel)
                {
                    bg = Color.Lerp(bg, UITheme.BtnPrimary, 0.55f);
                    txtCol = Color.white;
                    borderCol = Color.white;
                }

                nodeBtn.GetComponent<Image>().color = bg;
                _stationBorders[so.stationId].SetColor(borderCol);
                _stationBorders[so.stationId].SetThickness(isSel || isReachableFront || (rt != null && rt.floodTimer > 0 && rt.floodTimer <= 5) ? 2.5f : 1.5f);

                string shortName = Loc.Current == GameLang.KO ? so.shortKo : so.shortEn;
                string regenStr = rt != null && rt.hasRegenIncident ? " ★" : "";
                string specStr = rt != null && rt.trappedSpecialist != SpecialistRole.None && !rt.specialistRescued ? " [+]" : "";
                string openTag = isOpen && so.nodeType != StationNodeType.Base ? Loc.T("개통", "OPEN") : "";

                _stationBtnLabels[so.stationId].color = txtCol;
                _stationBtnLabels[so.stationId].text = $"{so.stationId} {shortName}\n{openTag}{specStr}{regenStr}{timerStr}".Trim();
            }

            // Rebuild crew toggle list cleanly with dark high-contrast buttons & white text
            for (int i = 0; i < _crewToggleBtns.Count; i++) Destroy(_crewToggleBtns[i].gameObject);
            _crewToggleBtns.Clear();

            int seatCap = ExpeditionSystem.GetMotorcarSeatCap(s.motorcarLv);
            _selectedCrewIds.RemoveAll(id =>
            {
                var r = FacilitySystem.FindResident(s, id);
                return r == null || r.isCommander || r.isQuarantined || r.isFatigued || r.isConfirmedInfected || r.isOnExpedition;
            });

            int rowIdx = 0;
            for (int i = 0; i < s.residents.Count; i++)
            {
                var r = s.residents[i];
                if (r.isCommander) continue;
                bool eligible = !r.isQuarantined && !r.isFatigued && !r.isConfirmedInfected && !r.isOnExpedition;
                bool chosen = _selectedCrewIds.Contains(r.id);

                int col = rowIdx % 2;
                int row = rowIdx / 2;
                rowIdx++;
                if (row >= 5) continue;

                float x0 = col * 0.50f;
                float y1 = 1f - row * 0.195f;
                float y0 = y1 - 0.175f;

                string lbl = $"{(chosen ? Loc.T("[탑승] ", "[Board] ") : "")}{(Loc.Current == GameLang.KO ? r.nameKo : r.nameEn)} ({FacilitySystem.GetRoleName(r.role)})";
                if (!eligible)
                {
                    if (r.isOnExpedition) lbl += Loc.T(" [원정중]", " [Away]");
                    else if (r.isQuarantined) lbl += Loc.T(" [격리]", " [Quar]");
                    else if (r.isConfirmedInfected) lbl += Loc.T(" [감염]", " [Sick]");
                    else lbl += Loc.T(" [피로]", " [Fatig]");
                }

                var btn = UITheme.CreateButton(_crewListRoot, $"Crew_{r.id}", lbl, UITheme.BtnNormal, 12);
                UITheme.SetAnchors(btn.GetComponent<RectTransform>(), x0, y0, x0 + 0.49f, y1, 1f);
                UITheme.StyleButton(btn, eligible && !hasPendingExp, chosen ? UITheme.BtnPrimary : UITheme.BtnNormal, chosen ? UITheme.ColdCyan : UITheme.BorderLight);

                string capturedId = r.id;
                btn.onClick.AddListener(() =>
                {
                    if (_selectedCrewIds.Contains(capturedId)) _selectedCrewIds.Remove(capturedId);
                    else if (_selectedCrewIds.Count < seatCap) _selectedCrewIds.Add(capturedId);
                    RefreshRouteMap();
                });
                _crewToggleBtns.Add(btn);
            }

            _mapSlotABtn.GetComponentInChildren<Text>().text = $"[S1] {FacilitySystem.GetModuleName(s.moduleSlotA)}";
            _mapSlotBBtn.GetComponentInChildren<Text>().text = $"[S2] {FacilitySystem.GetModuleName(s.moduleSlotB)}";
            UITheme.StyleButton(_mapSlotABtn, !hasPendingExp && s.unlockedModules.Count > 0, UITheme.BtnNormal);
            UITheme.StyleButton(_mapSlotBBtn, !hasPendingExp && s.unlockedModules.Count > 0, UITheme.BtnNormal);

            // Station preview
            var selSo = ContentDatabase.GetStation(_selectedStationId) ?? ContentDatabase.GetStation("521");
            if (selSo == null) return;
            _selectedStationId = selSo.stationId;

            var selRt = FacilitySystem.FindStationRuntime(s, _selectedStationId);
            var eval = ExpeditionSystem.EvaluateRoute(s, _selectedStationId);

            string floodDesc = selRt != null && selRt.floodTimer == 0
                ? Loc.T("침수 구역 (배수 모듈 미장착 시 +80L/보상50%)", "Flooded (+80L/50% haul without Drain Module)")
                : (selRt != null && selRt.floodTimer > 0 ? Loc.T($"비상발전기 잔여: {selRt.floodTimer}일", $"Flood timer: D-{selRt.floodTimer}") : Loc.T("침수 안전", "Flood Safe"));
            string specDesc = selRt != null && selRt.trappedSpecialist != SpecialistRole.None && !selRt.specialistRescued
                ? Loc.T($"고립 전문가: {FacilitySystem.GetRoleName(selRt.trappedSpecialist)}", $"Trapped: {selRt.trappedSpecialist}")
                : Loc.T("고립 전문가 없음", "No trapped specialist");
            string openDesc = selRt != null && selRt.isOpened
                ? (selSo.nodeType == StationNodeType.Base ? Loc.T("현재 본진", "Home Base") : Loc.T("개통 완료 (재파밍 + 이벤트)", "Opened (Repeat + events)"))
                : Loc.T($"미개통 ({eval.unopenedCount}칸 개척 필요)", $"Unopened ({eval.unopenedCount} seg to breach)");
            string regenDesc = selRt != null && selRt.hasRegenIncident
                ? Loc.T($"★ 재탐색 이벤트: {selRt.regenTitleKo} (+{selRt.regenFuel}L / +{selRt.regenParts}P)\n", $"★ Regen Event: {selRt.regenTitleEn} (+{selRt.regenFuel}L / +{selRt.regenParts}P)\n")
                : "";
            string partsStrKo = eval.partsCost > 0 ? $" + 부품 {eval.partsCost}" : "";
            string partsStrEn = eval.partsCost > 0 ? $" + {eval.partsCost} Parts" : "";

            string crewWarn = eval.canLaunch && _selectedCrewIds.Count == 0
                ? Loc.T("[대기] 좌측에서 탑승 대원을 1명 이상 선택하세요.", "[Wait] Select at least 1 crew member on the left.")
                : (eval.canLaunch
                    ? Loc.T("출격 가능 (오후 출발 -> 내일 오전 복귀 및 보고)", "Ready to Dispatch (Returns tomorrow dawn with report)")
                    : Loc.T($"[출격 불가] {eval.blockReasonKo}", $"[Locked] {eval.blockReasonEn}"));

            _mapDetailText.text = Loc.T(
                $"선택 역: {selSo.nameKo}  |  {openDesc}\n" +
                $"기본 자원: 경유 {selSo.baseFuel}L / 부품 {selSo.baseParts} / 식량 {selSo.baseFood} / 약 {selSo.baseMeds}\n" +
                $"상태: {floodDesc} | {specDesc}\n{regenDesc}" +
                $"탑승 대원: {_selectedCrewIds.Count}/{seatCap}명 | 소모 비용: 경유 {eval.fuelCost}L{partsStrKo}\n{crewWarn}",
                $"Station: {selSo.nameEn}  |  {openDesc}\n" +
                $"Base Haul: Fuel {selSo.baseFuel}L / Parts {selSo.baseParts} / Food {selSo.baseFood} / Meds {selSo.baseMeds}\n" +
                $"Status: {floodDesc} | {specDesc}\n{regenDesc}" +
                $"Crew: {_selectedCrewIds.Count}/{seatCap} | Cost: {eval.fuelCost}L{partsStrEn}\n{crewWarn}"
            );

            bool canLaunchBtn = eval.canLaunch && _selectedCrewIds.Count > 0;
            _mapLaunchBtn.GetComponentInChildren<Text>().text = Loc.T(
                "원정대 출발 (내일 오전 결과 보고)",
                "Dispatch Expedition (Report Tomorrow Dawn)");
            UITheme.StyleButton(_mapLaunchBtn, canLaunchBtn, UITheme.BtnPurple, UITheme.Line5Purple);
        }

        private void RefreshExpeditionReturnModal(GameState s)
        {
            var pe = s.pendingExpedition;
            if (pe == null || !pe.active) return;

            var so = ContentDatabase.GetStation(pe.targetStationId);
            string stName = so != null ? Loc.T(so.nameKo, so.nameEn) : pe.targetStationId;
            _retHeaderText.text = Loc.T(
                $"[DAY {s.day} 오전 — 5호선 원정대 복귀 보고: {stName}]",
                $"[DAY {s.day} DAWN — EXPEDITION REPORT: {stName}]");

            var crewNames = new List<string>();
            for (int i = 0; i < pe.crewIds.Count; i++)
            {
                var r = FacilitySystem.FindResident(s, pe.crewIds[i]);
                if (r != null) crewNames.Add($"{(Loc.Current == GameLang.KO ? r.nameKo : r.nameEn)}({FacilitySystem.GetRoleName(r.role)})");
            }
            _retCrewText.text = Loc.T("귀환 대원: ", "Returning Crew: ") + string.Join(", ", crewNames);

            bool showChoices = !pe.eventResolved;
            _retTitleText.gameObject.SetActive(showChoices);
            _retDescText.gameObject.SetActive(showChoices);
            _retSafeBtn.gameObject.SetActive(showChoices);
            _retPushBtn.gameObject.SetActive(showChoices);
            _retRetreatBtn.gameObject.SetActive(showChoices);

            _retSummaryText.gameObject.SetActive(pe.eventResolved);
            _retConfirmBtn.gameObject.SetActive(pe.eventResolved);

            if (showChoices)
            {
                var evt = ContentDatabase.GetEvent(pe.eventId);
                _retTitleText.text = Loc.T(evt.titleKo, evt.titleEn);
                _retDescText.text = Loc.T(evt.descKo, evt.descEn);

                bool moduleCovers = evt.preferredModule != MotorcarModule.None && FacilitySystem.HasEquippedModule(s, evt.preferredModule);
                if (evt.requiresMist && s.mist <= 0 && !moduleCovers)
                {
                    _retSafeBtn.GetComponentInChildren<Text>().text = Loc.T(
                        "안전: 비상 양압 환기 (미스트 대신 경유 90L 소모 · 무피해)",
                        "Safe: Emergency Positive-Pressure Purge (Spend 90L Fuel, 0% spore)");
                }
                else
                {
                    _retSafeBtn.GetComponentInChildren<Text>().text = Loc.T(evt.safeTextKo, evt.safeTextEn);
                }
                _retPushBtn.GetComponentInChildren<Text>().text = Loc.T(evt.pushTextKo, evt.pushTextEn);
                _retRetreatBtn.GetComponentInChildren<Text>().text = Loc.T(evt.retreatTextKo, evt.retreatTextEn);

                UITheme.StyleButton(_retSafeBtn, true, UITheme.BtnPrimary, UITheme.ColdCyan);
                UITheme.StyleButton(_retPushBtn, true, UITheme.BtnDanger, UITheme.AlertRed);
                UITheme.StyleButton(_retRetreatBtn, true, UITheme.BtnNormal);
            }
            else
            {
                _retSummaryText.text = Loc.T(pe.summaryKo, pe.summaryEn);
                _retConfirmBtn.GetComponentInChildren<Text>().text = Loc.T(
                    "물자 하역 완료 -> 오전 일과 시작",
                    "Unload Cargo -> Start Morning Ops");
                UITheme.StyleButton(_retConfirmBtn, true, UITheme.BtnPrimary, UITheme.ColdCyan);
            }
        }

        private void RefreshMidnightTrainModal(GameState s)
        {
            _trainHeaderText.text = Loc.T(
                $"[00:00 제0노선 무인 화차 정차] — 오늘 밤 적재 시 내일 00:00 반송\n현재 보유: 경유 {s.fuel:N0}L | 식량 {s.food} | 항진균제 {s.meds} | 부품 {s.parts} | 미스트 {s.mist}",
                $"[00:00 Line 0 Ghost Train] — Load tonight for tomorrow 00:00 delivery\nStock: Fuel {s.fuel:N0}L | Food {s.food} | Meds {s.meds} | Parts {s.parts} | Mist {s.mist}");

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
                        $"익일 00:00 반송:\n식량 +{inv.rewardFood}, 미스트 +{inv.rewardMist}, 부품 +{inv.rewardParts}" + (inv.grantsChip ? ", 관제 칩 1" : ""),
                        $"Returns tomorrow 00:00:\nFood +{inv.rewardFood}, Mist +{inv.rewardMist}, Parts +{inv.rewardParts}" + (inv.grantsChip ? ", Protocol Chip" : ""));

                _invoiceTexts[i].text = (inv.isAnomalyMystery ? Loc.T("[규격 외 요청]\n", "[ANOMALY REQUEST]\n") : Loc.T($"[청구 송장 {inv.slotCode}]\n", $"[Invoice {inv.slotCode}]\n")) +
                                        Loc.T($"적재 비용: -{costStr}\n\n{retStr}", $"Load Cost: -{costStr}\n\n{retStr}");

                bool canPay = !inv.acceptedTonight && QuarantineSystem.HasResource(s, inv.costType, inv.costAmount);
                _invoiceBtns[i].GetComponentInChildren<Text>().text = inv.acceptedTonight
                    ? Loc.T("적재 완료 (내일 도착)", "Loaded (Due Tomorrow)")
                    : (canPay ? Loc.T("화차 적재 승인", "Load Cargo") : Loc.T("자원 부족", "Insufficient"));
                UITheme.StyleButton(_invoiceBtns[i], canPay, UITheme.BtnAmber, UITheme.WarmAmber);
            }

            _trainNextDayBtn.GetComponentInChildren<Text>().text = Loc.T("화차 회차 -> 다음 날 진행", "Dispatch Train -> Next Day");
            UITheme.StyleButton(_trainNextDayBtn, true, UITheme.BtnPrimary, UITheme.ColdCyan);
        }

        private void RefreshPolicyModal()
        {
            _policyTitleText.text = Loc.T("Day 5 — B2 거주 구역 영구 운영 방침 선택", "Day 5 — Choose Permanent B2 Operating Policy");
            _policyEliteBtn.GetComponentInChildren<Text>().text = Loc.T(
                "[엄격 배급 · 정예 통제]\n• 권장 정원 10명\n• 원정 보상 +15%\n• 자정 열차 제독 미스트 +1\n• 단, 매일 불만도 +2%",
                "[Strict Elite Rationing]\n• Recommended Cap: 10\n• +15% Expedition Haul\n• +1 Extra Mist on Train\n• +2% Daily Discontent");
            UITheme.StyleButton(_policyEliteBtn, true, UITheme.BtnPurple, UITheme.Line5Purple);

            _policyOpenBtn.GetComponentInChildren<Text>().text = Loc.T(
                "[개방 구호 · 자치 배급]\n• 권장 정원 14명 확장\n• 1인당 식량 소모 절감 (1.65)\n• 매일 불만도 -3% 자연 회복\n• 원정 보너스 없음",
                "[Open Citizen Rationing]\n• Recommended Cap: 14\n• Reduced Food (1.65/person)\n• -3% Daily Discontent\n• No Expedition Bonus");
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

            bool canSecondTrip = s.fuel >= 300;
            _escapeAllBtn.GetComponentInChildren<Text>().text = canSecondTrip
                ? Loc.T("경유 300L 추가 소모 -> 2차 왕복 전원 구출\n(진엔딩)", "Spend +300L Fuel -> 2nd Shuttle for ALL\n(True Ending)")
                : Loc.T("경유 300L 부족 (2차 왕복 불가)", "Need 300L Fuel for 2nd Trip");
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
                case DayPhase.Day5PolicyChoice:    return Loc.T("Day 5 운영 방침", "Day 5 Policy");
                case DayPhase.ExpeditionReturn:    return Loc.T("새벽: 원정대 복귀", "Dawn: Crew Return");
                case DayPhase.EscapeChoice:        return Loc.T("한강 돌파 분기", "Escape Choice");
                case DayPhase.Victory:             return Loc.T("탈출 성공!", "VICTORY");
                case DayPhase.GameOver:            return Loc.T("역사 정지", "GAME OVER");
                default:                           return p.ToString();
            }
        }
    }
}
