// LAST STATION -60C : Multi-step Branching Tunnel Events (Ink)
// Auto-compiled by ink-unity-integration into TunnelEvents.json in Resources/Ink/

// Context variables injected by C# before knot entry
VAR lang_ko = true
VAR has_mist = false
VAR has_armor = false
VAR has_drain = false
VAR has_cargo = false
VAR has_uvc = false
VAR has_guard = false
VAR has_doctor = false
VAR has_engineer = false
VAR fuel = 1000
VAR line0_anomaly = 0
VAR roll = 50

// Outcome variables read by C# when story ends
VAR delta_fuel = 0
VAR delta_parts = 0
VAR delta_food = 0
VAR delta_meds = 0
VAR delta_mist = 0
VAR delta_contam = 0
VAR delta_disc = 0
VAR reward_pct = 100
VAR crew_exposed = false
VAR crew_injured = false
VAR is_retreat = false

-> EVT_H2S

=== EVT_H2S ===
{lang_ko:
    H2S 20ppm 후각 마비 구간
    썩은 달걀 냄새가 갑자기 사라졌다. 공기가 맑아진 게 아니라 황화수소 폭발한계 지대다. 터널 벽면 밸브실에서 희미한 비상등이 깜빡인다.
- else:
    H2S 20ppm Olfactory Paralysis Zone
    The rotten-egg odor vanished abruptly — H2S has numbed your nose near explosive LEL levels. A faint emergency lamp blinks inside a wall valve room.
}
+ {has_uvc} [{lang_ko:UV-C 포탑: 자동 살균 양압 돌파 (무소모 · 안전)|UV-C Turret: Auto-sterilize & purge (Free · Safe)}]
    -> h2s_valve_room
+ {not has_uvc and has_mist} [{lang_ko:안전: 제독 미스트 1 소모하여 가스 중화|Safe: Spend 1 Mist to neutralize H2S}]
    ~ delta_mist = delta_mist - 1
    -> h2s_valve_room
+ {not has_uvc and not has_mist and fuel >= 90} [{lang_ko:비상 환기: 경유 90L 추가 소모해 양압 돌파|Emergency Purge: Burn +90L Fuel for positive pressure}]
    ~ delta_fuel = delta_fuel - 90
    -> h2s_valve_room
+ [{lang_ko:강행: 조명 끄고 무환기 고속 돌파 (고보상 · 폭발/부상 위험)|Push: Kill lights and floor it (High loot · Blast/injury risk)}]
    { (has_engineer and roll < 27) or (not has_engineer and roll < 45) :
        ~ delta_contam = delta_contam + 8
        ~ crew_exposed = true
        ~ crew_injured = not has_armor
        {lang_ko:
            터널 스파크에 미량 점화! 충격파로 대원이 쓰러지고 포자 분진이 쏟아졌다.
        - else:
            A rail spark ignited the gas pocket! Blast wave threw the crew and stirred thick spores.
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 220
        ~ delta_parts = delta_parts + 1
        {lang_ko:
            무사히 가스대를 돌파했다! 선로 옆 점검 구역에서 버려진 유류 탱크와 밸브실을 발견했다.
        - else:
            You cleared the gas pocket intact! Beside the rail sits a fuel drum and an intact valve room.
        }
        -> h2s_valve_room
    }
+ [{lang_ko:후퇴: 측면 대피로 우회 (무피해 · 보상 50%)|Retreat: Bypass via side tunnel (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    {lang_ko:
        측면 점검로로 안전하게 회차했다.
    - else:
        Backed out safely through the maintenance corridor.
    }
    -> DONE

= h2s_valve_room
{lang_ko:
    2단계 — 밸브실 내부
    가스 농도가 안정된 밸브실 안에 밀봉된 비상 부품함과 정체불명의 시료 통이 보인다.
- else:
    Step 2 — Inside the Valve Room
    Gas readings stabilize. Inside the valve bay you spot a sealed parts crate and an unlabeled bio-canister.
}
+ [{lang_ko:부품함만 안전하게 회수 (+부품 1)|Take only the sealed parts crate (+1 Part)}]
    ~ delta_parts = delta_parts + 1
    {lang_ko:
        무리하지 않고 설비 부품 1개를 안전하게 적재했다.
    - else:
        Secured 1 Equipment Part cleanly without risking exposure.
    }
    -> DONE
+ [{lang_ko:시료 통까지 강제 개봉 (+경유 140L/+약 1, 단 포자 위험)|Pry open the bio-canister too (+140L/+1 Meds, spore risk)}]
    { has_doctor or roll >= 40 :
        ~ delta_fuel = delta_fuel + 140
        ~ delta_meds = delta_meds + 1
        {lang_ko:
            항진균 시약과 보조 연료 팩을 온전히 회수했다!
        - else:
            Recovered intact antifungal vials and backup fuel cells!
        }
    - else:
        ~ delta_contam = delta_contam + 6
        ~ crew_exposed = true
        {lang_ko:
            밀봉이 터지며 녹색 포자가 분출됐다! (포자 +6% · 대원 노출)
        - else:
            The seal burst, spraying green spores! (+6% Spore · Crew exposed)
        }
    }
    -> DONE


=== EVT_RATS ===
{lang_ko:
    침수 선로 변이 쥐 떼
    선로 침수 구간 너머에서 적외선 감시망에 수십 개체 열원이 포착됐다. 쥐 떼 뒤편 폐차량에 비상 식량 상자가 쌓여 있다.
- else:
    Flooded Track Mutant Rat Swarm
    Thermal scopes pick up dozens of heat signatures across the flooded rail. Behind the swarm lies a derailed car packed with ration crates.
}
+ {has_uvc} [{lang_ko:UV-C 포탑: 고출력 자외선 소탕 (무소모 · 안전)|UV-C Turret: Sweep swarm with UV-C (Free · Safe)}]
    -> rats_wreck
+ {not has_uvc and has_mist} [{lang_ko:안전: 제독 미스트 1 분사 후 진압|Safe: Deploy 1 Mist canister to clear swarm}]
    ~ delta_mist = delta_mist - 1
    -> rats_wreck
+ {not has_uvc and not has_mist and fuel >= 90} [{lang_ko:비상 환기: 경유 90L 배기가스 역분사 돌파|Emergency: Burn +90L Fuel exhaust purge}]
    ~ delta_fuel = delta_fuel - 90
    -> rats_wreck
+ [{lang_ko:강행: 헤드라이트 점멸·충각 돌파 (+부품 2 · 부상/노출 위험)|Push: Ram straight through (+2 Parts · Scratch/injury risk)}]
    { (has_guard and roll < 22) or (not has_guard and roll < 40) :
        ~ delta_contam = delta_contam + 7
        ~ crew_exposed = true
        ~ crew_injured = not has_armor
        {lang_ko:
            쥐 떼가 모터카 틈새로 기어올라 대원을 할퀴었다!
        - else:
            The swarm breached the cabin gaps and scratched the crew!
        }
        -> DONE
    - else:
        ~ delta_parts = delta_parts + 2
        {lang_ko:
            충각 돌파로 무리를 흩어놓고 선로 부품을 뜯어냈다!
        - else:
            Scattered the swarm cleanly and stripped parts from the track!
        }
        -> rats_wreck
    }
+ [{lang_ko:후퇴: 선로 회차 (무피해 · 보상 50%)|Retreat: Reverse cleanly (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= rats_wreck
{lang_ko:
    2단계 — 폐전동차 내부
    쥐 떼가 물러난 객차 안에 반쯤 뜯긴 보급 상자들이 흩어져 있다.
- else:
    Step 2 — Inside the Wrecked Car
    With the swarm scattered, half-chewed ration crates litter the carriage floor.
}
+ [{lang_ko:밀봉된 캔 식량만 선별 수거 (+식량 6)|Collect only sealed ration tins (+6 Food)}]
    ~ delta_food = delta_food + 6
    {lang_ko:
        오염되지 않은 통조림 6개를 안전하게 챙겼다.
    - else:
        Salvaged 6 uncontaminated ration tins safely.
    }
    -> DONE
+ [{lang_ko:운전실 공구함까지 수색 (+부품 1, 단 경유 -50L 지연)|Search cab toolbox too (+1 Part, -50L idling fuel)}]
    ~ delta_parts = delta_parts + 1
    ~ delta_fuel = delta_fuel - 50
    {lang_ko:
        공회전 연료를 소모해 운전실 예비 부품 1개를 확보했다.
    - else:
        Idled the engine to pry out 1 spare Part from the cab.
    }
    -> DONE


=== EVT_AMBUSH ===
{lang_ko:
    선로 차단 바리케이드와 약탈단
    폐전동차 대차를 끌고 나와 선로를 막은 무장 약탈단이 통행료를 요구한다.
- else:
    Tunnel Barricade & Raiders
    Armed scavengers dragged a bogie across the track and demand a diesel toll.
}
+ {has_armor} [{lang_ko:강철 장갑: 장갑 전면 돌파로 위협 무력화 (무소모 · 안전)|Steel Armor: Plow through barricade safely (Free)}]
    -> ambush_aftermath
+ {not has_armor and fuel >= 120} [{lang_ko:안전: 경유 120L 바치고 신속 통과|Safe: Pay 120L diesel toll and pass}]
    ~ delta_fuel = delta_fuel - 120
    {lang_ko:
        통행료를 내고 교전 없이 목적지까지 진출했다.
    - else:
        Paid the toll and rolled through without gunfire.
    }
    -> DONE
+ [{lang_ko:강행: 바리케이드 정면 강습 (+경유 260L/+부품 2 · 반격 위험)|Push: Assault the barricade (+260L/+2 Parts · Ambush risk)}]
    { (has_guard and roll < 27) or (not has_guard and roll < 45) :
        ~ delta_contam = delta_contam + 5
        ~ crew_injured = not has_armor
        {lang_ko:
            교전 중 약탈단의 화염병에 대원이 부상을 입었다!
        - else:
            A scavenger Molotov injured one of your crew during the clash!
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 260
        ~ delta_parts = delta_parts + 2
        -> ambush_aftermath
    }
+ [{lang_ko:후퇴: 교전 회피 및 선로 후진 (무피해 · 보상 50%)|Retreat: Back off before shots fired (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= ambush_aftermath
{lang_ko:
    2단계 — 무너진 검문소
    약탈단이 흩어지며 남긴 보급 손수레 옆에 부상당한 민간인 포로가 묶여 있다.
- else:
    Step 2 — Abandoned Checkpoint
    Beside the fleeing raiders' supply cart sits a tied-up captive waving weakly.
}
+ [{lang_ko:포로를 풀어주고 응급 식량 건네기 (불만 -6%)|Free the captive with rations (-6% Station Discontent)}]
    ~ delta_disc = delta_disc - 6
    {lang_ko:
        포로를 안전한 대피 통로로 안내했다. 대원들의 사기가 올랐다! (불만 -6%)
    - else:
        Guided the captive to safety. Crew morale lifted back at base! (-6% Discontent)
    }
    -> DONE
+ [{lang_ko:약탈단 연료 캔까지 싹쓸이 (+경유 130L · 불만 +4%)|Strip all remaining raider fuel cans (+130L · +4% Discontent)}]
    ~ delta_fuel = delta_fuel + 130
    ~ delta_disc = delta_disc + 4
    {lang_ko:
        남은 경유 130L를 전부 챙겨 돌아왔다.
    - else:
        Loaded every last drop of their 130L diesel reserve.
    }
    -> DONE


=== EVT_SHELTER ===
{lang_ko:
    고립 대피소 잔여 물자창고
    무너진 승강장 역무실 너머에 비상 발전기용 보조 드럼통과 구호품 상자가 보인다. 천장에 미세한 균열이 가 있다.
- else:
    Collapsed Shelter Supply Locker
    Behind a caved-in station office lie emergency diesel drums and relief crates under a cracked ceiling.
}
+ {has_cargo} [{lang_ko:화물 적재함: 원격 윈치로 안전 인양 (무소모 · 안전)|Cargo Bay: Winch crates remotely (Free · Safe)}]
    -> shelter_inner
+ {not has_cargo and fuel >= 90} [{lang_ko:안전: 경유 90L 들여 인양 크레인 가동|Safe: Spend 90L fuel to run hoist crane}]
    ~ delta_fuel = delta_fuel - 90
    -> shelter_inner
+ [{lang_ko:강행: 균열 천장 아래 수작업 반출 (+경유 200L/+부품 2 · 낙반 위험)|Push: Haul manually under cracked roof (+200L/+2 Parts · Collapse risk)}]
    { (has_engineer and roll < 17) or (not has_engineer and roll < 35) :
        ~ delta_contam = delta_contam + 6
        ~ crew_injured = not has_armor
        {lang_ko:
            천장 콘크리트 파편이 무너지며 대원이 다쳤다!
        - else:
            Ceiling slabs gave way, injuring a crew member!
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 200
        ~ delta_parts = delta_parts + 2
        -> shelter_inner
    }
+ [{lang_ko:후퇴: 진입 포기 (무피해 · 보상 50%)|Retreat: Leave unstable ceiling (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= shelter_inner
{lang_ko:
    2단계 — 역무실 금고
    잔해를 치우자 역무실 구호품 로커와 동결 경유 드럼통 중 하나만 더 실을 공간이 남았다.
- else:
    Step 2 — Station Office Locker
    Space remains on the motorcar for one last load from the cleared office.
}
+ [{lang_ko:비상 구호 식량 상자 적재 (+식량 8)|Load emergency relief rations (+8 Food)}]
    ~ delta_food = delta_food + 8
    -> DONE
+ [{lang_ko:보조 경유 드럼통 적재 (+경유 160L)|Load backup diesel drum (+160L Fuel)}]
    ~ delta_fuel = delta_fuel + 160
    -> DONE


=== EVT_SURGE ===
{lang_ko:
    단층 여진과 지하수 역류
    선로 측벽 유공관에서 흙탕물이 뿜어져 나오며 궤도가 빠르게 잠기고 있다.
- else:
    Aftershock & Groundwater Surge
    Side-wall drain pipes burst after a tremor, flooding the rail bed rapidly.
}
+ {has_drain} [{lang_ko:배수 펌프: 고속 배수하며 안전 돌파 (무소모)|Drain Pump: Pump through cleanly (Free)}]
    -> surge_sump
+ {not has_drain and fuel >= 110} [{lang_ko:안전: 경유 110L 보조 양수 우회|Safe: Burn 110L fuel for auxiliary pumping}]
    ~ delta_fuel = delta_fuel - 110
    -> surge_sump
+ [{lang_ko:강행: 침수 궤도 수중 주행 강행 (+경유 150L/+부품 2 · 쇼트/부상 위험)|Push: Drive through rising water (+150L/+2 Parts · Short/injury risk)}]
    { (has_engineer and roll < 22) or (not has_engineer and roll < 40) :
        ~ delta_contam = delta_contam + 8
        ~ crew_exposed = true
        ~ crew_injured = not has_armor
        {lang_ko:
            누전 스파크와 오염수가 객실로 들이쳤다!
        - else:
            Electrical arc and contaminated water surged into the cab!
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 150
        ~ delta_parts = delta_parts + 2
        -> surge_sump
    }
+ [{lang_ko:후퇴: 수위 안정화 전 철수 (무피해 · 보상 50%)|Retreat: Pull back before surge peaks (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= surge_sump
{lang_ko:
    2단계 — 배수 집수정 밸브
    터널 배수 펌프 제어반이 아직 살아 있다. 필요한 보급을 하나 골라 회수할 수 있다.
- else:
    Step 2 — Tunnel Sump Control Panel
    The tunnel pump panel still has residual charge. You can salvage one item quickly.
}
+ [{lang_ko:제어반 부품을 분해해 본진으로 회수 (+부품 1)|Strip pump control relay for base (+1 Part)}]
    ~ delta_parts = delta_parts + 1
    -> DONE
+ [{lang_ko:제독 미스트 예비 통 수거 (+미스트 1)|Grab spare decontamination canister (+1 Mist)}]
    ~ delta_mist = delta_mist + 1
    -> DONE


=== EVT_GHOST10 ===
{lang_ko:
    미개통 구 10호선 유령 연결통로
    설계도엔 닫혀 있던 방화셔터 틈새에서 오래된 보급 상자와 균사체 포자가 함께 감지된다. 벽면엔 제0노선 출입금지 스텐실이 찍혀 있다.
- else:
    Sealed Ghost Line 10 Passage
    An old supply cache sits inside a forgotten transfer shaft thick with spores. The wall bears a faded stencil: LINE 0 — DO NOT ENTER.
}
+ {has_uvc} [{lang_ko:UV-C 포탑: 통로 완전 멸균 후 진입 (무소모 · 안전)|UV-C Turret: Sterilize shaft completely (Free · Safe)}]
    -> ghost_vault
+ {not has_uvc and has_mist} [{lang_ko:안전: 제독 미스트 1 살포 후 상자 회수|Safe: Sterilize shaft with 1 Mist}]
    ~ delta_mist = delta_mist - 1
    -> ghost_vault
+ {not has_uvc and not has_mist and fuel >= 90} [{lang_ko:비상 환기: 경유 90L 양압 분사 후 진입|Emergency Purge: Burn 90L fuel to purge shaft}]
    ~ delta_fuel = delta_fuel - 90
    -> ghost_vault
+ [{lang_ko:강행: 방독면만 믿고 깊숙이 탐색 (+경유 280L/+부품 2 · 50% 감염)|Push: Dive in on filter mask (+280L/+2 Parts · 50% spore risk)}]
    { (has_doctor and roll < 32) or (not has_doctor and roll < 50) :
        ~ delta_contam = delta_contam + 10
        ~ crew_exposed = true
        {lang_ko:
            균사체 포자가 필터를 뚫고 대원에게 달라붙었다!
        - else:
            Dense spores overwhelmed the filter mask!
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 280
        ~ delta_parts = delta_parts + 2
        -> ghost_vault
    }
+ [{lang_ko:후퇴: 셔터 재봉쇄 후 복귀 (무피해 · 보상 50%)|Retreat: Reseal the shutter (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= ghost_vault
{lang_ko:
    2단계 — 제0노선 표식 상자
    먼지 한 톨 없는 은색 화물 상자가 놓여 있다. 자정 무인 화차의 송장과 똑같은 바코드가 붙어 있다.
- else:
    Step 2 — Line 0 Marked Crate
    A dust-free silver cargo box sits inside, tagged with the exact barcode seen on the 00:00 ghost train.
}
+ [{lang_ko:상자를 열어 의약품·미스트 회수 (+약 1 · +미스트 1)|Open crate for medical & mist supplies (+1 Meds · +1 Mist)}]
    ~ delta_meds = delta_meds + 1
    ~ delta_mist = delta_mist + 1
    -> DONE
+ [{lang_ko:숨겨진 대차로 전체 전리품 +25% 추가 적재|Use hidden rail trolley to haul +25% total loot}]
    ~ reward_pct = 125
    -> DONE


=== EVT_MEDICAL_VAULT ===
{lang_ko:
    발산 의료역 지하 6층 저온 약품고
    병원 직결 엘리베이터 아래 비상 약품고가 전자잠금 상태로 버티고 있다. 보조 배터리가 곧 꺼지려 한다.
- else:
    Balsan Medical B6 Cryo-Pharmacy
    The hospital sub-basement pharmacy door clings to its last 2% battery charge.
}
+ {has_doctor or has_engineer} [{lang_ko:전문가 우회: 비상 코드를 해제하고 무손실 개방 (+약 2)|Specialist Override: Bypass lock cleanly (+2 Meds)}]
    ~ delta_meds = delta_meds + 2
    -> med_step2
+ {fuel >= 80} [{lang_ko:전력 점프: 경유 80L로 도어 액추에이터 가동 (+약 1)|Jumpstart: Spend 80L fuel to power actuator (+1 Meds)}]
    ~ delta_fuel = delta_fuel - 80
    ~ delta_meds = delta_meds + 1
    -> med_step2
+ [{lang_ko:후퇴: 일반 승강장 보급만 수거 (보상 50%)|Retreat: Stick to main platform only (50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= med_step2
{lang_ko:
    2단계 — 저온 보관실
    약품고 안쪽에 남은 제독 카트리지와 영양 팩을 발견했다.
- else:
    Step 2 — Cold Storage Bay
    Inside you find spare sterilizing cartridges and nutrient packs.
}
+ [{lang_ko:제독 미스트 카트리지 확보 (+미스트 2)|Take sterilizing mist cartridges (+2 Mist)}]
    ~ delta_mist = delta_mist + 2
    -> DONE
+ [{lang_ko:고열량 의료 영양식 확보 (+식량 10)|Take high-calorie medical rations (+10 Food)}]
    ~ delta_food = delta_food + 10
    -> DONE


=== EVT_LINE0_ECHO ===
{lang_ko:
    제0노선 선로 공명 — 미등록 표지판
    터널 한가운데서 자정 무인 화차의 철륜 소리가 메아리친다. 정차 흔적 옆에 따뜻한 금속 컨테이너가 놓여 있다.
- else:
    Line 0 Rail Resonance — Unlisted Marker
    The unmistakable rumble of the 00:00 ghost train echoes down the empty bore. A warm metal container sits beside fresh rail marks.
}
+ [{lang_ko:컨테이너 개봉 (+경유 250L · +부품 1, 단 불길한 포자 기운)|Unseal container (+250L Fuel · +1 Part, eerie spore trace)}]
    ~ delta_fuel = delta_fuel + 250
    ~ delta_parts = delta_parts + 1
    ~ delta_contam = delta_contam + 4
    {lang_ko:
        안쪽에는 서리가 전혀 끼지 않은 경유 탱크와 부품이 들어 있었다. 송장에는 양화나루 역장 귀하라 적혀 있다.
    - else:
        Inside sit frost-free diesel drums and parts. The manifest is addressed directly to: Stationmaster, Yanghwa.
    }
    -> DONE
+ [{lang_ko:건드리지 않고 기록만 남기고 통과 (안전 · 불만 -4%)|Log the anomaly and move on cleanly (Safe · -4% Discontent)}]
    ~ delta_disc = delta_disc - 4
    -> DONE
