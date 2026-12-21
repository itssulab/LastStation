// LAST STATION -60°C : Multi-step Branching Tunnel Events (Ink)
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
VAR food = 20
VAR line0_anomaly = 0
VAR roll = 50
VAR trust_eng = 0
VAR trust_doc = 0
VAR trust_guard = 0
VAR policy_strict = false
VAR policy_open = false
VAR banish_count = 0
VAR flag_saved_captive = false
VAR flag_helped_locals = false
VAR flag_ghost_note = false
VAR flag_line0_key = false
VAR flag_met_marcus = false
VAR flag_has_cat = false
VAR flag_airlift_signal = false
VAR flag_republic_pact = false
VAR flag_spore_sample = false
VAR flag_black_market = false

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
VAR set_flag = ""
VAR delta_line0 = 0
VAR delta_trust_eng = 0
VAR delta_trust_doc = 0
VAR delta_trust_guard = 0
VAR push_failed = false
VAR eng_name = "기술자"
VAR doc_name = "의사"
VAR guard_name = "경호원"

-> EVT_H2S

=== EVT_H2S ===
{lang_ko:
    H2S 20ppm 후각 마비 구간
    썩은 달걀 냄새가 갑자기 사라졌다. 공기가 맑아진 게 아니라 황화수소 폭발한계 지대다. 터널 벽면 밸브실에서 희미한 비상등이 깜빡인다.
- else:
    H2S 20ppm Olfactory Paralysis Zone
    The sulfur stench cuts out dead—H2S saturation has paralyzed your olfactory nerves near explosive LEL. An amber beacon pulses inside a recessed valve bay.
}
+ {has_uvc} [{lang_ko:UV-C 포탑: 자동 살균 양압 돌파 (무소모 · 안전)|UV-C Turret: Auto-sterilize & purge (Free · Safe)}]
    -> h2s_valve_room
+ {not has_uvc and has_mist} [{lang_ko:안전: 제독 미스트 1 소모하여 가스 중화|Safe: Spend 1 Mist to neutralize H2S}]
    ~ delta_mist = delta_mist - 1
    -> h2s_valve_room
+ {not has_uvc and not has_mist and fuel >= 90} [{lang_ko:비상 환기: 경유 90L 추가 소모해 양압 돌파|Emergency Purge: Burn +90L Fuel for positive pressure}]
    ~ delta_fuel = delta_fuel - 90
    -> h2s_valve_room
+ {has_engineer} [{lang_ko:기술자 우회: 벽면 배기 밸브 수동 개방 (+부품 1 · 안전)|Engineer Bypass: Crack wall exhaust valve (+1 Pt · Safe)}]
    ~ delta_parts = delta_parts + 1
    -> h2s_valve_room
+ {food >= 2} [{lang_ko:저속 포복: 비상식량 소모해 가스대 우회 (-식량 2 · 보상 85%)|Slow Crawl: Ration boost & creep past (-2 Food · 85% haul)}]
    ~ delta_food = delta_food - 2
    ~ reward_pct = 85
    -> h2s_valve_room
+ [{lang_ko:강행: 조명 끄고 무환기 고속 돌파 (고보상 · 폭발/부상 위험)|Push: Blackout run at full throttle (High haul · Ignition/injury risk)}]
    { (has_engineer and roll < 27) or (not has_engineer and roll < 45) :
        ~ delta_contam = delta_contam + 8
        ~ crew_exposed = true
        ~ crew_injured = not has_armor
        ~ push_failed = true
        {lang_ko:
            터널 스파크에 미량 점화! 충격파로 대원이 쓰러지고 포자 분진이 쏟아졌다. 물자 없이 철수했다.
        - else:
            Wheel-rail spark ignited the pocket! The concussive blast floored the crew and kicked up dense spores. Retreated empty-handed.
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
        Extracted 1 Equipment Part cleanly with zero bio-exposure.
    }
    -> DONE
+ [{lang_ko:시료 통까지 강제 개봉 (+경유 140L/+치료제 1, 단 포자 위험)|Pry open the bio-canister too (+140L/+1 Medkitkit, spore risk)}]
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
+ [{lang_ko:밸브실 잔여 경유 배관 드레인 (+경유 110L · 안전)|Drain residual diesel line (+110L Fuel · Safe)}]
    ~ delta_fuel = delta_fuel + 110
    -> DONE


=== EVT_RATS ===
{lang_ko:
    침수 선로 변이 쥐 떼
    선로 침수 구간 너머에서 적외선 감시망에 수십 개체 열원이 포착됐다. 쥐 떼 뒤편 폐차량에 비상 식량 상자가 쌓여 있다.
- else:
    Flooded Track Mutant Rat Swarm
    FLIR detects dozens of erratic heat signatures swarming the flooded ballast. Beyond them sits a derailed coach stacked with ration crates.
}
+ {has_uvc} [{lang_ko:UV-C 포탑: 고출력 자외선 소탕 (무소모 · 안전)|UV-C Turret: Sweep swarm with UV-C (Free · Safe)}]
    -> rats_wreck
+ {not has_uvc and has_mist} [{lang_ko:안전: 제독 미스트 1 분사 후 진압|Safe: Deploy 1 Mist canister to clear swarm}]
    ~ delta_mist = delta_mist - 1
    -> rats_wreck
+ {not has_uvc and not has_mist and fuel >= 90} [{lang_ko:비상 환기: 경유 90L 배기가스 역분사 돌파|Emergency: Burn +90L Fuel exhaust purge}]
    ~ delta_fuel = delta_fuel - 90
    -> rats_wreck
+ {has_guard} [{lang_ko:경호원 섬광탄: 열원 무리 즉시 분산 (+식량 4 · 안전)|Guard Flashbang: Scatter swarm cleanly (+4 Food · Safe)}]
    ~ delta_food = delta_food + 4
    -> rats_wreck
+ {food >= 3} [{lang_ko:식량 유인: 미끼 투척 후 안전 우회 (-식량 3 · 안전)|Ration Decoy: Lure swarm away (-3 Food · Safe)}]
    ~ delta_food = delta_food - 3
    -> rats_wreck
+ [{lang_ko:강행: 헤드라이트 점멸·충각 돌파 (+부품 2 · 부상/노출 위험)|Push: Strobe headlights & ram through (+2 Parts · Bite/exposure risk)}]
    { (has_guard and roll < 22) or (not has_guard and roll < 40) :
        ~ delta_contam = delta_contam + 7
        ~ crew_exposed = true
        ~ crew_injured = not has_armor
        ~ push_failed = true
        {lang_ko:
            쥐 떼가 모터카 틈새로 기어올라 대원을 할퀴었다! 급히 후진했다.
        - else:
            The swarm breached the cabin gaps and scratched the crew! Forced to reverse empty-handed.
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
+ [{lang_ko:객차 구급함 및 생존자 기록 수습 (+치료제 1 · 불만 -2%)|Recover carriage first-aid kit (+1 Medkit · -2% Unrest)}]
    ~ delta_meds = delta_meds + 1
    ~ delta_disc = delta_disc - 2
    -> DONE


=== EVT_AMBUSH ===
{lang_ko:
    선로 차단 바리케이드와 약탈단
    폐전동차 대차를 끌고 나와 선로를 막은 무장 약탈단이 통행료를 요구한다.
    {flag_black_market:약탈단 두목이 비웃으며 소리쳤다. "양화나루 B3 암시장에서 흘러나온 물건 잘 썼지! 이번엔 정식으로 내놔!" }
    {banish_count >= 2:대치선 뒤편에서 낯익은 얼굴이 노려본다 — 과거 양화나루 셔터 밖으로 추방됐던 자다. }
    {trust_guard >= 1:{guard_name}이(가) 무전으로 시야 사각지대를 짚어 주었다. "오른쪽 기둥 뒤 둘, 탄창이 비어 있습니다." }
- else:
    Tunnel Barricade & Raiders
    Armed raiders dragged a stripped bogie across the rails, demanding a diesel toll.
    {flag_black_market:Their leader sneers: "Loved the gear leaking out of your B3 black market—now pay up!" }
    {banish_count >= 2:Behind the barricade glares a familiar face—someone you once cast out of Yanghwa's shutter. }
    {trust_guard >= 1:{guard_name} calls out sightlines over radio: "Two behind the right pillar—dry mags." }
}
+ {has_armor} [{lang_ko:강철 장갑: 장갑 전면 돌파로 위협 무력화 (무소모 · 안전)|Steel Armor: Plow through barricade safely (Free)}]
    ~ delta_trust_guard = delta_trust_guard + 1
    -> ambush_aftermath
+ {not has_armor and fuel >= 120} [{lang_ko:안전: 경유 120L 바치고 신속 통과|Safe: Pay 120L diesel toll and pass}]
    ~ delta_fuel = delta_fuel - 120
    ~ delta_trust_guard = delta_trust_guard - 1
    {lang_ko:
        통행료를 내고 교전 없이 목적지까지 진출했다. {guard_name}은(는) 묵묵히 방아쇠에서 손가락을 뗐다.
    - else:
        Paid the toll and rolled through without gunfire. {guard_name} silently lowered his rifle.
    }
    -> DONE
+ {has_guard} [{lang_ko:{guard_name} 전술 대치: 무혈 후퇴 유도 (무소모 · {guard_name} 신뢰 +1)|{guard_name} Standoff: Force raiders back cleanly (Free · {guard_name} +1)}]
    ~ delta_trust_guard = delta_trust_guard + 1
    -> ambush_aftermath
+ {food >= 6} [{lang_ko:식량 거래: 통조림 6개 넘기고 우회 통과 (-식량 6 · 불만 -2%)|Ration Barter: Trade 6 Food for passage (-6 Food · -2% Unrest)}]
    ~ delta_food = delta_food - 6
    ~ delta_disc = delta_disc - 2
    -> DONE
+ [{lang_ko:강행: 바리케이드 정면 강습 (+경유 260L/+부품 2 · 반격 위험)|Push: Assault the barricade (+260L/+2 Parts · Ambush risk)}]
    { (has_guard and roll < 27) or (not has_guard and roll < 45) :
        ~ delta_contam = delta_contam + 5
        ~ crew_injured = not has_armor
        ~ push_failed = true
        {lang_ko:
            교전 중 약탈단의 화염병에 대원이 부상을 입었다! 돌파에 실패하고 물러났다.
        - else:
            A scavenger Molotov injured one of your crew during the clash! Forced back without loot.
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
    Beside the raiders' abandoned handcart, a bound civilian waves weakly in the headlamp glare.
}
+ [{lang_ko:포로를 풀어주고 응급 식량 건네기 (불만 -6%)|Cut the captive loose with rations (-6% Unrest)}]
    ~ delta_disc = delta_disc - 6
    ~ set_flag = "saved_captive"
    {lang_ko:
        포로를 안전한 대피 통로로 안내했다. 대원들의 사기가 올랐다! (불만 -6%)
    - else:
        Guided the captive to safety. Crew morale lifted back at base! (-6% Unrest)
    }
    -> DONE
+ [{lang_ko:약탈단 연료 캔까지 싹쓸이 (+경유 130L · 불만 +4%)|Strip all remaining raider fuel cans (+130L · +4% Unrest)}]
    ~ delta_fuel = delta_fuel + 130
    ~ delta_disc = delta_disc + 4
    {lang_ko:
        남은 경유 130L를 전부 챙겨 돌아왔다.
    - else:
        Loaded every last drop of their 130L diesel reserve.
    }
    -> DONE
+ [{lang_ko:무장 무전기·철물 장비 해체 (+부품 2)|Strip raider radio & barricade parts (+2 Pt)}]
    ~ delta_parts = delta_parts + 2
    -> DONE


=== EVT_SHELTER ===
{lang_ko:
    고립 대피소 잔여 물자창고
    무너진 승강장 역무실 너머에 비상 발전기용 보조 드럼통과 구호품 상자가 보인다. 천장에 미세한 균열이 가 있다.
- else:
    Collapsed Shelter Supply Locker
    Past a collapsed stationmaster's office sit emergency diesel drums and relief pallets beneath a stress-fractured slab.
}
+ {has_cargo} [{lang_ko:화물 적재함: 원격 윈치로 안전 인양 (무소모 · 안전)|Cargo Bay: Winch crates remotely (Free · Safe)}]
    -> shelter_inner
+ {not has_cargo and fuel >= 90} [{lang_ko:안전: 경유 90L 들여 인양 크레인 가동|Safe: Spend 90L fuel to run hoist crane}]
    ~ delta_fuel = delta_fuel - 90
    -> shelter_inner
+ {has_engineer} [{lang_ko:기술자 지지대 보강: 균열 천장 안전 고정 (+부품 1)|Engineer Shore-Up: Brace ceiling safely (+1 Pt)}]
    ~ delta_parts = delta_parts + 1
    -> shelter_inner
+ [{lang_ko:외곽 팔레트 신속 수거 (안전 · 보상 80%)|Quick Sweep: Outer pallets only (Safe · 80% haul)}]
    ~ reward_pct = 80
    -> DONE
+ [{lang_ko:강행: 균열 천장 아래 수작업 반출 (+경유 200L/+부품 2 · 낙반 위험)|Push: Haul manually under cracked roof (+200L/+2 Parts · Collapse risk)}]
    { (has_engineer and roll < 17) or (not has_engineer and roll < 35) :
        ~ delta_contam = delta_contam + 6
        ~ crew_injured = not has_armor
        ~ push_failed = true
        {lang_ko:
            천장 콘크리트 파편이 무너지며 대원이 다쳤다! 진입을 포기하고 철수했다.
        - else:
            Ceiling slabs gave way, injuring a crew member! Forced to withdraw empty-handed.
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
    {flag_has_cat:선반 구석에서 미개봉 참치 캔 몇 개가 보였다 — 돌아가면 치즈가 반길 것이다. }
- else:
    Step 2 — Station Office Locker
    Space remains on the motorcar for one last load from the cleared office.
    {flag_has_cat:A few sealed tuna tins glint on a shelf—Cheese will be thrilled back at B2. }
}
+ [{lang_ko:비상 구호 식량 상자 적재 (+식량 8)|Load emergency relief rations (+8 Food)}]
    ~ delta_food = delta_food + 8
    -> DONE
+ [{lang_ko:보조 경유 드럼통 적재 (+경유 160L)|Load backup diesel drum (+160L Fuel)}]
    ~ delta_fuel = delta_fuel + 160
    -> DONE
+ [{lang_ko:제독 장비와 예비 부품 수습 (+부품 1 · +미스트 1)|Grab parts & decon mist (+1 Pt · +1 Mist)}]
    ~ delta_parts = delta_parts + 1
    ~ delta_mist = delta_mist + 1
    -> DONE


=== EVT_SURGE ===
{lang_ko:
    단층 여진과 지하수 역류
    선로 측벽 유공관에서 흙탕물이 뿜어져 나오며 궤도가 빠르게 잠기고 있다.
- else:
    Aftershock & Groundwater Surge
    An aftershock sheared the wall weep-pipes—black groundwater is surging across the track bed.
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
        ~ push_failed = true
        {lang_ko:
            누전 스파크와 오염수가 객실로 들이쳤다! 돌파 실패로 물자 없이 철수했다.
        - else:
            Electrical arc and contaminated water surged into the cab! Pulled back empty-handed.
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
    Behind a half-jammed fire shutter lies an unmapped transfer shaft heavy with spores. Stenciled across the concrete: LINE 0 — DO NOT ENTER.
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
        ~ push_failed = true
        {lang_ko:
            균사체 포자가 필터를 뚫고 대원에게 달라붙었다! 급히 객실 문을 닫고 후퇴했다.
        - else:
            Dense spores overwhelmed the filter mask! Sealed the hatch and retreated empty-handed.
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
    A spotless silver cargo case rests on the platform—bearing the exact barcode from the 00:00 Ghost Train's manifests.
}
+ [{lang_ko:상자를 열어 의약품·미스트 회수 (+치료제 1 · +미스트 1)|Open crate for medical & mist supplies (+1 Medkitkit · +1 Mist)}]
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
    The hospital B6 cryo-pharmacy airlock flickers on 2% backup battery—one dead cell away from permanent lockdown.
}
+ {has_doctor or has_engineer} [{lang_ko:전문가 우회: 비상 코드를 해제하고 무손실 개방 (+치료제 2)|Specialist Override: Bypass lock cleanly (+2 Medkits)}]
    ~ delta_meds = delta_meds + 2
    -> med_step2
+ {fuel >= 80} [{lang_ko:전력 점프: 경유 80L로 도어 액추에이터 가동 (+치료제 1)|Jumpstart: Spend 80L fuel to power actuator (+1 Medkitkit)}]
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
+ [{lang_ko:심부 균사체 냉동 시료 확보 (+치료제 1 · 포자 연구 개시)|Recover frozen spore specimen (+1 Medkitkit · Spore Research)}]
    ~ delta_meds = delta_meds + 1
    ~ set_flag = "spore_sample"
    -> DONE


=== EVT_LINE0_ECHO ===
{lang_ko:
    제0노선 선로 공명 — 미등록 표지판
    터널 한가운데서 자정 무인 화차의 철륜 소리가 메아리친다. 정차 흔적 옆에 따뜻한 금속 컨테이너가 놓여 있다.
    {line0_anomaly >= 2:이미 두 차례 이상 공명을 겪은 탓인지, 역장 본인의 귓가에 익숙한 차내 종소리가 또렷하다. }
    {flag_ghost_note:8년 전 도면 여백에 적혔던 '보관함 B-0'과 외형이 완전히 일치한다. }
    {trust_eng >= 1:무전 너머 {eng_name}이(가) 낮게 경고했다. "그 은색 통, 열면 521-X 회로가 반응해." }
- else:
    Line 0 Rail Resonance — Unlisted Marker
    Steel-wheel resonance from the 00:00 Ghost Train reverberates through the empty bore. Beside fresh rail scoring sits a warm alloy container.
    {line0_anomaly >= 2:After repeated Line 0 contacts, the familiar door chime rings crisp inside your ears. }
    {flag_ghost_note:Its serial matches 'Cache B-0' scribbled on the 8-year-old blueprint. }
    {trust_eng >= 1:Over radio {eng_name} warns grimly: "Crack that silver crate and 521-X's circuits will spike." }
}
+ [{lang_ko:컨테이너 개봉 (+경유 250L · +부품 1, 단 불길한 포자 기운)|Unseal container (+250L Fuel · +1 Part, eerie spore trace)}]
    ~ delta_fuel = delta_fuel + 250
    ~ delta_parts = delta_parts + 1
    ~ delta_contam = delta_contam + 4
    {lang_ko:
        안쪽에는 서리가 전혀 끼지 않은 경유 탱크와 부품이 들어 있었다. 송장에는 양화나루 역장 귀하라 적혀 있다.
    - else:
        Inside sit frost-free diesel drums and mint relays. The shipping tag reads: ATTN — STATIONMASTER, 521-X YANGHWA.
    }
    -> DONE
+ [{lang_ko:건드리지 않고 기록만 남기고 통과 (안전 · 불만 -4%)|Log the anomaly and move on cleanly (Safe · -4% Unrest)}]
    ~ delta_disc = delta_disc - 4
    -> DONE


// =========================================================================
// SPECIAL STATION & LINE 0 2-STEP EVENTS (Max 3 simultaneous choices/step)
// =========================================================================

=== EVT_512_GIMPO ===
{lang_ko:
    512 김포공항 — 지하 83m 초심도 변전실
    공항 활주로 아래 83m 암반 변전실은 영하 60도에도 12°C를 유지하고 있다. 고압 차단기 너머로 직결 송전 모선과 비상 경유 저장고가 보인다.
    {flag_airlift_signal:천장 항공 중계선에서 121.5MHz 극지 구조기 응답 비콘이 선명하게 깜빡이고 있다! }
    {flag_met_marcus:송정에서 도운 마커스가 남겨 둔 '활주로 유도등 예비 차단기' 표식이 눈앞에 보인다. }
    {trust_eng >= 1:{eng_name}이(가) 감탄하며 휘파람을 불었다. "이 모선만 물리면 양화나루 발전기가 숨통이 트여!" }
- else:
    512 Gimpo Airport — 83m Deep Substation
    Buried 83m beneath frozen runways, the bedrock substation still holds at 12°C. Beyond the high-voltage breakers sit the main grid bus and reserve diesel tanks.
    {flag_airlift_signal:Overhead aviation relays flash the 121.5MHz polar airlift beacon loud and clear! }
    {flag_met_marcus:A chalk tag left by Marcus marks the 'Runway Flare Auxiliary Breaker' right beside the bus. }
    {trust_eng >= 1:{eng_name} lets out a low whistle: "Tie this bus in and Yanghwa's generators will breathe again!" }
}
+ {has_engineer} [{lang_ko:{eng_name} 직결: 변압기 위상 동기화 후 무손실 송전 (+{eng_name} 신뢰 +1)|{eng_name} Sync: Phase-lock breakers cleanly ({eng_name} +1)}]
    ~ delta_fuel = delta_fuel + 180
    ~ delta_trust_eng = delta_trust_eng + 1
    -> gimpo_vault
+ {not has_engineer and fuel >= 100} [{lang_ko:안전: 경유 100L 들여 보조 발전기로 위상 맞춤|Safe: Burn 100L Fuel to stabilize breaker phase}]
    ~ delta_fuel = delta_fuel - 100
    -> gimpo_vault
+ [{lang_ko:강행: 차단기 수동 강제 투입 (+경유 260L/+부품 2 · 감전 부상 위험)|Push: Slam breaker manually (+260L/+2 Parts · Arc injury risk)}]
    { (has_armor and roll < 22) or (not has_armor and roll < 42) :
        ~ crew_injured = not has_armor
        ~ delta_disc = delta_disc + 5
        ~ push_failed = true
        {lang_ko:
            아크 섬광이 변전실을 집어삼켰다! 대원이 화상을 입고 빈손으로 물러섰다.
        - else:
            A blinding arc flash tore through the bay! Crew fell back empty-handed with burns.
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
        ~ push_failed = true
        {lang_ko:
            동결된 냉매관 파열! 급격한 저온 화상과 포자 결로가 대원을 덮쳐 철수했다.
        - else:
            A frozen coolant line ruptured, blasting the crew with frost and spores! Forced to withdraw.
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
+ [{lang_ko:지게차 경유 탱크와 구급함 회수 (+경유 180L · +치료제 1)|Take forklift diesel & first-aid box (+180L Fuel · +1 Medkitkit)}]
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
        ~ push_failed = true
        {lang_ko:
            차축이 크게 튀며 승무원이 격벽에 부딪혔다! 수거 없이 간신히 회차했다.
        - else:
            The bogie jumped violently, bruising the crew! Reversed empty-handed.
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
        ~ push_failed = true
        {lang_ko:
            천장 고드름이 떨어져 대원 어깨를 강타했다! 진입에 실패하고 급히 후퇴했다.
        - else:
            Falling ice struck a crew member! Forced to abandon the depot empty-handed.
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
+ {has_engineer} [{lang_ko:기술자 임시 차수: 배수벽 패치 보수 (+부품 1 · 안전)|Engineer Patch: Brace seepage seam (+1 Pt · Safe)}]
    ~ delta_parts = delta_parts + 1
    -> yangpyeong_sump
+ [{lang_ko:도보 우회: 가벼운 화물만 회수 (안전 · 보상 80%)|Light Bypass: Carry outer haul cleanly (80% haul)}]
    ~ reward_pct = 80
    -> DONE
+ [{lang_ko:강행: 빙하수 속 수레 인양 (+경유 180L/+식량 6 · 저체온/노출 위험)|Push: Haul the cart in freezing water (+180L/+6 Food · Risk)}]
    { (has_engineer and roll < 20) or (not has_engineer and roll < 38) :
        ~ delta_contam = delta_contam + 6
        ~ crew_exposed = true
        ~ crew_injured = not has_armor
        ~ push_failed = true
        {lang_ko:
            얼음물에 미끄러지며 방수복이 찢어졌다! 물자를 버리고 간신히 빠져나왔다.
        - else:
            A slip tore a waterproof suit in icy spore-laced water! Retreated empty-handed.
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
+ [{lang_ko:펌프 임펠러 부품 회수 (+부품 1 · 불만 -3%)|Salvage pump impeller (+1 Part · -3% Unrest)}]
    ~ delta_parts = delta_parts + 1
    ~ delta_disc = delta_disc - 3
    -> DONE
+ [{lang_ko:배수 밸브실 예비 경유 드럼 회수 (+경유 150L)|Drain spare diesel drum (+150L Fuel)}]
    ~ delta_fuel = delta_fuel + 150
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
+ {has_doctor} [{lang_ko:의사 생물 채취: 포자 시료 안전 확보 (+치료제 1 · 포자 연구)|Doctor Sweep: Secure bio-sample cleanly (+1 Medkit · Spore Arc)}]
    ~ delta_meds = delta_meds + 1
    ~ set_flag = "spore_sample"
    -> ghost_524_inner
+ [{lang_ko:원격 조명 탐색: 상층 궤도만 신속 수색 (안전 · 보상 75%)|Remote Lamp Recon: Stay on upper deck (Safe · 75% haul)}]
    ~ reward_pct = 75
    -> DONE
+ [{lang_ko:강행: 소음 없이 어둠 속 진입 (+부품 2/+치료제 1 · 45% 포자 노출)|Push: Enter silently in the dark (+2 Parts/+1 Medkitkit · 45% spore)}]
    { (has_doctor and roll < 25) or (not has_doctor and roll < 45) :
        ~ delta_contam = delta_contam + 9
        ~ crew_exposed = true
        ~ push_failed = true
        {lang_ko:
            천장 균사체가 진동에 반응해 포자를 쏟아냈다! 빈손으로 철수했다. (포자 +9% · 대원 노출)
        - else:
            Ceiling mycelia reacted to your footsteps, raining spores! Retreated empty-handed. (+9% Spore)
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
+ [{lang_ko:봉인된 보급 궤짝 개봉 (+경유 200L · +치료제 1)|Open sealed Line 0 supply trunk (+200L Fuel · +1 Medkitkit)}]
    ~ delta_fuel = delta_fuel + 200
    ~ delta_meds = delta_meds + 1
    -> DONE
+ [{lang_ko:관제 기록 회수 및 전체 전리품 +25% 확장 적재|Recover Line 0 logs & haul +25% total loot}]
    ~ reward_pct = 125
    ~ delta_disc = delta_disc - 4
    ~ delta_line0 = 1
    -> DONE
+ [{lang_ko:제0노선 릴레이 보드 분해 (+부품 2 · 제0노선 공명 +1)|Strip Line 0 relay board (+2 Pt · Line 0 +1)}]
    ~ delta_parts = delta_parts + 2
    ~ delta_line0 = 1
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
+ {has_engineer} [{lang_ko:기술자 우회: 후면 전력구 배선으로 무혈 진입 (무소모)|Engineer Bypass: Slip through rear bus tunnel (Free)}]
    -> ifc_core
+ {food >= 8} [{lang_ko:식량 협상: 여의도 정찰대와 식량 교환 (-식량 8 · 불만 -5%)|Food Diplomacy: Share 8 Food for peace (-8 Food · -5% Unrest)}]
    ~ delta_food = delta_food - 8
    ~ delta_disc = delta_disc - 5
    -> ifc_core
+ [{lang_ko:강행: 비상 계단 우회 강습 (+경유 280L/+부품 2 · 교전 부상 위험)|Push: Flank via service stairs (+280L/+2 Parts · Combat risk)}]
    { (has_guard and roll < 22) or (not has_guard and roll < 45) :
        ~ crew_injured = not has_armor
        ~ delta_disc = delta_disc + 6
        ~ push_failed = true
        {lang_ko:
            산탄 총격에 대원이 파편상을 입었다! 송전실 진입에 실패하고 후퇴했다.
        - else:
            Buckshot wounded a crew member! Forced back before reaching the grid tie.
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
+ [{lang_ko:임원용 장기보존 식량고 반출 (+식량 12 · 불만 -4%)|Loot executive pantry (+12 Food · -4% Unrest)}]
    ~ delta_food = delta_food + 12
    ~ delta_disc = delta_disc - 4
    -> DONE
+ [{lang_ko:고압 커패시터 및 발전 부품 회수 (+부품 2 · +경유 140L)|Salvage grid capacitors & diesel (+2 Parts · +140L Fuel)}]
    ~ delta_parts = delta_parts + 2
    ~ delta_fuel = delta_fuel + 140
    -> DONE
+ [{lang_ko:IFC 의무실 응급 약품·미스트 반출 (+치료제 2 · +미스트 1)|Loot IFC clinic vault (+2 Medkits · +1 Mist)}]
    ~ delta_meds = delta_meds + 2
    ~ delta_mist = delta_mist + 1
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
        ~ push_failed = true
        {lang_ko:
            동결된 유압 호스가 터지며 대원이 타박상을 입었다! 돌파에 실패하고 물러섰다.
        - else:
            A frozen hydraulic hose burst, knocking a crew member down! Forced to pull back.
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
+ [{lang_ko:응답기 주파수만 복사 후 안전 이탈 (+미스트 1 · 불만 -5%)|Copy transponder frequency only (+1 Mist · -5% Unrest)}]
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
    {flag_line0_key:이미 복제해 둔 접속 키가 단말 슬롯에 가까워지자 저절로 녹색 인증등을 켰다! }
    {flag_ghost_note:전임 역장의 노트에 적힌 좌표와 화면의 다음 정차역 번호가 소름 돋게 일치한다. }
- else:
    Step 2 — Line 0 Central Dispatch Terminal
    The terminal reads: [521-X YANGHWA — LINE 0 TRANSFER CLEARANCE PENDING].
    {flag_line0_key:Your cloned access key trips the green clearance LED before it even touches the slot! }
    {flag_ghost_note:The coordinates from the former stationmaster's note match the next stop on screen to the digit. }
}
+ [{lang_ko:제0노선 접속 키 복제 (+치료제 1 · +부품 1 · {eng_name} 신뢰 -1)|Clone Line 0 access key (+1 Medkitkit · +1 Part · {eng_name} -1)}]
    ~ delta_meds = delta_meds + 1
    ~ delta_parts = delta_parts + 1
    ~ delta_trust_eng = delta_trust_eng - 1
    ~ set_flag = "line0_key"
    {lang_ko:
        접속 키를 확보했다. {eng_name}은(는) 미간을 찌푸린 채 "그 열차는 구호가 아니야"라고 중얼거렸다.
    - else:
        Access key cloned. {eng_name} scowls grimly: "That train isn't rescue—it's collection."
    }
    -> DONE
+ [{lang_ko:단말기 전원 차단 후 물자만 회수 (+식량 10 · {eng_name} 신뢰 +1)|Shut down terminal & take rations (+10 Food · {eng_name} +1)}]
    ~ delta_food = delta_food + 10
    ~ delta_disc = delta_disc - 4
    ~ delta_trust_eng = delta_trust_eng + 1
    -> DONE


=== EVT_521_OMOKGYO ===
{lang_ko:
    521 오목교 — 지하상가 난민 캠프 (대표 서윤)
    오목교 지하상가 셔터 너머로 드럼통 난로 연기가 피어오른다. 자치 대표 서윤과 주민 10여 명이 얇은 이불에 의지해 보급 창고를 지키고 있다.
    {flag_helped_locals:서윤이 손전등을 내리며 반갑게 외쳤다. "양화나루 역장님 팀이군요! 이전 호의는 잊지 않았습니다." }
    {flag_republic_pact:연맹 깃발이 걸린 벽면 아래 주민들이 경례하듯 길을 열어 준다. }
    {policy_strict:다만 "양화나루는 통제가 매섭다더라"는 수군거림이 천막 뒤에서 들려온다. }
    {policy_open:주민들이 "양화나루는 사람 대접을 해준다더라"며 기대 어린 눈빛을 보낸다. }
- else:
    521 Omokgyo — Mall Camp (Representative Seoyun)
    Wood smoke drifts from behind Omokgyo's mall shutter. Representative Seoyun and a dozen locals guard their last supply locker around a barrel stove.
    {flag_helped_locals:Seoyun lowers her lantern with relief: "Yanghwa's crew! We never forgot your help." }
    {flag_republic_pact:Beneath the Confederation banner, residents part smoothly to let your motorcar pass. }
    {policy_strict:Yet hushed whispers linger behind the tents about Yanghwa's strict iron rationing. }
    {policy_open:Locals trade hopeful glances, having heard of Yanghwa's open shelter charter. }
}
+ {fuel >= 100} [{lang_ko:연료 나눔: 경유 100L를 나눠주고 상호 협약 맺기 (불만 -6% · 서사 기억)|Share Diesel: Give 100L Fuel for goodwill (-6% Unrest · Remembered)}]
    ~ delta_fuel = delta_fuel - 100
    ~ delta_disc = delta_disc - 6
    ~ set_flag = "helped_locals"
    -> omokgyo_bazaar
+ {food >= 5} [{lang_ko:식량 나눔: 통조림 5개 배분 (-식량 5 · 불만 -4% · 서사 기억)|Share Rations: Hand over 5 Food (-5 Food · -4% Unrest)}]
    ~ delta_food = delta_food - 5
    ~ delta_disc = delta_disc - 4
    ~ set_flag = "helped_locals"
    -> omokgyo_bazaar
+ {has_doctor} [{lang_ko:의사 무료 진료: 상가 환자 치료 (무소모 · 불만 -8% · 서사 기억)|Doctor Clinic: Treat camp patients (Free · -8% Unrest)}]
    ~ delta_disc = delta_disc - 8
    ~ set_flag = "helped_locals"
    -> omokgyo_bazaar
+ [{lang_ko:강제 징발: 창고 자물쇠를 끊고 물자 압수 (+경유 180L/+식량 6 · 불만 +5%)|Requisition: Cut locker and seize stock (+180L/+6 Food · +5% Unrest)}]
    { (has_guard and roll < 20) or (not has_guard and roll < 38) :
        ~ crew_injured = not has_armor
        ~ delta_disc = delta_disc + 7
        ~ push_failed = true
        {lang_ko:
            주민들이 격렬하게 저항하며 쇠파이프를 휘둘렀다! 대원이 부상을 입고 빈손으로 철수했다.
        - else:
            The desperate locals fought back with pipes! A crew member took a hit and retreated empty-handed.
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 180
        ~ delta_food = delta_food + 6
        ~ delta_disc = delta_disc + 5
        {lang_ko:
            주민들을 제압하고 지하상가 비상 창고를 징발했다. 대원들의 표정이 어둡다.
        - else:
            Secured the mall locker by force. Your crew looks uneasy on the ride back.
        }
        -> DONE
    }
+ [{lang_ko:후퇴: 갈등을 피하고 본선만 수색 (안전 · 보상 50%)|Retreat: Avoid conflict and sweep main rail (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= omokgyo_bazaar
{lang_ko:
    2단계 — 오목교 주민 감사 답례
    난로가 다시 타오르자 상가 자치회장이 낡은 비상 열쇠를 꺼내며 답례품을 골라 가라고 말한다.
- else:
    Step 2 — Omokgyo Locals' Gratitude
    As the stove flares back to life, the mall elder unlocks a back storeroom and offers your pick in return.
}
+ [{lang_ko:상가 약국 비상함과 식량 꾸러미 수령 (+치료제 1 · +식량 4)|Accept pharmacy kit & ration pack (+1 Medkitkit · +4 Food)}]
    ~ delta_meds = delta_meds + 1
    ~ delta_food = delta_food + 4
    {lang_ko:
        주민들이 양화나루의 이름을 기억하겠다고 약속했다.
    - else:
        The locals swore they would remember Yanghwa's kindness.
    }
    -> DONE
+ [{lang_ko:기계실 예비 공구 및 부품 수령 (+부품 2)|Accept mall generator spare parts (+2 Parts)}]
    ~ delta_parts = delta_parts + 2
    {lang_ko:
        정비에 요긴한 부품 2세트를 기분 좋게 받아왔다.
    - else:
        Traded warm diesel for 2 clean equipment parts.
    }
    -> DONE
+ [{lang_ko:상가 발전기 잉여 경유 수령 (+경유 160L)|Accept surplus mall generator diesel (+160L Fuel)}]
    ~ delta_fuel = delta_fuel + 160
    -> DONE


=== EVT_520_MOKDONG ===
{lang_ko:
    520 목동 — 학원가 비상 대피소
    지하 통로에 연결된 대형 건물 대피소 앞에 교사의 메모가 붙어 있다. 학생들을 먼저 보내고 남은 보급 금고의 도어락이 얼어붙었다.
- else:
    520 Mokdong — Cram School Emergency Shelter
    A teacher's handwritten note hangs on the locked basement shelter. Students evacuated days ago; the supply vault keypad is frozen solid.
}
+ {has_engineer} [{lang_ko:기술자 해킹: 배선 우회로 금고 무손실 개방 (무소모 · 안전)|Engineer Bypass: Jump keypad cleanly (Free · Safe)}]
    -> mokdong_vault
+ {not has_engineer and fuel >= 80} [{lang_ko:안전: 경유 80L 토치로 도어락 해빙 후 진입|Safe: Burn 80L Fuel to thaw the lock}]
    ~ delta_fuel = delta_fuel - 80
    -> mokdong_vault
+ [{lang_ko:강행: 쇠지렛대로 방화문 경첩 강제 파손 (+식량 10/+부품 1 · 부상 위험)|Push: Crowbar the hinge open (+10 Food/+1 Part · Injury risk)}]
    { (has_armor and roll < 18) or (not has_armor and roll < 38) :
        ~ crew_injured = not has_armor
        ~ delta_contam = delta_contam + 4
        ~ push_failed = true
        {lang_ko:
            문짝이 뜯어지며 천장 석면 먼지와 파편이 쏟아져 대원이 다쳤다! 철수했다.
        - else:
            The jammed door snapped back, injuring a crew member amid falling dust! Retreated empty-handed.
        }
        -> DONE
    - else:
        ~ delta_food = delta_food + 10
        ~ delta_parts = delta_parts + 1
        -> mokdong_vault
    }
+ [{lang_ko:후퇴: 외곽 보급함만 챙기고 이탈 (안전 · 보상 50%)|Retreat: Grab outer box only (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= mokdong_vault
{lang_ko:
    2단계 — 목동 대피소 내부
    대피소 안에는 급식용 레토르트 상자와 보건실 구급 가방, 그리고 교내 방송 앰프 부품이 정갈하게 정리돼 있다.
- else:
    Step 2 — Inside Mokdong Shelter
    Stacked cafeteria rations, a school nurse's bag, and PA amplifier components rest neatly on dry shelves.
}
+ [{lang_ko:단체 급식용 장기보존 식량 회수 (+식량 10)|Load cafeteria emergency rations (+10 Food)}]
    ~ delta_food = delta_food + 10
    -> DONE
+ [{lang_ko:보건실 구급함과 방송 부품 회수 (+치료제 1 · +부품 1 · 불만 -3%)|Take clinic bag & PA parts (+1 Medkitkit · +1 Part · -3% Unrest)}]
    ~ delta_meds = delta_meds + 1
    ~ delta_parts = delta_parts + 1
    ~ delta_disc = delta_disc - 3
    -> DONE


=== EVT_513_SONGJEONG ===
{lang_ko:
    513 송정 — 공항 배수로와 항공 정비사 마커스
    김포공항 인접 배수로에서 제빙 차량의 비상등이 깜빡인다. 외국인 항공 전자 정비사 마커스(Marcus)가 얼어붙은 히터를 붙잡고 도움을 요청한다.
    {flag_airlift_signal:마커스의 무전기에서 121.5MHz 극지 수송기 호출음이 울려 퍼진다 — 양화나루가 잡았던 바로 그 주파수다! }
    {flag_met_marcus:마커스가 다시 만나 반갑다며 손에 쥔 활주로 주파수 수첩을 흔들어 보였다. }
    {trust_guard >= 1:{guard_name}이(가) 무전으로 속삭였다. "저 정비사, 무장도 없는데 항공 암호기를 숨기고 있습니다. 예의주시하십시오." }
- else:
    513 Songjeong — Airport Drain & Mechanic Marcus
    An airport de-icing truck blinks along the culvert. Stranded avionics engineer Marcus waves beside a stalled heater.
    {flag_airlift_signal:His radio crackles with the 121.5MHz polar cargo beacon—the exact band Yanghwa intercepted! }
    {flag_met_marcus:Recognizing your crew, Marcus waves his laminated runway frequency chart. }
    {trust_guard >= 1:{guard_name} mutters over comms: "Unarmed, yet carrying a military cipher key. Keep eyes sharp." }
}
+ {has_cargo or has_engineer} [{lang_ko:협력 복구: 장비와 인력으로 제빙 펌프 즉시 수리 (무소모 · 마커스 기억)|Assist: Repair de-icing pump cleanly (Free · Marcus remembered)}]
    ~ set_flag = "met_marcus"
    -> songjeong_truck
+ {not has_cargo and not has_engineer and fuel >= 80} [{lang_ko:연료 지원: 경유 80L 나눠주고 히터 재점화 (안전 · 마커스 기억)|Share Fuel: Give 80L to restart heater (Safe · Marcus remembered)}]
    ~ delta_fuel = delta_fuel - 80
    ~ set_flag = "met_marcus"
    -> songjeong_truck
+ {food >= 5} [{lang_ko:식량 나눔: 따뜻한 비상식량 지원 (-식량 5 · 마커스 기억)|Share Rations: Warm meal for Marcus (-5 Food · Remembered)}]
    ~ delta_food = delta_food - 5
    ~ set_flag = "met_marcus"
    -> songjeong_truck
+ [{lang_ko:강행: 대화 없이 제빙유 탱크 강제 추출 (+경유 240L · 동상/노출 위험)|Push: Siphon tank without waiting (+240L Fuel · Frost risk)}]
    { (has_guard and roll < 22) or (not has_guard and roll < 42) :
        ~ crew_injured = not has_armor
        ~ delta_contam = delta_contam + 5
        ~ push_failed = true
        {lang_ko:
            급히 연료 호스를 꺾다가 고압 제빙액이 튀어 대원이 동상 화상을 입었다! 물자 없이 물러났다.
        - else:
            The pressured line sprayed freezing glycol blend across your crew! Forced to retreat empty-handed.
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 240
        -> DONE
    }
+ [{lang_ko:후퇴: 배수로 진입 포기 (안전 · 보상 50%)|Retreat: Skip the culvert (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= songjeong_truck
{lang_ko:
    2단계 — 마커스의 감사 보급
    엔진이 힘차게 돌자 마커스가 짧은 한국어로 고맙다고 웃으며 공항 예비 부속과 특제 항공 경유 혼합액 중 하나를 권한다.
- else:
    Step 2 — Marcus's Airport Cache
    As the turbine heater roars back to life, Marcus grins with relief and opens the service bay for your team.
}
+ [{lang_ko:고내한 항공용 밸브 부품 수령 (+부품 2 · 불만 -4%)|Take cold-rated aviation valves (+2 Parts · -4% Unrest)}]
    ~ delta_parts = delta_parts + 2
    ~ delta_disc = delta_disc - 4
    -> DONE
+ [{lang_ko:결빙 방지 항공 혼합 경유와 소독액 (+경유 220L · +미스트 1)|Siphon anti-gel jet diesel & mist (+220L Fuel · +1 Mist)}]
    ~ delta_fuel = delta_fuel + 220
    ~ delta_mist = delta_mist + 1
    -> DONE
+ [{lang_ko:기내 응급 키트 및 장기 식량 수령 (+치료제 1 · +식량 6)|Take flight med-kit & rations (+1 Medkit · +6 Food)}]
    ~ delta_meds = delta_meds + 1
    ~ delta_food = delta_food + 6
    -> DONE


=== EVT_523_YDP_GU ===
{lang_ko:
    523 영등포구청 — 민방위 지휘 벙커
    구청 지하 환승 통로 끝에서 두꺼운 민방위 벙커 문이 반쯤 열린 채 방치돼 있다. 내부 비상방송에서 지지직거리는 자동 대피 안내가 반복된다.
- else:
    523 YDP-gu Office — Civil Defense Bunker
    At the end of the transfer passage stands a half-open civil defense door. Static-laced evacuation announcements loop inside.
}
+ {has_guard} [{lang_ko:경호원 선두: 내부 안전 확보 후 벙커 진입 (무소모 · 안전)|Guard Sweep: Clear bunker corridor safely (Free · Safe)}]
    -> ydpgu_bunker
+ {not has_guard and has_mist} [{lang_ko:안전: 제독 미스트 1 살포 후 진입|Safe: Purge stagnant air with 1 Mist}]
    ~ delta_mist = delta_mist - 1
    -> ydpgu_bunker
+ {not has_guard and not has_mist and fuel >= 80} [{lang_ko:비상 환기: 경유 80L 팬 가동 후 진입|Emergency Vent: Burn 80L Fuel to clear air}]
    ~ delta_fuel = delta_fuel - 80
    -> ydpgu_bunker
+ [{lang_ko:강행: 방폭문 강제 개방 수색 (+식량 12/+부품 1 · 포자/부상 위험)|Push: Breach jammed bulkhead (+12 Food/+1 Part · Spore risk)}]
    { (has_doctor and roll < 24) or (not has_doctor and roll < 42) :
        ~ delta_contam = delta_contam + 7
        ~ crew_exposed = true
        ~ crew_injured = not has_armor
        ~ push_failed = true
        {lang_ko:
            장기간 고인 곰팡이 포자가 급기구로 역류했다! 철수했다. (포자 +7% · 대원 노출)
        - else:
            Stagnant mold spores blasted out of the dusty intake vent! Forced back. (+7% Spore)
        }
        -> DONE
    - else:
        ~ delta_food = delta_food + 12
        ~ delta_parts = delta_parts + 1
        -> ydpgu_bunker
    }
+ [{lang_ko:후퇴: 로비 물자만 챙기고 철수 (안전 · 보상 50%)|Retreat: Sweep lobby only (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= ydpgu_bunker
{lang_ko:
    2단계 — 지휘 벙커 비축고
    먼지를 털어내자 민방위 전투식량 궤짝과 예비 배전반이 그대로 보존돼 있다.
- else:
    Step 2 — Civil Defense Stockpile
    Under a layer of dust lie intact emergency ration crates and backup switchgear panels.
}
+ [{lang_ko:민방위 비축 식량과 의약품 회수 (+식량 10 · +치료제 1)|Load civil defense rations & meds (+10 Food · +1 Medkitkit)}]
    ~ delta_food = delta_food + 10
    ~ delta_meds = delta_meds + 1
    -> DONE
+ [{lang_ko:예비 배전반 부품과 발전 경유 확보 (+부품 2 · +경유 120L)|Strip switchgear & backup fuel (+2 Parts · +120L Fuel)}]
    ~ delta_parts = delta_parts + 2
    ~ delta_fuel = delta_fuel + 120
    -> DONE


=== EVT_525_SINGIL ===
{lang_ko:
    525 신길 — 1호선 환승 에스컬레이터 대치
    국내 최장 환승 통로 너머에서 1호선 무장 정찰대가 바리케이드를 세우고 통행을 차단 중이다. 총구 너머로 긴장이 감돈다.
- else:
    525 Singil — Line 1 Transfer Standoff
    Armed scouts from Line 1 hold a barricade across the long transfer escalator. Rifles gleam in the cold flashlight beams.
}
+ {flag_saved_captive} [{lang_ko:은혜 보답: 전에 풀어준 포로가 중재에 나서 무혈 통과 (+180L · +부품 1 · 불만 -5%)|Captive Vouches: Freed prisoner negotiates free passage (+180L/+1 Part)}]
    ~ delta_fuel = delta_fuel + 180
    ~ delta_parts = delta_parts + 1
    ~ delta_disc = delta_disc - 5
    {lang_ko:
        바리케이드 뒤에서 익숙한 얼굴이 달려 나왔다! 양화나루에서 풀어줬던 포로가 1호선 대원들을 설득해 연료와 부품까지 보태줬다.
    - else:
        A familiar face stepped behind the barricade! The captive you spared convinced Line 1 scouts to grant safe passage and gifts.
    }
    -> singil_transfer
+ {not flag_saved_captive and (has_armor or has_guard)} [{lang_ko:무력 억제: 장갑/경호원 전개로 교전 없이 길 개방 (무소모 · 안전)|Deterrence: Force scouts back with armor/guard (Free · Safe)}]
    -> singil_transfer
+ {not flag_saved_captive and not has_armor and not has_guard and fuel >= 100} [{lang_ko:통행료 합의: 경유 100L 지불하고 신속 통과|Pay Toll: Hand over 100L Fuel for passage}]
    ~ delta_fuel = delta_fuel - 100
    -> singil_transfer
+ {food >= 6} [{lang_ko:식량 교섭: 1호선 대원들에게 통조림 제공 (-식량 6 · 불만 -3%)|Ration Pact: Share 6 Food with Line 1 (-6 Food · -3% Unrest)}]
    ~ delta_food = delta_food - 6
    ~ delta_disc = delta_disc - 3
    -> singil_transfer
+ [{lang_ko:강행: 바리케이드 돌파 교전 (+경유 220L/+부품 2 · 부상 위험)|Push: Storm the barricade (+220L/+2 Parts · Combat risk)}]
    { (has_guard and roll < 22) or (not has_guard and roll < 44) :
        ~ crew_injured = not has_armor
        ~ delta_disc = delta_disc + 5
        ~ push_failed = true
        {lang_ko:
            에스컬레이터 위쪽에서 날아온 총격에 대원이 부상을 입고 후퇴했다!
        - else:
            Fire from the upper escalator grazed a crew member, forcing a retreat!
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 220
        ~ delta_parts = delta_parts + 2
        -> singil_transfer
    }
+ [{lang_ko:후퇴: 환승 통로 봉쇄 유지 후 회차 (안전 · 보상 50%)|Retreat: Leave transfer sealed (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= singil_transfer
{lang_ko:
    2단계 — 환승 계전기실과 매점
    1호선 연결 구역 안쪽에서 정비 계전기실과 버려진 지하 매점을 확보했다.
- else:
    Step 2 — Transfer Relay & Canteen
    Beyond the checkpoint lie an intact relay closet and a forgotten platform canteen.
}
+ [{lang_ko:환승 신호 계전기 회수 (+부품 2)|Salvage transfer signal relays (+2 Parts)}]
    ~ delta_parts = delta_parts + 2
    -> DONE
+ [{lang_ko:매점 비상식량과 소독 미스트 수거 (+식량 8 · +미스트 1)|Clear canteen rations & mist (+8 Food · +1 Mist)}]
    ~ delta_food = delta_food + 8
    ~ delta_mist = delta_mist + 1
    -> DONE
+ [{lang_ko:1호선 예비 발전 경유 확보 (+경유 170L)|Claim Line 1 backup diesel (+170L Fuel)}]
    ~ delta_fuel = delta_fuel + 170
    -> DONE


=== EVT_FROZEN_TRAIN ===
{lang_ko:
    멈춰 선 5호선 마지막 막차 5088편성
    정전과 동시에 터널 한가운데 얼어붙은 마지막 열차다. 출입문 틈으로 하얀 성에가 두껍게 끼어 있고, 차내에 남겨진 배낭들이 보인다.
- else:
    Stranded Final Train 5088
    The last Line 5 train froze mid-tunnel during the blackout. Thick rime coats the doors hiding abandoned commuter bags inside.
}
+ {has_armor} [{lang_ko:강철 장갑: 차량 유압으로 동결 출입문 개방 (무소모 · 안전)|Steel Armor: Pry frozen doors cleanly (Free · Safe)}]
    -> train5088_cab
+ {not has_armor and fuel >= 70} [{lang_ko:안전: 경유 70L 열풍기 해빙 후 객차 진입|Safe: Burn 70L Fuel to thaw doors}]
    ~ delta_fuel = delta_fuel - 70
    -> train5088_cab
+ {has_engineer} [{lang_ko:기술자 해제: 외부 비상 공기 코크 개방 (무소모 · 안전)|Engineer Release: Trip emergency air cock (Free · Safe)}]
    -> train5088_cab
+ [{lang_ko:승강장 낙하 짐만 신속 수거 (안전 · 보상 80%)|Quick Sweep: Grab spilled bags only (Safe · 80% haul)}]
    ~ reward_pct = 80
    -> DONE
+ [{lang_ko:강행: 지붕 비상 해치 돌파 수색 (+경유 160L/+부품 1 · 낙상 위험)|Push: Climb icy roof hatch (+160L/+1 Part · Fall risk)}]
    { (has_guard and roll < 20) or (not has_guard and roll < 38) :
        ~ crew_injured = not has_armor
        ~ delta_disc = delta_disc + 3
        ~ push_failed = true
        {lang_ko:
            얼어붙은 차체 지붕에서 미끄러져 대원이 발목을 다쳤다! 수색을 중단했다.
        - else:
            A crew member slipped off the frosted roof and sprained an ankle! Aborted the search.
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 160
        ~ delta_parts = delta_parts + 1
        -> train5088_cab
    }
+ [{lang_ko:후퇴: 열차 우회 통과 (안전 · 보상 50%)|Retreat: Bypass the wreck (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= train5088_cab
{lang_ko:
    2단계 — 5088편성 운전실과 객실
    조용한 객차 안에 승객들이 급히 남긴 비상약과 운전실 인버터 모듈이 놓여 있다.
- else:
    Step 2 — Cab & Passenger Car
    Inside the silent train lie abandoned commuter packs and an intact cab inverter unit.
}
+ [{lang_ko:승객 배낭 식량과 상비약 수거 (+식량 8 · +치료제 1)|Search packs for rations & meds (+8 Food · +1 Medkitkit)}]
    ~ delta_food = delta_food + 8
    ~ delta_meds = delta_meds + 1
    -> DONE
+ [{lang_ko:운전실 인버터 예비 부품 분해 (+부품 2)|Strip driver cab inverter (+2 Parts)}]
    ~ delta_parts = delta_parts + 2
    -> DONE
+ [{lang_ko:차량 보조 히터 경유 회수 (+경유 160L)|Siphon auxiliary heater diesel (+160L Fuel)}]
    ~ delta_fuel = delta_fuel + 160
    -> DONE


=== EVT_SPORE_BLOOM ===
{lang_ko:
    발광 균사체 군락
    터널 배수 벽면 전체가 푸르스름하게 빛나는 균사체로 뒤덮여 있다. 강한 포자 기류가 흐르지만 약용 성분이 응축된 자실체도 보인다.
    {flag_spore_sample:이미 확보한 균사체 시료와 같은 푸른 발광이다. 벽면에서 미세한 온기가 뿜어져 나온다. }
    {trust_doc >= 1:{doc_name}이(가) 무전으로 냉정히 지시했다. "포자낭 뿌리만 절개하세요. 저온 저항 단백질을 뽑을 수 있어요." }
- else:
    Bioluminescent Spore Bloom
    Glowing blue-green mycelia carpet the drainage wall. Airborne spores swirl thick, yet rare medicinal caps glitter within.
    {flag_spore_sample:The exact blue luminescence of your B2 specimen—and faint heat radiates off the frozen concrete. }
    {trust_doc >= 1:{doc_name} radios calmly: "Slice only the base hyphae—that's where the cryoprotectant protein sits." }
}
+ {has_uvc} [{lang_ko:UV-C 포탑: 유해 포자 소각 후 안전 진입 (무소모 · 안전)|UV-C Turret: Sterilize spores safely (Free · Safe)}]
    -> spore_core
+ {not has_uvc and has_mist} [{lang_ko:안전: 제독 미스트 1 분사로 군락 안정화|Safe: Spray 1 Mist to calm the bloom}]
    ~ delta_mist = delta_mist - 1
    -> spore_core
+ {not has_uvc and not has_mist and fuel >= 80} [{lang_ko:비상 소각: 경유 80L 화염 배기로 포자 억제|Emergency Burn: Spend 80L Fuel to suppress spores}]
    ~ delta_fuel = delta_fuel - 80
    -> spore_core
+ {has_doctor} [{lang_ko:{doc_name} 정밀 채취: 약용 자실체 확보 (+치료제 1 · {doc_name} 신뢰 +1)|{doc_name} Harvest: Clinical sample (+1 Medkitkit · {doc_name} +1)}]
    ~ delta_meds = delta_meds + 1
    ~ delta_trust_doc = delta_trust_doc + 1
    ~ set_flag = "spore_sample"
    -> spore_core
+ [{lang_ko:강행: 포자막 속으로 들어가 발광 균사 채취 (+치료제 2/+경유 140L · 노출 위험)|Push: Harvest caps raw (+2 Medkits/+140L · High spore risk)}]
    { (has_doctor and roll < 28) or (not has_doctor and roll < 48) :
        ~ delta_contam = delta_contam + 9
        ~ crew_exposed = true
        ~ push_failed = true
        {lang_ko:
            균사체가 건드리자마자 대량 포자를 터뜨렸다! 빈손으로 철수했다. (포자 +9% · 대원 노출)
        - else:
            The glowing cluster burst, coating the team in dense spores! Forced back empty-handed. (+9% Spore)
        }
        -> DONE
    - else:
        ~ delta_meds = delta_meds + 2
        ~ delta_fuel = delta_fuel + 140
        -> spore_core
    }
+ [{lang_ko:후퇴: 호흡기 보호 후 즉시 우회 (안전 · 보상 50%)|Retreat: Seal masks and bypass (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= spore_core
{lang_ko:
    2단계 — 균사체 중심부
    안정된 군락 아래에 오래된 방역반 작업 궤짝과 선로 유지보수 연료 캔이 묻혀 있다.
- else:
    Step 2 — Heart of the Bloom
    Beneath the dormant bloom sit a bio-team crate and track crew diesel drums.
}
+ [{lang_ko:항진균 배양액과 제독 미스트 정제 (+치료제 1 · +미스트 1)|Refine antifungal extract & mist (+1 Medkitkit · +1 Mist)}]
    ~ delta_meds = delta_meds + 1
    ~ delta_mist = delta_mist + 1
    ~ set_flag = "spore_sample"
    -> DONE
+ [{lang_ko:봉인 연료 캔과 장비 부품 수거 (+경유 180L · +부품 1)|Haul sealed fuel drum & part (+180L Fuel · +1 Part)}]
    ~ delta_fuel = delta_fuel + 180
    ~ delta_parts = delta_parts + 1
    -> DONE
+ [{lang_ko:군락 전면 소독 및 공기 정화 (포자 -5% · 불만 -3%)|Sterilize bloom completely (-5% Spore · -3% Unrest)}]
    ~ delta_contam = delta_contam - 5
    ~ delta_disc = delta_disc - 3
    -> DONE


=== EVT_RADIO_GHOST ===
{lang_ko:
    8년 전 설비 일지 — 미공개 제0노선 도면
    침목 아래 방수 함에서 521-X 양화나루가 지어지기 8년 전의 공사 도면이 나왔다. 도면 하단에는 현재 우리 역장과 똑같은 필체로 경고문이 적혀 있다.
- else:
    8-Year-Old Maintenance Log — Unlisted Line 0 Map
    A waterproof box beneath the sleepers holds blueprints dated eight years before 521-X Yanghwa opened, signed in your own handwriting.
}
+ [{lang_ko:암호 릴레이 해독 및 도면 확보 (+부품 1 · 포자 +4% · 제0노선 공명)|Decode relay box & keep blueprint (+1 Part · +4% Spore · Line 0 +1)}]
    ~ set_flag = "ghost_note"
    ~ delta_line0 = 1
    ~ delta_parts = delta_parts + 1
    ~ delta_contam = delta_contam + 4
    -> radio_ghost_vault
+ [{lang_ko:도면은 덮고 옆의 예비 경유만 챙기기 (+경유 160L)|Leave the blueprint and take diesel (+160L Fuel)}]
    ~ delta_fuel = delta_fuel + 160
    {lang_ko:
        찜찜한 도면을 다시 밀봉해 두고 경유 드럼만 싣고 나왔다.
    - else:
        You sealed the eerie blueprints back beneath the rail and hauled only the diesel.
    }
    -> DONE
+ [{lang_ko:후퇴: 함을 건드리지 않고 복귀 (안전 · 보상 50%)|Retreat: Leave the box untouched (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= radio_ghost_vault
{lang_ko:
    2단계 — 숨겨진 변전 니치
    도면이 가리킨 벽면 틈을 열자 미사용 방역 미스트 2통과 미등록 은색 변압기가 놓여 있다.
- else:
    Step 2 — Hidden Relay Niche
    Following the blueprint reveals a recessed niche holding sealed mist canisters and an unnumbered silver transformer.
}
+ [{lang_ko:미스트 회수 및 도면 분석 보고 (+미스트 2 · 불만 -4%)|Take sealed mist & share calming note (+2 Mist · -4% Unrest)}]
    ~ delta_mist = delta_mist + 2
    ~ delta_disc = delta_disc - 4
    -> DONE
+ [{lang_ko:미등록 변압기 부품 분해 (+부품 2 · +경유 120L)|Strip unlisted transformer (+2 Parts · +120L Fuel)}]
    ~ delta_parts = delta_parts + 2
    ~ delta_fuel = delta_fuel + 120
    -> DONE


// =========================================================================
// STATION A/B VARIANT SCENARIOS (Per-run seed variety!)
// =========================================================================

=== EVT_521_OMOKGYO_B ===
{lang_ko:
    521 오목교 — 침수 암시장 경매장 (변형)
    반쯤 얼어붙은 오목교 지하상가 광장에서 인근 역 상인들이 모닥불을 피우고 비밀 물물교환 경매를 열고 있다. 경계심이 날카롭다.
    {flag_helped_locals:상인 조합 한쪽에서 서윤의 연락원이 고개를 끄덕이며 경비병들에게 길을 트라고 손짓했다. }
    {flag_black_market:양화나루 B3 암시장에서 온 거래처라며 상인들이 귓속말로 웃값을 부른다. }
- else:
    521 Omokgyo — Flooded Black-Market Auction (Variant)
    Under flickering emergency lamps, rogue traders hold a hushed barter auction across Omokgyo's frozen mall floor.
    {flag_helped_locals:One of Seoyun's liaisons nods from the back stall, waving market guards off your rail. }
    {flag_black_market:Brokers whisper that Yanghwa's B3 backroom buyers always pay top diesel. }
}
+ {fuel >= 100} [{lang_ko:공정 거래 참여: 경유 100L를 예치해 상인 조합 호의 확보 (불만 -5%)|Fair Trade: Deposit 100L Fuel to earn goodwill (-5% Unrest)}]
    ~ delta_fuel = delta_fuel - 100
    ~ delta_disc = delta_disc - 5
    ~ set_flag = "helped_locals"
    -> omokgyo_b_step2
+ [{lang_ko:강행: 경매장 기습 압수 (+경유 210L/+식량 6 · 교전/불만 위험)|Push: Raid the auction stalls (+210L/+6 Food · Combat risk)}]
    { (has_guard and roll < 22) or (not has_guard and roll < 42) :
        ~ crew_injured = not has_armor
        ~ delta_disc = delta_disc + 7
        ~ push_failed = true
        {lang_ko:
            경매장 경비병들의 반격으로 대원이 다치고 빈손으로 물러났다!
        - else:
            Market guards fought back sharply, forcing a bruised empty-handed retreat!
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 210
        ~ delta_food = delta_food + 6
        ~ delta_disc = delta_disc + 5
        -> DONE
    }
+ [{lang_ko:후퇴: 거래 없이 선로 외곽만 수색 (안전 · 보상 50%)|Retreat: Skip auction and sweep outer track (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= omokgyo_b_step2
{lang_ko:
    2단계 — 비밀 경매 낙찰함
    상인 대표가 양화나루의 신용을 인정하며 창고 깊숙한 낙찰 물품을 내놓았다.
- else:
    Step 2 — Winning Auction Lot
    The traders honor Yanghwa's credit and roll out two prized salvage lots.
}
+ [{lang_ko:희귀 설비 부품 상자 수령 (+부품 2)|Claim rare equipment parts crate (+2 Parts)}]
    ~ delta_parts = delta_parts + 2
    -> DONE
+ [{lang_ko:밀수 식량과 치료제 묶음 수령 (+식량 8 · +치료제 1)|Claim smuggled rations & medkits (+8 Food · +1 Medkitkit)}]
    ~ delta_food = delta_food + 8
    ~ delta_meds = delta_meds + 1
    -> DONE


=== EVT_520_MOKDONG_B ===
{lang_ko:
    520 목동 — 방송국 지하 단파 중계실 (변형)
    목동 방송사 지하에서 긴급 송신탑과 연결된 단파 중계기가 희미한 대기음을 울린다. 극지 구조 주파수가 잡힐 듯 끊긴다.
- else:
    520 Mokdong — Broadcast Basement Relay (Variant)
    Beneath Mokdong's studios, a shortwave relay humming off backup batteries catches fragments of a polar rescue band.
}
+ {has_engineer} [{lang_ko:기술자 복구: 중계기 주파수 보정으로 구조 신호 포착 (무소모)|Engineer Tune: Lock onto rescue relay band (Free)}]
    ~ set_flag = "airlift_signal"
    -> mokdong_b_step2
+ {not has_engineer and fuel >= 80} [{lang_ko:안전: 경유 80L 발전기 예열 후 구조 주파수 수신|Safe: Burn 80L Fuel to warm relay transmitter}]
    ~ delta_fuel = delta_fuel - 80
    ~ set_flag = "airlift_signal"
    -> mokdong_b_step2
+ [{lang_ko:강행: 중계 랙 급히 분해 수거 (+부품 2 · 감전/부상 위험)|Push: Rip out relay racks fast (+2 Parts · Shock risk)}]
    { (has_armor and roll < 20) or (not has_armor and roll < 40) :
        ~ crew_injured = not has_armor
        ~ delta_disc = delta_disc + 4
        ~ push_failed = true
        {lang_ko:
            축전기 잔류전하가 터지며 대원이 뒤로 날아갔다! 물자 없이 철수했다.
        - else:
            A live capacitor popped violently, injuring a crew member! Forced to withdraw.
        }
        -> DONE
    - else:
        ~ delta_parts = delta_parts + 2
        -> mokdong_b_step2
    }
+ [{lang_ko:후퇴: 중계실 봉쇄 후 복귀 (안전 · 보상 50%)|Retreat: Leave relay sealed (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= mokdong_b_step2
{lang_ko:
    2단계 — 방송국 예비 장비고
    지상 송신선 옆에 방송차량용 비상 경유와 정밀 부품 상자가 남아 있다.
- else:
    Step 2 — Studio Backup Locker
    Beside the antenna feed sit OB-van diesel drums and precision spare relays.
}
+ [{lang_ko:고정밀 중계 부품 회수 (+부품 2 · 불만 -4%)|Take precision relay parts (+2 Parts · -4% Unrest)}]
    ~ delta_parts = delta_parts + 2
    ~ delta_disc = delta_disc - 4
    -> DONE
+ [{lang_ko:방송차 비상 경유와 소독액 확보 (+경유 180L · +미스트 1)|Siphon OB-van diesel & mist (+180L Fuel · +1 Mist)}]
    ~ delta_fuel = delta_fuel + 180
    ~ delta_mist = delta_mist + 1
    -> DONE


=== EVT_523_YDP_GU_B ===
{lang_ko:
    523 영등포구청 — 2호선 환승 구호 열차 잔해 (변형)
    2호선 환승 통로 아래로 탈선한 민간 구호 열차 한 량이 꺾여 있다. 차체 아래에 식량 상자와 예비 발전 부품이 끼어 있다.
- else:
    523 YDP-gu — Derailed Line 2 Relief Car (Variant)
    A derailed relief carriage leans across the Line 2 transfer bay, pinning ration crates and spare generator parts beneath its frame.
}
+ {has_cargo or has_armor} [{lang_ko:중장비 견인: 적재함/장갑으로 차체 고정 후 안전 반출 (무소모)|Heavy Tow: Brace frame cleanly with gear (Free · Safe)}]
    -> ydpgu_b_step2
+ {not has_cargo and not has_armor and fuel >= 80} [{lang_ko:안전: 경유 80L 윈치 구동으로 안전 확보|Safe: Burn 80L Fuel to winch carriage steady}]
    ~ delta_fuel = delta_fuel - 80
    -> ydpgu_b_step2
+ [{lang_ko:강행: 흔들리는 차체 아래 즉시 진입 (+경유 180L/+부품 1 · 붕괴 위험)|Push: Crawl under tilting car (+180L/+1 Part · Collapse risk)}]
    { (has_guard and roll < 22) or (not has_guard and roll < 42) :
        ~ crew_injured = not has_armor
        ~ delta_disc = delta_disc + 4
        ~ push_failed = true
        {lang_ko:
            차체가 한 차례 내려앉으며 대원의 팔이 철판에 끼어 다쳤다! 급히 후퇴했다.
        - else:
            The carriage shifted suddenly, bruising a crew member! Retreated empty-handed.
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 180
        ~ delta_parts = delta_parts + 1
        -> ydpgu_b_step2
    }
+ [{lang_ko:후퇴: 탈선 구역 우회 (안전 · 보상 50%)|Retreat: Bypass wreck safely (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= ydpgu_b_step2
{lang_ko:
    2단계 — 구호 열차 화물칸
    끼어 있던 문을 열자 깨끗하게 밀봉된 구호 물품이 그대로 모습을 드러냈다.
- else:
    Step 2 — Relief Car Cargo Bay
    Opening the jammed hatch reveals sealed relief crates untouched by frost.
}
+ [{lang_ko:구호 식량과 치료제 수거 (+식량 10 · +치료제 1)|Load relief rations & medkits (+10 Food · +1 Medkitkit)}]
    ~ delta_food = delta_food + 10
    ~ delta_meds = delta_meds + 1
    -> DONE
+ [{lang_ko:보조 발전 부품과 경유 드럼 확보 (+부품 2 · +경유 140L)|Recover parts & fuel drum (+2 Parts · +140L Fuel)}]
    ~ delta_parts = delta_parts + 2
    ~ delta_fuel = delta_fuel + 140
    -> DONE


=== EVT_525_SINGIL_B ===
{lang_ko:
    525 신길 — 1호선 환승 난민 교역소 (변형)
    1·5호선 환승 통로에 무장 대치 대신 임시 천막과 교환 게시판이 서 있다. 1호선 자치단이 물물교환과 동맹 제안을 걸어 왔다.
- else:
    525 Singil — Line 1 Refugee Trading Post (Variant)
    Instead of an ambush, temporary tents and a barter board line the transfer hall. Line 1 delegates hail your headlights peacefully.
}
+ {flag_saved_captive} [{lang_ko:은혜 보답: 전에 구해준 포로가 우호 증정 (+160L · +부품 1 · 불만 -5%)|Captive Gift: Freed prisoner shares supplies (+160L/+1 Part)}]
    ~ delta_fuel = delta_fuel + 160
    ~ delta_parts = delta_parts + 1
    ~ delta_disc = delta_disc - 5
    -> singil_b_step2
+ {not flag_saved_captive and fuel >= 90} [{lang_ko:공정 교역: 경유 90L 나눠주고 상호 통행 협약 (-불만 4% · 우호 기억)|Fair Trade: Give 90L Fuel for alliance (-4% Unrest · Remembered)}]
    ~ delta_fuel = delta_fuel - 90
    ~ delta_disc = delta_disc - 4
    ~ set_flag = "helped_locals"
    -> singil_b_step2
+ [{lang_ko:강행: 야간 교역소 창고 강탈 (+경유 220L/+식량 8 · 반격/불만 위험)|Push: Raid trading post depot (+220L/+8 Food · Risk)}]
    { (has_guard and roll < 22) or (not has_guard and roll < 44) :
        ~ crew_injured = not has_armor
        ~ delta_disc = delta_disc + 8
        ~ push_failed = true
        {lang_ko:
            교역소 자경단이 경보탄을 쏘며 반격했다! 빈손으로 후퇴했다.
        - else:
            Station militia returned fire with flare rounds! Forced back empty-handed.
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 220
        ~ delta_food = delta_food + 8
        ~ delta_disc = delta_disc + 6
        -> DONE
    }
+ [{lang_ko:후퇴: 거래 거절 후 본선 복귀 (안전 · 보상 50%)|Retreat: Decline trade and pull back (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= singil_b_step2
{lang_ko:
    2단계 — 1호선 교환 보관소
    신뢰를 얻은 1호선 관리자가 창고 열쇠를 건네며 원하는 보급품을 고르라고 제안한다.
- else:
    Step 2 — Line 1 Barter Locker
    Trust secured, the Line 1 quartermaster lets your team pick one supply bundle.
}
+ [{lang_ko:건조 식량과 방역 미스트 확보 (+식량 10 · +미스트 1)|Take rations & mist (+10 Food · +1 Mist)}]
    ~ delta_food = delta_food + 10
    ~ delta_mist = delta_mist + 1
    -> DONE
+ [{lang_ko:철도 보수 부품 세트 확보 (+부품 2)|Take rail repair parts (+2 Parts)}]
    ~ delta_parts = delta_parts + 2
    -> DONE


=== EVT_515_BALSAN_B ===
{lang_ko:
    515 발산 — 병원 지하 포자 격리 연구동 (변형)
    폐쇄된 연구동 유리벽 너머로 영하의 추위에서도 푸르게 숨 쉬는 심부 균사체 배양기가 가동 중이다. 연구 노트가 책상에 펼쳐져 있다.
    {flag_spore_sample:{doc_name}이(가) B2에서 배양 중인 시료와 정확히 같은 균주 코드(MYC-60)가 유리벽에 적혀 있다! }
- else:
    515 Balsan — Sub-Basement Spore Research Wing (Variant)
    Behind cracked glass, a cold-adapted mycelial incubator still glows blue. Open research logs reveal notes on human symbiosis.
    {flag_spore_sample:The glass bears strain code MYC-60—identical to the culture {doc_name} is studying back at B2! }
}
+ {has_doctor or has_uvc} [{lang_ko:{doc_name}/UV-C 전문 채취: 시료와 노트 안전 확보 (무소모 · {doc_name} 신뢰 +1)|{doc_name}/UV-C Sample: Recover logs safely (Free · {doc_name} +1)}]
    ~ set_flag = "spore_sample"
    ~ delta_trust_doc = delta_trust_doc + 1
    -> balsan_b_step2
+ {not has_doctor and not has_uvc and has_mist} [{lang_ko:안전: 제독 미스트 1 살포 후 시료 회수 (포자 연구)|Safe: Spray 1 Mist & gather sample (Spore Arc)}]
    ~ delta_mist = delta_mist - 1
    ~ set_flag = "spore_sample"
    -> balsan_b_step2
+ [{lang_ko:강행: 배양실 문 강제 개방 (+치료제 2 · 시료 확보 · 높은 포자 위험)|Push: Force incubator bay (+2 Medkits · Sample · High spore risk)}]
    { (has_doctor and roll < 26) or (not has_doctor and roll < 46) :
        ~ delta_contam = delta_contam + 9
        ~ crew_exposed = true
        ~ push_failed = true
        {lang_ko:
            배양액 병이 깨지며 강한 포자가 터져 시료조차 잃고 후퇴했다!
        - else:
            A broken flask flooded the bay with spores, forcing a retreat before securing the sample!
        }
        -> DONE
    - else:
        ~ set_flag = "spore_sample"
        ~ delta_meds = delta_meds + 2
        -> balsan_b_step2
    }
+ [{lang_ko:후퇴: 연구동 접근 포기 (안전 · 보상 50%)|Retreat: Seal the research wing (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= balsan_b_step2
{lang_ko:
    2단계 — 저온 배양 백업실
    연구 기록과 함께 백업 냉장고 안에 치료제와 제독 카트리지가 보관돼 있다.
- else:
    Step 2 — Cryo Backup Lab
    Beside the notes, a backup chiller holds intact antifungals and sterilizing mist.
}
+ [{lang_ko:고순도 치료제 2세트 확보 (+치료제 2)|Take 2 medkit sets (+2 Medkits)}]
    ~ delta_meds = delta_meds + 2
    -> DONE
+ [{lang_ko:치료제 및 대량 미스트 확보 (+치료제 1 · +미스트 2)|Take medkit & bulk mist (+1 Medkitkit · +2 Mist)}]
    ~ delta_meds = delta_meds + 1
    ~ delta_mist = delta_mist + 2
    -> DONE


=== EVT_524_MARKET_B ===
{lang_ko:
    524 영등포시장 — 동결 지하상가 약탈단 아지트 (변형)
    유령승강장 대신 인근 약탈단이 지하상가 통로를 점거해 철조망을 쳤다. 안쪽 창고에서 묶여 있는 민간인의 신음 소리가 들린다.
- else:
    524 YDP Market — Frozen Raider Hideout (Variant)
    Armed raiders fortified the mall concourse with razor wire. Muffled cries echo from a captive locked behind their supply gate.
}
+ {has_guard or has_armor} [{lang_ko:전술 제압: 경호원/장갑으로 아지트 무력 해체 (무소모 · 안전)|Tactical Raid: Break hideout cleanly (Free · Safe)}]
    -> market_b_step2
+ {not has_guard and not has_armor and fuel >= 100} [{lang_ko:거래: 경유 100L 바치고 신속 통과|Safe: Pay 100L Fuel to pass unharmed}]
    ~ delta_fuel = delta_fuel - 100
    -> market_b_step2
+ [{lang_ko:강행: 철조망 정면 돌파 (+경유 200L/+부품 2 · 교전 부상 위험)|Push: Storm the wire (+200L/+2 Parts · Combat risk)}]
    { (has_guard and roll < 22) or (not has_guard and roll < 44) :
        ~ crew_injured = not has_armor
        ~ delta_disc = delta_disc + 5
        ~ push_failed = true
        {lang_ko:
            매복 사격에 대원이 파편상을 입어 빈손으로 급히 후퇴했다!
        - else:
            Ambush fire forced a hasty empty-handed retreat with injuries!
        }
        -> DONE
    - else:
        ~ delta_fuel = delta_fuel + 200
        ~ delta_parts = delta_parts + 2
        -> market_b_step2
    }
+ [{lang_ko:후퇴: 상가 외곽 우회 (안전 · 보상 50%)|Retreat: Skirt around hideout (Safe · 50% haul)}]
    ~ reward_pct = 50
    ~ is_retreat = true
    -> DONE

= market_b_step2
{lang_ko:
    2단계 — 아지트 안쪽 창고
    약탈단이 밀려난 자리에는 포로가 갇힌 철문과 약탈품 드럼통이 나란히 놓여 있다.
- else:
    Step 2 — Back Storeroom
    With raiders routed, a locked cell and stolen diesel drums stand side by side.
}
+ [{lang_ko:포로를 구출하고 식량 확보 (+식량 6 · 불만 -6% · 서사 기억)|Free captive & take rations (+6 Food · -6% Unrest · Remembered)}]
    ~ delta_food = delta_food + 6
    ~ delta_disc = delta_disc - 6
    ~ set_flag = "saved_captive"
    -> DONE
+ [{lang_ko:약탈품 경유·부품 전량 압수 (+경유 220L · +부품 2)|Seize stolen diesel & parts (+220L Fuel · +2 Parts)}]
    ~ delta_fuel = delta_fuel + 220
    ~ delta_parts = delta_parts + 2
    -> DONE
