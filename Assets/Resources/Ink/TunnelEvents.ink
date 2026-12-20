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


// =========================================================================
// SPECIAL STATION & LINE 0 2-STEP EVENTS (Max 3 simultaneous choices/step)
// =========================================================================

=== EVT_512_GIMPO ===
{lang_ko:
    512 김포공항 — 지하 83m 초심도 변전실
    공항 활주로 아래 83m 암반 변전실은 영하 60도에도 12°C를 유지하고 있다. 고압 차단기 너머로 직결 송전 모선과 비상 경유 저장고가 보인다.
- else:
    512 Gimpo Airport — 83m Deep Substation
    Buried 83m beneath frozen runways, the bedrock substation still holds at 12C. Beyond the high-voltage breakers sit the main grid bus and reserve diesel tanks.
}
+ {has_engineer} [{lang_ko:기술자 직결: 변압기 위상 동기화 후 무손실 송전 개통|Engineer Sync: Phase-lock breakers for clean grid link}]
    ~ delta_fuel = delta_fuel + 180
    -> gimpo_vault
+ {not has_engineer and fuel >= 100} [{lang_ko:안전: 경유 100L 들여 보조 발전기로 위상 맞춤|Safe: Burn 100L Fuel to stabilize breaker phase}]
    ~ delta_fuel = delta_fuel - 100
    -> gimpo_vault
+ [{lang_ko:강행: 차단기 수동 강제 투입 (+경유 260L/+부품 2 · 감전 부상 위험)|Push: Slam breaker manually (+260L/+2 Parts · Arc injury risk)}]
    { (has_armor and roll < 22) or (not has_armor and roll < 42) :
        ~ crew_injured = not has_armor
        ~ delta_disc = delta_disc + 5
        {lang_ko:
            아크 섬광이 변전실을 집어삼켰다! 대원이 화상을 입고 물러섰다.
        - else:
            A blinding arc flash tore through the bay! Crew fell back with burns.
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 260
        ~ delta_parts = delta_parts + 2
        -> gimpo_vault
    }
+ [{lang_ko:후퇴: 주 모선 접촉 포기 (안전 · 보상 50%)|Retreat: Abort bus hookup (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= gimpo_vault
{lang_ko:
    2단계 — 공항 터미널 지하 화물 리프트
    송전 릴레이가 켜지자 멈춰 있던 공항 면세·기내식 리프트 문이 절반 열렸다.
- else:
    Step 2 — Airport Cargo Lift
    As power hums online, a jammed airport catering lift cracks half open.
}
+ [{lang_ko:기내 비상식량 카트 회수 (+식량 12)|Haul airline emergency ration carts (+12 Food)}]
    ~ delta_food = delta_food + 12
    {lang_ko:
        진공 포장된 장거리 기내 비상식량 12단위를 온전히 실었다.
    - else:
        Loaded 12 units of vacuum-sealed flight rations intact.
    }
    -> DONE
+ [{lang_ko:항공기 제빙용 예비 펌프 분해 (+부품 2 · 경유 -60L 작업 지연)|Strip de-icing pump assembly (+2 Parts, -60L idling)}]
    ~ delta_parts = delta_parts + 2
    ~ delta_fuel = delta_fuel - 60
    {lang_ko:
        고내한성 밸브와 부품 2세트를 확보했다.
    - else:
        Recovered 2 sets of cold-rated aviation parts.
    }
    -> DONE


=== EVT_514_MAGOK ===
{lang_ko:
    514 마곡 물류역 — 동결 냉동창고 게이트
    물류단지 직결 화물 승강기 앞에 냉동 컨테이너들이 쌓여 있다. 냉매 누출 경보등이 주황색으로 점멸하며 시야를 가린다.
- else:
    514 Magok Logistics — Frozen Cold-Storage Gate
    Reefer containers jam the freight elevator. Amber refrigerant leak strobes blink through dense frost mist.
}
+ {has_cargo} [{lang_ko:화물 적재함: 윈치 견인으로 안전 반출 (무소모 · 안전)|Cargo Bay: Winch pallets out safely (Free · Safe)}]
    -> magok_racks
+ {not has_cargo and has_mist} [{lang_ko:안전: 제독 미스트 1 살포해 냉매·포자 중화|Safe: Use 1 Mist to clear refrigerant haze}]
    ~ delta_mist = delta_mist - 1
    -> magok_racks
+ {not has_cargo and not has_mist and fuel >= 90} [{lang_ko:비상 환기: 경유 90L 배기 팬 가동 후 진입|Emergency Vent: Burn 90L Fuel to clear haze}]
    ~ delta_fuel = delta_fuel - 90
    -> magok_racks
+ [{lang_ko:강행: 호흡기만 믿고 컨테이너 강제 개방 (+식량 14 · 동상/노출 위험)|Push: Pry doors blind (+14 Food · Frost/spore risk)}]
    { (has_guard and roll < 24) or (not has_guard and roll < 42) :
        ~ delta_contam = delta_contam + 7
        ~ crew_exposed = true
        ~ crew_injured = not has_armor
        {lang_ko:
            동결된 냉매관 파열! 급격한 저온 화상과 포자 결로가 대원을 덮쳤다.
        - else:
            A frozen coolant line ruptured, blasting the crew with frost and spores!
        }
        -> DONE
    - else:
        ~ delta_food = delta_food + 14
        -> magok_racks
    }
+ [{lang_ko:후퇴: 외곽 팔레트만 회수 후 복귀 (안전 · 보상 50%)|Retreat: Take outer pallets only (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= magok_racks
{lang_ko:
    2단계 — 중앙 물류 랙
    안개가 걷히자 2단 랙 위에 방한 식량 상자와 물류 지게차용 경유 탱크가 나란히 보인다.
- else:
    Step 2 — Central Logistics Racks
    Clearing frost reveals stacked ration crates alongside a forklift diesel drum.
}
+ [{lang_ko:동결건조 식량 팔레트 우선 적재 (+식량 10)|Load freeze-dried ration pallet (+10 Food)}]
    ~ delta_food = delta_food + 10
    -> DONE
+ [{lang_ko:지게차 경유 탱크와 구급함 회수 (+경유 180L · +약 1)|Take forklift diesel & first-aid box (+180L Fuel · +1 Meds)}]
    ~ delta_fuel = delta_fuel + 180
    ~ delta_meds = delta_meds + 1
    -> DONE


=== EVT_518_KKACHISAN ===
{lang_ko:
    518 까치산 분기 — 신정지선 분기기 동결
    2호선 신정지선으로 넘어가는 연결 선로 분기기가 두꺼운 얼음에 잠겨 있다. 레버를 억지로 꺾으면 선로가 탈선할 수 있다.
- else:
    518 Kkachisan Branch — Frozen Switch Points
    The switch linking Line 5 to the Sinjeong Depot branch is locked solid in black ice. Forcing it risks derailment.
}
+ {has_engineer} [{lang_ko:기술자 해빙: 히터 직결로 분기기 무손실 전환|Engineer Thaw: Wire rail heaters cleanly (Free)}]
    -> kkachi_box
+ {not has_engineer and fuel >= 80} [{lang_ko:안전: 경유 80L 토치 해빙 후 신정지선 개통|Safe: Burn 80L Fuel to torch-thaw the switch}]
    ~ delta_fuel = delta_fuel - 80
    -> kkachi_box
+ [{lang_ko:강행: 모터카 저속 충각으로 얼음 파쇄 (+부품 2 · 탈선 부상 위험)|Push: Ram ice wedge at low speed (+2 Parts · Derail risk)}]
    { (has_armor and roll < 20) or (not has_armor and roll < 40) :
        ~ crew_injured = not has_armor
        ~ delta_fuel = delta_fuel - 60
        {lang_ko:
            차축이 크게 튀며 승무원이 격벽에 부딪혔다! 급히 선로를 복구했다.
        - else:
            The bogie jumped violently, bruising the crew before re-railing!
        }
        -> DONE
    - else:
        ~ delta_parts = delta_parts + 2
        -> kkachi_box
    }
+ [{lang_ko:후퇴: 분기기 조작 포기 (안전 · 보상 50%)|Retreat: Leave branch sealed (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= kkachi_box
{lang_ko:
    2단계 — 분기 신호소
    분기기가 철컥거리며 신정차량기지 방면 신호등에 녹색 불이 들어왔다. 신호소 책상 위에 열쇠 꾸러미가 놓여 있다.
- else:
    Step 2 — Branch Signal Box
    The points clank home and the Sinjeong Depot signal turns green. A locker key sits on the console.
}
+ [{lang_ko:신호소 예비 계전기 회수 (+부품 2)|Salvage signal relay rack (+2 Parts)}]
    ~ delta_parts = delta_parts + 2
    -> DONE
+ [{lang_ko:보선반 비상 난로용 경유 캔 수거 (+경유 170L)|Take track crew stove diesel (+170L Fuel)}]
    ~ delta_fuel = delta_fuel + 170
    -> DONE


=== EVT_234_DEPOT ===
{lang_ko:
    234-3 신정차량기지 — 중정비 검수고 피트
    거대한 지하 차량기지 천장에서 얼음 고드름이 매달려 있다. 검수 피트 중앙에 44t 방수문용 고압 배수 펌프 설계도와 유압 부품이 보관돼 있다.
- else:
    234-3 Sinjeong Depot — Heavy Maintenance Pit
    Icicles hang from the vast underground depot roof. In the center pit rest the Drain Pump blueprints and heavy hydraulics.
}
+ {has_armor} [{lang_ko:강철 장갑: 낙빙 방호하며 검수 피트 직진 (무소모 · 안전)|Steel Armor: Shield against falling ice (Free · Safe)}]
    -> depot_bay
+ {not has_armor and fuel >= 90} [{lang_ko:안전: 경유 90L 크레인 예열 후 우회 접근|Safe: Burn 90L Fuel to warm gantry crane}]
    ~ delta_fuel = delta_fuel - 90
    -> depot_bay
+ [{lang_ko:강행: 고드름 아래 신속 돌파 (+부품 3 · 낙빙 부상 위험)|Push: Sprint under icicles (+3 Parts · Falling ice risk)}]
    { (has_guard and roll < 22) or (not has_guard and roll < 42) :
        ~ crew_injured = not has_armor
        ~ delta_disc = delta_disc + 4
        {lang_ko:
            천장 고드름이 떨어져 대원 어깨를 강타했다! 설계도만 겨우 챙겼다.
        - else:
            Falling ice struck a crew member! You barely grabbed the blueprints.
        }
        -> DONE
    - else:
        ~ delta_parts = delta_parts + 3
        -> depot_bay
    }
+ [{lang_ko:후퇴: 검수고 진입 중단 (안전 · 보상 50%)|Retreat: Pull back from pit (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= depot_bay
{lang_ko:
    2단계 — 전동차 정비창고
    배수 펌프 설계도를 확보했다. 인접한 도장고에 미개봉 부품 랙과 정비사 휴게실 보급함이 남아 있다.
- else:
    Step 2 — Rolling Stock Storeroom
    Drain Pump blueprints secured. Nearby sit an unopened parts rack and a crew breakroom locker.
}
+ [{lang_ko:중정비 예비 부품 랙 해체 (+부품 2)|Strip heavy maintenance parts rack (+2 Parts)}]
    ~ delta_parts = delta_parts + 2
    -> DONE
+ [{lang_ko:정비창 비상 경유 탱크 주입 (+경유 220L · +미스트 1)|Siphon depot reserve drum (+220L Fuel · +1 Mist)}]
    ~ delta_fuel = delta_fuel + 220
    ~ delta_mist = delta_mist + 1
    -> DONE


=== EVT_522_YANGPYEONG ===
{lang_ko:
    522 양평 — 안양천 인접 차수벽 누수
    안양천 하상 바로 아래 구간이라 천장 이음새에서 빙하수가 폭포처럼 쏟아진다. 배수로 옆에 침수 직전의 보급 수레가 걸려 있다.
- else:
    522 Yangpyeong — Anyang Stream Seepage
    Directly beneath the frozen stream bed, icy runoff cascades from ceiling joints near a half-submerged supply cart.
}
+ {has_drain} [{lang_ko:배수 펌프: 즉석 배수하며 안전 통과 (무소모 · 안전)|Drain Pump: Pump water clear cleanly (Free · Safe)}]
    -> yangpyeong_sump
+ {not has_drain and fuel >= 80} [{lang_ko:안전: 경유 80L 고출력 가속으로 침수대 우회|Safe: Burn 80L Fuel to power past the cascade}]
    ~ delta_fuel = delta_fuel - 80
    -> yangpyeong_sump
+ [{lang_ko:강행: 빙하수 속 수레 인양 (+경유 180L/+식량 6 · 저체온/노출 위험)|Push: Haul the cart in freezing water (+180L/+6 Food · Risk)}]
    { (has_engineer and roll < 20) or (not has_engineer and roll < 38) :
        ~ delta_contam = delta_contam + 6
        ~ crew_exposed = true
        ~ crew_injured = not has_armor
        {lang_ko:
            얼음물에 미끄러지며 방수복이 찢어졌다! 대원이 동상과 오염수에 노출됐다.
        - else:
            A slip tore a waterproof suit in icy spore-laced water!
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 180
        ~ delta_food = delta_food + 6
        -> yangpyeong_sump
    }
+ [{lang_ko:후퇴: 누수 구간 진입 포기 (안전 · 보상 50%)|Retreat: Avoid seepage zone (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= yangpyeong_sump
{lang_ko:
    2단계 — 안양천 차수밸브실
    밸브실 선반에 하천 방역용 미스트 통과 예비 펌프 임펠러가 묶여 있다.
- else:
    Step 2 — Stream Bulkhead Valve Room
    On the dry shelf sit disinfection mist canisters and a spare pump impeller.
}
+ [{lang_ko:제독 미스트 2통 수거 (+미스트 2)|Take 2 disinfection mist canisters (+2 Mist)}]
    ~ delta_mist = delta_mist + 2
    -> DONE
+ [{lang_ko:펌프 임펠러 부품 회수 (+부품 1 · 불만 -3%)|Salvage pump impeller (+1 Part · -3% Discontent)}]
    ~ delta_parts = delta_parts + 1
    ~ delta_disc = delta_disc - 3
    -> DONE


=== EVT_524_GHOST_PLATFORM ===
{lang_ko:
    524 영등포시장 — 미개통 유령승강장
    구 10호선 환승용으로 지어졌으나 한 번도 개통되지 않은 어두운 하층 승강장이 열려 있다. 벽면 전광판에 '제0노선 도착 예정'이 깜빡인다.
- else:
    524 Yeongdeungpo Market — Unopened Ghost Platform
    The sealed lower transfer platform built for cancelled Line 10 stands open. Its dead board flickers: 'LINE 0 ARRIVING'.
}
+ {has_uvc} [{lang_ko:UV-C 포탑: 유령승강장 포자막 완전 소각 후 진입 (무소모)|UV-C Turret: Burn away spore veil cleanly (Free)}]
    -> ghost_524_inner
+ {not has_uvc and has_mist} [{lang_ko:안전: 제독 미스트 1 살포 후 하층 승강장 수색|Safe: Deploy 1 Mist before entering lower bay}]
    ~ delta_mist = delta_mist - 1
    -> ghost_524_inner
+ [{lang_ko:강행: 소음 없이 어둠 속 진입 (+부품 2/+약 1 · 45% 포자 노출)|Push: Enter silently in the dark (+2 Parts/+1 Meds · 45% spore)}]
    { (has_doctor and roll < 25) or (not has_doctor and roll < 45) :
        ~ delta_contam = delta_contam + 9
        ~ crew_exposed = true
        {lang_ko:
            천장 균사체가 진동에 반응해 포자를 쏟아냈다! (포자 +9% · 대원 노출)
        - else:
            Ceiling mycelia reacted to your footsteps, raining spores! (+9% Spore)
        }
        -> DONE
    - else:
        ~ delta_parts = delta_parts + 2
        ~ delta_meds = delta_meds + 1
        -> ghost_524_inner
    }
+ [{lang_ko:후퇴: 상층 본선만 통과 (안전 · 보상 50%)|Retreat: Stay on main upper track (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= ghost_524_inner
{lang_ko:
    2단계 — 제0노선 임시 관제 부스
    부스 안에는 1990년대 도면과 함께 최신 날짜가 찍힌 양화나루 송장 묶음이 놓여 있다.
- else:
    Step 2 — Line 0 Control Booth
    Inside lie 1990s blueprints beside freshly printed manifests addressed to 521-X Yanghwa.
}
+ [{lang_ko:봉인된 보급 궤짝 개봉 (+경유 200L · +약 1)|Open sealed Line 0 supply trunk (+200L Fuel · +1 Meds)}]
    ~ delta_fuel = delta_fuel + 200
    ~ delta_meds = delta_meds + 1
    -> DONE
+ [{lang_ko:관제 기록 회수 및 전체 전리품 +25% 확장 적재|Recover Line 0 logs & haul +25% total loot}]
    ~ reward_pct = 125
    ~ delta_disc = delta_disc - 4
    -> DONE


=== EVT_526_YEOUIDO_IFC ===
{lang_ko:
    526 여의도 IFC — 지하 변전소 및 데이터 벙커
    금융가 지하 비상발전동이 아직 잔열을 뿜고 있다. 그러나 로비 철문 너머에 타 거점 무장 정찰대가 먼저 도착해 대치 중이다.
- else:
    526 Yeouido IFC — Underground Grid & Data Bunker
    The financial district's backup power wing still radiates warmth, but rival armed scouts hold the lobby bulkhead.
}
+ {has_armor or has_guard} [{lang_ko:전술 제압: 강철 장갑/경호원 앞세워 무혈 퇴거 유도 (무소모)|Tactical Show: Force rival scouts to stand down (Free)}]
    -> ifc_core
+ {not has_armor and not has_guard and fuel >= 110} [{lang_ko:안전: 경유 110L 나눠주고 변전실 단독 접근권 합의|Safe: Share 110L Fuel for sole substation access}]
    ~ delta_fuel = delta_fuel - 110
    -> ifc_core
+ [{lang_ko:강행: 비상 계단 우회 강습 (+경유 280L/+부품 2 · 교전 부상 위험)|Push: Flank via service stairs (+280L/+2 Parts · Combat risk)}]
    { (has_guard and roll < 22) or (not has_guard and roll < 45) :
        ~ crew_injured = not has_armor
        ~ delta_disc = delta_disc + 6
        {lang_ko:
            산탄 총격에 대원이 파편상을 입었다! 가까스로 송전 스위치만 올렸다.
        - else:
            Buckshot wounded a crew member before you flipped the grid tie!
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 280
        ~ delta_parts = delta_parts + 2
        -> ifc_core
    }
+ [{lang_ko:후퇴: 교전 회피 후 철수 (안전 · 보상 50%)|Retreat: Avoid firefight (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= ifc_core
{lang_ko:
    2단계 — IFC 비상 발전동 서버실
    여의도 변전 모선을 양화나루로 직결했다. 서버실 옆 비상 식량고와 배터리 뱅크 중 하나를 챙길 수 있다.
- else:
    Step 2 — IFC Generator Server Wing
    Yeouido grid power now feeds Yanghwa. Beside the servers sit executive rations and capacitor banks.
}
+ [{lang_ko:임원용 장기보존 식량고 반출 (+식량 12 · 불만 -4%)|Loot executive pantry (+12 Food · -4% Discontent)}]
    ~ delta_food = delta_food + 12
    ~ delta_disc = delta_disc - 4
    -> DONE
+ [{lang_ko:고압 커패시터 및 발전 부품 회수 (+부품 2 · +경유 140L)|Salvage grid capacitors & diesel (+2 Parts · +140L Fuel)}]
    ~ delta_parts = delta_parts + 2
    ~ delta_fuel = delta_fuel + 140
    -> DONE


=== EVT_527_FLOODGATE ===
{lang_ko:
    527 여의나루 — 44톤 한강 방수문 제어실
    한강 하저터널 입구를 가로막은 거대한 44톤 강철 방수문이 모습을 드러냈다. 유압 실린더가 얼어붙어 강북 측 신호가 간헐적으로 끊긴다.
- else:
    527 Yeouinaru — 44-Ton Han River Floodgate
    The colossal 44-ton steel floodgate seals the under-river bore. Frozen hydraulic rams distort the Gangbuk beacon.
}
+ {has_drain or has_engineer} [{lang_ko:정밀 점검: 배수/기술자 협업으로 유압 압력 사전 해제 (무소모)|Precision Check: Pre-bleed frozen hydraulics cleanly (Free)}]
    -> gate527_control
+ {not has_drain and not has_engineer and fuel >= 90} [{lang_ko:안전: 경유 90L 보조 보일러 가동해 제어실 제빙|Safe: Burn 90L Fuel to de-ice gate control room}]
    ~ delta_fuel = delta_fuel - 90
    -> gate527_control
+ [{lang_ko:강행: 수동 밸브 강제 개방 점검 (+부품 2 · 고압 파열 위험)|Push: Crack manual bleed valves (+2 Parts · Pressure risk)}]
    { roll < 38 :
        ~ crew_injured = not has_armor
        ~ delta_contam = delta_contam + 5
        {lang_ko:
            동결된 유압 호스가 터지며 대원이 타박상을 입었다!
        - else:
            A frozen hydraulic hose burst, knocking a crew member down!
        }
        -> DONE
    - else:
        ~ delta_parts = delta_parts + 2
        -> gate527_control
    }
+ [{lang_ko:후퇴: 외관 정찰만 마치고 복귀 (안전 · 보상 50%)|Retreat: Recon gate exterior only (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= gate527_control
{lang_ko:
    2단계 — 방수문 관제 데스크
    강북 통합 거점의 응답 신호가 선명해졌다. 제어실 비상함에 돌파용 장비가 남아 있다.
- else:
    Step 2 — Floodgate Control Desk
    Gangbuk Hub's transponder locks clear. An emergency locker holds breach gear.
}
+ [{lang_ko:유압 절단용 예비 부품 확보 (+부품 2)|Take hydraulic cutter parts (+2 Parts)}]
    ~ delta_parts = delta_parts + 2
    -> DONE
+ [{lang_ko:방수문 비상 발전 경유 회수 (+경유 220L · +미스트 1)|Drain gate backup diesel (+220L Fuel · +1 Mist)}]
    ~ delta_fuel = delta_fuel + 220
    ~ delta_mist = delta_mist + 1
    -> DONE


=== EVT_528_HAN_RIVER ===
{lang_ko:
    528 마포 — 한강 하저터널 최종 돌파
    44톤 방수문이 굉음과 함께 열렸다! 한강 바닥 아래 침수 궤도 너머로 강북 전력망의 황금빛 유도등이 보인다. 중앙부 결빙 압력이 차체를 짓누른다.
- else:
    528 Mapo — Final Han River Tunnel Breach
    The 44-ton floodgate grinds open! Beyond the flooded under-river bore shine the amber guide lamps of Gangbuk Grid. Ice pressure groans against the hull.
}
+ [{lang_ko:전속 배수 돌파: 배수 펌프 최대 출력으로 하저터널 관통 (탈출 완료)|Full Drain Breach: Max pump thrust through the bore (ESCAPE)}]
    {lang_ko:
        배수 펌프가 침수 궤도를 가르고 모터카가 마포역 승강장으로 돌입했다! 강북 구호팀의 탐조등이 우리를 비춘다.
    - else:
        Drain pumps tear through the flooded bore as the motorcar bursts onto Mapo platform! Gangbuk spotlights lock on!
    }
    -> DONE
+ {fuel >= 100} [{lang_ko:저속 정밀 통과: 천장 균열 회피하며 안정 주행 (경유 -100L · 무피해 탈출)|Controlled Crawl: Dodge ceiling cracks (-100L Fuel · Clean Escape)}]
    ~ delta_fuel = delta_fuel - 100
    {lang_ko:
        단 한 명의 낙오자도 없이 하저터널을 통과해 마포역 방폭문에 도킹했다!
    - else:
        Cleared the under-river bore without a scratch and docked at Mapo blast gate!
    }
    -> DONE
+ [{lang_ko:긴급 회차: 수압 이상 감지 — 양화나루로 즉시 후퇴|Emergency Abort: Pressure spike — reverse back to Yanghwa}]
    ~ reward_pct = 50
    ~ is_retreat = true
    {lang_ko:
        하저터널 중앙부 압력 경보에 따라 방수문을 재폐쇄하고 본진으로 안전 회차했다.
    - else:
        Re-sealed the floodgate on pressure warning and reversed safely to Yanghwa.
    }
    -> DONE


=== EVT_LINE0_SIGNAL ===
{lang_ko:
    제0노선 심층 공명 — 사라진 역명판 '521-0'
    터널 암반 틈새에서 자정 화차와 똑같은 궤도폭의 숨겨진 인입선이 발견됐다. 무선기에서 역장 본인의 목소리로 녹음된 좌표가 흘러나온다.
- else:
    Line 0 Deep Resonance — Missing Plaque '521-0'
    A hidden siding matching the midnight train's exact gauge splits off the bore. Your radio replays coordinates in your own voice.
}
+ [{lang_ko:인입선 끝 벙커 도킹: 송장 원본과 비상 연료 회수 (+경유 300L · +부품 2 · 포자 +5%)|Dock at hidden siding: Recover original manifest (+300L/+2 Parts · +5% Spore)}]
    ~ delta_fuel = delta_fuel + 300
    ~ delta_parts = delta_parts + 2
    ~ delta_contam = delta_contam + 5
    -> line0_core
+ [{lang_ko:응답기 주파수만 복사 후 안전 이탈 (+미스트 1 · 불만 -5%)|Copy transponder frequency only (+1 Mist · -5% Discontent)}]
    ~ delta_mist = delta_mist + 1
    ~ delta_disc = delta_disc - 5
    -> DONE
+ [{lang_ko:인입선 진입 거부 및 즉시 복귀 (안전 · 보상 50%)|Refuse the siding and pull back (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= line0_core
{lang_ko:
    2단계 — 제0노선 중앙 지령 단말
    단말기 화면에 [양화나루 521-X — 제0노선 환승 허가 대기 중] 문구가 떠 있다.
- else:
    Step 2 — Line 0 Central Dispatch Terminal
    The terminal reads: [521-X YANGHWA — LINE 0 TRANSFER CLEARANCE PENDING].
}
+ [{lang_ko:제0노선 접속 키 복제 (+약 1 · +부품 1 · 자정 화차 공명 기록)|Clone Line 0 access key (+1 Meds · +1 Part · Resonance logged)}]
    ~ delta_meds = delta_meds + 1
    ~ delta_parts = delta_parts + 1
    {lang_ko:
        접속 키를 확보했다. 자정 무인 화차가 이제 우리 역의 호출에 응답할 것이다.
    - else:
        Access key cloned. The 00:00 ghost train will now answer Yanghwa's hail.
    }
    -> DONE
+ [{lang_ko:단말기 전원 차단 후 물자만 회수 (+식량 10 · 불만 -4%)|Shut down terminal & take rations (+10 Food · -4% Discontent)}]
    ~ delta_food = delta_food + 10
    ~ delta_disc = delta_disc - 4
    -> DONE
