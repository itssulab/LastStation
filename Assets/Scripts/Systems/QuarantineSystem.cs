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

        public static void GenerateMorningContacts(GameState s)
        {
            s.todayContacts.Clear();
            s.currentContactIndex = 0;

            var rng = MakeRng(s.seed, s.day, 101);

            // Day 1 fixed tutorial group: 3-person rail crew (1 Engineer + 2 Citizens)
            if (s.day == 1)
            {
                var tut = new GateContactData
                {
                    contactType = GateContactType.SurvivorCard,
                    titleKo = "3인 선로 점검 작업반 (Day 1 초기 합류)",
                    titleEn = "3-Person Rail Maintenance Crew (Day 1)",
                    descKo = "대정전 직전 대피 중이던 지하철 보선 작업반 3명이 방화셔터를 두드린다. 기술자 1명과 일반 시민 2명이다.",
                    descEn = "Three rail maintenance workers caught in the blackout knock on the shutter. 1 Engineer and 2 Citizens.",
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
                        cargoSummaryKo = "우리 역 소속 대원 (의무실 격리 관찰 시 약 소모 없이 확산 차단)",
                        cargoSummaryEn = "Station personnel (Isolation Bed halts spread · 0 Meds)",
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

        private static GateContactData BuildVariedVisitorCard(GameState s, System.Random rng, int avoidIndex, out int pickedIndex)
        {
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
                        descKo = "역전 약국 진열장에서 항진균제 상자를 챙겨 내려온 생존자. 화산재를 마셨는지 연신 마른기침을 한다.",
                        descEn = "Fled a surface pharmacy clutching crates of antifungals, hacking from volcanic ash.",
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
                        descKo = "환자들을 대피시키다 병원 본관 정전으로 고립됐던 의사. 왕진 가방에 항진균제만 챙겨 내려왔다.",
                        descEn = "An ER doctor carrying a medical kit with antifungals after the surface clinic froze.",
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
            if (c.carryMeds > 0) { ko.Add($"항진균제 +{c.carryMeds}"); en.Add($"Meds +{c.carryMeds}"); }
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
                descKo = "경유 240L를 나눠주면 항진균제 2개를 넘겨주겠다고 한다.",
                descEn = "They will trade 2 Antifungals for 240L of Diesel.",
                scanClueKo = "교환 조건: 경유 -240L  ->  항진균제 +2",
                scanClueEn = "Barter: -240L Fuel  ->  +2 Meds",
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
                return ko ? "[Lv.1 스캔] 발열(38.1~38.3°C) 감지 — 단순 동상인지 포자 잠복인지 판별 불가 (병상 격리 관찰 시 약 소모 0)"
                          : "[Lv.1 Scan] Fever (38.2°C) — frostbite or spores? (Isolation Bed requires 0 Meds)";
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
                            $"[검역] 복귀 대원 {r.nameKo} 음압 병상 관찰 격리 (약 소모 0, 확산 차단).",
                            $"[GATE] {r.nameEn} placed in Isolation Bed (0 Meds, spread blocked).");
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
                    FacilitySystem.AddScadaLog(s, Loc.T("[검역] 복귀 대원 일반 구역 입역 허가.", "[Gate] Returning crew cleared to enter."));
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
                }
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
                AudioManager.PlaySfx(AudioManager.SFX_AIRLOCK_HISS);
                FacilitySystem.AddScadaLog(s,
                    $"[개찰구] {c.titleKo} 입역 — 발열 의심자 음압 병상 관찰 격리 (약 소모 0).",
                    $"[GATE] {c.titleEn} admitted—suspect placed in Isolation Bed (0 Meds).");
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
            AudioManager.PlaySfx(AudioManager.SFX_TURNSTILE_PASS);
            FacilitySystem.AddScadaLog(s, Loc.T(
                $"[개찰구] {c.titleKo} 전원 일반 입역 허가.",
                $"[Gate] {c.titleEn} admitted directly."));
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
                    string injKo = injured ? $" / {chosen.nameKo} 부상({BalanceConfig.RaiderSortieInjuryDays}일)" : "";
                    string injEn = injured ? $" / {chosen.nameEn} injured ({BalanceConfig.RaiderSortieInjuryDays}d)" : "";
                    FacilitySystem.AddScadaLog(s, Loc.T(
                        $"[기습 요격 성공!] 역공 방어력({sortieDef}) >= 습격({c.raidPower}). 노획 부품 +{BalanceConfig.RaiderSortieSalvageParts}{injKo}!",
                        $"[Counter-Sortie Win!] Sortie ({sortieDef}) >= Raid ({c.raidPower}). Salvaged +{BalanceConfig.RaiderSortieSalvageParts} Parts{injEn}!"));
                }
                else
                {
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
                        FacilitySystem.AddScadaLog(s, Loc.T(
                            $"[교전 부상] {chosen.nameKo} 기습전 중 부상 ({BalanceConfig.RaiderSortieInjuryDays}일 요양 필요).",
                            $"[Sortie Injury] {chosen.nameEn} wounded in clash ({BalanceConfig.RaiderSortieInjuryDays}d recovery)."));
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
                FacilitySystem.AddScadaLog(s, Loc.T(
                    $"[방어 성공] B1 방어력({def}) >= 약탈단({c.raidPower}). 무피해 격퇴!",
                    $"[Defense] B1 Defense ({def}) repelled Raiders ({c.raidPower}) cleanly!"));
            }
            else
            {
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
                FacilitySystem.AddScadaLog(s, Loc.T($"[교역 성사] {c.scanClueKo}{bonusKo}", $"[Trade] {c.scanClueEn}{bonusEn}"));
            }
            else
            {
                AudioManager.PlaySfx(AudioManager.SFX_UI_DENY);
                FacilitySystem.AddScadaLog(s, Loc.T("[교역 종료] 교역단이 셔터 밖으로 철수했습니다.", "[Trade] Caravan departed."));
            }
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
                    isInfectedLatent = inf,
                    latentDaysLeft = (inf && !quar) ? 2 : 0,
                    isConfirmedInfected = false,
                    isObservationOnly = quar,
                    isQuarantined = quar,
                    quarantineDaysLeft = quar ? 1 : 0
                };
                s.residents.Add(r);
                FacilitySystem.AutoAssignSpecialistIfEmpty(s, r);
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
                FacilitySystem.AddScadaLog(s, Loc.T(
                    "[오전 완료] 오후 5호선 원정 단계로 전환됨. (전일 원정 대원 피로 회복)",
                    "[Morning Done] Afternoon Line 5 Expedition phase active. (Crew fatigue cleared)"));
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
