using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LastStation
{
    public partial class PrototypeUIController
    {
        private static Vector2 MapPosToArea(Vector2 raw)
        {
            return new Vector2(raw.x, 0.50f + (raw.y - 0.50f) * 0.90f);
        }

        private void BuildRouteMapModal(RectTransform root)
        {
            _routeModal = UITheme.CreatePanel(root, "RouteMapModal", new Color(0f, 0f, 0f, 0.86f)).gameObject;
            UITheme.SetAnchors(_routeModal.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);

            var box = UITheme.CreatePanel(_routeModal.transform, "Box", UITheme.PanelDark, true);
            _routeBox = box;
            UITheme.SetAnchors(box, 0.03f, 0.04f, 0.97f, 0.96f);
            UITheme.GetOrAddBorder(box, UITheme.Line5Purple, 2f);

            _mapHeaderText = UITheme.CreateText(box, "Header", "", 19, TextAnchor.MiddleLeft, UITheme.Line5Purple, FontStyle.Bold);
            UITheme.SetAnchors(_mapHeaderText.rectTransform, 0.02f, 0.92f, 0.84f, 0.98f);

            _mapCloseBtn = UITheme.CreateButton(box, "CloseBtn", "", UITheme.BtnNormal, 15);
            UITheme.SetAnchors(_mapCloseBtn.GetComponent<RectTransform>(), 0.87f, 0.92f, 0.98f, 0.98f, 4f);
            _mapCloseBtn.onClick.AddListener(() =>
            {
                AudioManager.PlaySfx(AudioManager.SFX_UI_MODAL_CLOSE);
                _routeModal.SetActive(false);
            });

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

            var crewScrollGo = new GameObject("CrewScroll", typeof(RectTransform), typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
            crewScrollGo.transform.SetParent(crewPanel, false);
            var crewScrollRt = crewScrollGo.GetComponent<RectTransform>();
            UITheme.SetAnchors(crewScrollRt, 0.02f, 0.31f, 0.98f, 0.84f);
            crewScrollGo.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.14f);

            _crewListRoot = new GameObject("CrewListContent", typeof(RectTransform)).GetComponent<RectTransform>();
            _crewListRoot.SetParent(crewScrollRt, false);
            _crewListRoot.anchorMin = new Vector2(0f, 1f);
            _crewListRoot.anchorMax = new Vector2(1f, 1f);
            _crewListRoot.pivot = new Vector2(0.5f, 1f);
            _crewListRoot.anchoredPosition = Vector2.zero;
            _crewListRoot.sizeDelta = new Vector2(0f, 180f);

            var crewScroll = crewScrollGo.GetComponent<ScrollRect>();
            crewScroll.viewport = crewScrollRt;
            crewScroll.content = _crewListRoot;
            crewScroll.horizontal = false;
            crewScroll.vertical = true;
            crewScroll.movementType = ScrollRect.MovementType.Clamped;
            crewScroll.scrollSensitivity = 28f;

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

            _mapStabilizeBtn = UITheme.CreateButton(infoPanel, "StabilizeBtn", "", UITheme.BtnSuccess, 14);
            UITheme.SetAnchors(_mapStabilizeBtn.GetComponent<RectTransform>(), 0.03f, 0.04f, 0.48f, 0.23f, 4f);
            _mapStabilizeBtn.onClick.AddListener(() =>
            {
                if (FacilitySystem.TryStabilizeStationFlood(_gm.State, _selectedStationId))
                    _gm.NotifyChanged();
            });
            _mapStabilizeBtn.gameObject.SetActive(false);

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
            _expReturnBox = box;
            UITheme.SetAnchors(box, 0.17f, 0.09f, 0.83f, 0.91f);
            UITheme.GetOrAddBorder(box, UITheme.Line5Purple, 2f);

            _retHeaderText = UITheme.CreateText(box, "Header", "", 20, TextAnchor.MiddleLeft, UITheme.Line5Purple, FontStyle.Bold);
            UITheme.SetAnchors(_retHeaderText.rectTransform, 0.04f, 0.90f, 0.96f, 0.97f);

            _retCrewText = UITheme.CreateText(box, "Crew", "", 14, TextAnchor.MiddleLeft, UITheme.ColdCyan);
            UITheme.SetAnchors(_retCrewText.rectTransform, 0.04f, 0.83f, 0.96f, 0.89f);

            _retTitleText = UITheme.CreateText(box, "EvtTitle", "", 19, TextAnchor.MiddleLeft, UITheme.WarmAmber, FontStyle.Bold);
            UITheme.SetAnchors(_retTitleText.rectTransform, 0.04f, 0.74f, 0.96f, 0.82f);

            _retDescText = UITheme.CreateText(box, "EvtDesc", "", 15, TextAnchor.UpperLeft, UITheme.TextLight);
            UITheme.SetAnchors(_retDescText.rectTransform, 0.04f, 0.56f, 0.96f, 0.73f);

            _retChoiceBtns.Clear();
            for (int i = 0; i < 5; i++)
            {
                int idx = i;
                var btn = UITheme.CreateButton(box, $"RetChoice_{i}", "", UITheme.BtnPrimary, 14);
                btn.onClick.AddListener(() =>
                {
                    int mapped = idx < _retChoiceInkIndices.Count ? _retChoiceInkIndices[idx] : idx;
                    _gm.ResolveDawnExpeditionChoice(mapped);
                });
                btn.gameObject.SetActive(false);
                _retChoiceBtns.Add(btn);
            }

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
                if (!r.isCommander && !r.isQuarantined && !r.isFatigued && !r.isConfirmedInfected && !r.isOnExpedition && r.injuryDaysLeft <= 0)
                    _selectedCrewIds.Add(r.id);
            }
        }

        private void OnLaunchExpeditionClick()
        {
            var s = _gm.State;
            if (s == null || _selectedCrewIds.Count == 0) return;
            if (_gm.LaunchExpedition(_selectedStationId, _selectedCrewIds))
            {
                _diorama.PlayMotorcarLaunch();
                _routeModal.SetActive(false);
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
                bool isExploredNode = isOpen || (rt != null && rt.visitCount > 0) || so.nodeType == StationNodeType.Base || so.nodeType == StationNodeType.Final;
                string regenStr = rt != null && rt.hasRegenIncident ? " ★" : "";
                string specStr = rt != null && rt.trappedSpecialist != SpecialistRole.None && !rt.specialistRescued
                    ? (isExploredNode ? " [+]" : " [?]")
                    : "";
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
                return r == null || r.isCommander || r.isQuarantined || r.isFatigued || r.isConfirmedInfected || r.isOnExpedition || r.injuryDaysLeft > 0;
            });

            int rowIdx = 0;
            const float rowStride = 32f;
            const float btnHeight = 28f;
            for (int i = 0; i < s.residents.Count; i++)
            {
                var r = s.residents[i];
                if (r.isCommander) continue;
                bool eligible = !r.isQuarantined && !r.isFatigued && !r.isConfirmedInfected && !r.isOnExpedition && r.injuryDaysLeft <= 0;
                bool chosen = _selectedCrewIds.Contains(r.id);

                int col = rowIdx % 2;
                int row = rowIdx / 2;
                rowIdx++;

                string lbl = $"{(chosen ? Loc.T("[탑승] ", "[Board] ") : "")}{(Loc.Current == GameLang.KO ? r.nameKo : r.nameEn)} ({FacilitySystem.GetRoleName(r.role)})";
                if (!eligible)
                {
                    if (r.isOnExpedition) lbl += Loc.T(" [원정중]", " [Away]");
                    else if (r.isQuarantined) lbl += Loc.T(" [격리]", " [Iso]");
                    else if (r.isConfirmedInfected) lbl += Loc.T(" [감염]", " [Sick]");
                    else if (r.injuryDaysLeft > 0) lbl += Loc.T(" [부상]", " [Inj]");
                    else lbl += Loc.T(" [피로]", " [Tired]");
                }

                var btn = UITheme.CreateButton(_crewListRoot, $"Crew_{r.id}", lbl, UITheme.BtnNormal, 11);
                var btnRt = btn.GetComponent<RectTransform>();
                float x0 = col * 0.50f;
                btnRt.anchorMin = new Vector2(x0, 1f);
                btnRt.anchorMax = new Vector2(x0 + 0.49f, 1f);
                btnRt.offsetMin = new Vector2(2f, -(row * rowStride + btnHeight + 2f));
                btnRt.offsetMax = new Vector2(-2f, -(row * rowStride + 2f));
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
            int totalRows = Mathf.CeilToInt(rowIdx / 2f);
            _crewListRoot.sizeDelta = new Vector2(0f, Mathf.Max(160f, totalRows * rowStride + 6f));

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

            bool hasFloodBypass = FacilitySystem.HasChip(s, "CHIP_FLOOD_BYPASS");
            string floodDesc = selRt != null && selRt.floodTimer == 0
                ? (hasFloodBypass
                    ? Loc.T("침수 (바이패스 칩: 배수모듈 없이 +35L · 보상75% · 포자+6%)", "Flooded (Bypass Chip: +35L · 75% haul · +6% Spore)")
                    : Loc.T("침수 (배수모듈 없이 +80L · 보상50% · 포자+6% · 노출 · 구출불가)", "Flooded (+80L · 50% haul · +6% Spore · Exposure · No rescue)"))
                : (selRt != null && selRt.floodTimer > 0
                    ? Loc.T($"비상발전기 잔여: {selRt.floodTimer}일 (0일 시 침수 패널티)", $"Flood timer: D-{selRt.floodTimer} (floods at D-0)")
                    : Loc.T("침수 안전 (영구)", "Flood Safe (Permanent)"));
            bool isExplored = (selRt != null && (selRt.isOpened || selRt.visitCount > 0))
                || selSo.nodeType == StationNodeType.Base
                || selSo.nodeType == StationNodeType.Final;
            string specDesc;
            if (selRt != null && selRt.trappedSpecialist != SpecialistRole.None && !selRt.specialistRescued)
            {
                specDesc = isExplored
                    ? Loc.T($"고립 전문가: {FacilitySystem.GetRoleName(selRt.trappedSpecialist, true)}", $"Trapped: {FacilitySystem.GetRoleName(selRt.trappedSpecialist, false)}")
                    : Loc.T("구조 신호: 미확인 생존자 비콘 감지 [?]", "Distress Beacon: Unidentified survivor signal [?]");
            }
            else
            {
                specDesc = isExplored ? Loc.T("고립 전문가 없음", "No trapped specialist") : Loc.T("생존자 신호: 미확인", "Survivor signal: Unknown");
            }
            string haulKo;
            string haulEn;
            if (isExplored)
            {
                haulKo = $"기본 자원: 경유 {selSo.baseFuel}L / 부품 {selSo.baseParts} / 식량 {selSo.baseFood} / 치료제 {selSo.baseMeds}";
                haulEn = $"Base Haul: Fuel {selSo.baseFuel}L / Parts {selSo.baseParts} / Food {selSo.baseFood} / Medkit {selSo.baseMeds}";
            }
            else
            {
                var hintsKo = new List<string>();
                var hintsEn = new List<string>();
                if (selSo.baseMeds > 0) { hintsKo.Add("의료·치료제 구역"); hintsEn.Add("Medical/Medkit Zone"); }
                if (selSo.baseFuel >= 600) { hintsKo.Add("대용량 연료 구역"); hintsEn.Add("Heavy Fuel Zone"); }
                if (selSo.baseParts >= 3) { hintsKo.Add("설비·부품 밀집 구역"); hintsEn.Add("Parts/Machinery Zone"); }
                if (selSo.baseFood >= 12) { hintsKo.Add("식량·보급 구역"); hintsEn.Add("Ration/Supply Zone"); }
                if (hintsKo.Count == 0) { hintsKo.Add("정찰 미완료 (소규모 보급 추정)"); hintsEn.Add("Unscouted (light salvage suspected)"); }
                haulKo = $"정찰 추정: {string.Join(" · ", hintsKo)} (개통 시 수치 공개)";
                haulEn = $"Recon Hint: {string.Join(" · ", hintsEn)} (exact haul revealed once opened)";
            }
            string openDesc = selRt != null && selRt.isOpened
                ? (selSo.nodeType == StationNodeType.Base ? Loc.T("현재 본진", "Command Base") : Loc.T("개통 완료 (재파밍 + 이벤트)", "Opened (Repeat + events)"))
                : Loc.T($"미개통 ({eval.unopenedCount}칸 개척 필요)", $"Unopened ({eval.unopenedCount} seg to breach)");
            string regenDesc = selRt != null && selRt.hasRegenIncident
                ? Loc.T($"★ 재탐색 이벤트: {selRt.regenTitleKo} (+{selRt.regenFuel}L / +{selRt.regenParts}P)\n", $"★ Regen Event: {selRt.regenTitleEn} (+{selRt.regenFuel}L / +{selRt.regenParts} Pt)\n")
                : "";
            string partsStrKo = eval.partsCost > 0 ? $" + 부품 {eval.partsCost}" : "";
            string partsStrEn = eval.partsCost > 0 ? $" + {eval.partsCost} Parts" : "";

            string crewWarn = eval.canLaunch && _selectedCrewIds.Count == 0
                ? Loc.T("[대기] 좌측에서 탑승 대원을 1명 이상 선택하세요.", "[Wait] Select at least 1 crew member on the left.")
                : (eval.canLaunch
                    ? (eval.isManualSalvage
                        ? Loc.T(
                            $"[도보 강행군] 경유 0L · 보상 40% · 불만 +{BalanceConfig.ManualSalvageDiscontentPenalty:0}% · {BalanceConfig.ManualSalvageFrostbiteChancePct}% 동상 부상",
                            $"[Foot March] 0L Fuel · 40% haul · +{BalanceConfig.ManualSalvageDiscontentPenalty:0}% Unrest · {BalanceConfig.ManualSalvageFrostbiteChancePct}% frostbite")
                        : Loc.T("출격 가능 (오후 출발 -> 내일 오전 복귀 및 보고)", "Ready to Dispatch (Returns tomorrow dawn with report)"))
                    : Loc.T($"[출격 불가] {eval.blockReasonKo}", $"[Locked] {eval.blockReasonEn}"));

            _mapDetailText.text = Loc.T(
                $"선택 역: {selSo.nameKo}  |  {openDesc}\n" +
                $"{haulKo}\n" +
                $"상태: {floodDesc} | {specDesc}\n{regenDesc}" +
                $"탑승 대원: {_selectedCrewIds.Count}/{seatCap}명 | 소모 비용: 경유 {eval.fuelCost}L{partsStrKo}\n{crewWarn}",
                $"Station: {selSo.nameEn}  |  {openDesc}\n" +
                $"{haulEn}\n" +
                $"Status: {floodDesc} | {specDesc}\n{regenDesc}" +
                $"Crew: {_selectedCrewIds.Count}/{seatCap} | Cost: {eval.fuelCost}L{partsStrEn}\n{crewWarn}"
            );

            bool showStabilize = selRt != null && selRt.isOpened && selRt.floodTimer >= 0 && _selectedStationId != "528";
            _mapStabilizeBtn.gameObject.SetActive(showStabilize);
            if (showStabilize)
            {
                FacilitySystem.GetStationStabilizeCost(s, out int stabFuel, out int stabParts);
                bool canStab = FacilitySystem.CanStabilizeStationFlood(s, _selectedStationId);
                string costKo = stabParts > 0 ? $"{stabFuel}L · 부품 {stabParts}" : $"{stabFuel}L";
                string costEn = stabParts > 0 ? $"{stabFuel}L · {stabParts} Pt" : $"{stabFuel}L";
                _mapStabilizeBtn.GetComponentInChildren<Text>().text = selRt.floodTimer == 0
                    ? Loc.T($"침수 복구·영구 방수 ({costKo})", $"Drain & Stabilize ({costEn})")
                    : Loc.T($"침수 방지 보수 ({costKo})", $"Stabilize Sump ({costEn})");
                UITheme.StyleButton(_mapStabilizeBtn, canStab, UITheme.BtnSuccess, UITheme.SporeGreen);
                UITheme.SetAnchors(_mapLaunchBtn.GetComponent<RectTransform>(), 0.50f, 0.04f, 0.97f, 0.23f, 4f);
            }
            else
            {
                UITheme.SetAnchors(_mapLaunchBtn.GetComponent<RectTransform>(), 0.03f, 0.04f, 0.97f, 0.23f, 4f);
            }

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
            for (int i = 0; i < _retChoiceBtns.Count; i++)
                _retChoiceBtns[i].gameObject.SetActive(false);

            _retSummaryText.gameObject.SetActive(pe.eventResolved);
            _retConfirmBtn.gameObject.SetActive(pe.eventResolved);

            if (showChoices)
            {
                if (InkTunnelStoryRunner.GetCurrentStep(s, out string inkBody, out var inkChoices) && inkChoices.Count > 0)
                {
                    string[] lines = inkBody.Split(new[] { '\n' }, 2);
                    _retTitleText.text = lines.Length > 0 ? lines[0].Trim() : stName;
                    _retDescText.text = lines.Length > 1 ? lines[1].Trim() : inkBody;

                    // Compress cluttered 4-5 choices into a sharp 60 Seconds!-style 2-3 choice trio
                    _retChoiceInkIndices.Clear();
                    if (inkChoices.Count <= 3)
                    {
                        for (int i = 0; i < inkChoices.Count; i++) _retChoiceInkIndices.Add(i);
                    }
                    else
                    {
                        _retChoiceInkIndices.Add(0); // Slot 1: Best tactical / module / specialist choice
                        int riskIdx = -1;
                        for (int i = 1; i < inkChoices.Count - 1; i++)
                        {
                            string cText = inkChoices[i];
                            if (cText.Contains("강행") || cText.Contains("징발") || cText.Contains("강탈")
                                || cText.Contains("Push") || cText.Contains("Requisition") || cText.Contains("Raid"))
                            {
                                riskIdx = i;
                                break;
                            }
                        }
                        _retChoiceInkIndices.Add(riskIdx > 0 ? riskIdx : 1);
                        _retChoiceInkIndices.Add(inkChoices.Count - 1); // Slot 3: Retreat / safe fallback
                    }

                    int count = Mathf.Min(_retChoiceInkIndices.Count, _retChoiceBtns.Count);
                    bool isCargo2nd = InkTunnelStoryRunner.IsCargoSecondPickActive(out int firstPickedInkIdx);
                    LayoutChoiceButtons(count);
                    for (int i = 0; i < count; i++)
                    {
                        int inkIdx = _retChoiceInkIndices[i];
                        string rawLabel = inkChoices[inkIdx];
                        string displayLabel = ChoiceTextFormatter.Format(rawLabel);
                        var btn = _retChoiceBtns[i];
                        btn.gameObject.SetActive(true);
                        if (isCargo2nd && inkIdx == firstPickedInkIdx)
                        {
                            btn.GetComponentInChildren<Text>().text = Loc.T("[적재 완료] ", "[Loaded] ") + displayLabel;
                            UITheme.StyleButton(btn, false, UITheme.BtnSuccess);
                        }
                        else
                        {
                            btn.GetComponentInChildren<Text>().text = displayLabel;
                            StyleExpeditionChoiceButton(btn, i, rawLabel);
                        }
                    }
                }
                else
                {
                    var evt = ContentDatabase.GetEvent(pe.eventId);
                    _retTitleText.text = Loc.T(evt.titleKo, evt.titleEn);
                    _retDescText.text = Loc.T(evt.descKo, evt.descEn);

                    bool moduleCovers = evt.preferredModule != MotorcarModule.None && FacilitySystem.HasEquippedModule(s, evt.preferredModule);
                    string safeText = (evt.requiresMist && s.mist <= 0 && !moduleCovers)
                        ? Loc.T("안전: 비상 양압 환기 (미스트 대신 경유 90L 소모 · 무피해)", "Safe: Emergency Positive-Pressure Purge (Spend 90L Fuel, 0% spore)")
                        : Loc.T(evt.safeTextKo, evt.safeTextEn);
                    string[] labels = { safeText, Loc.T(evt.pushTextKo, evt.pushTextEn), Loc.T(evt.retreatTextKo, evt.retreatTextEn) };
                    LayoutChoiceButtons(3);
                    for (int i = 0; i < 3; i++)
                    {
                        _retChoiceBtns[i].gameObject.SetActive(true);
                        _retChoiceBtns[i].GetComponentInChildren<Text>().text = labels[i];
                        UITheme.StyleButton(_retChoiceBtns[i], true,
                            i == 0 ? UITheme.BtnPrimary : (i == 1 ? UITheme.BtnDanger : UITheme.BtnNormal),
                            i == 0 ? UITheme.ColdCyan : (i == 1 ? UITheme.AlertRed : (Color?)null));
                    }
                }
            }
            else
            {
                _retSummaryText.text = Loc.T(pe.summaryKo, pe.summaryEn);
                _retConfirmBtn.GetComponentInChildren<Text>().text = Loc.T(
                    "물자 하역 완료 -> 오전 일과 시작",
                    "Unload Cargo → Start Morning Ops");
                UITheme.StyleButton(_retConfirmBtn, true, UITheme.BtnPrimary, UITheme.ColdCyan);
            }
        }

        private void LayoutChoiceButtons(int count)
        {
            if (count <= 0) return;
            const float topY = 0.54f;
            const float botY = 0.04f;
            const float gap = 0.015f;
            float totalH = topY - botY;
            float btnH = Mathf.Min(0.14f, (totalH - gap * (count - 1)) / count);
            float usedH = btnH * count + gap * (count - 1);
            float startY = topY - (totalH - usedH) * 0.5f;

            for (int i = 0; i < count && i < _retChoiceBtns.Count; i++)
            {
                float yMax = startY - i * (btnH + gap);
                float yMin = yMax - btnH;
                UITheme.SetAnchors(_retChoiceBtns[i].GetComponent<RectTransform>(), 0.04f, yMin, 0.96f, yMax, 2f);
            }
        }

        private static void StyleExpeditionChoiceButton(Button btn, int index, string label)
        {
            if (label.Contains("후퇴") || label.Contains("Retreat") || label.Contains("Abort"))
                UITheme.StyleButton(btn, true, UITheme.BtnNormal);
            else if (label.Contains("강행") || label.Contains("징발") || label.Contains("강탈") || label.Contains("Push") || label.Contains("Requisition") || label.Contains("Raid"))
                UITheme.StyleButton(btn, true, UITheme.BtnDanger, UITheme.AlertRed);
            else if (label.Contains("기술자") || label.Contains("의사") || label.Contains("경호원") || label.Contains("포로") || label.Contains("은혜")
                     || label.Contains("Engineer") || label.Contains("Doctor") || label.Contains("Guard") || label.Contains("Captive"))
                UITheme.StyleButton(btn, true, UITheme.BtnPurple, UITheme.Line5Purple);
            else if (label.Contains("식량") || label.Contains("교역") || label.Contains("나눔") || label.Contains("Ration") || label.Contains("Trade") || label.Contains("Share"))
                UITheme.StyleButton(btn, true, UITheme.BtnAmber, UITheme.WarmAmber);
            else if (index == 0)
                UITheme.StyleButton(btn, true, UITheme.BtnPrimary, UITheme.ColdCyan);
            else
                UITheme.StyleButton(btn, true, UITheme.BtnSuccess, UITheme.SporeGreen);
        }
    }
}
