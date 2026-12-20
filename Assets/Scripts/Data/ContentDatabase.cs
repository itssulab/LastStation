using System.Collections.Generic;
using UnityEngine;

namespace LastStation
{
    public static class ContentDatabase
    {
        private static bool _initialized;
        private static readonly List<StationDataSO> _stations = new List<StationDataSO>();
        private static readonly Dictionary<string, StationDataSO> _stationMap = new Dictionary<string, StationDataSO>();
        private static readonly List<TunnelEventSO> _events = new List<TunnelEventSO>();
        private static readonly List<ProtocolChipSO> _chips = new List<ProtocolChipSO>();
        private static readonly Dictionary<string, ProtocolChipSO> _chipMap = new Dictionary<string, ProtocolChipSO>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void OnSubsystemReset()
        {
            // Force validation check on Play Mode entry (handles Reload Domain Disabled + ForceAssetUnload)
            if (_stations.Count == 0 || _stations[0] == null || _events.Count == 0 || _events[0] == null || _chips.Count == 0 || _chips[0] == null)
            {
                _initialized = false;
            }
        }

        public static IReadOnlyList<StationDataSO> Stations
        {
            get { EnsureInit(); return _stations; }
        }

        public static IReadOnlyList<TunnelEventSO> Events
        {
            get { EnsureInit(); return _events; }
        }

        public static IReadOnlyList<ProtocolChipSO> Chips
        {
            get { EnsureInit(); return _chips; }
        }

        public static StationDataSO GetStation(string id)
        {
            EnsureInit();
            if (!string.IsNullOrEmpty(id) && _stationMap.TryGetValue(id, out var so) && so != null)
                return so;
            // Self-heal if Unity unloaded any runtime ScriptableObject
            _initialized = false;
            EnsureInit();
            return !string.IsNullOrEmpty(id) && _stationMap.TryGetValue(id, out var retrySo) ? retrySo : null;
        }

        public static ProtocolChipSO GetChip(string id)
        {
            EnsureInit();
            if (!string.IsNullOrEmpty(id) && _chipMap.TryGetValue(id, out var so) && so != null)
                return so;
            _initialized = false;
            EnsureInit();
            return !string.IsNullOrEmpty(id) && _chipMap.TryGetValue(id, out var retrySo) ? retrySo : null;
        }

        public static TunnelEventSO GetEvent(string id)
        {
            EnsureInit();
            for (int i = 0; i < _events.Count; i++)
            {
                if (_events[i] != null && _events[i].eventId == id)
                    return _events[i];
            }
            _initialized = false;
            EnsureInit();
            for (int i = 0; i < _events.Count; i++)
            {
                if (_events[i] != null && _events[i].eventId == id)
                    return _events[i];
            }
            return _events.Count > 0 ? _events[0] : null;
        }

        public static void EnsureInit()
        {
            bool valid = _initialized
                         && _stations.Count == 19 && _stations[0] != null
                         && _events.Count >= 6 && _events[0] != null
                         && _chips.Count >= 4 && _chips[0] != null;
            if (valid) return;

            _initialized = true;
            LoadOrBuildStations();
            LoadOrBuildEvents();
            LoadOrBuildChips();
        }

        private static void LoadOrBuildStations()
        {
            _stations.Clear();
            _stationMap.Clear();

            var sheets = GameSheetLoader.LoadSynchronously();
            if (sheets != null && sheets.Stations != null && sheets.Stations.Count >= 19)
            {
                foreach (var row in sheets.Stations)
                {
                    if (row == null || string.IsNullOrEmpty(row.Id)) continue;
                    string[] path = string.IsNullOrEmpty(row.PathCsv)
                        ? new string[0]
                        : row.PathCsv.Split('|');
                    AddStation(
                        row.Id, row.ShortKo, row.ShortEn, row.NameKo, row.NameEn, row.NodeType,
                        path, row.BaseFuel, row.BaseParts, row.BaseFood, row.BaseMeds,
                        row.NeverFloods, row.StartsFlooded, new Vector2(row.MapX, row.MapY));
                }
                if (_stations.Count == 19) return;
                _stations.Clear();
                _stationMap.Clear();
            }

            var loaded = Resources.LoadAll<StationDataSO>("SO");
            if (loaded != null && loaded.Length >= 19)
            {
                foreach (var so in loaded)
                {
                    if (so != null && !_stationMap.ContainsKey(so.stationId))
                    {
                        _stations.Add(so);
                        _stationMap[so.stationId] = so;
                    }
                }
                if (_stations.Count == 19) return;
                _stations.Clear();
                _stationMap.Clear();
            }

            // Clean 3-Row S-Snake Seoul Line 5 Map Layout (zero overlap, 134x62 cards!)
            // Row 1 (Top West Line, y = 0.82): 512 -> 518 left-to-right
            AddStation("512", "김포 83m", "Gimpo 83m", "512 김포공항 (83m 송전)", "512 Gimpo Airport (83m Grid)", StationNodeType.Major,
                new[] { "521", "520", "519", "518", "517", "516", "515", "514", "513", "512" },
                1300, 4, 6, 0, true, false, new Vector2(0.08f, 0.82f));

            AddStation("513", "송정", "Songjeong", "513 송정", "513 Songjeong", StationNodeType.Minor,
                new[] { "521", "520", "519", "518", "517", "516", "515", "514", "513" },
                360, 1, 6, 0, false, false, new Vector2(0.21f, 0.82f));

            AddStation("514", "마곡 물류", "Magok Hub", "514 마곡 물류역", "514 Magok Logistics Hub", StationNodeType.Major,
                new[] { "521", "520", "519", "518", "517", "516", "515", "514" },
                880, 3, 22, 1, false, false, new Vector2(0.34f, 0.82f));

            AddStation("515", "발산 의료", "Balsan Med", "515 발산 의료역 (병원B6)", "515 Balsan Medical (B6)", StationNodeType.Major,
                new[] { "521", "520", "519", "518", "517", "516", "515" },
                520, 2, 8, 3, false, false, new Vector2(0.47f, 0.82f));

            AddStation("516", "우장산", "Ujangsan", "516 우장산", "516 Ujangsan", StationNodeType.Minor,
                new[] { "521", "520", "519", "518", "517", "516" },
                380, 2, 6, 0, false, false, new Vector2(0.60f, 0.82f));

            AddStation("517", "화곡", "Hwagok", "517 화곡", "517 Hwagok", StationNodeType.Minor,
                new[] { "521", "520", "519", "518", "517" },
                400, 2, 7, 0, false, false, new Vector2(0.73f, 0.82f));

            AddStation("518", "까치산 분기", "Kkachisan", "518 까치산 (신정지선 분기)", "518 Kkachisan (Depot Jct)", StationNodeType.Branch,
                new[] { "521", "520", "519", "518" },
                500, 3, 8, 0, false, false, new Vector2(0.86f, 0.82f));

            // Row 2 (Middle Band, y = 0.50): 234-3 Sinjeong Depot under 518; main line snakes right-to-left 519 -> 520 -> 521 -> 521-X(Base)
            AddStation("234-3", "신정기지", "Depot 234-3", "234-3 신정차량기지 (부품)", "234-3 Sinjeong Rail Depot", StationNodeType.Major,
                new[] { "521", "520", "519", "518", "234-3" },
                880, 5, 6, 0, true, false, new Vector2(0.91f, 0.50f));

            AddStation("519", "신정", "Sinjeong", "519 신정", "519 Sinjeong", StationNodeType.Minor,
                new[] { "521", "520", "519" },
                420, 2, 6, 0, false, false, new Vector2(0.71f, 0.50f));

            AddStation("520", "목동", "Mokdong", "520 목동", "520 Mokdong", StationNodeType.Minor,
                new[] { "521", "520" },
                440, 2, 8, 0, false, false, new Vector2(0.54f, 0.50f));

            AddStation("521", "오목교", "Omokgyo", "521 오목교", "521 Omokgyo", StationNodeType.Minor,
                new[] { "521" },
                480, 2, 8, 1, false, false, new Vector2(0.37f, 0.50f));

            AddStation("521-X", "양화본진★", "Yanghwa★", "521-X 양화나루 (우리 본진)", "521-X Yanghwa (Command)", StationNodeType.Base,
                new string[0],
                0, 0, 0, 0, true, false, new Vector2(0.20f, 0.50f));

            // Row 3 (Bottom East Line to Han River, y = 0.18): 522 -> 528 left-to-right
            AddStation("522", "양평", "Yangpyeong", "522 양평 (안양천 인접)", "522 Yangpyeong (Stream)", StationNodeType.Minor,
                new[] { "522" },
                400, 2, 6, 0, false, false, new Vector2(0.14f, 0.18f));

            AddStation("523", "영등포구청", "YDP-gu", "523 영등포구청", "523 YDP-gu Office", StationNodeType.Minor,
                new[] { "522", "523" },
                450, 2, 8, 0, false, false, new Vector2(0.27f, 0.18f));

            AddStation("524", "영등포시장*", "YDP Mkt*", "524 영등포시장 (유령승강장)", "524 YDP Market (Ghost Platform)", StationNodeType.Minor,
                new[] { "522", "523", "524" },
                580, 3, 8, 1, false, false, new Vector2(0.40f, 0.18f));

            AddStation("525", "신길", "Singil", "525 신길", "525 Singil", StationNodeType.Minor,
                new[] { "522", "523", "524", "525" },
                400, 2, 6, 0, false, false, new Vector2(0.53f, 0.18f));

            AddStation("526", "여의도 IFC", "Yeouido", "526 여의도 IFC (송전)", "526 Yeouido IFC (Grid)", StationNodeType.Major,
                new[] { "522", "523", "524", "525", "526" },
                1150, 4, 12, 1, false, false, new Vector2(0.66f, 0.18f));

            AddStation("527", "여의나루", "Yeouinaru", "527 여의나루 (방수문 입구)", "527 Yeouinaru (44t Floodgate)", StationNodeType.Gate,
                new[] { "522", "523", "524", "525", "526", "527" },
                500, 3, 4, 0, false, false, new Vector2(0.79f, 0.18f));

            AddStation("528", "마포[탈출]", "Mapo [EXIT]", "528 마포 [한강 돌파·탈출]", "528 Mapo [HAN RIVER EXIT]", StationNodeType.Final,
                new[] { "522", "523", "524", "525", "526", "527", "528" },
                0, 0, 0, 0, false, true, new Vector2(0.93f, 0.18f));
        }

        private static void AddStation(
            string id, string shortKo, string shortEn, string ko, string en, StationNodeType nodeType,
            string[] path, int fuel, int parts, int food, int meds,
            bool neverFloods, bool startsFlooded, Vector2 pos)
        {
            var so = ScriptableObject.CreateInstance<StationDataSO>();
            so.hideFlags = HideFlags.HideAndDontSave;
            so.name = $"Station_{id}";
            so.stationId = id;
            so.shortKo = shortKo;
            so.shortEn = shortEn;
            so.nameKo = ko;
            so.nameEn = en;
            so.nodeType = nodeType;
            so.pathFromBase = path;
            so.baseFuel = fuel;
            so.baseParts = parts;
            so.baseFood = food;
            so.baseMeds = meds;
            so.neverFloods = neverFloods;
            so.startsFlooded = startsFlooded;
            so.mapPos = pos;
            _stations.Add(so);
            _stationMap[id] = so;
        }

        private static void LoadOrBuildEvents()
        {
            _events.Clear();
            var loaded = Resources.LoadAll<TunnelEventSO>("SO");
            if (loaded != null && loaded.Length >= 6)
            {
                _events.AddRange(loaded);
                return;
            }

            AddEvent("EVT_H2S",
                "H2S 20ppm 후각 마비 구간", "H2S 20ppm Olfactory Paralysis Zone",
                "썩은 달걀 냄새가 갑자기 사라졌다. 공기가 맑아진 게 아니라 황화수소 폭발한계 지대다.",
                "The rotten-egg smell suddenly vanished. H2S has numbed your nose near the explosive LEL threshold.",
                true, 0, MotorcarModule.UvcTurret,
                "안전: 제독 미스트 1 소모 + 양압 환기 돌파 (무피해 100%)",
                "Safe: Spend 1 Mist + positive pressure purge (100% safe)",
                "강행: 환기 없이 조명 켜고 전진 (+경유 250L/+부품 1, 단 45% 폭발·감염)",
                "Push: Force through without mist (+250L/+1 Part, 45% blast/infection risk)",
                45, SpecialistRole.Engineer, 250, 1, 8f, true,
                "후퇴: 측면 대피로 우회 (무피해, 보상 50%)",
                "Retreat: Take side service tunnel (Safe, 50% haul)");

            AddEvent("EVT_RATS",
                "침수 선로 변이 쥐 떼", "Flooded Track Mutant Rat Swarm",
                "선로 침수 구간 너머에서 적외선 감시망에 수십 개체 열원이 포착됐다.",
                "Dozens of heat signatures cluster just past the flooded rail tie.",
                true, 0, MotorcarModule.UvcTurret,
                "안전: 제독 미스트 1 분사 후 진압 (무피해 100%)",
                "Safe: Deploy 1 Mist canister to neutralize swarm (100% safe)",
                "강행: 모터카 헤드라이트 점멸·충각 돌파 (+부품 2, 단 40% 대원 노출)",
                "Push: Ram straight through (+2 Parts, 40% spore scratch risk)",
                40, SpecialistRole.Guard, 120, 2, 7f, true,
                "후퇴: 정지 후 선로 회차 (무피해, 보상 50%)",
                "Retreat: Reverse before swarm closes (Safe, 50% haul)");

            AddEvent("EVT_AMBUSH",
                "선로 차단 바리케이드와 약탈단", "Tunnel Barricade & Raiders",
                "폐전동차 대차를 끌고 나와 선로를 막은 무장 약탈단이 통행료를 요구한다.",
                "Armed scavengers derailed a bogie across the rail and demand a toll.",
                false, 120, MotorcarModule.SteelArmor,
                "안전: 경유 120L 바치고 신속 통과 (무피해, 장갑 장착 시 무료)",
                "Safe: Pay 120L diesel toll (Free if Steel Armor equipped)",
                "강행: 바리케이드 정면 돌파 (+경유 300L/+부품 2, 45% 역습 위험)",
                "Push: Smash the barricade (+300L/+2 Parts, 45% ambush damage)",
                45, SpecialistRole.Guard, 300, 2, 5f, false,
                "후퇴: 교전 회피 및 선로 후진 (무피해, 보상 50%)",
                "Retreat: Back off to avoid gunfire (Safe, 50% haul)");

            AddEvent("EVT_SHELTER",
                "고립 대피소 잔여 물자창고", "Collapsed Shelter Supply Locker",
                "무너진 승강장 역무실 너머에 비상 발전기용 보조 드럼통과 구호품이 보인다.",
                "Behind a caved-in station office lie emergency diesel drums and medical crates.",
                false, 90, MotorcarModule.CargoBay,
                "안전: 경유 90L 들여 인양 크레인 가동 (화물칸 장착 시 무료)",
                "Safe: Spend 90L fuel on hoist winching (Free with Cargo Bay)",
                "강행: 균열 천장 아래 수작업 반출 (+경유 220L/+부품 2, 35% 낙반·오염)",
                "Push: Hauling under cracked ceiling (+220L/+2 Parts, 35% collapse)",
                35, SpecialistRole.Engineer, 220, 2, 6f, false,
                "후퇴: 진입 포기 및 복귀 (무피해, 보상 50%)",
                "Retreat: Leave unstable ceiling (Safe, 50% haul)");

            AddEvent("EVT_SURGE",
                "단층 여진과 지하수 역류", "Aftershock & Groundwater Surge",
                "선로 측벽 유공관에서 흙탕물이 뿜어져 나오며 궤도가 빠르게 잠기고 있다.",
                "Side-wall drain pipes burst after a tremor, flooding the rail bed.",
                false, 110, MotorcarModule.DrainPump,
                "안전: 경유 110L 보조 양수 우회 (배수 모듈 장착 시 무료)",
                "Safe: Spend 110L pumping bypass (Free with Drain Module)",
                "강행: 침수 궤도 수중 주행 강행 (+부품 2, 40% 쇼트·포자 유입)",
                "Push: Drive through rising water (+2 Parts, 40% spore surge)",
                40, SpecialistRole.Engineer, 150, 2, 8f, true,
                "후퇴: 수위 안정화 전 철수 (무피해, 보상 50%)",
                "Retreat: Pull back before water rises (Safe, 50% haul)");

            AddEvent("EVT_GHOST10",
                "미개통 구 10호선 유령 연결통로", "Sealed Ghost Line 10 Passage",
                "설계도엔 닫혀 있던 방화셔터 틈새에서 오래된 보급 상자와 균사체 포자가 함께 감지된다.",
                "An old supply cache sits inside a forgotten transfer shaft thick with spores.",
                true, 0, MotorcarModule.UvcTurret,
                "안전: 제독 미스트 1 살포 후 상자 회수 (무피해 100%)",
                "Safe: Sterilize shaft with 1 Mist before looting (100% safe)",
                "강행: 방독면만 믿고 깊숙이 탐색 (+경유 280L/+부품 2, 50% 포자 잠복)",
                "Push: Dive in on filter mask alone (+280L/+2 Parts, 50% infection)",
                50, SpecialistRole.Doctor, 280, 2, 10f, true,
                "후퇴: 셔터 재봉쇄 후 복귀 (무피해, 보상 50%)",
                "Retreat: Reseal the shutter (Safe, 50% haul)");
        }

        private static void AddEvent(
            string id, string tKo, string tEn, string dKo, string dEn,
            bool reqMist, int extraFuel, MotorcarModule prefMod, string sKo, string sEn,
            string pKo, string pEn, int risk, SpecialistRole mitigator, int bFuel, int bParts,
            float failContam, bool failInfect, string rKo, string rEn)
        {
            var so = ScriptableObject.CreateInstance<TunnelEventSO>();
            so.hideFlags = HideFlags.HideAndDontSave;
            so.name = id;
            so.eventId = id;
            so.titleKo = tKo;
            so.titleEn = tEn;
            so.descKo = dKo;
            so.descEn = dEn;
            so.requiresMist = reqMist;
            so.extraFuelCost = extraFuel;
            so.preferredModule = prefMod;
            so.safeTextKo = sKo;
            so.safeTextEn = sEn;
            so.pushTextKo = pKo;
            so.pushTextEn = pEn;
            so.riskChancePct = risk;
            so.specialistMitigator = mitigator;
            so.bonusFuel = bFuel;
            so.bonusParts = bParts;
            so.failContamination = failContam;
            so.failInfectCrew = failInfect;
            so.retreatTextKo = rKo;
            so.retreatTextEn = rEn;
            _events.Add(so);
        }

        private static void LoadOrBuildChips()
        {
            _chips.Clear();
            _chipMap.Clear();

            var sheets = GameSheetLoader.LoadSynchronously();
            if (sheets != null && sheets.Chips != null && sheets.Chips.Count >= 4)
            {
                foreach (var row in sheets.Chips)
                {
                    if (row == null || string.IsNullOrEmpty(row.Id)) continue;
                    AddChip(row.Id, row.NameKo, row.NameEn, row.DescKo, row.DescEn);
                }
                if (_chips.Count >= 4) return;
                _chips.Clear();
                _chipMap.Clear();
            }

            var loaded = Resources.LoadAll<ProtocolChipSO>("SO");
            if (loaded != null && loaded.Length >= 4)
            {
                foreach (var so in loaded)
                {
                    if (so != null && !_chipMap.ContainsKey(so.chipId))
                    {
                        _chips.Add(so);
                        _chipMap[so.chipId] = so;
                    }
                }
                if (_chips.Count >= 4) return;
                _chips.Clear();
                _chipMap.Clear();
            }

            AddChip("CHIP_NIGHT_ECO", "야간 폐열 회수 칩", "Waste-Heat Recovery Chip",
                "난방 전력 수요 -20% 영구 절감.", "Permanently cuts B3 heating load by 20%.");
            AddChip("CHIP_EXTRA_BED", "음압 격리 텐트 칩", "Neg-Pressure Isolation Chip",
                "B2 의무실 격리 병상 +1칸 추가.", "+1 B2 Infirmary isolation bed capacity.");
            AddChip("CHIP_FAST_RAIL", "고속 관제 연동 칩", "Express Track Override Chip",
                "이미 개통한 선로 통과 경유 소모 22L -> 14L.", "Cuts cleared-track transit fuel from 22L to 14L per segment.");
            AddChip("CHIP_STRICT_GATE", "고압 개찰구 차단 칩", "High-Voltage Turnstile Chip",
                "B1 약탈 방어력 +20 및 야간 포자 자연 정화 +2.", "+20 B1 defense and +2% extra nightly spore purge.");
            AddChip("CHIP_HYDRO_LED", "B2 수경 LED 증설 칩", "B2 Hydro-LED Chip",
                "B2 자급 식량 생산 인원 기준 3명->2명당 +1 식량.", "Lowers B2 worker food production threshold from 3 to 2 workers per +1 Food.");
            AddChip("CHIP_SUMP_INVERTER", "인버터 배수 펌프 칩", "Sump Inverter Chip",
                "배수 전력 수요 -20% 및 야간 수위 자연 하강 -1.5% 추가.", "Cuts pump power demand by 20% and adds -1.5% nightly water drain.");
            AddChip("CHIP_THERMAL_SCAN", "적외선 포자 분광 칩", "IR Spore Specter Chip",
                "B1 방폭셔터 Lv.1에서도 정밀 검역 스캔 즉시 활성화.", "Enables Precision Quarantine Scan even at B1 Blast Shutter Lv.1.");
            AddChip("CHIP_DIESEL_ADDITIVE", "극저온 경유 첨가제 칩", "Cryo-Diesel Additive Chip",
                "모터카 원정 기본 작전 연료 소모 -25% 영구 절감.", "Permanently reduces expedition operation fuel cost by 25%.");
            AddChip("CHIP_AUTO_RECYCLE", "폐자재 분해 회수 칩", "Salvage Recycler Chip",
                "개통된 일반 역 재방문 시 보상 하한 20%->35% 상향.", "Raises repeat-visit Minor station loot floor from 20% to 35%.");
            AddChip("CHIP_MORALE_PA", "역내 안내방송 복구 칩", "PA Broadcast Chip",
                "식량 충족 시 매일 불만도 추가 -2% 회복 및 추방 페널티 12%->8%.", "Extra -2% daily Unrest when fed and cuts expulsion penalty from 12% to 8%.");
            AddChip("CHIP_TRAUMA_KIT", "자동 제세동 의무 칩", "Trauma Auto-Kit Chip",
                "부상 회복 속도 +1일/밤 및 기습 요격 부상 확률 -15%.", "+1 faster nightly injury recovery and -15% Counter-Sortie injury chance.");
            AddChip("CHIP_FLOOD_BYPASS", "임시 차수 바이패스 칩", "Flood Bypass Chip",
                "배수 펌프 없이 침수 역 통과 시 추가 경유 80L->35L 및 보상 50%->75%.", "Cuts flooded-track penalty without Drain Pump to +35L fuel and 75% haul.");
            AddChip("CHIP_TRADE_DECODER", "교역 암호 해독 칩", "Trade Cipher Chip",
                "외부 교역단 수령 자원 +25% 증가 및 약탈 협상 비용 -25%.", "Grants +25% trader payouts and -25% raider bribe costs.");
            AddChip("CHIP_LINE0_TRANSPONDER", "제0노선 응답기 칩", "Line 0 Transponder Chip",
                "자정 화차 기본 식량 +2 추가 및 제0노선 이상현상 감지율 2배.", "Adds +2 Midnight Train base food and doubles Line 0 anomaly echo rate.");
        }

        private static void AddChip(string id, string ko, string en, string dKo, string dEn)
        {
            var so = ScriptableObject.CreateInstance<ProtocolChipSO>();
            so.hideFlags = HideFlags.HideAndDontSave;
            so.name = id;
            so.chipId = id;
            so.nameKo = ko;
            so.nameEn = en;
            so.descKo = dKo;
            so.descEn = dEn;
            _chips.Add(so);
            _chipMap[id] = so;
        }
    }
}
