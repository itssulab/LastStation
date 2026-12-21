using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastStation
{
    public static class QuarantineSystem
    {
        private static readonly string[] NamesKo =
        {
            "김태호", "박지연", "이준혁", "최수진", "정우성", "강민지",
            "조현우", "윤서아", "임동건", "한예은", "오승민", "서하늘",
            "배성훈", "신유나", "남도현", "문채원", "류진수", "홍다은",
            "권민수", "황보라", "안재현", "송지효", "전도연", "유승호",
            "장원영", "허성태", "노민우", "고윤정", "양세종", "구교환",
            "차은우", "변요한", "김고은", "박정민", "이솜", "주지훈"
        };
        private static readonly string[] NamesEn =
        {
            "Taeho", "Jiyeon", "Junhyuk", "Sujin", "Woosung", "Minji",
            "Hyunwoo", "Seoah", "Donggun", "Yeeun", "Seungmin", "Haneul",
            "Sunghoon", "Yuna", "Dohyun", "Chaewon", "Jinsu", "Daeun",
            "Minsu", "Bora", "Jaehyun", "Jihyo", "Doyeon", "Seungho",
            "Wonyoung", "Sungtae", "Minwoo", "Yunjung", "Sejong", "Kyohwan",
            "Eunwoo", "Yohan", "Goeun", "Jungmin", "Esom", "Jihoon"
        };

        private static System.Random MakeRng(int seed, int day, int salt)
        {
            unchecked
            {
                uint h = (uint)seed;
                h ^= (uint)(day * 0x9E3779B9);
                h = (h ^ (h >> 16)) * 0x85EBCA6B;
                h ^= (uint)(salt * 0xC2B2AE35);
                h = (h ^ (h >> 13)) * 0xC2B2AE35;
                h ^= h >> 16;
                return new System.Random((int)(h & 0x7FFFFFFF));
            }
        }

        public static void PickUniqueName(GameState s, System.Random rng, out string nameKo, out string nameEn)
        {
            var used = new HashSet<string>();
            if (s != null && s.residents != null)
            {
                for (int i = 0; i < s.residents.Count; i++)
                    if (!string.IsNullOrEmpty(s.residents[i].nameKo)) used.Add(s.residents[i].nameKo);
            }
            int pick = rng != null ? rng.Next(NamesKo.Length) : 0;
            for (int step = 0; step < NamesKo.Length; step++)
            {
                int cand = (pick + step) % NamesKo.Length;
                if (!used.Contains(NamesKo[cand]))
                {
                    nameKo = NamesKo[cand];
                    nameEn = NamesEn[cand];
                    return;
                }
            }
            nameKo = NamesKo[pick];
            nameEn = NamesEn[pick];
        }

        private static GateContactData BuildMysteryStrangerCard(System.Random rng)
        {
            int variant = rng.Next(4);
            GateContactData c;
            switch (variant)
            {
                case 0:
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = "[정체불명] 트렌치코트와 중절모의 사내",
                        titleEn = "[UNKNOWN] Trenchcoat & Fedora Stranger",
                        descKo = "깊게 눌러쓴 페도라 챙 아래 얼굴이 전혀 보이지 않는다. 젖은 코트 주머니에 낡은 손전등과 알 수 없는 금속 칩을 쥐고 조용히 고개를 숙인다.",
                        descEn = "A brimmed fedora hides their face completely. Inside the damp trenchcoat pocket clinks a worn flashlight and an unlabeled metallic chip.",
                        scanClueKo = "[판독 불가] 열화상 반사 차폐 — 체온·감염 여부 확인 실패",
                        scanClueEn = "[UNREADABLE] Thermal shielding detected — vitals inconclusive",
                        isGroup = false,
                        groupSize = 1,
                        leadRole = SpecialistRole.None,
                        mysteryVisualType = 1,
                        carryFood = 2
                    };
                    break;
                case 1:
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = "[정체불명] 구식 쌍통 방독면의 선로원",
                        titleEn = "[UNKNOWN] Vintage Gas-Mask Railman",
                        descKo = "5호선 개통 초기 형식을 닮은 낡은 황동 렌즈 방독면을 쓴 채 아무 말 없이 철로 방향을 가리킨다. 젖은 필터통에서 희미한 쇳소리가 난다.",
                        descEn = "Wearing a relic twin-canister brass-lens mask, they point silently down the dark tunnel. Faint rattling leaks from the rusted filters.",
                        scanClueKo = "[판독 불가] 구식 차폐 마스크로 호흡음·체온 판독 실패",
                        scanClueEn = "[UNREADABLE] Mask blocks respiration audio & thermal lock",
                        isGroup = false,
                        groupSize = 1,
                        leadRole = SpecialistRole.None,
                        mysteryVisualType = 2,
                        carryParts = 1
                    };
                    break;
                case 2:
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = "[정체불명] 은색 서류가방의 침묵자",
                        titleEn = "[UNKNOWN] Mute with Silver Briefcase",
                        descKo = "어두운 후드로 얼굴을 감싼 인물이 차가운 은색 서류가방을 두 팔로 꼭 껴안고 있다. 질문에는 대답 대신 손목에 찬 손전등을 두 번 깜빡인다.",
                        descEn = "A hooded figure cradles a frost-free silver briefcase tightly against their chest. Instead of speaking, they blink a torch twice.",
                        scanClueKo = "[판독 불가] 전자기 노이즈 간섭 — 생체 스캔 오류",
                        scanClueEn = "[UNREADABLE] Heavy EM interference scrambling bio-scanner",
                        isGroup = false,
                        groupSize = 1,
                        leadRole = SpecialistRole.None,
                        mysteryVisualType = 3,
                        carryMeds = 1
                    };
                    break;
                default:
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = "[정체불명] 거꾸로 가는 회중시계의 방랑자",
                        titleEn = "[UNKNOWN] Wanderer with Backward Watch",
                        descKo = "바바리코트 소매 밖으로 내민 손목에 초침이 거꾸로 도는 회중시계가 걸려 있다. \"아직 그 열차 시간이 아닙니다\"라고만 낮게 중얼거린다.",
                        descEn = "A pocketwatch ticking backward dangles from a damp coat cuff. \"It isn't time for that train yet,\" they murmur softly.",
                        scanClueKo = "[판독 불가] 체온계 바늘 진동 이상 — 정밀 검진 불가",
                        scanClueEn = "[UNREADABLE] Sensor needle erratic — vitals unverified",
                        isGroup = false,
                        groupSize = 1,
                        leadRole = SpecialistRole.None,
                        mysteryVisualType = 1,
                        carryMist = 1
                    };
                    break;
            }
            FillCargoSummary(c);
            c.cargoSummaryKo += " · [성향 불명]";
            c.cargoSummaryEn += " · [Intent Unknown]";
            return c;
        }

        public static void GenerateMorningContacts(GameState s)
        {
            s.todayContacts.Clear();
            s.currentContactIndex = 0;

            var rng = MakeRng(s.seed, s.day, 101);

            // Day 1: 5 varied starter arrival scenarios per run seed!
            if (s.day == 1)
            {
                int scenario = rng.Next(5);
                GateContactData tut;
                switch (scenario)
                {
                    case 0:
                        tut = new GateContactData
                        {
                            contactType = GateContactType.SurvivorCard,
                            titleKo = "선임 보선 기술자 & 작업반 (Day 1 초기 합류)",
                            titleEn = "Veteran Rail Engineer & Crew (Day 1)",
                            descKo = "5호선 노후 설비만 15년째 만져 온 선임 기술자와 보선반 시민 2명이 방화셔터를 두드린다. \"울 시간 있으면 펌프부터 돌려. 얼어 죽는 건 공평하거든.\"",
                            descEn = "A veteran Line 5 engineer and two crewmates knock at the shutter. \"Save the tears and grab a wrench—the freeze kills everyone equally.\"",
                            scanClueKo = "[정상] 전원 체온 36.5°C / 호흡기 이상 없음",
                            scanClueEn = "[CLEAR] All 36.5°C · Clear respiration",
                            isGroup = true,
                            groupSize = 3,
                            hasSingleFeverMember = false,
                            leadRole = SpecialistRole.Engineer,
                            leadActuallyInfected = false,
                            carryParts = 1,
                            carryFood = 3
                        };
                        break;
                    case 1:
                        tut = new GateContactData
                        {
                            contactType = GateContactType.SurvivorCard,
                            titleKo = "당직 응급의료팀 (Day 1 초기 합류)",
                            titleEn = "ER Triage Team (Day 1)",
                            descKo = "인근 병원 정전 직후 비상 약품 가방을 챙겨 지하로 내려온 의사와 간호 보조 2명. \"환자 받을 준비가 돼 있나요?\"",
                            descEn = "An ER physician and two clinic staff who fled the blackout with emergency kits. \"Do you have an isolation bed ready?\"",
                            scanClueKo = "[정상] 전원 체온 36.4°C / 호흡기 깨끗함",
                            scanClueEn = "[CLEAR] All 36.4°C · Clear respiration",
                            isGroup = true,
                            groupSize = 3,
                            hasSingleFeverMember = false,
                            leadRole = SpecialistRole.Doctor,
                            leadActuallyInfected = false,
                            carryMeds = 1,
                            carryMist = 1,
                            carryFood = 2
                        };
                        break;
                    case 2:
                        tut = new GateContactData
                        {
                            contactType = GateContactType.SurvivorCard,
                            titleKo = "지하 호송 경호원 & 피난민 (Day 1 초기 합류)",
                            titleEn = "Transit Guard & Evacuees (Day 1)",
                            descKo = "진압 방패를 든 전직 경호원이 시민 2명을 보호하며 B1 셔터를 두드린다. \"앞으로 지상에서 내려오는 놈들, 전부 착하진 않을 겁니다.\"",
                            descEn = "A veteran security guard escorting two citizens pounds on B1. \"Not everyone coming down those stairs will stay friendly.\"",
                            scanClueKo = "[정상] 전원 체온 36.5°C / 호흡기 이상 없음",
                            scanClueEn = "[CLEAR] All 36.5°C · Clear respiration",
                            isGroup = true,
                            groupSize = 3,
                            hasSingleFeverMember = false,
                            leadRole = SpecialistRole.Guard,
                            leadActuallyInfected = false,
                            carryMist = 1,
                            carryFood = 4
                        };
                        break;
                    case 3:
                        tut = new GateContactData
                        {
                            contactType = GateContactType.SurvivorCard,
                            titleKo = "지하상가 식료품 대피 가족 (Day 1 초기 합류)",
                            titleEn = "Subway Market Family (Day 1)",
                            descKo = "셔터가 내리기 직전 매점 통조림을 가득 쓸어 담아 온 시민 3명이다. 전문 기술은 없지만 든든한 비상 식량과 일손을 들고 왔다.",
                            descEn = "Three civilians carrying armloads of canned rations salvaged from the subway mall. No specialists, but ample food and willing hands.",
                            scanClueKo = "[정상] 전원 체온 36.6°C / 호흡기 이상 없음",
                            scanClueEn = "[CLEAR] All 36.6°C · Clear respiration",
                            isGroup = true,
                            groupSize = 3,
                            hasSingleFeverMember = false,
                            leadRole = SpecialistRole.None,
                            leadActuallyInfected = false,
                            carryFood = 8,
                            carryParts = 1
                        };
                        break;
                    default:
                        tut = new GateContactData
                        {
                            contactType = GateContactType.SurvivorCard,
                            titleKo = "비상 경유 수송 기술자 2인조 (Day 1 초기 합류)",
                            titleEn = "Emergency Diesel Haulers (Day 1)",
                            descKo = "보조 경유 드럼통을 손수레에 싣고 선로를 따라 내려온 설비 기술자와 조수다. \"불부터 안 꺼지게 해 두자고요.\"",
                            descEn = "A technician and assistant pushing backup diesel drums down the frozen track. \"Let's keep the lights on first.\"",
                            scanClueKo = "[정상] 전원 체온 36.5°C / 호흡기 이상 없음",
                            scanClueEn = "[CLEAR] All 36.5°C · Clear respiration",
                            isGroup = true,
                            groupSize = 2,
                            hasSingleFeverMember = false,
                            leadRole = SpecialistRole.Engineer,
                            leadActuallyInfected = false,
                            carryFuel = 280,
                            carryParts = 1
                        };
                        break;
                }
                FillCargoSummary(tut);
                s.todayContacts.Add(tut);
                return;
            }

            // Returning Expedition Suspect (only if yesterday's expedition had spore exposure)
            if (s.pendingReturningSuspect)
            {
                var suspect = FacilitySystem.FindResident(s, s.pendingSuspectResidentId);
                if (suspect != null)
                {
                    bool actuallyInfected = suspect.isInfectedLatent || suspect.isConfirmedInfected;
                    var ret = new GateContactData
                    {
                        contactType = GateContactType.ReturningSuspect,
                        titleKo = $"원정 복귀 재검역: {suspect.nameKo} ({FacilitySystem.GetRoleName(suspect.role, true)})",
                        titleEn = $"Returning Crew Re-Scan: {suspect.nameEn} ({FacilitySystem.GetRoleName(suspect.role, false)})",
                        descKo = "어제 터널 원정 중 포자 분진에 노출된 대원이 B1 제독 에어락에서 입역 판정을 기다린다.",
                        descEn = "Crew member exposed to tunnel spores yesterday awaits clearance in the B1 airlock.",
                        scanClueKo = GetScanText(s, actuallyInfected, true, true),
                        scanClueEn = GetScanText(s, actuallyInfected, true, false),
                        cargoSummaryKo = "우리 역 소속 대원 (의무실 격리 관찰 시 치료제 소모 없이 확산 차단)",
                        cargoSummaryEn = "Station personnel (Isolation Bed halts spread · 0 Medkits)",
                        isGroup = false,
                        groupSize = 1,
                        leadActuallyInfected = actuallyInfected,
                        suspectResidentId = suspect.id
                    };
                    s.todayContacts.Add(ret);
                }
                s.pendingReturningSuspect = false;
                s.pendingSuspectResidentId = null;
            }

            // Cross-Phase Story-Linked B1 Contacts (max 1 per morning on Day 4+)
            if (s.day >= 4 && s.todayContacts.Count < 3)
            {
                var storyCard = TryBuildStoryContact(s);
                if (storyCard != null)
                    s.todayContacts.Add(storyCard);
            }

            // Day 2~7: Varied refugees, families, clerks, injured workers, and occasional high-risk temptation
            if (s.day <= 7)
            {
                // Quiet day only 12% on Day 4~7 (never on Day 2~3 so early game stays lively)
                if (s.day >= 4 && s.todayContacts.Count == 0 && rng.Next(100) < 12)
                {
                    FacilitySystem.AddScadaLog(s,
                        "[B1 관문] 눈보라로 인해 오늘 오전은 외부 접근자가 없습니다.",
                        "[B1 GATE] Heavy blizzard—no surface arrivals this morning.");
                    return;
                }

                int cardCount = (s.day >= 3 && s.day <= 6 && rng.Next(100) < 50) ? 2 : 1;
                int firstArchetype = -1;
                for (int i = 0; i < cardCount && s.todayContacts.Count < 3; i++)
                {
                    var subRng = MakeRng(s.seed, s.day, 307 + i * 97);
                    var card = BuildVariedVisitorCard(s, subRng, firstArchetype, out int pickedIdx);
                    if (i == 0) firstArchetype = pickedIdx;
                    s.todayContacts.Add(card);
                }
                return;
            }

            // Day 8+: Surface freezes over (-43C to -60C) -> Armed Raiders & Outpost Traders
            int contactCount = (s.activeCrisis == CrisisType.HeavyRaiderWave || rng.Next(100) < 60) ? 2 : 1;
            for (int i = 0; i < contactCount; i++)
            {
                var subRng = MakeRng(s.seed, s.day, 701 + i * 53);
                if (i == 0 && (s.activeCrisis == CrisisType.HeavyRaiderWave || subRng.Next(100) < 55))
                {
                    int basePower = s.day < 15 ? BalanceConfig.RaiderBaseThreatMid : BalanceConfig.RaiderBaseThreatLate;
                    int popThreat = Mathf.Max(0, s.residents.Count - BalanceConfig.RaiderPopThreatThreshold) * BalanceConfig.RaiderThreatPerExtraPop;
                    int power = basePower + popThreat + (s.activeCrisis == CrisisType.HeavyRaiderWave ? 25 : 0);

                    s.todayContacts.Add(new GateContactData
                    {
                        contactType = GateContactType.RaiderAssault,
                        titleKo = s.activeCrisis == CrisisType.HeavyRaiderWave ? "대규모 무장 약탈단 습격!" : "인근 역 무장 약탈단 접근",
                        titleEn = s.activeCrisis == CrisisType.HeavyRaiderWave ? "Heavy Raider Assault!" : "Armed Raider Raid",
                        descKo = $"극지 방한복과 산소 절단기를 든 약탈단이 B1 셔터를 노린다. (습격 위협도 {power})",
                        descEn = $"Arctic-geared raiders with cutting torches are breaching B1 Blast Shutter. (Threat {power})",
                        scanClueKo = $"현재 B1 방어력: {GetB1DefensePower(s)}  vs  습격력: {power}",
                        scanClueEn = $"Current B1 Defense: {GetB1DefensePower(s)}  vs  Threat: {power}",
                        cargoSummaryKo = GetB1DefensePower(s) >= power ? "예상 결과: 무피해 방어 가능" : "경고: 방어력 부족 시 경유 300L 또는 식량 10 약탈!",
                        cargoSummaryEn = GetB1DefensePower(s) >= power ? "Forecast: Defense holds" : "Warning: Breach loses 300L Fuel or 10 Food!",
                        raidPower = power
                    });
                }
                else
                {
                    s.todayContacts.Add(BuildTraderCard(subRng));
                }
            }
        }

        private static GateContactData TryBuildStoryContact(GameState s)
        {
            if (FacilitySystem.HasStoryFlag(s, "helped_locals") && !FacilitySystem.HasStoryFlag(s, "envoy_visited"))
            {
                return new GateContactData
                {
                    contactType = GateContactType.TraderCaravan,
                    titleKo = "[스토리 사절] 오목교 연맹 대표 서윤",
                    titleEn = "[STORY ENVOY] Seoyun of Omokgyo Confederation",
                    descKo = "오목교 생존자 대표 서윤이 직접 5호선 선로를 걸어 찾아왔다. \"양화나루의 호의는 잊지 않았습니다. 우선 우호 물물교환부터 시작하죠.\"",
                    descEn = "Omokgyo representative Seoyun walked the dark track to your shutter. \"We remember Yanghwa's mercy. Let's start with a friendly trade.\"",
                    scanClueKo = "요청: 경유 120L  ->  제공: 설비 부품 2 (자치연맹 호감↑)",
                    scanClueEn = "Give: 120L Fuel  ->  Receive: 2 Parts (Republic Arc+)",
                    cargoSummaryKo = "연맹 사절 특별 교역 (수락 시 서윤 대표단과 신뢰 강화)",
                    cargoSummaryEn = "Special envoy trade (accepting strengthens Confederation ties)",
                    giveType = ResourceType.Fuel,
                    giveAmount = 120,
                    receiveType = ResourceType.Parts,
                    receiveAmount = 2,
                    storyFlagOnAnyResolve = "envoy_visited",
                    storyFlagOnAccept = "envoy_trade_ok"
                };
            }

            if (FacilitySystem.HasStoryFlag(s, "airlift_signal") && !FacilitySystem.HasStoryFlag(s, "marcus_courier"))
            {
                return new GateContactData
                {
                    contactType = GateContactType.TraderCaravan,
                    titleKo = "[스토리 연락] 마커스의 송정 항공 연락병",
                    titleEn = "[STORY COURIER] Marcus's Songjeong Runner",
                    descKo = "항공 정비사 마커스가 보낸 연락병이 121.5MHz 중계 주파수 쪽지를 들고 셔터 앞에 섰다. \"마커스 씨가 비상 식량만 조금 나누어 주면 항공용 예비 부품을 넘기랍니다.\"",
                    descEn = "A runner sent by aviation mechanic Marcus holds a 121.5MHz frequency card. \"Marcus says spare a few rations and this avionics part is yours.\"",
                    scanClueKo = "요청: 식량 6  ->  제공: 설비 부품 2 (구조기 암호 보강)",
                    scanClueEn = "Give: 6 Food  ->  Receive: 2 Parts (Airlift Cipher+)",
                    cargoSummaryKo = "마커스 연락병 특별 교역 (구조기 아크 연계)",
                    cargoSummaryEn = "Marcus courier trade (links into Airlift Arc)",
                    giveType = ResourceType.Food,
                    giveAmount = 6,
                    receiveType = ResourceType.Parts,
                    receiveAmount = 2,
                    storyFlagOnAnyResolve = "marcus_courier",
                    storyFlagOnAccept = "marcus_trade_ok"
                };
            }

            if (FacilitySystem.HasStoryFlag(s, "spore_sample") && !FacilitySystem.HasStoryFlag(s, "cult_pilgrim"))
            {
                var pilgrim = new GateContactData
                {
                    contactType = GateContactType.SurvivorCard,
                    titleKo = "[스토리 접촉] 심부 포자 순례자 (치료제·미스트)",
                    titleEn = "[STORY CONTACT] Deep Spore Pilgrim (Medkit & Mist)",
                    descKo = "푸른빛 유리병을 품에 안은 생존자가 떨림 없는 목소리로 말한다. \"영하 60도에서도 얼지 않는 온기가 여기 모인다는 소문을 들었습니다.\"",
                    descEn = "A calm stranger clutching a glowing vial speaks without shivering. \"Word travels down the bores—you hold the spore that defies -60°C.\"",
                    scanClueKo = "[의심] 체온 37.9°C · 소매에 발광 포자 미세 분진",
                    scanClueEn = "[SUSPECT] 37.9°C · Faint bioluminescent spore dust on cuffs",
                    isGroup = false,
                    groupSize = 1,
                    leadRole = SpecialistRole.None,
                    leadActuallyInfected = true,
                    carryMeds = 1,
                    carryMist = 1,
                    storyFlagOnAnyResolve = "cult_pilgrim",
                    storyFlagOnAccept = "cult_pilgrim_admitted"
                };
                FillCargoSummary(pilgrim);
                return pilgrim;
            }

            return null;
        }

        private static GateContactData BuildVariedVisitorCard(GameState s, System.Random rng, int avoidIndex, out int pickedIndex)
        {
            // Day 2+: ~22% chance to spawn an unpredictable Mysterious Stranger
            if (s.day >= 2 && s.day <= 14 && rng.Next(100) < 22)
            {
                pickedIndex = -2;
                return BuildMysteryStrangerCard(rng);
            }

            var visitorSheet = GameSheetLoader.LoadSynchronously()?.Visitors;
            if (visitorSheet != null && visitorSheet.Count > 0)
            {
                pickedIndex = rng.Next(visitorSheet.Count);
                if (pickedIndex == avoidIndex && visitorSheet.Count > 1)
                    pickedIndex = (pickedIndex + 1 + rng.Next(visitorSheet.Count - 1)) % visitorSheet.Count;

                var row = visitorSheet[pickedIndex];
                if (row != null)
                {
                    bool sus = row.SuspiciousPct >= 100 || (row.SuspiciousPct > 0 && rng.Next(100) < row.SuspiciousPct);
                    bool inf = sus && (row.InfectPct >= 100 || (row.InfectPct > 0 && rng.Next(100) < row.InfectPct));
                    bool spy = s.day >= 3 && sus && !inf && row.LeadRole != SpecialistRole.Doctor && rng.Next(100) < 22;
                    int fuel = row.CarryFuelMax > row.CarryFuelMin
                        ? rng.Next(row.CarryFuelMin, row.CarryFuelMax)
                        : row.CarryFuelMin;
                    int food = row.CarryFoodMax > row.CarryFoodMin
                        ? rng.Next(row.CarryFoodMin, row.CarryFoodMax)
                        : row.CarryFoodMin;

                    string titleKo = fuel > 0 ? $"{row.TitleKo} (+{fuel}L)" : row.TitleKo;
                    string titleEn = fuel > 0 ? $"{row.TitleEn} (+{fuel}L)" : row.TitleEn;

                    var sheetCard = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = titleKo,
                        titleEn = titleEn,
                        descKo = row.DescKo,
                        descEn = row.DescEn,
                        scanClueKo = GetScanText(s, inf, sus, true),
                        scanClueEn = GetScanText(s, inf, sus, false),
                        isGroup = row.IsGroup,
                        groupSize = Mathf.Max(1, row.GroupSize),
                        hasSingleFeverMember = row.HasSingleFever,
                        leadRole = row.LeadRole,
                        leadActuallyInfected = inf,
                        isRaiderSpy = spy,
                        carryFuel = fuel,
                        carryFood = food,
                        carryParts = row.CarryParts,
                        carryMeds = row.CarryMeds,
                        carryMist = row.CarryMist
                    };
                    FillCargoSummary(sheetCard);
                    return sheetCard;
                }
            }

            // Fallback hardcoded 10 archetypes
            pickedIndex = rng.Next(10);
            if (pickedIndex == avoidIndex)
                pickedIndex = (pickedIndex + 1 + rng.Next(8)) % 10;

            GateContactData c;
            switch (pickedIndex)
            {
                case 0: // Shivering Convenience Store Clerk (Green Citizen + Food, frostbite fever mostly harmless!)
                {
                    bool fever = true;
                    bool inf = rng.Next(100) < 15; // 85% just frostbite!
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = "지하상가 편의점 직원 (시민 1명)",
                        titleEn = "Subway Convenience Clerk (1 Citizen)",
                        descKo = "얼어붙은 상가 매점에서 남은 레토르트 식량 배낭을 메고 내려온 청년. 추위에 입술이 파랗게 질려 떨고 있다.",
                        descEn = "A shivering store clerk carrying a backpack of canned rations from an upper mall.",
                        scanClueKo = GetScanText(s, inf, fever, true),
                        scanClueEn = GetScanText(s, inf, fever, false),
                        isGroup = false,
                        groupSize = 1,
                        leadRole = SpecialistRole.None,
                        leadActuallyInfected = inf,
                        carryFood = rng.Next(6, 10)
                    };
                    break;
                }
                case 1: // Clean Apartment Couple / Office Workers (2 Green Citizens, light food, safe manpower)
                {
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = "동파된 오피스텔 대피 주민 (시민 2명)",
                        titleEn = "Frozen High-Rise Evacuees (2 Citizens)",
                        descKo = "보일러가 터진 지상 건물을 버리고 지하철 출구를 찾아 내려온 건강한 남녀 두 명이다.",
                        descEn = "Two healthy residents fleeing a frozen apartment block looking for shelter and work.",
                        scanClueKo = GetScanText(s, false, false, true),
                        scanClueEn = GetScanText(s, false, false, false),
                        isGroup = true,
                        groupSize = 2,
                        hasSingleFeverMember = false,
                        leadRole = SpecialistRole.None,
                        leadActuallyInfected = false,
                        carryFood = 4
                    };
                    break;
                }
                case 2: // Pharmacy Survivor (Green Citizen carrying Antifungal Meds, suspicious cough)
                {
                    bool inf = rng.Next(100) < 25;
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = "약국 약제사 조수 (시민 1명 · 의약품 소지)",
                        titleEn = "Pharmacy Assistant (1 Citizen · Meds)",
                        descKo = "역전 약국 진열장에서 치료제 상자를 챙겨 내려온 생존자. 화산재를 마셨는지 연신 마른기침을 한다.",
                        descEn = "Fled a surface pharmacy clutching crates of medkits, hacking from volcanic ash.",
                        scanClueKo = GetScanText(s, inf, true, true),
                        scanClueEn = GetScanText(s, inf, true, false),
                        isGroup = false,
                        groupSize = 1,
                        leadRole = SpecialistRole.None,
                        leadActuallyInfected = inf,
                        carryMeds = 1,
                        carryFood = 2
                    };
                    break;
                }
                case 3: // 3-Person Refugee Family with 1 Fever Member (Group Split Dilemma!)
                {
                    bool inf = rng.Next(100) < 35;
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = "얕은 역 탈출 3인 가족 (1명 고열)",
                        titleEn = "3-Person Refugee Family (1 High Fever)",
                        descKo = "배수펌프가 멈춰 얼어붙은 인근 역에서 탈출한 세 가족. 뒤따라온 한 명이 38.3°C 발열 증세를 보인다.",
                        descEn = "A family of 3 fleeing a flooded shallow station. One member registers a 38.3°C fever.",
                        scanClueKo = GetScanText(s, inf, true, true),
                        scanClueEn = GetScanText(s, inf, true, false),
                        isGroup = true,
                        groupSize = 3,
                        hasSingleFeverMember = true,
                        leadRole = SpecialistRole.None,
                        leadActuallyInfected = inf,
                        carryFood = 5,
                        carryMist = 1
                    };
                    break;
                }
                case 4: // Retired Security Officer / Soldier (Blue Guard + Mist, clean)
                {
                    bool sus = false;
                    bool inf = false;
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = "전직 호송 경비원 (경호원 1명)",
                        titleEn = "Ex-Transit Security Officer (1 Guard)",
                        descKo = "방독면과 진압 장비를 갖춘 전직 경비원. B1 관문 수비를 돕겠다며 합류를 제안한다.",
                        descEn = "An equipped security veteran offering to guard B1 against raiders.",
                        scanClueKo = GetScanText(s, inf, sus, true),
                        scanClueEn = GetScanText(s, inf, sus, false),
                        isGroup = false,
                        groupSize = 1,
                        leadRole = SpecialistRole.Guard,
                        leadActuallyInfected = inf,
                        carryMist = 1,
                        carryFood = 2
                    };
                    break;
                }
                case 5: // ER Triage Physician / Medic (Blue Doctor + Meds, NO diesel!)
                {
                    bool sus = rng.Next(100) < 25;
                    bool inf = sus && rng.Next(100) < 25;
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = "고립 응급실 당직 의사 (의사 1명)",
                        titleEn = "Stranded ER Physician (1 Doctor)",
                        descKo = "환자들을 대피시키다 병원 본관 정전으로 고립됐던 의사. 왕진 가방에 치료제만 챙겨 내려왔다.",
                        descEn = "An ER doctor carrying a medical kit after the surface clinic froze.",
                        scanClueKo = GetScanText(s, inf, sus, true),
                        scanClueEn = GetScanText(s, inf, sus, false),
                        isGroup = false,
                        groupSize = 1,
                        leadRole = SpecialistRole.Doctor,
                        leadActuallyInfected = inf,
                        carryMeds = 1
                    };
                    break;
                }
                case 6: // 4-Person Construction Work Team (1 Guard/Engineer + 3 Citizens + Parts, 1 Fever!)
                {
                    bool inf = rng.Next(100) < 35;
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = "4인 지하 보수 작업반 (부품 소지 · 1명 발열)",
                        titleEn = "4-Person Tunnel Repair Crew (1 Fever)",
                        descKo = "철골 자재와 설비 부품을 챙겨 온 4인 작업반. 반장(경호 가능)은 멀쩡하나 막내 인부 1명이 38.4°C 고열이다.",
                        descEn = "Four tunnel workers hauling spare parts. The foreman is healthy, but 1 worker has a 38.4°C fever.",
                        scanClueKo = GetScanText(s, inf, true, true),
                        scanClueEn = GetScanText(s, inf, true, false),
                        isGroup = true,
                        groupSize = 4,
                        hasSingleFeverMember = true,
                        leadRole = SpecialistRole.Guard,
                        leadActuallyInfected = inf,
                        carryParts = 2,
                        carryFood = 3
                    };
                    break;
                }
                case 7: // Substation Technician (Blue Engineer + Parts, no fuel, clean)
                {
                    bool sus = false;
                    bool inf = false;
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = "변전소 전기 설비원 (기술자 1명)",
                        titleEn = "Substation Electrician (1 Engineer)",
                        descKo = "인근 변전소 폐쇄 후 예비 배전 부품 가방을 들고 찾아온 전기 기술자다.",
                        descEn = "A substation technician carrying circuit breakers and spare plant parts.",
                        scanClueKo = GetScanText(s, inf, sus, true),
                        scanClueEn = GetScanText(s, inf, sus, false),
                        isGroup = false,
                        groupSize = 1,
                        leadRole = SpecialistRole.Engineer,
                        leadActuallyInfected = inf,
                        carryParts = 2
                    };
                    break;
                }
                case 8: // High-Risk Greed Temptation: Infected-suspicion Trucker/Engineer with Diesel!
                {
                    bool inf = rng.Next(100) < 50;
                    int fuelAmt = rng.Next(300, 430);
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = $"[고위험 유혹] 비상 경유 운반 기술자 (+{fuelAmt}L)",
                        titleEn = $"[High-Risk] Diesel Hauler Engineer (+{fuelAmt}L)",
                        descKo = $"손수레에 비상 경유 드럼통({fuelAmt}L)을 싣고 온 설비 기술자. 숨을 거칠게 몰아쉬며 체온이 높다!",
                        descEn = $"An engineer hauling {fuelAmt}L of emergency diesel by handcart—labored breathing and high fever.",
                        scanClueKo = GetScanText(s, inf, true, true),
                        scanClueEn = GetScanText(s, inf, true, false),
                        isGroup = false,
                        groupSize = 1,
                        leadRole = SpecialistRole.Engineer,
                        leadActuallyInfected = inf,
                        carryFuel = fuelAmt,
                        carryParts = 0
                    };
                    break;
                }
                default: // Case 9: Sanitation Worker with Mist Canisters (Green Citizen + 2 Mist, clean)
                {
                    bool sus = false;
                    bool inf = false;
                    c = new GateContactData
                    {
                        contactType = GateContactType.SurvivorCard,
                        titleKo = "구청 방역 창고 관리인 (시민 1명 · 제독제)",
                        titleEn = "Municipal Sanitation Worker (1 Citizen)",
                        descKo = "방역 자재 창고에서 차아염소산 제독 미스트 카트리지 2통을 챙겨 온 중년 시민이다.",
                        descEn = "A municipal worker carrying 2 Decon Mist cartridges salvaged from storage.",
                        scanClueKo = GetScanText(s, inf, sus, true),
                        scanClueEn = GetScanText(s, inf, sus, false),
                        isGroup = false,
                        groupSize = 1,
                        leadRole = SpecialistRole.None,
                        leadActuallyInfected = inf,
                        carryMist = 2,
                        carryFood = 2
                    };
                    break;
                }
            }

            FillCargoSummary(c);
            if (s.day >= 3 && !c.leadActuallyInfected && c.leadRole != SpecialistRole.Doctor
                && c.scanClueKo != null && !c.scanClueKo.Contains("정상") && rng.Next(100) < 22)
            {
                c.isRaiderSpy = true;
            }
            return c;
        }

        private static void FillCargoSummary(GateContactData c)
        {
            var ko = new List<string>();
            var en = new List<string>();
            string roleKo = FacilitySystem.GetRoleName(c.leadRole, true);
            string roleEn = FacilitySystem.GetRoleName(c.leadRole, false);
            if (c.isGroup)
            {
                ko.Add(c.leadRole != SpecialistRole.None ? $"인원 {c.groupSize}명({roleKo} 1 포함)" : $"시민 {c.groupSize}명");
                en.Add(c.leadRole != SpecialistRole.None ? $"{c.groupSize} ppl (incl. 1 {roleEn})" : $"{c.groupSize} Citizens");
            }
            else
            {
                ko.Add($"{roleKo} 1명");
                en.Add($"1 {roleEn}");
            }

            if (c.carryFuel > 0) { ko.Add($"경유 +{c.carryFuel}L"); en.Add($"Fuel +{c.carryFuel}L"); }
            if (c.carryFood > 0) { ko.Add($"식량 +{c.carryFood}"); en.Add($"Food +{c.carryFood}"); }
            if (c.carryParts > 0) { ko.Add($"부품 +{c.carryParts}"); en.Add($"Parts +{c.carryParts}"); }
            if (c.carryMeds > 0) { ko.Add($"치료제 +{c.carryMeds}"); en.Add($"Medkit +{c.carryMeds}"); }
            if (c.carryMist > 0) { ko.Add($"제독미스트 +{c.carryMist}"); en.Add($"Mist +{c.carryMist}"); }

            c.cargoSummaryKo = "합류/지참: " + string.Join(" · ", ko);
            c.cargoSummaryEn = "Brings: " + string.Join(" · ", en);
        }

        private static GateContactData BuildTraderCard(System.Random rng)
        {
            int variant = rng.Next(3);
            if (variant == 0)
            {
                return new GateContactData
                {
                    contactType = GateContactType.TraderCaravan,
                    titleKo = "외부 거점 교역단 (긴급 경유 거래)",
                    titleEn = "Salvage Caravan (Diesel Deal)",
                    descKo = "방한 장갑차를 탄 타 거점 상인이 식량 12를 주면 경유 500L를 넘기겠다고 제안한다.",
                    descEn = "Armored traders from another bunker offer 500L Diesel for 12 Food.",
                    scanClueKo = "교환 조건: 식량 -12  ->  경유 +500L",
                    scanClueEn = "Barter: -12 Food  ->  +500L Diesel",
                    cargoSummaryKo = "외부 상인 (역내 입주하지 않고 물자만 교환)",
                    cargoSummaryEn = "External trader (Barter only, does not join station)",
                    giveType = ResourceType.Food,
                    giveAmount = 12,
                    receiveType = ResourceType.Fuel,
                    receiveAmount = 500
                };
            }
            if (variant == 1)
            {
                return new GateContactData
                {
                    contactType = GateContactType.TraderCaravan,
                    titleKo = "여의도 정찰 교역단 (부품 매입)",
                    titleEn = "Yeouido Salvage Caravan (Parts)",
                    descKo = "설비 부품 2개를 넘기면 비상 경유 550L를 즉시 급유해 주겠다고 제안한다.",
                    descEn = "They offer 550L of emergency Diesel in exchange for 2 Equipment Parts.",
                    scanClueKo = "교환 조건: 설비 부품 -2  ->  경유 +550L",
                    scanClueEn = "Barter: -2 Parts  ->  +550L Diesel",
                    cargoSummaryKo = "외부 상인 (역내 입주하지 않고 물자만 교환)",
                    cargoSummaryEn = "External trader (Barter only, does not join station)",
                    giveType = ResourceType.Parts,
                    giveAmount = 2,
                    receiveType = ResourceType.Fuel,
                    receiveAmount = 550
                };
            }
            return new GateContactData
            {
                contactType = GateContactType.TraderCaravan,
                titleKo = "병원 탈출 구호팀 (의약품 교환)",
                titleEn = "Hospital Supply Runners",
                descKo = "경유 240L를 나눠주면 치료제 2개를 넘겨주겠다고 한다.",
                descEn = "They will trade 2 Medkits for 240L of Diesel.",
                scanClueKo = "교환 조건: 경유 -240L  ->  치료제 +2",
                scanClueEn = "Barter: -240L Fuel  ->  +2 Medkits",
                cargoSummaryKo = "외부 상인 (역내 입주하지 않고 물자만 교환)",
                cargoSummaryEn = "External trader (Barter only, does not join station)",
                giveType = ResourceType.Fuel,
                giveAmount = 240,
                receiveType = ResourceType.Meds,
                receiveAmount = 2
            };
        }

        private static string GetScanText(GameState s, bool actuallyInfected, bool suspicious, bool ko)
        {
            bool highPrecision = s.b1DoorLv >= 2 || FacilitySystem.IsDoctorActiveAtB2(s) || FacilitySystem.HasChip(s, "CHIP_THERMAL_SCAN");
            if (highPrecision)
            {
                if (actuallyInfected)
                    return ko ? "[정밀 스캔] 38.4°C + 호흡기 포자 반응 유력! (격리 입역 권장)" : "[Precision Scan] 38.4°C + spore trace likely! (Isolation advised)";
                if (suspicious)
                    return ko ? "[정밀 스캔] 37.9°C 미열 — 단순 동상 발열 가능성 높음" : "[Precision Scan] 37.9°C mild fever — likely harmless frostbite";
                return ko ? "[정밀 스캔] 정상 수치 (36.5°C, 포자 음성)" : "[Precision Scan] CLEAR (36.5°C · Negative)";
            }

            if (actuallyInfected || suspicious)
                return ko ? "[Lv.1 스캔] 발열(38.1~38.3°C) 감지 — 단순 동상인지 포자 잠복인지 판별 불가 (병상 격리 관찰 시 치료제 소모 0)"
                          : "[Lv.1 Scan] Fever (38.2°C) — frostbite or spores? (Isolation Bed requires 0 Medkits)";
            return ko ? "[Lv.1 스캔] 정상 체온 (36.5°C) / 외관 특이사항 없음" : "[Lv.1 Scan] Normal temp (36.5°C) · No anomalies";
        }

        public static int GetB1DefensePower(GameState s)
        {
            int def = s.b1DoorLv * 30;
            if (FacilitySystem.IsGuardActiveAtB1(s)) def += 40;
            if (FacilitySystem.HasChip(s, "CHIP_STRICT_GATE")) def += 20;
            int workerDef = Mathf.Min(BalanceConfig.MaxWorkerDefenseBonus, FacilitySystem.GetActiveBaseWorkers(s) * BalanceConfig.WorkerDefenseBonusPerPerson);
            def += workerDef;
            return def;
        }

        public static int GetRaiderBribeFuel(GameState s)
        {
            return FacilitySystem.HasChip(s, "CHIP_TRADE_DECODER")
                ? Mathf.RoundToInt(BalanceConfig.RaiderBribeFuel * 0.75f)
                : BalanceConfig.RaiderBribeFuel;
        }

        public static int GetRaiderBribeFood(GameState s)
        {
            return FacilitySystem.HasChip(s, "CHIP_TRADE_DECODER")
                ? Mathf.RoundToInt(BalanceConfig.RaiderBribeFood * 0.75f)
                : BalanceConfig.RaiderBribeFood;
        }

        public static bool CanBribeRaiders(GameState s)
        {
            return s != null && (s.fuel >= GetRaiderBribeFuel(s) || s.food >= GetRaiderBribeFood(s));
        }

        public static void ResolveSurvivorChoice(GameState s, GateContactData c, int choice)
        {
            // choice: 0 = AdmitAll, 1 = QuarantineInfirmary (Observation, 0 Meds!), 2 = SplitBanishFever (Group), 3 = RejectAll
            var rng = MakeRng(s.seed, s.day, 911 + s.currentContactIndex * 37);

            if (c.contactType == GateContactType.ReturningSuspect)
            {
                var r = FacilitySystem.FindResident(s, c.suspectResidentId);
                if (choice == 1)
                {
                    if (FacilitySystem.GetOccupiedInfirmaryBeds(s) < FacilitySystem.GetMaxInfirmaryBeds(s) && r != null)
                    {
                        FacilitySystem.ClearFloorSlotsFor(s, r.id);
                        r.isQuarantined = true;
                        r.isObservationOnly = true;
                        r.quarantineDaysLeft = 1;
                        AudioManager.PlaySfx(AudioManager.SFX_AIRLOCK_HISS);
                        FacilitySystem.AddScadaLog(s,
                            $"[검역] 복귀 대원 {r.nameKo} 음압 병상 관찰 격리 (치료제 소모 0, 확산 차단).",
                            $"[GATE] {r.nameEn} placed in Isolation Bed (0 Medkits, spread blocked).");
                    }
                    else
                    {
                        return;
                    }
                }
                else if (choice == 3)
                {
                    if (r != null)
                    {
                        FacilitySystem.ClearFloorSlotsFor(s, r.id);
                        s.residents.Remove(r);
                        s.banishCount++;
                        s.discontent = Mathf.Min(100f, s.discontent + 12f);
                        AudioManager.PlaySfx(AudioManager.SFX_SHUTTER_SLAM);
                        FacilitySystem.AddScadaLog(s,
                            $"[추방] 원정 대원 {r.nameKo} 카드 정지 추방 (불만 +12%).",
                            $"[GATE] Returning crew {r.nameEn} expelled (+12% Unrest).");
                    }
                }
                else
                {
                    FacilitySystem.AddScadaLog(s, "[검역] 복귀 대원 일반 구역 입역 허가.", "[GATE] Returning crew cleared to enter.");
                }
                AdvanceContact(s);
                return;
            }

            if (choice == 3) // RejectAll
            {
                AudioManager.PlaySfx(AudioManager.SFX_SHUTTER_SLAM);
                if (c.isRaiderSpy && c.interrogated)
                {
                    s.parts += 1;
                    s.discontent = Mathf.Max(0f, s.discontent - 3f);
                    AudioManager.PlaySfx(AudioManager.SFX_EVENT_SUCCESS);
                    FacilitySystem.AddScadaLog(s,
                        "[첩자 적발!] 심문으로 약탈단 첩자를 색출해 장비 부품 +1 노획 (불만 -3%).",
                        "[SPY CAUGHT] Interrogation exposed a raider scout—seized +1 Part (-3% Unrest).");
                }
                else
                {
                    AudioManager.PlaySfx(AudioManager.SFX_UI_DENY);
                    FacilitySystem.AddScadaLog(s, $"[개찰구] {c.titleKo} 입역 거부.", $"[GATE] {c.titleEn} denied entry.");
                    if (s.day >= 3 && GameRng.NextInt(s, 100) < 30)
                        EchoSystem.ScheduleEcho(s, 3, "rejected_revenge", c.titleKo, c.titleEn);
                }
                if (!string.IsNullOrEmpty(c.storyFlagOnAnyResolve))
                    FacilitySystem.SetStoryFlag(s, c.storyFlagOnAnyResolve);
                AdvanceContact(s);
                return;
            }

            if (choice == 2 && c.isGroup && c.hasSingleFeverMember) // SplitBanishFever
            {
                AudioManager.PlaySfx(AudioManager.SFX_SHUTTER_SLAM);
                s.discontent = Mathf.Min(100f, s.discontent + 15f);
                s.banishCount++;
                if (rng.Next(100) < 25)
                {
                    FacilitySystem.AddScadaLog(s,
                        "[개찰구] 발열자 분리 추방 통보 -> 남은 일행이 반발하여 전원 떠났습니다! (불만 +15%)",
                        "[GATE] Split expulsion rejected—remaining group walked out (+15% Unrest).");
                    AdvanceContact(s);
                    return;
                }

                GrantLoot(s, c);
                int countToAdd = Mathf.Max(1, c.groupSize - 1);
                AddResidentsFromCard(s, c, countToAdd, false, false, rng);
                FacilitySystem.AddScadaLog(s,
                    $"[개찰구] 발열자 1명 분리 추방 후 {countToAdd}명 입역 (감염 위험 0%, 불만 +15%).",
                    $"[GATE] Expelled fevered member, admitted {countToAdd} (0% spore risk, +15% Unrest).");
                AdvanceContact(s);
                return;
            }

            if (choice == 1) // Quarantine in Infirmary (Observation!)
            {
                if (c.isRaiderSpy)
                {
                    AudioManager.PlaySfx(AudioManager.SFX_SHUTTER_SLAM);
                    s.discontent = Mathf.Max(0f, s.discontent - 2f);
                    FacilitySystem.AddScadaLog(s,
                        "[에어락 적발] 격리 검문 중 약탈단 첩자의 무전기를 발견해 즉시 추방했습니다! (피해 0)",
                        "[AIRLOCK CATCH] Disguised raider scout caught during isolation check and expelled (0 loss).");
                    AdvanceContact(s);
                    return;
                }
                if (FacilitySystem.GetOccupiedInfirmaryBeds(s) >= FacilitySystem.GetMaxInfirmaryBeds(s))
                    return;

                GrantLoot(s, c);
                AddResidentsFromCard(s, c, c.groupSize, c.leadActuallyInfected, true, rng);
                if (!string.IsNullOrEmpty(c.storyFlagOnAnyResolve))
                    FacilitySystem.SetStoryFlag(s, c.storyFlagOnAnyResolve);
                if (!string.IsNullOrEmpty(c.storyFlagOnAccept))
                    FacilitySystem.SetStoryFlag(s, c.storyFlagOnAccept);
                AudioManager.PlaySfx(AudioManager.SFX_AIRLOCK_HISS);
                FacilitySystem.AddScadaLog(s,
                    $"[개찰구] {c.titleKo} 입역 — 발열 의심자 음압 병상 관찰 격리 (치료제 소모 0).",
                    $"[GATE] {c.titleEn} admitted—suspect placed in Isolation Bed (0 Medkits).");
                AdvanceContact(s);
                return;
            }

            // choice == 0: AdmitAll directly without quarantine
            if (c.isRaiderSpy)
            {
                int stolenFuel = Mathf.Min(s.fuel, 160);
                if (stolenFuel > 0)
                {
                    s.fuel -= stolenFuel;
                    s.discontent = Mathf.Min(100f, s.discontent + 8f);
                    AudioManager.PlaySfx(AudioManager.SFX_RAIDER_ALARM);
                    FacilitySystem.AddScadaLog(s,
                        $"[첩자 잠입!] 위장 생존자가 야간에 경유 {stolenFuel}L를 훔쳐 도주했습니다! (불만 +8%)",
                        $"[SABOTAGE] Disguised raider scout stole {stolenFuel}L Diesel and fled (+8% Unrest).");
                }
                else
                {
                    int stolenFood = Mathf.Min(s.food, 5);
                    s.food -= stolenFood;
                    s.discontent = Mathf.Min(100f, s.discontent + 8f);
                    AudioManager.PlaySfx(AudioManager.SFX_RAIDER_ALARM);
                    FacilitySystem.AddScadaLog(s,
                        $"[첩자 잠입!] 위장 생존자가 식량 {stolenFood}개를 훔쳐 도주했습니다! (불만 +8%)",
                        $"[SABOTAGE] Disguised raider scout stole {stolenFood} Food and fled (+8% Unrest).");
                }
                AdvanceContact(s);
                return;
            }
            GrantLoot(s, c);
            AddResidentsFromCard(s, c, c.groupSize, c.leadActuallyInfected, false, rng);
            if (!string.IsNullOrEmpty(c.storyFlagOnAnyResolve))
                FacilitySystem.SetStoryFlag(s, c.storyFlagOnAnyResolve);
            if (!string.IsNullOrEmpty(c.storyFlagOnAccept))
                FacilitySystem.SetStoryFlag(s, c.storyFlagOnAccept);
            AudioManager.PlaySfx(AudioManager.SFX_TURNSTILE_PASS);
            FacilitySystem.AddScadaLog(s,
                $"[개찰구] {c.titleKo} 전원 일반 입역 허가.",
                $"[GATE] {c.titleEn} admitted directly.");
            AdvanceContact(s);
        }

        public static void ResolveRaider(GameState s, GateContactData c, int choice = 0)
        {
            // choice: 0 = Hold Shutter, 1 = Bribe/Negotiate, 2 = Counter-Sortie (+30 Def, injury risk)
            if (choice == 1)
            {
                int bribeFuel = GetRaiderBribeFuel(s);
                int bribeFood = GetRaiderBribeFood(s);
                if (s.fuel >= bribeFuel)
                {
                    s.fuel -= bribeFuel;
                    s.discontent = Mathf.Min(100f, s.discontent + BalanceConfig.RaiderBribeDiscontent);
                    AudioManager.PlaySfx(AudioManager.SFX_UI_CONFIRM);
                    FacilitySystem.AddScadaLog(s,
                        $"[협상 타결] 약탈단에게 경유 {bribeFuel}L를 내주고 철수시켰습니다. (불만 +{BalanceConfig.RaiderBribeDiscontent:0}%)",
                        $"[NEGOTIATED] Paid raiders {bribeFuel}L Diesel to withdraw (+{BalanceConfig.RaiderBribeDiscontent:0}% Unrest).");
                }
                else if (s.food >= bribeFood)
                {
                    s.food -= bribeFood;
                    s.discontent = Mathf.Min(100f, s.discontent + BalanceConfig.RaiderBribeDiscontent);
                    FacilitySystem.AddScadaLog(s,
                        $"[협상 타결] 약탈단에게 식량 {bribeFood}개를 내주고 철수시켰습니다. (불만 +{BalanceConfig.RaiderBribeDiscontent:0}%)",
                        $"[NEGOTIATED] Paid raiders {bribeFood} Food to withdraw (+{BalanceConfig.RaiderBribeDiscontent:0}% Unrest).");
                }
                else
                {
                    return;
                }
                AdvanceContact(s);
                return;
            }

            if (choice == 2)
            {
                AudioManager.PlaySfx(AudioManager.SFX_RAIDER_CLASH);
                int sortieDef = GetB1DefensePower(s) + BalanceConfig.RaiderSortieDefenseBonus;
                var defenders = new List<ResidentData>();
                for (int i = 0; i < s.residents.Count; i++)
                {
                    var r = s.residents[i];
                    if (!r.isCommander && !r.isOnExpedition && !r.isQuarantined && r.injuryDaysLeft <= 0)
                        defenders.Add(r);
                }

                ResidentData chosen = defenders.Count > 0 ? defenders[GameRng.NextInt(s, defenders.Count)] : null;

                if (sortieDef >= c.raidPower)
                {
                    s.parts += BalanceConfig.RaiderSortieSalvageParts;
                    int injPct = Mathf.Max(5, BalanceConfig.RaiderSortieWinInjuryChancePct - (FacilitySystem.HasChip(s, "CHIP_TRAUMA_KIT") ? 15 : 0));
                    bool injured = chosen != null && GameRng.NextInt(s, 100) < injPct;
                    if (injured)
                    {
                        FacilitySystem.ClearFloorSlotsFor(s, chosen.id);
                        chosen.injuryDaysLeft = BalanceConfig.RaiderSortieInjuryDays;
                    }
                    string injKo = injured ? $" / {chosen.nameKo} 부상" : "";
                    string injEn = injured ? $" / {chosen.nameEn} injured" : "";
                    FacilitySystem.AddScadaLog(s,
                        $"[기습 요격 성공!] 역공 방어력({sortieDef}) >= 습격({c.raidPower}). 노획 부품 +{BalanceConfig.RaiderSortieSalvageParts}{injKo}!",
                        $"[COUNTER-SORTIE WIN] Sortie ({sortieDef}) >= Raid ({c.raidPower}). Salvaged +{BalanceConfig.RaiderSortieSalvageParts} Pt{injEn}!");
                }
                else
                {
                    s.raidFailCount++;
                    if (s.fuel >= 180)
                    {
                        s.fuel -= 180;
                        s.discontent = Mathf.Min(100f, s.discontent + 10f);
                        FacilitySystem.AddScadaLog(s,
                            $"[기습 요격 실패] 역공({sortieDef}) < 습격({c.raidPower}). 경유 180L 손실 + 불만 +10%.",
                            $"[SORTIE FAILED] Defense ({sortieDef}) < Raid ({c.raidPower}). Lost 180L Diesel + 10% Unrest.");
                    }
                    else
                    {
                        int lostFood = Mathf.Min(s.food, 6);
                        s.food -= lostFood;
                        s.discontent = Mathf.Min(100f, s.discontent + 10f);
                        FacilitySystem.AddScadaLog(s,
                            $"[기습 요격 실패] 역공({sortieDef}) < 습격({c.raidPower}). 식량 {lostFood} 손실 + 불만 +10%.",
                            $"[SORTIE FAILED] Defense ({sortieDef}) < Raid ({c.raidPower}). Lost {lostFood} Food + 10% Unrest.");
                    }
                    if (chosen != null)
                    {
                        FacilitySystem.ClearFloorSlotsFor(s, chosen.id);
                        chosen.injuryDaysLeft = BalanceConfig.RaiderSortieInjuryDays;
                        FacilitySystem.AddScadaLog(s,
                            $"[교전 부상] {chosen.nameKo} 기습전 중 부상 (의무실 요양 필요).",
                            $"[SORTIE INJURY] {chosen.nameEn} wounded in clash (requires recovery).");
                    }
                }
                AdvanceContact(s);
                return;
            }

            // choice == 0: Hold the Shutter (clean defense, no free parts farming)
            AudioManager.PlaySfx(AudioManager.SFX_RAIDER_CLASH);
            int def = GetB1DefensePower(s);
            if (def >= c.raidPower)
            {
                FacilitySystem.AddScadaLog(s,
                    $"[방어 성공] B1 방어력({def}) >= 약탈단({c.raidPower}). 무피해 격퇴!",
                    $"[DEFENSE] B1 Defense ({def}) repelled Raiders ({c.raidPower}) cleanly.");
            }
            else
            {
                s.raidFailCount++;
                if (s.fuel >= 300)
                {
                    s.fuel -= 300;
                    s.discontent = Mathf.Min(100f, s.discontent + 15f);
                    FacilitySystem.AddScadaLog(s,
                        "[방어 실패] 약탈단에게 경유 300L 약탈당함! (불만 +15%)",
                        "[BREACH] Raiders looted 300L Diesel (+15% Unrest).");
                }
                else
                {
                    int lostFood = Mathf.Min(s.food, 10);
                    s.food -= lostFood;
                    s.discontent = Mathf.Min(100f, s.discontent + 15f);
                    FacilitySystem.AddScadaLog(s,
                        $"[방어 실패] 식량 {lostFood} 약탈당함! (불만 +15%)",
                        $"[BREACH] Raiders stole {lostFood} Food (+15% Unrest).");
                }
            }
            AdvanceContact(s);
        }

        public static void ResolveTrader(GameState s, GateContactData c, bool accept)
        {
            if (accept && HasResource(s, c.giveType, c.giveAmount))
            {
                ModifyResource(s, c.giveType, -c.giveAmount);
                int recv = FacilitySystem.HasChip(s, "CHIP_TRADE_DECODER")
                    ? Mathf.CeilToInt(c.receiveAmount * 1.25f)
                    : c.receiveAmount;
                ModifyResource(s, c.receiveType, recv);
                string bonusKo = recv > c.receiveAmount ? $" (암호 해독 +{recv - c.receiveAmount})" : "";
                string bonusEn = recv > c.receiveAmount ? $" (Cipher +{recv - c.receiveAmount})" : "";
                AudioManager.PlaySfx(AudioManager.SFX_UI_CONFIRM);
                if (!string.IsNullOrEmpty(c.storyFlagOnAccept))
                    FacilitySystem.SetStoryFlag(s, c.storyFlagOnAccept);
                FacilitySystem.AddScadaLog(s, $"[교역 성사] {c.scanClueKo}{bonusKo}", $"[TRADE] {c.scanClueEn}{bonusEn}");
            }
            else
            {
                AudioManager.PlaySfx(AudioManager.SFX_UI_DENY);
                FacilitySystem.AddScadaLog(s, "[교역 종료] 교역단이 셔터 밖으로 철수했습니다.", "[TRADE] Caravan departed.");
            }
            if (!string.IsNullOrEmpty(c.storyFlagOnAnyResolve))
                FacilitySystem.SetStoryFlag(s, c.storyFlagOnAnyResolve);
            AdvanceContact(s);
        }

        private static void GrantLoot(GameState s, GateContactData c)
        {
            s.fuel = Mathf.Min(s.maxFuel, s.fuel + c.carryFuel);
            s.food += c.carryFood;
            s.parts += c.carryParts;
            s.meds += c.carryMeds;
            s.mist += c.carryMist;
        }

        private static void AddResidentsFromCard(GameState s, GateContactData c, int count, bool hasInfected, bool quarantineSuspect, System.Random rng)
        {
            // Leader is index 0; fever/quarantined member is index (count - 1) so group leaders stay healthy!
            int suspectIdx = count - 1;
            var usedNames = new HashSet<string>();
            for (int e = 0; e < s.residents.Count; e++)
                usedNames.Add(s.residents[e].nameKo);

            for (int i = 0; i < count; i++)
            {
                int namePick = rng.Next(NamesKo.Length);
                for (int step = 0; step < NamesKo.Length; step++)
                {
                    int cand = (namePick + step) % NamesKo.Length;
                    if (!usedNames.Contains(NamesKo[cand]))
                    {
                        namePick = cand;
                        break;
                    }
                }
                usedNames.Add(NamesKo[namePick]);

                SpecialistRole role = (i == 0) ? c.leadRole : SpecialistRole.None;
                bool isSuspect = (i == suspectIdx);
                bool inf = isSuspect && hasInfected;
                bool quar = isSuspect && quarantineSuspect;

                var r = new ResidentData
                {
                    id = $"RES_{s.day}_{s.residents.Count}_{i}_{rng.Next(9999)}",
                    nameKo = NamesKo[namePick],
                    nameEn = NamesEn[namePick],
                    tier = role != SpecialistRole.None ? PassTier.Blue : PassTier.Green,
                    role = role,
                    isCommander = false,
                    sporeStage = inf ? SporeStage.Latent : SporeStage.Clean,
                    sporeStageDays = 0,
                    isInfectedLatent = inf,
                    latentDaysLeft = (inf && !quar) ? 2 : 0,
                    isConfirmedInfected = false,
                    isObservationOnly = quar,
                    isQuarantined = quar,
                    quarantineDaysLeft = quar ? 1 : 0,
                    infectedByNameKo = inf ? c.titleKo : "",
                    infectedByNameEn = inf ? c.titleEn : "",
                    infectedDay = inf ? s.day : 0,
                    isMystery = (i == 0 && c.mysteryVisualType > 0),
                    mysteryVisualType = (i == 0) ? c.mysteryVisualType : 0
                };
                FacilitySystem.AssignNamedSpecialistIfNeeded(s, r);
                s.residents.Add(r);
                FacilitySystem.AutoAssignSpecialistIfEmpty(s, r);
                if (r.isMystery)
                    EchoSystem.ScheduleEcho(s, rng.Next(1, 3), "mystery_reveal", r.nameKo, r.nameEn);
                if (inf && !quar)
                {
                    if (string.IsNullOrEmpty(s.lastPlagueSourceKo))
                    {
                        s.lastPlagueSourceKo = r.nameKo;
                        s.lastPlagueSourceEn = r.nameEn;
                    }
                    EchoSystem.ScheduleEcho(s, 2, "admitted_cough_burst", r.nameKo, r.nameEn);
                }
            }
        }

        private static void AdvanceContact(GameState s)
        {
            s.currentContactIndex++;
            FacilitySystem.CheckGameOver(s);

            // Auto-transition to AfternoonExpedition once all morning contacts are handled
            if (s.phase == DayPhase.MorningGate && s.currentContactIndex >= s.todayContacts.Count)
            {
                for (int i = 0; i < s.residents.Count; i++)
                    s.residents[i].isFatigued = false;
                s.phase = DayPhase.AfternoonExpedition;
                FacilitySystem.AddScadaLog(s,
                    "[오전 완료] 오후 5호선 원정 단계로 전환됨. (전일 원정 대원 피로 회복)",
                    "[MORNING DONE] Afternoon Line 5 Expedition active. (Crew fatigue cleared)");
            }
            SaveSystem.Save(s);
        }

        public static bool HasResource(GameState s, ResourceType t, int amt)
        {
            switch (t)
            {
                case ResourceType.Fuel:  return s.fuel >= amt;
                case ResourceType.Food:  return s.food >= amt;
                case ResourceType.Meds:  return s.meds >= amt;
                case ResourceType.Parts: return s.parts >= amt;
                case ResourceType.Mist:  return s.mist >= amt;
                default:                 return false;
            }
        }

        public static void ModifyResource(GameState s, ResourceType t, int delta)
        {
            switch (t)
            {
                case ResourceType.Fuel:  s.fuel = Mathf.Clamp(s.fuel + delta, 0, s.maxFuel); break;
                case ResourceType.Food:  s.food = Mathf.Max(0, s.food + delta); break;
                case ResourceType.Meds:  s.meds = Mathf.Max(0, s.meds + delta); break;
                case ResourceType.Parts: s.parts = Mathf.Max(0, s.parts + delta); break;
                case ResourceType.Mist:  s.mist = Mathf.Max(0, s.mist + delta); break;
            }
        }
    }
}
