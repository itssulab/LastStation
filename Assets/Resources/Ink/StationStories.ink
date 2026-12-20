// LAST STATION -60°C : Multi-Route Station Narrative Deck, 3 Story Arcs & 7 Dynamic Epilogues (Ink)
// Auto-compiled by ink-unity-integration into an InkFile asset in Resources/Ink/

// Context variables injected by C# before knot entry
VAR lang_ko = true
VAR run_theme = 0
VAR day = 1
VAR survivors = 1
VAR fuel = 3000
VAR food = 32
VAR parts = 2
VAR meds = 2
VAR mist = 2
VAR water = 10
VAR contam = 5
VAR Unrest = 10
VAR banish_count = 0
VAR line0_anomaly = 0
VAR has_doctor = false
VAR has_guard = false
VAR has_engineer = false
VAR roll = 50
VAR policy_strict = false
VAR policy_open = false
VAR flag_saved_captive = false
VAR flag_helped_locals = false
VAR flag_ghost_note = false
VAR flag_line0_key = false
VAR flag_met_marcus = false
VAR flag_has_cat = false
VAR flag_airlift_signal = false
VAR flag_airlift_cipher = false
VAR flag_republic_pact = false
VAR flag_spore_sample = false
VAR flag_spore_serum = false

// Outcome variables read by C# when interactive story ends
VAR delta_fuel = 0
VAR delta_parts = 0
VAR delta_food = 0
VAR delta_meds = 0
VAR delta_mist = 0
VAR delta_water = 0
VAR delta_contam = 0
VAR delta_disc = 0
VAR delta_line0 = 0
VAR set_flag = ""
VAR trigger_ending = ""

-> OPENING_INTRO

// =========================================================================
// DAY 1 OPENING (3 seed-varied intros)
// =========================================================================

=== OPENING_INTRO ===
{lang_ko:
    제521-X 양화나루역 — 영하 60°C 대정전 D-DAY
    {run_theme == 0:화산재가 서울의 하늘을 덮은 지 이레째. 지상 기온이 급락하고 5호선 본선 송전망이 차례로 꺼졌다. 지하 4층 비상 발전기 하나만이 521-X 양화나루를 지키고 있다.}
    {run_theme == 1:기습적인 성층권 재앙과 함께 수도권 전력망이 마비됐다. B4 배수 펌프의 낮고 거친 진동만이 살아 있다는 유일한 증거다. 지상에서는 눈보라가 셔터를 긁고 있다.}
    {run_theme == 2:마지막 정규 열차가 양화나루를 통과하지 못한 채 멎어 버렸다. SCADA 화면엔 512 김포공항부터 528 마포까지 붉은 정전 경고등이 가득하다. 이제 살아남을 방법은 하나뿐이다.}
- else:
    Station 521-X Yanghwa — Blackout D-DAY
    {run_theme == 0:Seven days since volcanic ash blotted out Seoul's sky. Surface temperatures plunged as Line 5 substations went dark. Only one B4 diesel generator keeps Yanghwa alive.}
    {run_theme == 1:A sudden ash blackout paralyzed the capital grid. The heavy thrum of B4 sump pumps is the only proof life remains beneath the howling blizzard.}
    {run_theme == 2:The final commuter train vanished before reaching Yanghwa. SCADA glows red from 512 Gimpo to 528 Mapo. Keeping this bunker breathing is now all on you.}
}
+ [{lang_ko:관제실 비상 프로토콜 확인 계속|Review station emergency protocol}]
    -> opening_priority

= opening_priority
{lang_ko:
    역장의 첫 번째 지시
    B1 방폭셔터 너머에서 누군가 두드리는 소리가 들린다. 대피 주민을 받기 전에 관제실이 가장 먼저 확보할 초기 우선순위를 결정하라.
- else:
    Stationmaster's First Order
    Knocking echoes beyond the B1 blast shutter. Before admitting survivors, set Yanghwa's opening emergency priority.
}
+ [{lang_ko:보조 유류 밸브 우선 개방 (+경유 150L)|Open auxiliary diesel valve (+150L Fuel)}]
    ~ delta_fuel = 150
    ~ set_flag = "opening_seen"
    {lang_ko:
        배관 잔여 경유 150L를 메인 탱크로 집수했다. 발전기 회전음이 한층 안정됐다.
    - else:
        Siphoned 150L of reserve diesel from the manifold. The generator hum steadies.
    }
    -> DONE
+ [{lang_ko:역무실 비상 식량고 봉인 확보 (+식량 6)|Secure office emergency pantry (+6 Food)}]
    ~ delta_food = 6
    ~ set_flag = "opening_seen"
    {lang_ko:
        대합실 자판기와 역무실 비축 식량 6단위를 B2 창고로 옮겨 봉인했다.
    - else:
        Locked away 6 extra emergency ration packs inside the B2 storeroom.
    }
    -> DONE
+ [{lang_ko:SCADA 환기 필터 예열 및 역내 안정화 (포자 -5% · 불만 -4%)|Pre-heat SCADA filters & calm deck (-5% Spore · -4% Unrest)}]
    ~ delta_contam = -5
    ~ delta_disc = -4
    ~ set_flag = "opening_seen"
    {lang_ko:
        공조 덕트를 예열하고 대피 안내 방송을 송출해 지하 역사 공기를 안정화했다.
    - else:
        Warmed the HVAC scrubbers and looped calming announcements through every floor.
    }
    -> DONE


// =========================================================================
// CLASSIC INTERLUDES & LINE 0 REVELATION
// =========================================================================

=== INTERLUDE_DAY3_FREEZE ===
{lang_ko:
    심층 한파 경보 — 벽면 결빙음
    새벽녘 콘크리트 이음새에서 쩌적거리는 결빙음이 울렸다. B2 대피 구역에 모인 주민들이 얇은 담요를 여미며 불안하게 천장을 올려다본다.
- else:
    Deep Freeze Alert — Concrete Cracking
    Sharp frost cracks ripple along the concrete walls before dawn. Survivors in B2 pull thin blankets tighter and stare anxiously at the dark vents.
}
+ [{lang_ko:주민 대표와의 짧은 간담회 열기|Hold a brief briefing with residents}]
    -> day3_choice

= day3_choice
{lang_ko:
    B2 난방과 사기의 갈림길
    아직 외부 구조 소식은 없다. 오늘 밤 한파를 견디게 할 역장의 대응을 선택하라.
- else:
    B2 Warmth vs Reserve
    Still no word from surface rescue. Choose how to steady the station against tonight's freeze.
}
+ {fuel >= 120} [{lang_ko:임시 보조 난방 가동 (-경유 120L · 불만 -10%)|Run temporary auxiliary heaters (-120L Fuel · -10% Unrest)}]
    ~ delta_fuel = -120
    ~ delta_disc = -10
    {lang_ko:
        B2 공기 중의 성에가 서서히 걷히자 웅성거리던 주민들이 안도하며 휴식을 취했다.
    - else:
        Frost faded along the B2 bunks. Murmurs gave way to quiet, grateful rest.
    }
    -> DONE
+ {food >= 4} [{lang_ko:따뜻한 야간 특식 배급 (-식량 4 · 불만 -8%)|Serve warm midnight soup ration (-4 Food · -8% Unrest)}]
    ~ delta_food = -4
    ~ delta_disc = -8
    {lang_ko:
        작은 컵에 담긴 따뜻한 국물이 추위를 녹였다. 역장의 판단에 대한 신뢰가 높아졌다.
    - else:
        A single warm mug of broth pushed back the dread. Trust in your deck grew stronger.
    }
    -> DONE
+ [{lang_ko:절약 통제 연설 및 예비 배선 정비 (+부품 1 · 불만 +3%)|Strict rationing speech & salvage wiring (+1 Part · +3% Unrest)}]
    ~ delta_parts = 1
    ~ delta_disc = 3
    {lang_ko:
        냉정한 현실을 알리고 유휴 배선을 회수했다. 불만은 남았지만 설비 여유가 생겼다.
    - else:
        Gave a blunt reality check and salvaged idle cable. Tensions rose, but parts grew.
    }
    -> DONE


=== INTERLUDE_DAY10_MIDPOINT ===
{lang_ko:
    생존자 총회 — 장기전 방향 점검
    {flag_helped_locals:오목교 등 인근 역과 나눈 온기가 무전망을 타고 양화나루의 평판을 지켰다. }
    {banish_count >= 2:하지만 거듭된 추방 기록 탓에 주민들의 시선에는 경계심이 짙다. }
    {policy_strict:엄격 배급 통제 아래 역사는 군기 있게 돌아가고 있으나 피로가 쌓여 간다. }
    {policy_open:개방 구호 체제 덕분에 공동체 의식은 강하지만 식량 소모가 만만치 않다. }
    현재 생존자 {survivors}명이 B2 대합실에 모여 앞으로의 돌파 전략을 묻고 있다.
- else:
    Midpoint Survivor Assembly
    {flag_helped_locals:Word of your charity spread softly along the underground rail network. }
    {banish_count >= 2:Yet repeated banishments have left uneasy stares across the deck. }
    {policy_strict:Strict rationing keeps Yanghwa disciplined, though exhaustion weighs heavy. }
    {policy_open:Open rationing keeps morale warm, though pantry stocks run lean. }
    All {survivors} survivors gather on B2 asking how Yanghwa will survive the long freeze.
}
+ [{lang_ko:비상 운영 안건 표결 진행|Open strategy vote}]
    -> day10_choice

= day10_choice
{lang_ko:
    중반 돌파 우선 과제
    한강 하저터널 돌파든 새로운 활로든 결단이 필요하다. 총회에서 승인할 특별 조치를 결정하라.
- else:
    Midpoint Priority Directive
    Whether breaching Mapo or charting another path, pick one special assembly directive.
}
+ [{lang_ko:대합실 폐철재 공동 분해 작업 (+부품 2 · 불만 -4%)|Community scrap salvage drive (+2 Parts · -4% Unrest)}]
    ~ delta_parts = 2
    ~ delta_disc = -4
    {lang_ko:
        주민들이 한마음으로 유휴 셔터 레일을 해체해 설비 부품 2개를 확보했다.
    - else:
        Working together, residents stripped unused shutter rails for 2 clean Parts.
    }
    -> DONE
+ {fuel >= 100} [{lang_ko:암시장 단파 교신 거래 (-경유 100L · +식량 8 · +미스트 1)|Shortwave rail barter (-100L Fuel · +8 Food · +1 Mist)}]
    ~ delta_fuel = -100
    ~ delta_food = 8
    ~ delta_mist = 1
    {lang_ko:
        인근 역 생존자와 야간 드롭으로 식량과 방역 미스트를 맞교환했다.
    - else:
        Swapped diesel with a neighboring station runner for fresh rations and Mist.
    }
    -> DONE
+ [{lang_ko:보존 연료 강제 개봉 및 비상 할당 (+경유 180L · 불만 +6%)|Crack sealed emergency drum (+180L Fuel · +6% Unrest)}]
    ~ delta_fuel = 180
    ~ delta_disc = 6
    {lang_ko:
        후순위 예비 드럼을 개봉해 경유 180L를 확보했으나 불안감이 다소 커졌다.
    - else:
        Opened the last-resort fuel drum for +180L, unsettling the assembly.
    }
    -> DONE


=== INTERLUDE_LINE0_TRUTH ===
{lang_ko:
    SCADA 심층 경보 — 제0노선의 진실
    B4 막장 인입선 콘크리트 벽 뒤에서 규칙적인 릴레이 신호가 잡혔다.
    {flag_ghost_note:앞서 회수한 8년 전 설계도와 주파수가 100% 일치한다. }
    {flag_line0_key:복제해 둔 접속 키가 콘솔 단자 옆에서 푸른 빛으로 공명한다. }
    521-X 양화나루는 처음부터 한강 하저터널 외에 존재하지 않는 미등록 노선으로 이어지는 비밀 환승역이었다.
- else:
    SCADA Deep Alert — Truth of Line 0
    A rhythmic relay pulse beats behind the concrete dead-end wall at B4.
    {flag_ghost_note:Its signature matches the 8-year-old blueprints you recovered down the rail. }
    {flag_line0_key:Your cloned access key hums with faint blue static beside the console. }
    Station 521-X Yanghwa was quietly engineered as a transfer gate to an unlisted line beneath the city.
}
+ [{lang_ko:기록 파일 복호화 계속|Continue decoding relay file}]
    -> line0_truth_choice

= line0_truth_choice
{lang_ko:
    00:00 무인 화차 호출 신호
    이제 선택은 역장의 몫이다. 자정 화차와의 공명을 계속 유지할지, 경보를 잠재울지 결정하라.
- else:
    00:00 Ghost Train Signal
    The choice is yours: keep answering Line 0's transponder, or suppress the anomaly.
}
+ [{lang_ko:응답기 출력 유지 (+미스트 1 · 포자 +3% · 제0노선 공명 +1)|Keep beacon open (+1 Mist · +3% Spore · Line 0 +1)}]
    ~ delta_mist = 1
    ~ delta_contam = 3
    ~ delta_line0 = 1
    {lang_ko:
        신호기를 개방 상태로 유지했다. 10일 차 이후 자정 화차가 특별한 탑승 신호를 보낼 것이다.
    - else:
        Left the transponder active. After Day 10, the midnight train may answer your call.
    }
    -> DONE
+ [{lang_ko:도면만 백업하고 릴레이 부품 회수 (+부품 1 · 불만 -4%)|Archive schematic & salvage relay (+1 Part · -4% Unrest)}]
    ~ delta_parts = 1
    ~ delta_disc = -4
    {lang_ko:
        기록을 안전하게 보관하고 불필요한 설비를 정비 부품으로 돌렸다.
    - else:
        Backed up the schematic calmly and converted spare relays into 1 Part.
    }
    -> DONE
+ [{lang_ko:경보 로그를 삭제해 주민 동요 차단 (불만 -6%)|Purge alarm log to calm crew (-6% Unrest)}]
    ~ delta_disc = -6
    {lang_ko:
        SCADA 경고등을 끄고 정상 운행 안내를 내보내 대피민들의 공포를 가라앉혔다.
    - else:
        Silenced the eerie alert and steadied nerves across B2.
    }
    -> DONE


// =========================================================================
// 60 SECONDS!-STYLE DAILY RANDOM EVENT DECK (Non-repeating per run)
// =========================================================================

=== DECK_TUNNEL_CAT ===
{lang_ko:
    B1 환풍구 침입자 — 치즈빛 터널 고양이
    정체불명의 열화상 신호가 셔터를 긁길래 확인했더니 야윈 치즈빛 고양이 한 마리가 웅크리고 있다. 주민들의 얼굴에 모처럼 웃음이 번졌다.
- else:
    B1 Vent Intruder — A Stray Tunnel Cat
    Thermal sensors caught a tiny blip behind the shutter: a shivering ginger stray cat. For the first time in days, survivors actually smiled.
}
+ {food >= 2} [{lang_ko:식량 2를 주고 역사 마스코트 치즈 입양 (불만 -10% · 이후 보물 탐색)|Adopt Cheese the station cat (-2 Food · -10% Unrest · Future luck)}]
    ~ delta_food = -2
    ~ delta_disc = -10
    ~ set_flag = "has_cat"
    {lang_ko:
        치즈가 B2 난로 옆에 자리를 잡았다. 곧 숨은 구석을 찾아다닐지도 모른다!
    - else:
        Cheese curled up beside the B2 heater. Who knows what stray paws might uncover?
    }
    -> DONE
+ [{lang_ko:잠시 몸만 녹이고 외부 통로로 돌려보내기 (불만 -2%)|Warm it briefly and release outside (-2% Unrest)}]
    ~ delta_disc = -2
    -> DONE
+ [{lang_ko:방역 규정에 따라 즉시 퇴거 (포자 -2% · 불만 +3%)|Strict bio-protocol: turn it away (-2% Spore · +3% Unrest)}]
    ~ delta_contam = -2
    ~ delta_disc = 3
    -> DONE


=== DECK_CAT_DISCOVERY ===
{lang_ko:
    고양이 치즈의 대발견!
    치즈가 B3 벽면 점검 패널 뒤로 계속 울부짖어 뜯어 보니, 구역 공사 당시 밀봉해 둔 비상 보급 공간과 작은 누수 균열이 동시에 드러났다!
- else:
    Cheese's Secret Discovery!
    Your adopted cat kept pawing behind a B3 panel. Prying it open reveals a forgotten construction stash beside a slow leak!
}
+ [{lang_ko:밀봉 유류 캔과 상비약 회수 (+경유 180L · +약 1 · 불만 -4%)|Claim hidden fuel & meds (+180L Fuel · +1 Meds · -4% Unrest)}]
    ~ delta_fuel = 180
    ~ delta_meds = 1
    ~ delta_disc = -4
    -> DONE
+ [{lang_ko:예비 부품 회수 및 벽면 누수 즉시 봉합 (+부품 2 · 수위 -6%)|Salvage parts & patch leak (+2 Parts · -6% Water)}]
    ~ delta_parts = 2
    ~ delta_water = -6
    -> DONE


=== DECK_FOOD_THIEF ===
{lang_ko:
    B2 식량 창고 도난 사건
    밤새 창고 봉인 테이프가 뜯기고 통조림이 사라졌다. 서로를 의심하는 눈빛이 거칠어진다.
- else:
    B2 Pantry Theft
    Overnight someone tore the pantry seal and vanished with several tins. Suspicion spreads swiftly across B2.
}
+ [{lang_ko:엄격한 소지품 수색으로 범인 적발 (+식량 4 · 불만 +4%)|Strict bag search (+4 Food · +4% Unrest)}]
    ~ delta_food = 4
    ~ delta_disc = 4
    -> DONE
+ [{lang_ko:전수 공개 배분으로 상호 의심 해소 (-식량 2 · 불만 -6%)|Share openly to defuse paranoia (-2 Food · -6% Unrest)}]
    ~ delta_food = -2
    ~ delta_disc = -6
    -> DONE
+ [{lang_ko:자물쇠와 CCTV 보강 작업 (+부품 1 · 불만 -1%)|Reinforce locks & sensors (+1 Part · -1% Unrest)}]
    ~ delta_parts = 1
    ~ delta_disc = -1
    -> DONE


=== DECK_SPORE_CULT ===
{lang_ko:
    지하 포자 숭배 모임 적발
    B4 외곽 어둠 속에서 몇몇 주민이 발광 균사체 유리병을 켜 놓고 추위가 끝날 것이라며 속삭이고 있다. 기이한 평온함이 역내에 번진다.
- else:
    Secret Spore Cult Gathering
    In the shadows near B4, a handful of residents pray over a glowing jar of mycelia, swearing the fungus remembers warmth.
}
+ [{lang_ko:유리병 시료 압수 후 정식 연구 이관 (+포자 3% · 포자 연구 개시)|Confiscate jar for research (+3% Spore · Spore Arc)}]
    ~ delta_contam = 3
    ~ set_flag = "spore_sample"
    -> DONE
+ [{lang_ko:즉시 강제 해산 및 소독 (포자 -5% · 불만 +5%)|Break up meeting & scrub bay (-5% Spore · +5% Unrest)}]
    ~ delta_contam = -5
    ~ delta_disc = 5
    -> DONE
+ {mist >= 1} [{lang_ko:미스트 살포 및 진정 상담 (-미스트 1 · 불만 -6%)|Decon & counsel gently (-1 Mist · -6% Unrest)}]
    ~ delta_mist = -1
    ~ delta_disc = -6
    -> DONE
+ {mist < 1} [{lang_ko:조용히 경고만 내리고 감시 유지 (불만 -2%)|Warn quietly and monitor (-2% Unrest)}]
    ~ delta_disc = -2
    -> DONE


=== DECK_MIL_RADIO ===
{lang_ko:
    극지 군용 단파 암호 수신
    노이즈 가득한 121.5MHz 비상 항공 대역에서 한반도 상공 쇄빙 수송기 호출 부호가 짧게 스쳤다. 김포 활주로와 연결될 수 있다!
- else:
    Polar Military Airlift Band Caught
    Through heavy static on 121.5MHz came a repeating polar cargo beacon calling for clear runways near Gimpo!
}
+ {has_engineer} [{lang_ko:기술자 즉시 수신 기록 고정 (무소모 · 구조기 루트 개시)|Engineer locks frequency cleanly (Free · Airlift Arc)}]
    ~ set_flag = "airlift_signal"
    -> DONE
+ {not has_engineer and parts >= 1} [{lang_ko:예비 부품으로 안테나 증폭 (-부품 1 · 구조기 루트 개시)|Boost antenna with part (-1 Part · Airlift Arc)}]
    ~ delta_parts = -1
    ~ set_flag = "airlift_signal"
    -> DONE
+ [{lang_ko:오류 가능성 — 임시 기록만 남김 (불만 -3% · 수송기 단서)|Log faint trace only (-3% Unrest · Airlift Clue)}]
    ~ delta_disc = -3
    ~ set_flag = "airlift_signal"
    -> DONE
+ [{lang_ko:전파 교란 우려 — 채널 차단 (불만 -2%)|Mute channel to avoid panic (-2% Unrest)}]
    ~ delta_disc = -2
    -> DONE


=== DECK_GEN_OVERCLOCK ===
{lang_ko:
    B3 발전기 과출력 개조 제안
    정비반이 연료 효율을 높이고 잔여 탱크를 비워 내는 임시 바이패스를 제안했다. 매연과 진동이 커질 수 있다.
- else:
    B3 Generator Overclock Proposal
    Mechanics pitch a risky bypass to squeeze extra reserve diesel and reclaim stalled line pressure.
}
+ [{lang_ko:과출력 실행 (+경유 220L · 35% 매연/포자 사고 위험)|Run risky overclock (+220L Fuel · 35% fume risk)}]
    { roll < 35 :
        ~ delta_fuel = 100
        ~ delta_contam = 7
        ~ delta_disc = 4
        {lang_ko:
            매연이 공조실로 역류해 포자 경보가 울렸다! 그래도 경유 100L는 건졌다.
        - else:
            Exhaust fumes backed into HVAC (+7% Spore), though you reclaimed +100L.
        }
    - else:
        ~ delta_fuel = 220
        {lang_ko:
            완벽한 출력 조정! 비상 탱크에서 경유 220L를 되살렸다.
        - else:
            Textbook tuning! Reclaimed +220L clean diesel from the reserve loop.
        }
    }
    -> DONE
+ [{lang_ko:안전 점검만 수행해 노후 부품 회수 (+부품 1)|Run safe inspection (+1 Part)}]
    ~ delta_parts = 1
    -> DONE
+ [{lang_ko:소음과 위험 방지 위해 보류 (불만 -3%)|Decline overclock (-3% Unrest)}]
    ~ delta_disc = -3
    -> DONE


=== DECK_PIPE_CRACK ===
{lang_ko:
    B4 지하수 배수관 균열 발생
    급격한 지반 결빙 때문에 메인 배수 파이프 이음새에서 빙하수가 새기 시작했다. 방치하면 수위가 오른다.
- else:
    B4 Sump Pipe Fracture
    Deep ground frost cracked a weld along the main sump pipe. Freezing groundwater seeps onto the floor.
}
+ {parts >= 1} [{lang_ko:부품 교체로 즉시 완전 보수 (-부품 1 · 수위 -10%)|Patch weld with part (-1 Part · -10% Water)}]
    ~ delta_parts = -1
    ~ delta_water = -10
    -> DONE
+ {fuel >= 90} [{lang_ko:토치 해빙·임시 용접 (-경유 90L · 수위 -7%)|Torch-thaw and seal (-90L Fuel · -7% Water)}]
    ~ delta_fuel = -90
    ~ delta_water = -7
    -> DONE
+ [{lang_ko:주민 교대 퍼내기 작업 (수위 -3% · 불만 +7%)|Bucket brigade by hand (-3% Water · +7% Unrest)}]
    ~ delta_water = -3
    ~ delta_disc = 7
    -> DONE


=== DECK_MYSTERY_KNOCK ===
{lang_ko:
    새벽 3시 — 방폭문 밖 세 번의 노크
    외부 CCTV 화면에는 눈보라만 보이지만, 분명 누군가 셔터를 세 번 두드리고 발자국을 남긴 채 사라졌다.
- else:
    03:00 AM — Three Knocks on the Shutter
    Snow hides everything on thermal CCTV, yet someone definitely tapped the shutter three times before vanishing.
}
+ [{lang_ko:살짝 열어 확인 (보급 상자 또는 포자 돌풍)|Crack shutter open (Supply crate or spore gust)}]
    { roll < 65 :
        ~ delta_fuel = 160
        ~ delta_food = 5
        {lang_ko:
            누군가 두고 간 방수 상자에서 경유 160L와 식량 5단위가 나왔다!
        - else:
            A waterproof drop box held +160L Fuel and +5 Food!
        }
    - else:
        ~ delta_contam = 7
        ~ delta_disc = 3
        {lang_ko:
            빈 상자 대신 차가운 포자 돌풍이 역 안으로 들이쳤다! (+7% 포자)
        - else:
            Only an empty box — and a freezing gust of spores! (+7% Spore)
        }
    }
    -> DONE
+ [{lang_ko:미스트 살균 커튼 가동하며 정밀 스캔 (+미스트 1)|Run mist curtain scan (+1 Mist)}]
    ~ delta_mist = 1
    -> DONE
+ [{lang_ko:완전 봉쇄 유지 (불만 -3%)|Keep shutter sealed tight (-3% Unrest)}]
    ~ delta_disc = -3
    -> DONE


=== DECK_BLACK_MARKET ===
{lang_ko:
    B2 지하 암시장 적발
    구석 계단 밑에서 일부 주민이 예비 배터리와 비축 식량을 몰래 거래하고 있다.
- else:
    B2 Underground Black Market
    Behind the stairwell, a few residents quietly barter spare batteries and tucked-away rations.
}
+ [{lang_ko:물자 전량 압수 및 국유화 (+식량 6 · +약 1 · 불만 +8%)|Confiscate everything (+6 Food · +1 Meds · +8% Unrest)}]
    ~ delta_food = 6
    ~ delta_meds = 1
    ~ delta_disc = 8
    -> DONE
+ [{lang_ko:통행세만 걷고 거래 공인 (+부품 1 · +경유 100L)|Tax & formalize market (+1 Part · +100L Fuel)}]
    ~ delta_parts = 1
    ~ delta_fuel = 100
    -> DONE
+ [{lang_ko:자치 장터로 허용해 사기 진작 (불만 -8%)|Allow free barter (-8% Unrest)}]
    ~ delta_disc = -8
    -> DONE


=== DECK_VENDING_JACKPOT ===
{lang_ko:
    동결된 환승 상가 자판기 발굴
    닫힌 셔터 뒤편 먼지 쌓인 비상 통로에서 전원이 나간 대용량 자판기와 보관함이 통째로 발견됐다!
- else:
    Frozen Arcade Vending Cache
    Behind a jammed partition stand two untouched vending machines and a coin locker bay!
}
+ {fuel >= 70} [{lang_ko:열풍기로 전면 해빙해 내용물 회수 (-경유 70L · +식량 10)|Thaw cleanly for full stock (-70L Fuel · +10 Food)}]
    ~ delta_fuel = -70
    ~ delta_food = 10
    -> DONE
+ [{lang_ko:기계 코일과 압축기만 분해 (+부품 2)|Salvage compressors & coils (+2 Parts)}]
    ~ delta_parts = 2
    -> DONE
+ [{lang_ko:나중을 위해 봉인 표시만 남기기 (불만 -2%)|Mark location and leave sealed (-2% Unrest)}]
    ~ delta_disc = -2
    -> DONE


=== DECK_CHILD_DRAWING ===
{lang_ko:
    대합실 벽면의 희망 벽화
    누군가 분필로 얼어붙은 벽에 서울 5호선 벚꽃길과 따뜻한 태양을 그려 놓았다. 주민들이 그 앞에서 잠시 발걸음을 멈춘다.
- else:
    Chalk Mural on B2 Platform
    Someone drew cherry blossoms along Line 5 beneath a bright yellow sun. Survivors pause silently before the wall.
}
+ {fuel >= 60} [{lang_ko:벽화 위 보조등 점등 허용 (-경유 60L · 불만 -10%)|Light the mural overnight (-60L Fuel · -10% Unrest)}]
    ~ delta_fuel = -60
    ~ delta_disc = -10
    -> DONE
+ [{lang_ko:훼손 금지 지정 및 짧은 휴식 방송 (불만 -5%)|Protect mural & pause shifts (-5% Unrest)}]
    ~ delta_disc = -5
    -> DONE
+ [{lang_ko:분필 대신 배선 정리 작업 독려 (+부품 1 · 불만 +4%)|Back to work orders (+1 Part · +4% Unrest)}]
    ~ delta_parts = 1
    ~ delta_disc = 4
    -> DONE


=== DECK_OLD_STATIONMASTER ===
{lang_ko:
    전임 역장의 비밀 금고
    관제실 바닥 패널 아래에서 전임 역장이 대정전 직전 숨긴 낡은 금고와 열쇠 노트를 찾았다.
- else:
    Former Stationmaster's Safe
    Under the console floorplate rests a rusted safe left behind just before the blackout.
}
+ {has_engineer} [{lang_ko:기술자 무손실 해독 (+부품 2 · +미스트 1 · 제0노선 공명 +1)|Engineer cracks safe cleanly (+2 Parts · +1 Mist · Line 0 +1)}]
    ~ delta_parts = 2
    ~ delta_mist = 1
    ~ delta_line0 = 1
    -> DONE
+ [{lang_ko:망치로 강제 파쇄 (+경유 150L · 포자 +4%)|Smash safe open (+150L Fuel · +4% Spore)}]
    ~ delta_fuel = 150
    ~ delta_contam = 4
    -> DONE
+ [{lang_ko:불길한 노트와 함께 재봉인 (불만 -4%)|Leave the past sealed (-4% Unrest)}]
    ~ delta_disc = -4
    -> DONE


=== DECK_MUTINY_WHISPER ===
{lang_ko:
    역내 불만 세력 밀담 포착
    지친 주민 일부가 B2 뒤편에서 역장의 권한을 문제 삼으며 배급 키 탈취를 모의하고 있다.
- else:
    Whispers of Mutiny
    Exhausted residents huddled near the stairwell whisper about seizing the pantry keys tonight.
}
+ {food >= 5} [{lang_ko:즉석 특식 배급으로 민심 수습 (-식량 5 · 불만 -12%)|Serve emergency feast (-5 Food · -12% Unrest)}]
    ~ delta_food = -5
    ~ delta_disc = -12
    -> DONE
+ {has_guard} [{lang_ko:경호원 투입으로 주동자 조용히 격리 (불만 -8% · +부품 1)|Guard detains ringleaders quietly (-8% Unrest · +1 Part)}]
    ~ delta_disc = -8
    ~ delta_parts = 1
    -> DONE
+ [{lang_ko:공개 연설과 비상 경유 할당 (+경유 100L · 불만 -4%)|Stern speech & fuel pledge (+100L Fuel · -4% Unrest)}]
    ~ delta_fuel = 100
    ~ delta_disc = -4
    -> DONE


=== DECK_COLD_DREAM ===
{lang_ko:
    극한 한파 속 집단 환청
    연이은 저온과 어둠 속에서 여러 주민이 밤마다 터널 너머에서 종소리와 안내방송이 들린다며 불면증을 호소한다.
- else:
    Sleepless Tunnel Echoes
    Days in freezing gloom wear minds thin. Several residents swear they hear chimes and departure announcements past midnight.
}
+ {meds >= 1} [{lang_ko:진정제·비타민 집중 처방 (-약 1 · 불만 -12%)|Issue sedatives & vitamins (-1 Meds · -12% Unrest)}]
    ~ delta_meds = -1
    ~ delta_disc = -12
    -> DONE
+ {has_doctor} [{lang_ko:의사 주도의 집단 심리 상담 진행 (불만 -8%)|Doctor-led counseling (-8% Unrest)}]
    ~ delta_disc = -8
    -> DONE
+ [{lang_ko:교대 휴식 및 안내방송 볼륨 조정 (불만 -4% · 포자 -2%)|Rotate rest shifts (-4% Unrest · -2% Spore)}]
    ~ delta_disc = -4
    ~ delta_contam = -2
    -> DONE


// =========================================================================
// 3 NEW MULTI-STAGE STORY ARCS & ENDING CLIMAXES
// =========================================================================

=== ARC_AIRLIFT_DECODE ===
{lang_ko:
    [구조기 루트 2단계] 극지 C-130 호출 암호 해독
    {flag_met_marcus:송정에서 도운 정비사 마커스가 보내온 항공 표준 주파수표 덕분에 수신률이 선명해졌다! }
    지상 쇄빙 수송기가 512 김포공항 활주로 착륙 슬롯을 열어 두고 역장의 응답 코드를 기다린다.
- else:
    [Airlift Arc 2/3] Decode Polar C-130 Beacon
    {flag_met_marcus:Marcus's aviation frequency chart sharpens the incoming signal dramatically! }
    A polar ice-breaker transport holds a brief window over Gimpo Airport awaiting your transponder reply.
}
+ {has_engineer} [{lang_ko:기술자 즉시 암호 동기화 (무소모 · 구조기 최종 단계 해금)|Engineer syncs cipher cleanly (Free · Unlock Airlift Ending)}]
    ~ set_flag = "airlift_cipher"
    -> DONE
+ {not has_engineer and parts >= 1} [{lang_ko:송신 부품 투입해 코드 해독 (-부품 1 · 구조기 최종 단계 해금)|Wire spare part to decode (-1 Part · Unlock Airlift Ending)}]
    ~ delta_parts = -1
    ~ set_flag = "airlift_cipher"
    -> DONE
+ {not has_engineer and parts < 1 and fuel >= 100} [{lang_ko:발전기 최대 출력 송신 (-경유 100L · 구조기 최종 단계 해금)|Max power broadcast (-100L Fuel · Unlock Airlift Ending)}]
    ~ delta_fuel = -100
    ~ set_flag = "airlift_cipher"
    -> DONE
+ [{lang_ko:위험한 지상 노출 포기 — 암호 폐기 (불만 -3%)|Abort airlift & focus on Line 5 (-3% Unrest)}]
    ~ delta_disc = -3
    ~ set_flag = "airlift_aborted"
    -> DONE


=== ARC_AIRLIFT_LAUNCH ===
{lang_ko:
    [구조기 루트 최종] 김포공항 활주로 구조기 착륙 임박!
    512 김포공항 83m 승강장이 열렸고, 해독된 암호에 응답한 극지 수송기가 화산재 폭풍을 뚫고 선회 중이다. 활주로 유도등과 신호탄 점화에 경유 350L가 필요하다.
- else:
    [Airlift Finale] Polar Transport Overhead!
    With 512 Gimpo open and the cipher locked, a polar cargo plane circles above the ash storm. Igniting the runway flares requires 350L of diesel.
}
+ {fuel >= 350} [{lang_ko:유도등 점화 및 전원 수송기 탑승 (-경유 350L) → 구조기 엔딩|Ignite Runway & Evacuate ALL (-350L Fuel) → Airlift Ending}]
    ~ delta_fuel = -350
    ~ trigger_ending = "AIRLIFT"
    -> DONE
+ {fuel < 350} [{lang_ko:경유 부족 (350L 필요) — 비상 드럼 수거하며 대기 (+경유 80L)|Short on fuel (350L) — gather reserve (+80L Fuel)}]
    ~ delta_fuel = 80
    -> DONE
+ [{lang_ko:아직 보류 — 교신 유지한 채 지하 작전 계속|Hold for now — keep beacon alive}]
    -> DONE


=== ARC_REPUBLIC_PACT ===
{lang_ko:
    [자치연맹 루트 2단계] 5호선 지하 공화국 제안서
    양화나루가 베푼 호의와 안정적인 관제 소식이 1·2호선까지 퍼졌다. 인근 역 대표단이 탈출 대신 이곳을 서울 지하 재건의 수도로 선포하자고 제안해 왔다!
- else:
    [Republic Arc 2/3] Line 5 Confederation Charter
    Word of Yanghwa's fair rule reached neighboring tunnels. Delegates propose founding a permanent underground capital instead of risking the river.
}
+ {food >= 6} [{lang_ko:대표단 환영 회담 및 연대 서명 (-식량 6 · 불만 -8% · 건국 해금)|Host summit & sign charter (-6 Food · -8% Unrest · Unlock Republic)}]
    ~ delta_food = -6
    ~ delta_disc = -8
    ~ set_flag = "republic_pact"
    -> DONE
+ {fuel >= 120} [{lang_ko:합동 송전 시험 경유 지원 (-경유 120L · 불만 -6% · 건국 해금)|Donate grid test diesel (-120L Fuel · -6% Unrest · Unlock Republic)}]
    ~ delta_fuel = -120
    ~ delta_disc = -6
    ~ set_flag = "republic_pact"
    -> DONE
+ [{lang_ko:거절 — 한강 돌파 목표 유지 (불만 +3%)|Decline charter — stay focused on escape (+3% Unrest)}]
    ~ delta_disc = 3
    ~ set_flag = "republic_aborted"
    -> DONE


=== ARC_REPUBLIC_FOUND ===
{lang_ko:
    [자치연맹 루트 최종] 서울 지하 공화국 건국 선포식
    대형 변전 거점까지 연결된 지금, 오목교와 신길의 생존자들이 양화나루 깃발 아래 모였다. 합동 중계 설비에 설비 부품 2개를 투입하면 영구 자치 공화국이 출범한다!
- else:
    [Republic Finale] Proclaim the Underground Republic
    With a major grid substation online, survivors from across western Seoul rally beneath Yanghwa. Spend 2 Parts to complete the confederation network!
}
+ {parts >= 2} [{lang_ko:중앙 방송망 점등 · 지하 공화국 건국 선포 (-부품 2) → 건국 엔딩|Found the Line 5 Republic (-2 Parts) → Republic Ending}]
    ~ delta_parts = -2
    ~ trigger_ending = "REPUBLIC"
    -> DONE
+ {parts < 2} [{lang_ko:설비 부품 부족 (2개 필요) — 대표단 지원 수령 (+부품 1)|Need 2 Parts — accept delegate scrap (+1 Part)}]
    ~ delta_parts = 1
    -> DONE
+ [{lang_ko:보류 — 탈출 선택지도 열어 둔 채 계속 진행|Defer proclamation — keep options open}]
    -> DONE


=== ARC_SPORE_TRIAL ===
{lang_ko:
    [포자 공생 루트 2단계] 내한성 면역 혈청 배양
    앞서 확보한 발광 균사체 시료가 영하 60도에서도 체온과 산소를 유지하는 대사 특성을 보였다! 항진균제를 결합해 공생 혈청으로 안정화할 수 있다.
- else:
    [Symbiosis Arc 2/3] Cold-Adapted Serum Trial
    Your recovered mycelial sample thrives at sub-zero temps while generating clean oxygen. Combining it with antifungals could create a symbiotic serum.
}
+ {has_doctor and meds >= 1} [{lang_ko:의사 주도 정밀 합성 (-약 1 · 무피해 · 공생 엔딩 해금)|Doctor synthesizes cleanly (-1 Meds · Safe · Unlock Symbiosis)}]
    ~ delta_meds = -1
    ~ set_flag = "spore_serum"
    -> DONE
+ {not has_doctor and meds >= 1} [{lang_ko:약품 투입 강행 합성 (-약 1 · 포자 +5% · 공생 엔딩 해금)|Force synthesis (-1 Meds · +5% Spore · Unlock Symbiosis)}]
    ~ delta_meds = -1
    ~ delta_contam = 5
    ~ set_flag = "spore_serum"
    -> DONE
+ {meds < 1} [{lang_ko:무약품 저온 배양 도박 (+포자 10% · 70% 성공)|Risky raw culture (+10% Spore · 70% success)}]
    ~ delta_contam = 10
    { roll < 70 :
        ~ set_flag = "spore_serum"
        {lang_ko:
            불안정하지만 기적적으로 공생 혈청 원액이 완성됐다!
        - else:
            Against all odds, the symbiotic culture stabilized!
        }
    - else:
        ~ set_flag = "spore_rejected"
        {lang_ko:
            배양기가 오염돼 시료를 긴급 폐기해야 했다.
        - else:
            The batch spoiled completely and had to be incinerated.
        }
    }
    -> DONE
+ [{lang_ko:위험하다 — 시료 즉시 소각 폐기 (포자 -8%)|Too dangerous — incinerate sample (-8% Spore)}]
    ~ delta_contam = -8
    ~ set_flag = "spore_rejected"
    -> DONE


=== ARC_SPORE_BLOOM_END ===
{lang_ko:
    [포자 공생 루트 최종] 심부 공생 정착 선언
    푸르게 빛나는 균사체 온실이 지하 역사를 감싸며 난방 없이도 온기를 유지하고 있다. 항진균제 1단위로 최종 안정화를 마치면 모두의 생존이 보장된다.
- else:
    [Symbiosis Finale] Seal the Living Station
    Bioluminescent mycelia warm the concrete walls without a drop of diesel. One final antifungal dose stabilizes the serum for every resident.
}
+ {meds >= 1} [{lang_ko:전원 면역 혈청 접종 · 공생 정착 선언 (-약 1) → 공생 엔딩|Inoculate ALL & Settle (-1 Meds) → Symbiosis Ending}]
    ~ delta_meds = -1
    ~ trigger_ending = "SYMBIOSIS"
    -> DONE
+ {meds < 1} [{lang_ko:촉매 약품 부족 (1개 필요) — 배양기 유지 대기 (+포자 3%)|Need 1 Meds — keep incubator running (+3% Spore)}]
    ~ delta_contam = 3
    -> DONE
+ [{lang_ko:중단 — 혈청 폐기하고 기존 탈출 계속 (포자 -10%)|Abort & incinerate serum (-10% Spore)}]
    ~ delta_contam = -10
    ~ set_flag = "spore_rejected"
    -> DONE


// =========================================================================
// 7 DYNAMIC EPILOGUES
// =========================================================================

=== EPILOGUE_ESCAPE_ALL ===
{lang_ko:
    강북 통합 전력망의 따뜻한 형광등 아래 {survivors}명의 생존자가 {day}일 만에 처음 코트를 벗었다.
    {flag_has_cat:고양이 치즈도 따뜻한 배기구 위에서 안도의 그르릉 소리를 냈다. }
    {flag_saved_captive:신길에서 중재했던 포로가 먼저 다가와 따뜻한 커피 캔을 건넸다. }
    {flag_helped_locals:오목교 주민들이 보낸 무전 인사가 관제실 스피커에 잔잔히 울려 퍼졌다. }
    {flag_met_marcus:송정에서 도운 정비사 마커스가 강북 정비창의 수석 엔지니어로 당신의 손을 굳게 잡았다. }
    {banish_count == 0:단 한 명도 내쫓지 않은 양화나루의 기록은 긴 겨울의 전설이 됐다.|차가운 생존의 대가로 {banish_count}명이 셔터 밖으로 떠난 기록은 역장의 일지에 조용히 남았다.}
- else:
    Beneath Gangbuk Grid's warm fluorescent lights, all {survivors} survivors shed their coats after {day} grueling days.
    {flag_has_cat:Cheese the tunnel cat purred loudly atop the warm exhaust grate. }
    {flag_saved_captive:The captive you spared once met you at the gate with steaming canned coffee. }
    {flag_helped_locals:Radio greetings from Omokgyo echoed softly across the dispatch speaker. }
    {flag_met_marcus:Marcus from Songjeong shook your hand warmly beside the Gangbuk hangar crew. }
    {banish_count == 0:Not a single soul was cast out — Yanghwa became a legend of the long freeze.|The ledger quietly remembers the {banish_count} banished at the shutter to keep the rest alive.}
}
-> DONE


=== EPILOGUE_ESCAPE_TRUE ===
{lang_ko:
    두 차례의 목숨 건 하저터널 왕복 끝에 {survivors}명 전원이 {day}일 만에 마포 방폭문을 넘었다.
    {flag_has_cat:치즈는 마지막 2차 셔틀 맨 앞좌석에서 모두의 귀환을 맞이했다. }
    {flag_saved_captive:선발대가 돌아오는 길목마다 과거 양화나루가 베풀었던 호의가 횃불처럼 길을 밝혔다. }
    {flag_helped_locals:오목교에서 보낸 감사의 무전이 끝없는 폭설을 뚫고 합류 방송에 실렸다. }
    {flag_met_marcus:마커스가 개조해 준 제빙 밸브 덕분에 2차 셔틀의 유압 장치는 끝까지 얼지 않았다. }
    모두를 데려오겠다는 약속을 지킨 역장의 이름이 5호선 새 노선도 맨 위에 새겨졌다.
- else:
    After two harrowing shuttle runs beneath the frozen Han River, all {survivors} survivors crossed Mapo's blast gate on Day {day}.
    {flag_has_cat:Cheese rode shotgun on the final shuttle run, greeting every last passenger. }
    {flag_saved_captive:Old mercies paid forward lit the return route like lanterns in the dark. }
    {flag_helped_locals:Grateful voices from Omokgyo crackled in over the Gangbuk welcome frequency. }
    {flag_met_marcus:Marcus's anti-gel valves kept the second shuttle's hydraulics running in brutal cold. }
    Your vow to leave no one behind now crowns Seoul's reborn Line 5 map.
}
-> DONE


=== EPILOGUE_ESCAPE_EIGHT ===
{lang_ko:
    선발대 8명은 {day}일 만에 강북의 빛에 닿았으나, 닫힌 44톤 방수문 뒤편에 남은 이들의 무전은 곧 눈보라 소리에 묻혔다.
    {flag_has_cat:빈 셔터 안쪽에서 마지막까지 들려온 건 작은 고양이의 울음소리뿐이었다. }
    {policy_strict:엄격 통제 아래 살아남은 이들은 침묵 속에서 서로의 시선을 피했다. }
    {flag_helped_locals:먼 오목교에서조차 양화나루의 마지막 결정을 두고 긴 탄식이 이어졌다. }
    살아남는다는 것이 언제나 구원을 뜻하지는 않았다.
- else:
    Eight reached Gangbuk's warmth on Day {day}, yet the radio voices left behind the 44-ton gate faded swiftly into static and snow.
    {flag_has_cat:Among the last fading sounds inside Yanghwa was a lone cat meowing by the dark heater. }
    {policy_strict:Hardened by strict rationing, the survivors avoided each other's eyes in heavy silence. }
    {flag_helped_locals:Even distant Omokgyo went quiet upon hearing Yanghwa's final call. }
    Survival did not always feel like salvation.
}
-> DONE


=== EPILOGUE_LINE0_HIDDEN ===
{lang_ko:
    은색 무인 화차의 출입문이 닫히자 -60°C의 한파도, 화산재도, 포자의 냄새도 기적처럼 사라졌다.
    {flag_has_cat:치즈 역시 은색 객실 창가에 얌전히 앉아 떨어지는 흰 눈을 올려다봤다. }
    {flag_ghost_note:당신이 8년 전 써 내려간 필체 그대로, 마지막 송장에 [귀환 완료] 도장이 찍혔다. }
    {flag_line0_key:복제해 둔 접속 키가 창밖의 깨끗한 흰 눈 속에서 조용히 녹아내렸다. }
    서울 지하철 어느 공식 지도에도 적히지 않은 제0노선은 {day}일간의 기억과 {survivors}명의 승객을 태우고 영원히 다음 역으로 향한다.
- else:
    As the silver doors sealed shut, the -60°C cold, volcanic ash, and smell of spores vanished like waking from a fever dream.
    {flag_has_cat:Even Cheese sat quietly by the frost-free window watching clean snow drift by. }
    {flag_ghost_note:On the final manifest, stamped in handwriting eight years ahead of its time, appeared two words: RETURN COMPLETE. }
    {flag_line0_key:Your cloned access key dissolved quietly into clean white snow along the glass. }
    Unlisted on any Seoul map, Line 0 glides onward through the silent night carrying {survivors} passengers and {day} days of memory.
}
-> DONE


=== EPILOGUE_AIRLIFT ===
{lang_ko:
    김포공항 활주로에 붉은 신호탄이 솟아오르자 거대한 쇄빙 수송기가 화산재 구름을 가르고 내려앉았다.
    {survivors}명의 생존자는 {day}일 만에 지하 어둠을 벗어나 남부 온대 안전 기지로 날아올랐다.
    {flag_met_marcus:마커스는 부조종석에서 활주로 유도등 스위치를 끝까지 지켰다. }
    {flag_has_cat:치즈는 역장의 코트 품 속에서 처음으로 진짜 구름 위를 날았다. }
    한강 하저터널을 열지 않고도 모두를 살려낸 극적인 기적이었다.
- else:
    As crimson flares erupted across Gimpo's runway, a towering ice-breaker transport tore through the ash clouds.
    After {day} days underground, all {survivors} survivors soared toward the southern temperate zone.
    {flag_met_marcus:Marcus held the runway lighting controls steady until the very last passenger boarded. }
    {flag_has_cat:Tucked warm inside your coat, Cheese flew above the clouds for the first time. }
    No floodgate breached — yet every soul escaped alive.
}
-> DONE


=== EPILOGUE_REPUBLIC ===
{lang_ko:
    양화나루 521-X의 중앙 방송망이 켜지자 오목교, 신길, 여의도의 지하 거점들이 동시에 응답했다.
    {day}일간의 시련 끝에 {survivors}명의 시민들은 강북으로 도망치는 대신 서부 서울 지하에 불을 밝혔다.
    {flag_saved_captive:당신이 풀어주었던 포로는 새 자치연맹의 첫 평화 교섭관이 됐다. }
    {flag_has_cat:치즈는 지하 공화국 공식 1호 마스코트로 노선도 한가운데 새겨졌다. }
    훗날 지상 눈보라가 멎었을 때, 사람들은 서울이 지하에서 다시 태어났다고 기억했다.
- else:
    When Yanghwa's central broadcast flickered green, Omokgyo, Singil, and Yeouido answered in unison.
    After {day} grueling days, {survivors} citizens chose not to flee, relighting western Seoul from beneath the frost.
    {flag_saved_captive:The captive you once spared became the new Confederation's first envoy. }
    {flag_has_cat:Cheese was immortalized as the Republic's official mascot right beside the seal. }
    When the blizzard finally broke years later, history remembered Seoul as reborn underground.
}
-> DONE


=== EPILOGUE_SYMBIOSIS ===
{lang_ko:
    면역 혈청이 효력을 발휘하자 영하 60도의 공포는 더 이상 양화나루의 적이 아니었다.
    발광 균사체가 벽면을 감싼 온실 아래, {survivors}명은 {day}일 만에 경유와 난방 걱정 없이 숨을 쉬기 시작했다.
    {flag_has_cat:푸른 포자 불빛 아래서 치즈도 고른 숨을 내쉬며 평온히 잠들었다. }
    강북도, 지상도 아닌 깊은 어둠 속에서 인류는 전혀 다른 계절을 열었다.
- else:
    Once the symbiotic serum took hold, the -60°C freeze lost its grip over Yanghwa forever.
    Beneath softly glowing mycelial arches, all {survivors} survivors breathed warm air after {day} days without burning a drop of diesel.
    {flag_has_cat:Even Cheese slumbered peacefully under the gentle blue light of the living tunnel. }
    Neither Gangbuk nor the ash-choked sky claimed them — deep below, humanity began a strange new season.
}
-> DONE
