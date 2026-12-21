using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LastStation
{
    public class StationDioramaController : MonoBehaviour
    {
        // B1 Diorama
        private Image _b1DioramaBg;
        private Image _b1DoorImg;
        private Image _b1GuardImg;
        private readonly Image[] _b1VisitorImgs = new Image[3];

        // B2 Diorama
        private Image _b2DioramaBg;
        private Image _b2StoveGlow;
        private Text _b2AwayBadge;
        private readonly RectTransform[] _b2CharRoots = new RectTransform[14];
        private readonly Image[] _b2CharImgs = new Image[14];
        private readonly Text[] _b2CharLabels = new Text[14];
        private int _b2ActiveLivingCount;
        private float _heatRatio = 1f;

        private readonly Image[] _b2PodImgs = new Image[3];
        private readonly Text[] _b2PodLabels = new Text[3];
        private Image _b2DoctorImg;

        // B3 Diorama
        private Image _b3DioramaBg;
        private Image _b3WaterFillImg;
        private Image _b3GenImg;
        private Image _b3EngImg;
        private Image _b3WarningLed;
        private RectTransform _b3FanRotorRt;
        private float _ventRatio = 1f;
        private bool _fuelAlert;

        // B4 Diorama
        private Image _b4MotorcarImg;
        private Image _b4ModOverlayA;
        private Image _b4ModOverlayB;
        private Image _b4HeadlightImg;
        private Text _b4AwayBanner;
        private Image _b4DeadEndGlowA;
        private Image _b4DeadEndGlowB;
        private bool _deadEndTrainSignal;

        // Quarantine CCTV
        private Image _cctvTintImg;
        private Text _cctvRecText;
        private Image _cctvThermalBox;
        private readonly Image[] _cctvSilhouettes = new Image[3];

        // UIParticle emitters (ParticleEffectForUGUI)
        private ParticleSystem _b1SnowPs;
        private ParticleSystem _b2SporePs;
        private ParticleSystem _b3SparkPs;
        private ParticleSystem _mistBurstPs;
        private ParticleSystem _weldBurstPs;
        private ParticleSystem _impactBurstPs;

        private static Image MakeSpriteImg(Transform parent, string name, Sprite sp, Color? col = null)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sp;
            img.preserveAspect = true;
            img.raycastTarget = false;
            img.color = col ?? Color.white;
            return img;
        }

        public void BuildB1Diorama(RectTransform b1Floor)
        {
            var bg = UITheme.CreatePanel(b1Floor, "B1_Diorama", UITheme.Hex("#161D26"), true);
            _b1DioramaBg = bg.GetComponent<Image>();
            UITheme.SetAnchors(bg, 0.015f, 0.06f, 0.495f, 0.61f);
            UITheme.GetOrAddBorder(bg, UITheme.BorderLight, 1f);

            // Cold exterior tint on left stairwell
            var coldBg = UITheme.CreatePanel(bg, "ColdExterior", new Color(UITheme.ColdCyan.r, UITheme.ColdCyan.g, UITheme.ColdCyan.b, 0.10f), false);
            UITheme.SetAnchors(coldBg, 0f, 0f, 0.42f, 1f);

            var stairs = MakeSpriteImg(bg, "Stairs", ProceduralSprites.GetFrostedStairsSprite());
            UITheme.SetAnchors(stairs.rectTransform, 0.01f, 0.04f, 0.36f, 0.96f);

            for (int i = 0; i < 3; i++)
            {
                var v = MakeSpriteImg(bg, $"OutsideVisitor_{i}", ProceduralSprites.GetCharacterSprite(SpecialistRole.None, false, false));
                float x = 0.10f + i * 0.085f;
                UITheme.SetAnchors(v.rectTransform, x, 0.06f, x + 0.10f, 0.68f);
                v.gameObject.SetActive(false);
                _b1VisitorImgs[i] = v;
            }

            _b1DoorImg = MakeSpriteImg(bg, "BlastDoor", ProceduralSprites.GetBlastDoorSprite(1));
            UITheme.SetAnchors(_b1DoorImg.rectTransform, 0.40f, 0.04f, 0.58f, 0.96f);

            var scanner = MakeSpriteImg(bg, "ScannerGate", ProceduralSprites.GetScannerGateSprite());
            UITheme.SetAnchors(scanner.rectTransform, 0.63f, 0.06f, 0.80f, 0.92f);

            _b1GuardImg = MakeSpriteImg(bg, "GuardSprite", ProceduralSprites.GetCharacterSprite(SpecialistRole.Guard, false, false));
            UITheme.SetAnchors(_b1GuardImg.rectTransform, 0.82f, 0.06f, 0.96f, 0.88f);
            _b1GuardImg.gameObject.SetActive(false);

            _b1SnowPs = UIVisualPolish.CreateBlizzardUIParticle(bg);
            _impactBurstPs = UIVisualPolish.CreateBurstUIParticle(bg, "ImpactBurstFX", UITheme.AlertRed, 0.22f, 3.8f, 0.55f, 18f);
        }

        public void BuildB2Diorama(RectTransform b2Floor)
        {
            var bg = UITheme.CreatePanel(b2Floor, "B2_Diorama", UITheme.Hex("#1A1C22"), true);
            _b2DioramaBg = bg.GetComponent<Image>();
            UITheme.SetAnchors(bg, 0.015f, 0.05f, 0.685f, 0.72f);
            UITheme.GetOrAddBorder(bg, UITheme.BorderLight, 1f);

            // Left warm shelter zone (0 .. 0.68)
            var warmZone = UITheme.CreatePanel(bg, "LivingZone", new Color(UITheme.WarmAmber.r, UITheme.WarmAmber.g, UITheme.WarmAmber.b, 0.08f), true);
            UITheme.SetAnchors(warmZone, 0f, 0f, 0.68f, 1f);

            _b2StoveGlow = UITheme.CreatePanel(warmZone, "StoveGlow", new Color(UITheme.WarmAmber.r, UITheme.WarmAmber.g, UITheme.WarmAmber.b, 0.22f), false).GetComponent<Image>();
            _b2StoveGlow.raycastTarget = false;
            UITheme.SetAnchors(_b2StoveGlow.rectTransform, 0.01f, 0.05f, 0.16f, 0.90f);

            var stove = MakeSpriteImg(warmZone, "BarrelStove", ProceduralSprites.GetStoveSprite());
            UITheme.SetAnchors(stove.rectTransform, 0.02f, 0.06f, 0.12f, 0.80f);

            _b2AwayBadge = UITheme.CreateText(warmZone, "AwayBadge", "", 11, TextAnchor.UpperRight, UITheme.ColdCyan, FontStyle.Bold);
            UITheme.SetAnchors(_b2AwayBadge.rectTransform, 0.45f, 0.80f, 0.98f, 0.98f);

            // 14 pooled resident sprite slots across 2 rows in the shelter room
            for (int i = 0; i < 14; i++)
            {
                int col = i % 7;
                int row = i / 7;
                float x0 = 0.13f + col * 0.122f;
                float y0 = row == 0 ? 0.04f : 0.48f;
                float y1 = row == 0 ? 0.50f : 0.94f;

                var slot = new GameObject($"ResSlot_{i}", typeof(RectTransform)).GetComponent<RectTransform>();
                slot.SetParent(warmZone, false);
                UITheme.SetAnchors(slot, x0, y0, x0 + 0.118f, y1);

                var img = MakeSpriteImg(slot, "Sprite", ProceduralSprites.GetCharacterSprite(SpecialistRole.None, false, false));
                UITheme.SetAnchors(img.rectTransform, 0.12f, 0.28f, 0.88f, 0.98f);

                var lbl = UITheme.CreateText(slot, "Tag", "", 10, TextAnchor.MiddleCenter, UITheme.TextLight, FontStyle.Normal, true);
                UITheme.SetAnchors(lbl.rectTransform, 0f, 0f, 1f, 0.28f);

                slot.gameObject.SetActive(false);
                _b2CharRoots[i] = slot;
                _b2CharImgs[i] = img;
                _b2CharLabels[i] = lbl;
            }

            // Right negative-pressure infirmary bay (0.68 .. 1.0)
            var infZone = UITheme.CreatePanel(bg, "InfirmaryZone", new Color(UITheme.ColdCyan.r, UITheme.ColdCyan.g, UITheme.ColdCyan.b, 0.07f), true);
            UITheme.SetAnchors(infZone, 0.685f, 0f, 1f, 1f);
            UITheme.GetOrAddBorder(infZone, UITheme.Hex("#264458"), 1f);

            for (int i = 0; i < 3; i++)
            {
                float x0 = 0.03f + i * 0.26f;
                var pod = MakeSpriteImg(infZone, $"Pod_{i}", ProceduralSprites.GetQuarantinePodSprite(false, false));
                UITheme.SetAnchors(pod.rectTransform, x0, 0.22f, x0 + 0.24f, 0.94f);
                _b2PodImgs[i] = pod;

                var lbl = UITheme.CreateText(infZone, $"PodLbl_{i}", "", 10, TextAnchor.MiddleCenter, UITheme.ColdCyan, FontStyle.Normal, true);
                UITheme.SetAnchors(lbl.rectTransform, x0, 0.02f, x0 + 0.24f, 0.22f);
                _b2PodLabels[i] = lbl;
            }

            _b2DoctorImg = MakeSpriteImg(infZone, "DoctorSprite", ProceduralSprites.GetCharacterSprite(SpecialistRole.Doctor, false, false));
            UITheme.SetAnchors(_b2DoctorImg.rectTransform, 0.80f, 0.08f, 0.98f, 0.84f);
            _b2DoctorImg.gameObject.SetActive(false);

            _b2SporePs = UIVisualPolish.CreateSporeUIParticle(bg);
            _mistBurstPs = UIVisualPolish.CreateBurstUIParticle(bg, "MistBurstFX", new Color(0.85f, 0.96f, 1f, 0.85f), 0.34f, 2.2f, 1.1f, 22f);
        }

        public void BuildB3Diorama(RectTransform b3Floor)
        {
            var bg = UITheme.CreatePanel(b3Floor, "B3_Diorama", UITheme.Hex("#161C24"), true);
            _b3DioramaBg = bg.GetComponent<Image>();
            UITheme.SetAnchors(bg, 0.015f, 0.48f, 0.43f, 0.75f);
            UITheme.GetOrAddBorder(bg, UITheme.BorderLight, 1f);

            // Water sump column + Pump
            var waterBg = UITheme.CreatePanel(bg, "WaterTank", UITheme.PanelDark, false);
            UITheme.SetAnchors(waterBg, 0.03f, 0.12f, 0.11f, 0.88f);
            _b3WaterFillImg = UITheme.CreatePanel(waterBg, "WaterLevel", UITheme.FloodBlue, false).GetComponent<Image>();
            _b3WaterFillImg.raycastTarget = false;
            UITheme.SetAnchors(_b3WaterFillImg.rectTransform, 0.08f, 0.04f, 0.92f, 0.30f);

            var pump = MakeSpriteImg(bg, "PumpUnit", ProceduralSprites.GetPumpUnitSprite());
            UITheme.SetAnchors(pump.rectTransform, 0.11f, 0.08f, 0.26f, 0.92f);

            // Diesel Generator + Engineer + Warning LED
            _b3GenImg = MakeSpriteImg(bg, "Generator", ProceduralSprites.GetGeneratorSprite(1));
            UITheme.SetAnchors(_b3GenImg.rectTransform, 0.29f, 0.06f, 0.57f, 0.94f);

            _b3WarningLed = UITheme.CreatePanel(bg, "FuelAlertLed", UITheme.AlertRed, false).GetComponent<Image>();
            _b3WarningLed.raycastTarget = false;
            UITheme.SetAnchors(_b3WarningLed.rectTransform, 0.51f, 0.72f, 0.55f, 0.88f);
            _b3WarningLed.gameObject.SetActive(false);

            _b3EngImg = MakeSpriteImg(bg, "EngineerSprite", ProceduralSprites.GetCharacterSprite(SpecialistRole.Engineer, false, false));
            UITheme.SetAnchors(_b3EngImg.rectTransform, 0.57f, 0.06f, 0.69f, 0.88f);
            _b3EngImg.gameObject.SetActive(false);

            // Ventilation Turbine
            var fanHouse = MakeSpriteImg(bg, "FanHousing", ProceduralSprites.GetFanHousingSprite());
            UITheme.SetAnchors(fanHouse.rectTransform, 0.73f, 0.06f, 0.96f, 0.94f);

            var rotorImg = MakeSpriteImg(fanHouse.rectTransform, "FanRotor", ProceduralSprites.GetFanRotorSprite());
            UITheme.SetAnchors(rotorImg.rectTransform, 0.08f, 0.08f, 0.92f, 0.92f);
            _b3FanRotorRt = rotorImg.rectTransform;

            _b3SparkPs = UIVisualPolish.CreateSparkUIParticle(bg);
            _weldBurstPs = UIVisualPolish.CreateBurstUIParticle(bg, "WeldBurstFX", UITheme.WarmAmber, 0.18f, 4.2f, 0.55f, 16f);
        }

        public void PlayMistBurst() => UIVisualPolish.EmitBurst(_mistBurstPs, 28);
        public void PlayWeldSparkBurst() => UIVisualPolish.EmitBurst(_weldBurstPs, 24);
        public void PlayImpactBurst() => UIVisualPolish.EmitBurst(_impactBurstPs, 24);
        public void PlayMotorcarLaunch() => UIVisualPolish.AnimateMotorcarLaunch(_b4MotorcarImg != null ? _b4MotorcarImg.rectTransform : null);

        public void BuildB4Dioramas(RectTransform b4Floor)
        {
            // Left: Motorcar Track Bay (0.015 .. 0.32, 0.54 .. 0.78)
            var leftBg = UITheme.CreatePanel(b4Floor, "B4_LeftDiorama", UITheme.Hex("#141921"), true);
            UITheme.SetAnchors(leftBg, 0.015f, 0.54f, 0.32f, 0.78f);
            UITheme.GetOrAddBorder(leftBg, UITheme.BorderLight, 1f);

            var rail = MakeSpriteImg(leftBg, "Rail", ProceduralSprites.GetRailTrackSprite());
            rail.preserveAspect = false;
            UITheme.SetAnchors(rail.rectTransform, 0f, 0.02f, 0.84f, 0.30f);

            var tunnel = MakeSpriteImg(leftBg, "MainTunnelPortal", ProceduralSprites.GetTunnelArchSprite());
            UITheme.SetAnchors(tunnel.rectTransform, 0.76f, 0.04f, 0.99f, 0.96f);

            _b4HeadlightImg = UITheme.CreatePanel(leftBg, "Headlight", new Color(1f, 0.92f, 0.55f, 0.22f), false).GetComponent<Image>();
            _b4HeadlightImg.raycastTarget = false;
            UITheme.SetAnchors(_b4HeadlightImg.rectTransform, 0.65f, 0.22f, 0.82f, 0.52f);

            _b4MotorcarImg = MakeSpriteImg(leftBg, "Motorcar", ProceduralSprites.GetMotorcarSprite(1));
            UITheme.SetAnchors(_b4MotorcarImg.rectTransform, 0.06f, 0.12f, 0.68f, 0.96f);

            _b4ModOverlayA = MakeSpriteImg(leftBg, "ModA", ProceduralSprites.GetModuleOverlaySprite(MotorcarModule.None));
            UITheme.SetAnchors(_b4ModOverlayA.rectTransform, 0.06f, 0.12f, 0.68f, 0.96f);

            _b4ModOverlayB = MakeSpriteImg(leftBg, "ModB", ProceduralSprites.GetModuleOverlaySprite(MotorcarModule.None));
            UITheme.SetAnchors(_b4ModOverlayB.rectTransform, 0.06f, 0.12f, 0.68f, 0.96f);

            _b4AwayBanner = UITheme.CreateText(leftBg, "AwayBanner", "", 13, TextAnchor.MiddleCenter, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_b4AwayBanner.rectTransform, 0.06f, 0.28f, 0.74f, 0.86f);
            _b4AwayBanner.gameObject.SetActive(false);

            // Right: Dead-End Line 0 Track (0.745 .. 0.985, 0.47 .. 0.74)
            var rightBg = UITheme.CreatePanel(b4Floor, "B4_RightDiorama", UITheme.Hex("#121720"), true);
            UITheme.SetAnchors(rightBg, 0.745f, 0.47f, 0.985f, 0.74f);
            UITheme.GetOrAddBorder(rightBg, UITheme.BorderLight, 1f);

            var rRail = MakeSpriteImg(rightBg, "DeadEndRail", ProceduralSprites.GetRailTrackSprite());
            rRail.preserveAspect = false;
            UITheme.SetAnchors(rRail.rectTransform, 0f, 0.02f, 0.66f, 0.28f);

            var deadTunnel = MakeSpriteImg(rightBg, "GhostTunnel", ProceduralSprites.GetTunnelArchSprite());
            UITheme.SetAnchors(deadTunnel.rectTransform, 0.56f, 0.04f, 0.98f, 0.96f);

            _b4DeadEndGlowA = UITheme.CreatePanel(rightBg, "GhostLightA", UITheme.ColdCyan, false).GetComponent<Image>();
            _b4DeadEndGlowA.raycastTarget = false;
            UITheme.SetAnchors(_b4DeadEndGlowA.rectTransform, 0.72f, 0.34f, 0.76f, 0.46f);

            _b4DeadEndGlowB = UITheme.CreatePanel(rightBg, "GhostLightB", UITheme.ColdCyan, false).GetComponent<Image>();
            _b4DeadEndGlowB.raycastTarget = false;
            UITheme.SetAnchors(_b4DeadEndGlowB.rectTransform, 0.79f, 0.34f, 0.83f, 0.46f);
        }

        public void BuildCctvMonitor(RectTransform modalBox)
        {
            var bezel = UITheme.CreatePanel(modalBox, "CCTV_Monitor", UITheme.Hex("#0B1016"), true);
            UITheme.SetAnchors(bezel, 0.03f, 0.27f, 0.36f, 0.83f);
            UITheme.GetOrAddBorder(bezel, UITheme.BorderLight, 2f);

            _cctvTintImg = UITheme.CreatePanel(bezel, "ScreenTint", new Color(0.10f, 0.28f, 0.30f, 0.35f), false).GetComponent<Image>();
            _cctvTintImg.raycastTarget = false;
            UITheme.SetAnchors(_cctvTintImg.rectTransform, 0.03f, 0.03f, 0.97f, 0.97f);

            for (int i = 0; i < 3; i++)
            {
                var sil = MakeSpriteImg(bezel, $"CCTV_Person_{i}", ProceduralSprites.GetCharacterSprite(SpecialistRole.None, false, false));
                UITheme.SetAnchors(sil.rectTransform, 0.10f + i * 0.25f, 0.08f, 0.40f + i * 0.25f, 0.78f);
                sil.gameObject.SetActive(false);
                _cctvSilhouettes[i] = sil;
            }

            _cctvThermalBox = UITheme.CreatePanel(bezel, "ThermalTarget", new Color(0.96f, 0.62f, 0.04f, 0.22f), false).GetComponent<Image>();
            _cctvThermalBox.raycastTarget = false;
            UITheme.SetAnchors(_cctvThermalBox.rectTransform, 0.32f, 0.50f, 0.68f, 0.82f);
            UITheme.GetOrAddBorder(_cctvThermalBox.transform, UITheme.WarmAmber, 1.5f);
            _cctvThermalBox.gameObject.SetActive(false);

            var scanlines = MakeSpriteImg(bezel, "Scanlines", ProceduralSprites.GetCctvScanlineSprite());
            scanlines.preserveAspect = false;
            UITheme.SetAnchors(scanlines.rectTransform, 0f, 0f, 1f, 1f);

            _cctvRecText = UITheme.CreateText(bezel, "RecHdr", "● REC  CAM-B1", 13, TextAnchor.UpperLeft, UITheme.AlertRed, FontStyle.Bold);
            UITheme.SetAnchors(_cctvRecText.rectTransform, 0.06f, 0.84f, 0.94f, 0.96f);
        }

        public void RefreshAll(GameState s)
        {
            if (s == null) return;
            _heatRatio = s.heatRatio;
            _ventRatio = s.ventRatio;

            // 1. B1 Gate
            if (_b1DoorImg != null) _b1DoorImg.sprite = ProceduralSprites.GetBlastDoorSprite(s.b1DoorLv);
            var guard = FacilitySystem.FindResident(s, s.b1GuardId);
            bool gActive = FacilitySystem.IsGuardActiveAtB1(s);
            if (_b1GuardImg != null)
            {
                _b1GuardImg.gameObject.SetActive(guard != null && !guard.isOnExpedition && !guard.isQuarantined);
                _b1GuardImg.color = gActive ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.8f);
            }

            bool hasPendingGate = s.phase == DayPhase.MorningGate && s.currentContactIndex < s.todayContacts.Count;
            if (hasPendingGate)
            {
                var c = s.todayContacts[s.currentContactIndex];
                bool raid = c.contactType == GateContactType.RaiderAssault;
                int visCount = raid ? 3 : Mathf.Clamp(c.groupSize, 1, 3);
                for (int i = 0; i < 3; i++)
                {
                    if (_b1VisitorImgs[i] == null) continue;
                    bool show = i < visCount;
                    _b1VisitorImgs[i].gameObject.SetActive(show);
                    if (show)
                    {
                        var role = (i == 0 && !raid) ? c.leadRole : SpecialistRole.None;
                        _b1VisitorImgs[i].sprite = ProceduralSprites.GetCharacterSprite(role, false, raid);
                        _b1VisitorImgs[i].color = raid ? new Color(1f, 0.65f, 0.65f, 1f) : new Color(0.80f, 0.93f, 1f, 0.92f);
                    }
                }
            }
            else
            {
                for (int i = 0; i < 3; i++)
                {
                    if (_b1VisitorImgs[i] != null) _b1VisitorImgs[i].gameObject.SetActive(false);
                }
            }

            // 2. B2 Living Characters & Infirmary Pods
            int livingSlot = 0;
            int awayCount = 0;
            int overflowLiving = 0;
            var quarantinedList = new List<ResidentData>();

            for (int i = 0; i < s.residents.Count; i++)
            {
                var r = s.residents[i];
                if (r.isOnExpedition)
                {
                    awayCount++;
                    continue;
                }
                if (r.isQuarantined)
                {
                    quarantinedList.Add(r);
                    continue;
                }
                if (livingSlot < _b2CharRoots.Length && _b2CharRoots[livingSlot] != null)
                {
                    _b2CharRoots[livingSlot].gameObject.SetActive(true);
                    bool isSev = r.sporeStage == SporeStage.Severe;
                    bool isSick = r.sporeStage == SporeStage.Symptomatic || r.isConfirmedInfected;
                    _b2CharImgs[livingSlot].sprite = r.isMystery
                        ? ProceduralSprites.GetMysteryCharacterSprite(r.mysteryVisualType)
                        : ProceduralSprites.GetCharacterSprite(r.role, r.isCommander, false, isSick, isSev);
                    _b2CharImgs[livingSlot].color = r.isFatigued ? new Color(0.65f, 0.68f, 0.72f, 0.9f) : Color.white;

                    string shortName = Loc.Current == GameLang.KO ? r.nameKo : r.nameEn;
                    if (r.isCommander)
                    {
                        _b2CharLabels[livingSlot].color = isSick || isSev ? UITheme.AlertRed : UITheme.WarmAmber;
                        _b2CharLabels[livingSlot].text = isSev ? Loc.T("!역장(위독)", "!Cmdr(CRIT)") : (isSick ? Loc.T("!역장(감염)", "!Cmdr(Sick)") : Loc.T("역장★", "Cmdr★"));
                    }
                    else if (isSev)
                    {
                        _b2CharLabels[livingSlot].color = UITheme.AlertRed;
                        _b2CharLabels[livingSlot].text = Loc.T($"!!{shortName}(중증)", $"!!{shortName}(Sev)");
                    }
                    else if (r.sanity == SanityState.Feral)
                    {
                        _b2CharLabels[livingSlot].color = UITheme.SporeGreen;
                        _b2CharLabels[livingSlot].text = Loc.T($"*{shortName}(광기)", $"*{shortName}(Feral)");
                    }
                    else if (isSick)
                    {
                        _b2CharLabels[livingSlot].color = UITheme.AlertRed;
                        _b2CharLabels[livingSlot].text = "!" + shortName;
                    }
                    else if (r.injuryDaysLeft > 0)
                    {
                        _b2CharLabels[livingSlot].color = UITheme.WarmAmber;
                        _b2CharLabels[livingSlot].text = Loc.T($"{shortName}(부)", $"{shortName}(Inj)");
                    }
                    else if (r.isFatigued)
                    {
                        _b2CharLabels[livingSlot].color = UITheme.TextMuted;
                        _b2CharLabels[livingSlot].text = Loc.T($"{shortName}(피)", $"{shortName}(Z)");
                    }
                    else
                    {
                        _b2CharLabels[livingSlot].color = UITheme.TextLight;
                        _b2CharLabels[livingSlot].text = shortName;
                    }
                    livingSlot++;
                }
                else
                {
                    overflowLiving++;
                }
            }
            _b2ActiveLivingCount = livingSlot;
            for (int i = livingSlot; i < _b2CharRoots.Length; i++)
            {
                if (_b2CharRoots[i] != null) _b2CharRoots[i].gameObject.SetActive(false);
            }

            if (_b2AwayBadge != null)
            {
                bool showBadge = awayCount > 0 || overflowLiving > 0;
                _b2AwayBadge.gameObject.SetActive(showBadge);
                if (showBadge)
                {
                    var partsKo = new List<string>();
                    var partsEn = new List<string>();
                    if (overflowLiving > 0)
                    {
                        partsKo.Add($"+{overflowLiving}명 대기");
                        partsEn.Add($"+{overflowLiving} Overflow");
                    }
                    if (awayCount > 0)
                    {
                        partsKo.Add($"터널 원정중 {awayCount}명");
                        partsEn.Add($"{awayCount} Away");
                    }
                    _b2AwayBadge.text = Loc.T($"[{string.Join(" · ", partsKo)}]", $"[{string.Join(" · ", partsEn)}]");
                }
            }

            int maxBeds = FacilitySystem.GetMaxInfirmaryBeds(s);
            for (int i = 0; i < 3; i++)
            {
                bool activeBed = i < maxBeds;
                if (_b2PodImgs[i] != null)
                {
                    _b2PodImgs[i].gameObject.SetActive(activeBed);
                    _b2PodLabels[i].gameObject.SetActive(activeBed);
                    if (activeBed)
                    {
                        if (i < quarantinedList.Count)
                        {
                            var q = quarantinedList[i];
                            _b2PodImgs[i].sprite = ProceduralSprites.GetQuarantinePodSprite(true, q.isConfirmedInfected);
                            _b2PodLabels[i].color = q.isConfirmedInfected ? UITheme.SporeGreen : UITheme.ColdCyan;
                            string qName = Loc.Current == GameLang.KO ? q.nameKo : q.nameEn;
                            _b2PodLabels[i].text = $"{qName} D-{q.quarantineDaysLeft}";
                        }
                        else
                        {
                            _b2PodImgs[i].sprite = ProceduralSprites.GetQuarantinePodSprite(false, false);
                            _b2PodLabels[i].color = UITheme.TextMuted;
                            _b2PodLabels[i].text = Loc.T("빈 병상", "Empty");
                        }
                    }
                }
            }

            var doc = FacilitySystem.FindResident(s, s.b2DoctorId);
            bool docActive = FacilitySystem.IsDoctorActiveAtB2(s);
            if (_b2DoctorImg != null)
            {
                _b2DoctorImg.gameObject.SetActive(doc != null && !doc.isOnExpedition && !doc.isQuarantined);
                _b2DoctorImg.color = docActive ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.8f);
            }

            // 3. B3 Plant
            if (_b3WaterFillImg != null)
            {
                float wr = Mathf.Clamp(s.waterLevel / 100f, 0.05f, 0.96f);
                UITheme.SetAnchors(_b3WaterFillImg.rectTransform, 0.08f, 0.04f, 0.92f, wr);
            }
            if (_b3GenImg != null) _b3GenImg.sprite = ProceduralSprites.GetGeneratorSprite(s.b3PlantLv);
            var eng = FacilitySystem.FindResident(s, s.b3EngineerId);
            bool engActive = FacilitySystem.IsEngineerActiveAtB3(s);
            if (_b3EngImg != null)
            {
                _b3EngImg.gameObject.SetActive(eng != null && !eng.isOnExpedition && !eng.isQuarantined);
                _b3EngImg.color = engActive ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.8f);
            }
            int projFuel = FacilitySystem.CalcProjectedFuelCost(s);
            _fuelAlert = s.fuel < 600 || projFuel > s.fuel;
            if (_b3WarningLed != null && !_fuelAlert) _b3WarningLed.gameObject.SetActive(false);

            // 4. B4 Motorcar & Ghost Track
            bool expOut = s.pendingExpedition != null && s.pendingExpedition.active;
            if (_b4MotorcarImg != null)
            {
                _b4MotorcarImg.gameObject.SetActive(!expOut);
                _b4HeadlightImg.gameObject.SetActive(!expOut);
                _b4AwayBanner.gameObject.SetActive(expOut);
                if (!expOut)
                {
                    _b4MotorcarImg.sprite = ProceduralSprites.GetMotorcarSprite(s.motorcarLv);
                    UpdateOverlay(_b4ModOverlayA, s.moduleSlotA);
                    UpdateOverlay(_b4ModOverlayB, s.moduleSlotB);
                }
                else
                {
                    _b4ModOverlayA.gameObject.SetActive(false);
                    _b4ModOverlayB.gameObject.SetActive(false);
                    _b4AwayBanner.text = Loc.T(
                        $"▶ 야간 터널 작전 중 ({s.pendingExpedition.targetStationId})",
                        $"▶ Crew En Route ({s.pendingExpedition.targetStationId})");
                }
            }

            _deadEndTrainSignal = s.pendingDeliveries.Count > 0 || s.phase == DayPhase.MidnightTrain;
            if (_b4DeadEndGlowA != null && !_deadEndTrainSignal)
            {
                _b4DeadEndGlowA.gameObject.SetActive(false);
                _b4DeadEndGlowB.gameObject.SetActive(false);
            }
            // Dynamic UIParticle rates & UIEffect blackout desaturation
            if (_b1SnowPs != null)
            {
                int temp = FacilitySystem.GetSurfaceTemp(s);
                float severity = Mathf.InverseLerp(-15f, -75f, temp);
                var em = _b1SnowPs.emission;
                em.rateOverTime = Mathf.Lerp(10f, 45f, severity);
            }
            if (_b2SporePs != null)
            {
                var em = _b2SporePs.emission;
                em.rateOverTime = s.contamination >= 10f ? Mathf.Lerp(2f, 28f, (s.contamination - 10f) / 90f) : 0f;
            }
            if (_b3SparkPs != null)
            {
                var em = _b3SparkPs.emission;
                em.rateOverTime = s.blackoutDays > 0 ? 0f : (s.pumpRatio > 1.05f || s.ventRatio > 1.05f ? 10f : 3f);
            }
            int surfTemp = FacilitySystem.GetSurfaceTemp(s);
            UIVisualPolish.SetBlackoutEffect(_b3GenImg, s.blackoutDays > 0);
            UIVisualPolish.ApplyFrostEffect(_b1DioramaBg, surfTemp <= -70);
            UIVisualPolish.ApplySporeAlertEffect(_b2DioramaBg, s.contamination);
        }

        private static void UpdateOverlay(Image img, MotorcarModule mod)
        {
            if (img == null) return;
            bool has = mod != MotorcarModule.None;
            img.gameObject.SetActive(has);
            if (has) img.sprite = ProceduralSprites.GetModuleOverlaySprite(mod);
        }

        public void RefreshCctv(GateContactData c)
        {
            if (c == null || _cctvTintImg == null) return;
            bool raid = c.contactType == GateContactType.RaiderAssault;
            bool trade = c.contactType == GateContactType.TraderCaravan;
            bool hasWarning = c.leadActuallyInfected || c.hasSingleFeverMember;

            if (raid) _cctvTintImg.color = new Color(0.45f, 0.08f, 0.08f, 0.42f);
            else if (hasWarning) _cctvTintImg.color = new Color(0.40f, 0.26f, 0.06f, 0.36f);
            else _cctvTintImg.color = new Color(0.08f, 0.28f, 0.32f, 0.36f);

            int count = raid ? 3 : (trade ? 2 : Mathf.Clamp(c.groupSize, 1, 3));
            for (int i = 0; i < 3; i++)
            {
                var sil = _cctvSilhouettes[i];
                if (sil == null) continue;
                bool show = i < count;
                sil.gameObject.SetActive(show);
                if (show)
                {
                    var role = (i == 0 && !raid && !trade) ? c.leadRole : (trade ? SpecialistRole.Guard : SpecialistRole.None);
                    sil.sprite = (i == 0 && c.mysteryVisualType > 0)
                        ? ProceduralSprites.GetMysteryCharacterSprite(c.mysteryVisualType)
                        : ProceduralSprites.GetCharacterSprite(role, false, raid);
                    sil.color = raid ? new Color(1f, 0.7f, 0.7f, 1f) : new Color(0.75f, 0.94f, 0.98f, 0.95f);
                    UIVisualPolish.ApplyCctvEffect(sil, raid);

                    // Center 1 sprite nicely or spread 2-3 sprites
                    float startX = count == 1 ? 0.32f : (count == 2 ? 0.16f : 0.05f);
                    float step = count == 2 ? 0.34f : 0.30f;
                    UITheme.SetAnchors(sil.rectTransform, startX + i * step, 0.08f, startX + i * step + 0.34f, 0.78f);
                }
            }

            if (_cctvThermalBox != null)
            {
                bool showThermal = !raid && !trade && hasWarning;
                _cctvThermalBox.gameObject.SetActive(showThermal);
                if (showThermal)
                {
                    int targetIdx = count - 1;
                    float startX = count == 1 ? 0.32f : (count == 2 ? 0.16f : 0.05f);
                    float step = count == 2 ? 0.34f : 0.30f;
                    float tx = startX + targetIdx * step;
                    UITheme.SetAnchors(_cctvThermalBox.rectTransform, tx + 0.03f, 0.44f, tx + 0.31f, 0.79f);
                }
            }
        }

        private void Update()
        {
            float t = Time.unscaledTime;

            // Gentle idle breathing for living residents
            for (int i = 0; i < _b2ActiveLivingCount; i++)
            {
                if (_b2CharImgs[i] == null) continue;
                float bob = 1f + Mathf.Sin(t * 2.4f + i * 0.9f) * 0.025f;
                _b2CharImgs[i].rectTransform.localScale = new Vector3(1f, bob, 1f);
            }

            // Stove ember flicker
            if (_b2StoveGlow != null)
            {
                float alpha = _heatRatio > 0.25f ? (0.16f + 0.08f * Mathf.Sin(t * 5.2f)) * Mathf.Clamp01(_heatRatio) : 0.02f;
                _b2StoveGlow.color = new Color(UITheme.WarmAmber.r, UITheme.WarmAmber.g, UITheme.WarmAmber.b, alpha);
            }

            // B3 Ventilation fan spin
            if (_b3FanRotorRt != null && _ventRatio > 0.02f)
            {
                _b3FanRotorRt.Rotate(0f, 0f, -Time.unscaledDeltaTime * _ventRatio * 240f);
            }

            // B3 Fuel warning strobe
            if (_b3WarningLed != null && _fuelAlert)
            {
                _b3WarningLed.gameObject.SetActive(Mathf.Sin(t * 6.5f) > 0f);
            }

            // B4 Ghost Train dead-end tunnel headlight pulse
            if (_b4DeadEndGlowA != null && _deadEndTrainSignal)
            {
                float pulse = 0.25f + 0.75f * Mathf.Abs(Mathf.Sin(t * 2.2f));
                Color c = new Color(UITheme.ColdCyan.r, UITheme.ColdCyan.g, UITheme.ColdCyan.b, pulse);
                _b4DeadEndGlowA.gameObject.SetActive(true);
                _b4DeadEndGlowB.gameObject.SetActive(true);
                _b4DeadEndGlowA.color = c;
                _b4DeadEndGlowB.color = c;
            }

            // CCTV ● REC blink
            if (_cctvRecText != null && _cctvRecText.gameObject.activeInHierarchy)
            {
                bool on = Mathf.Sin(t * 3.2f) > -0.3f;
                _cctvRecText.text = on ? "● REC   CAM-B1 AIRLOCK" : "  REC   CAM-B1 AIRLOCK";
            }
        }
    }
}
