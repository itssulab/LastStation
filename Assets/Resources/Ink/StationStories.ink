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
VAR disc = 10
VAR banish_count = 0
VAR line0_anomaly = 0
VAR has_doctor = false
VAR has_guard = false
VAR has_engineer = false
VAR roll = 50
VAR policy_strict = false
VAR policy_open = false
VAR trust_eng = 0
VAR trust_doc = 0
VAR trust_guard = 0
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
VAR flag_black_market = false
VAR flag_thief_spared = false
VAR flag_cult_tolerated = false
VAR flag_old_truth_public = false
VAR flag_envoy_visited = false
VAR flag_marcus_courier = false
VAR flag_cult_pilgrim = false
VAR flag_opened_512 = false
VAR flag_opened_526 = false
VAR eng_name = "기술자"
VAR doc_name = "의사"
VAR guard_name = "경호원"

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
VAR delta_trust_eng = 0
VAR delta_trust_doc = 0
VAR delta_trust_guard = 0
VAR set_flag = ""
VAR set_flag_2 = ""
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
    {flag_helped_locals:오목교 대표 서윤 쪽과 나눈 호의가 지하 무전망에 퍼져 양화나루의 평판을 지켰다. }
    {banish_count >= 2:하지만 거듭된 추방 기록 탓에 주민들의 시선에는 서늘한 경계심이 짙다. }
    {policy_strict:엄격 배급 통제 아래 역사는 군기 있게 돌아가고 있으나 피로가 쌓여 간다. }
    {policy_open:개방 구호 체제 덕분에 공동체 의식은 강하지만 식량 소모가 만만치 않다. }
    {disc >= 45:대합실 공기가 팽팽하다 — 작은 불씨 하나면 폭동으로 번질 분위기다. }
    {trust_eng >= 1:{eng_name}이(가) 도면을 펼치며 고개를 끄덕인다. "역장님 지시라면 B3 배관은 끝까지 버텨 낼게요."|{eng_name}이(가) 팔짱을 낀 채 배관 압력계만 뚫어져라 노려본다.}
    현재 생존자 {survivors}명이 B2 대합실에 모여 앞으로의 돌파 전략을 묻고 있다.
- else:
    Midpoint Survivor Assembly
    {flag_helped_locals:Word of your alliance with Seoyun at Omokgyo steadied Yanghwa's reputation down the line. }
    {banish_count >= 2:Yet repeated banishments have left cold, wary stares across the deck. }
    {policy_strict:Strict rationing keeps Yanghwa disciplined, though exhaustion weighs heavy. }
    {policy_open:Open rationing keeps morale warm, though pantry stocks run lean. }
    {disc >= 45:Tension crackles across B2—one wrong word could spark open unrest. }
    {trust_eng >= 1:{eng_name} taps the blueprint calmly: "Follow your call, Chief—B3 will hold."|{eng_name} folds his arms, staring only at the pressure gauges.}
    All {survivors} survivors gather on B2 asking how Yanghwa will survive the long freeze.
}
+ [{lang_ko:비상 운영 안건 표결 진행|Open strategy vote}]
    -> day10_choice

= day10_choice
{lang_ko:
    중반 돌파 우선 과제
    {flag_airlift_signal:김포 구조기 교신, }{flag_republic_pact:서윤과의 5호선 연맹, }{flag_spore_sample and has_doctor:{doc_name}의 포자 연구, }그리고 한강 하저터널 돌파까지 — 총회에서 승인할 특별 조치를 결정하라.
- else:
    Midpoint Priority Directive
    {flag_airlift_signal:Marcus's Gimpo airlift, }{flag_republic_pact:Seoyun's Line 5 charter, }{flag_spore_sample and has_doctor:{doc_name}'s spore research, }and Mapo's floodgate—pick one assembly directive.
}
+ [{lang_ko:대합실 폐철재 공동 분해 (+부품 2 · 불만 -4% · {eng_name} +1)|Community scrap salvage (+2 Parts · -4% Unrest · {eng_name} +1)}]
    ~ delta_parts = 2
    ~ delta_disc = -4
    ~ delta_trust_eng = 1
    {lang_ko:
        {eng_name}의 지휘 아래 주민들이 한마음으로 유휴 셔터 레일을 해체해 부품 2개를 확보했다.
    - else:
        Led by {eng_name}, residents stripped unused shutter rails for 2 clean Parts.
    }
    -> DONE
+ {fuel >= 100} [{lang_ko:인근 역 야간 물물교환 (-경유 100L · +식량 8 · +미스트 1)|Night rail barter (-100L Fuel · +8 Food · +1 Mist)}]
    ~ delta_fuel = -100
    ~ delta_food = 8
    ~ delta_mist = 1
    {lang_ko:
        인근 역 연락원과 야간 드롭으로 식량과 방역 미스트를 맞교환했다.
    - else:
        Swapped diesel with a neighboring station runner for fresh rations and Mist.
    }
    -> DONE
+ [{lang_ko:보존 연료 강제 개봉 (+경유 180L · 불만 +6% · {eng_name} -1)|Crack sealed fuel drum (+180L Fuel · +6% Unrest · {eng_name} -1)}]
    ~ delta_fuel = 180
    ~ delta_disc = 6
    ~ delta_trust_eng = -1
    {lang_ko:
        {eng_name}의 만류를 뿌리치고 비상 드럼을 개봉해 경유 180L를 확보했다.
    - else:
        Over {eng_name}'s objection, you cracked the last-resort fuel drum for +180L.
    }
    -> DONE


=== INTERLUDE_LINE0_TRUTH ===
{lang_ko:
    SCADA 심층 경보 — 제0노선의 진실 (1/2)
    B4 막장 인입선 콘크리트 벽 뒤에서 규칙적인 릴레이 신호가 잡혔다. 공명 누적 {line0_anomaly}회.
    {flag_ghost_note:8년 전 설계도와 주파수가 100% 일치한다. }
    {flag_line0_key:복제해 둔 접속 키가 콘솔 단자 옆에서 푸른 빛으로 진동한다. }
    {eng_name}이(가) 거칠게 브레이커 앞을 가로막았다. "역장님, 저 주파수 물리면 B3 펌프가 멈춥니다! {water >= 30:지금 수위도 높은데 제정신입니까!}"
- else:
    SCADA Deep Alert — Truth of Line 0 (1/2)
    A rhythmic relay beats behind B4's concrete dead-end wall (Resonance x{line0_anomaly}).
    {flag_ghost_note:Its signature matches the 8-year-old blueprints down to the hertz. }
    {flag_line0_key:Your cloned access key vibrates with blue static beside the console. }
    {eng_name} steps in front of the breaker: "Sync that frequency and B3's sump pumps stall! {water >= 30:Look at our water gauge!}"
}
+ [{lang_ko:{eng_name}을(를) 설득해 릴레이 녹취 원문까지 복호화|Convince {eng_name} to finish decoding the relay log}]
    -> line0_truth_revelation
+ [{lang_ko:{guard_name}을(를) 불러 콘솔 통제권을 확보하고 단독 해독 ({eng_name} -1)|Have {guard_name} secure the console and decode alone ({eng_name} -1)}]
    ~ delta_trust_eng = -1
    ~ delta_trust_guard = 1
    -> line0_truth_revelation

= line0_truth_revelation
{lang_ko:
    제0노선의 정체 (2/2)
    스피커에서 전임 역장의 암호가 풀리며 냉정한 자동 음성이 흘렀다. "미등록 편성 '제0노선' — 구호 열차가 아닌 심부 격리 기록·생존 코어 회수 편성."
    {flag_old_truth_public:앞서 공개했던 전임 역장의 음성 기록 덕분에 주민들도 숨죽인 채 진실을 직면했다. }
    {trust_eng >= 1:{eng_name}이(가) 한숨을 내쉬며 예비 우회 스위치를 가리켰다. "정 가겠다면, 내 손으로 펌프 과부하는 막아 두겠소."}
    자정 화차와의 공명을 유지할지, 여기서 끊어 낼지 결단하라.
- else:
    What Line 0 Truly Carries (2/2)
    The former stationmaster's cipher unlocks a flat automated voice: "Unlisted Line 0—not a relief train, but a deep-core archive & survivor collection unit."
    {flag_old_truth_public:Having heard the old stationmaster's tape earlier, the crew faces the truth in hushed awe. }
    {trust_eng >= 1:{eng_name} exhales and taps an override switch: "If you insist on answering it, I'll shield the pumps myself."}
    Decide whether to keep answering Line 0's hail or sever the relay.
}
+ [{lang_ko:응답기 출력 유지 (+미스트 1 · 포자 +3% · 제0노선 +1)|Keep beacon open (+1 Mist · +3% Spore · Line 0 +1)}]
    ~ delta_mist = 1
    ~ delta_contam = 3
    ~ delta_line0 = 1
    {lang_ko:
        신호기를 개방 상태로 유지했다. 10일 차 이후 자정 화차가 특별한 탑승 신호를 보낼 것이다.
    - else:
        Left the transponder active. After Day 10, the midnight train will answer your call.
    }
    -> DONE
+ [{lang_ko:도면만 백업하고 릴레이 부품 회수 (+부품 1 · 불만 -4% · {eng_name} +1)|Archive schematic & salvage relay (+1 Part · -4% Unrest · {eng_name} +1)}]
    ~ delta_parts = 1
    ~ delta_disc = -4
    ~ delta_trust_eng = delta_trust_eng + 1
    {lang_ko:
        {eng_name}이(가) 안도하며 릴레이 회로를 깔끔히 분리해 부품 1개를 챙겼다.
    - else:
        {eng_name} exhales in relief, isolating the relay cleanly for 1 Part.
    }
    -> DONE
+ [{lang_ko:경보 로그 영구 삭제 · 주민 동요 차단 (불만 -6% · {guard_name} +1)|Purge alarm log & calm deck (-6% Unrest · {guard_name} +1)}]
    ~ delta_disc = -6
    ~ delta_trust_guard = delta_trust_guard + 1
    {lang_ko:
        {guard_name}이(가) 콘솔 기록을 잠그고 B2 순찰을 강화해 동요를 완전히 가라앉혔다.
    - else:
        {guard_name} locks the terminal and steadies B2 before rumors can spread.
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
    고양이 치즈의 대발견! (1/2)
    치즈가 B3 환기 점검 패널 뒤로 계속 울부짖으며 사라졌다. {contam >= 40:환기구 안쪽에 포자 분진이 짙어 호흡기 없이는 위험하다!|좁은 통로 안쪽에서 오래된 콘크리트 밀실의 기운이 느껴진다.}
- else:
    Cheese's Secret Discovery! (1/2)
    Cheese slipped behind a loose B3 vent panel, meowing insistently. {contam >= 40:Thick spore dust swirls inside the shaft!|A forgotten maintenance alcove lies just beyond the duct.}
}
+ [{lang_ko:치즈를 따라 밀실 안쪽까지 직접 확인|Follow Cheese deep into the maintenance alcove}]
    -> cat_alcove_step2
+ [{lang_ko:{eng_name}과(와) 함께 벽면 누수부터 선제 봉합 (+부품 1 · 수위 -5% · {eng_name} +1)|Seal the adjacent leak with {eng_name} first (+1 Part · -5% Water · {eng_name} +1)}]
    ~ delta_parts = 1
    ~ delta_water = -5
    ~ delta_trust_eng = 1
    {lang_ko:
        치즈가 안전하게 빠져나온 뒤 {eng_name}이(가) 배관 이음새를 깔끔히 용접했다.
    - else:
        Once Cheese padded back out safely, {eng_name} welded the weeping seam tight.
    }
    -> DONE

= cat_alcove_step2
{lang_ko:
    숨겨진 B3 비상 밀실 (2/2)
    손전등을 비추자 공사 당시 밀봉된 유류 캔과 상비약이 놓여 있다.
    {flag_thief_spared:구석에는 앞서 식량 도난 때 사라졌던 통조림 상자 일부도 숨겨져 있다! }
    {flag_ghost_note or line0_anomaly >= 1:벽면에는 '521-0 비상 통로'라는 낡은 페인트 표식이 희미하게 남아 있다! }
- else:
    Hidden B3 Alcove (2/2)
    Your flashlight reveals sealed construction fuel cans and emergency vials.
    {flag_thief_spared:Tucked in the corner sit several tins from the earlier pantry theft! }
    {flag_ghost_note or line0_anomaly >= 1:Faded stencil paint on the concrete reads: '521-0 EMERGENCY PASSAGE'! }
}
+ [{lang_ko:밀봉 유류 캔과 상비약 전량 회수 (+경유 180L · +치료제 1 · 불만 -4%)|Claim fuel & meds openly (+180L Fuel · +1 Meds · -4% Unrest)}]
    ~ delta_fuel = 180
    ~ delta_meds = 1
    ~ delta_disc = -4
    {contam >= 40:
        ~ delta_contam = 3
    }
    -> DONE
+ [{lang_ko:예비 부품 회수 및 벽면 누수 봉합 (+부품 2 · 수위 -6% · {eng_name} +1)|Salvage parts & patch leak (+2 Parts · -6% Water · {eng_name} +1)}]
    ~ delta_parts = 2
    ~ delta_water = -6
    ~ delta_trust_eng = 1
    -> DONE
+ [{lang_ko:표식만 비밀 기록하고 치즈의 은신처로 봉인 (제0노선 +1 · 불만 -6%)|Log the stencil secretly and keep alcove sealed (Line 0 +1 · -6% Unrest)}]
    ~ delta_line0 = 1
    ~ delta_disc = -6
    -> DONE


=== DECK_FOOD_THIEF ===
{lang_ko:
    B2 식량 창고 도난 사건 (1/2)
    밤새 창고 봉인 테이프가 뜯기고 통조림이 사라졌다. {policy_strict:엄격 배급 불만이 쌓인 터라 대합실이 금방이라도 폭발할 듯 험악하다.|서로를 의심하는 눈빛이 거칠어진다.} {disc >= 40:이미 불만도가 높아 강압 수색은 역효과가 날 수 있다.}
- else:
    B2 Pantry Theft (1/2)
    Overnight someone tore the pantry seal and vanished with several tins. {policy_strict:Under strict rationing, B2 looks ready to snap.|Suspicious glares sharpen across B2.} {disc >= 40:With unrest already high, a heavy-handed raid could backfire.}
}
+ {has_guard and trust_guard >= 1} [{lang_ko:{guard_name}의 정밀 탐문: 발자국과 동선만으로 진범 추적 (무피해)|{guard_name}'s Quiet Sweep: Trace bootprints to true culprit}]
    -> thief_confront_clean
+ {not (has_guard and trust_guard >= 1)} [{lang_ko:전체 소지품 긴급 수색 및 용의자 색출 (불만 +4%)|Emergency deck-wide bag search (+4% Unrest)}]
    ~ delta_disc = 4
    -> thief_confront_tense
+ [{lang_ko:수색 대신 전수 공개 배분으로 상호 의심 해소 (-식량 2 · 불만 -6%)|Share openly instead of searching (-2 Food · -6% Unrest)}]
    ~ delta_food = -2
    ~ delta_disc = -6
    ~ set_flag = "thief_spared"
    {lang_ko:
        범인을 잡지 못했지만 역내 긴장은 가라앉았다. 다만 어둠 속의 손버릇이 나중에 다시 돌아올지도 모른다.
    - else:
        The thief walked free, yet tensions eased—though the same shadow may resurface later.
    }
    -> DONE

= thief_confront_clean
{lang_ko:
    진범 대질 (2/2)
    {guard_name}이(가) 무고한 주민은 건드리지 않고 B3 배관 뒤 운반책을 정확히 붙잡았다. "병든 가족 몫이 아니라 암시장 거래용이었습니다. 처분을 내리십시오."
- else:
    Confronting the Smuggler (2/2)
    Without alarming innocents, {guard_name} corners a runner behind the B3 pipes: "Not for a sick kid—they were stashing tins to trade. Your call, Chief."
}
+ [{lang_ko:식량 전량 회수 · B1 격리 구금 노역 (+식량 5 · +부품 1 · {guard_name} +1)|Recover tins & assign B1 work detail (+5 Food · +1 Part · {guard_name} +1)}]
    ~ delta_food = 5
    ~ delta_parts = 1
    ~ delta_trust_guard = 1
    ~ set_flag = "thief_punished"
    -> DONE
+ [{lang_ko:식량만 회수하고 훈방 · 배급 불만 경청 (+식량 3 · 불만 -5% · {guard_name} -1)|Reclaim tins and pardon quietly (+3 Food · -5% Unrest · {guard_name} -1)}]
    ~ delta_food = 3
    ~ delta_disc = -5
    ~ delta_trust_guard = -1
    ~ set_flag = "thief_spared"
    -> DONE

= thief_confront_tense
{lang_ko:
    용의자 대질 (2/2)
    수색 끝에 통조림을 품고 있던 마른 주민이 붙잡혔다. 옆에서 고열로 떨던 아이를 가리키며 용서를 빈다. {guard_name}이(가) 냉정히 묻는다. "규정을 세울지, 예외를 둘지 결정하십시오."
- else:
    Suspect Confrontation (2/2)
    Your search catches a thin resident clutching stolen tins, begging mercy for a feverish child beside them. {guard_name} asks coldly: "Enforce the rule, or bend it?"
}
+ [{lang_ko:원칙대로 전량 압수 및 공개 경고 (+식량 4 · 불만 +4% · {guard_name} +1)|Confiscate all & issue public warning (+4 Food · +4% Unrest · {guard_name} +1)}]
    ~ delta_food = 4
    ~ delta_disc = delta_disc + 4
    ~ delta_trust_guard = 1
    ~ set_flag = "thief_punished"
    -> DONE
+ [{lang_ko:절반만 회수하고 B2 의무실 연계 지원 (+식량 2 · 불만 -5% · {doc_name} +1)|Reclaim half & refer child to B2 (+2 Food · -5% Unrest · {doc_name} +1)}]
    ~ delta_food = 2
    ~ delta_disc = delta_disc - 5
    ~ delta_trust_doc = 1
    ~ set_flag = "thief_spared"
    -> DONE
+ [{lang_ko:창고 자물쇠와 CCTV 보강으로 마무리 (+부품 1 · 불만 -2%)|Let it slide and reinforce locks (+1 Part · -2% Unrest)}]
    ~ delta_parts = 1
    ~ delta_disc = delta_disc - 2
    ~ set_flag = "thief_spared"
    -> DONE


=== DECK_SPORE_CULT ===
{lang_ko:
    지하 포자 숭배 모임 적발 (1/2)
    B4 외곽 어둠 속에서 몇몇 주민이 발광 균사체 유리병을 켜 놓고 추위가 끝날 것이라며 속삭이고 있다.
    {flag_cult_pilgrim:얼마 전 개찰구로 들였던 순례자가 앞장서서 푸른 유리병을 들어 올리고 있다! }
    {contam >= 35:역내 포자 농도가 이미 높아 설교자의 기침 소리가 기묘하게 울린다. }
- else:
    Secret Spore Cult Gathering (1/2)
    In B4's shadows, residents pray over a glowing jar of mycelia, swearing the fungus remembers warmth.
    {flag_cult_pilgrim:The pilgrim from your B1 shutter leads the chant, raising a blue-lit vial! }
    {contam >= 35:With spore counts already high, their wet coughs echo eerily off the concrete. }
}
+ {has_doctor} [{lang_ko:{doc_name}과(와) 함께 공청회 대면 — 의학적 근거로 대응|Step in with {doc_name} to confront them clinically}]
    -> cult_confront_doc
+ {not has_doctor} [{lang_ko:직접 어둠 속으로 들어가 설교자와 대면|Step into the shadows and confront the preacher yourself}]
    -> cult_confront_raw
+ [{lang_ko:즉시 강제 해산 및 소독 (포자 -5% · 불만 +5% · {guard_name} +1)|Force breakup & scrub bay (-5% Spore · +5% Unrest · {guard_name} +1)}]
    ~ delta_contam = -5
    ~ delta_disc = 5
    ~ delta_trust_guard = 1
    -> DONE

= cult_confront_doc
{lang_ko:
    {doc_name}과(와) 포자 교단 대치 (2/2)
    {trust_doc >= 1:{doc_name}이(가) 유리병을 냉정히 비춰 보이며 주민들을 진정시켰다. "신비가 아니라 저온 대사 균주예요. 제 연구실로 넘기면 모두 안전하게 쓸 수 있습니다."|{doc_name}의 눈빛이 묘하게 흔들렸다. "윤리는 난방이 돌 때나 지키는 거예요... 이 시료, 제가 직접 확인해야겠어요."}
- else:
    {doc_name} Faces the Cult (2/2)
    {trust_doc >= 1:{doc_name} inspects the jar calmly, steadying the crowd: "Not a miracle—a cryophilic strain. Hand it to B2 and nobody gets hurt."|{doc_name}'s gaze lingers intently on the glow: "Ethics belong to warm rooms... I need that specimen."}
}
+ [{lang_ko:시료를 {doc_name} 연구실로 정식 이관 (+포자 2% · {doc_name} +1 · 포자 연구)|Transfer specimen to {doc_name} (+2% Spore · {doc_name} +1 · Spore Arc)}]
    ~ delta_contam = 2
    ~ delta_trust_doc = 1
    ~ set_flag = "spore_sample"
    -> DONE
+ {mist >= 1} [{lang_ko:미스트 살포 및 온건 해산 (-미스트 1 · 불만 -6% · 포자 -4%)|Mist decon & gentle dispersal (-1 Mist · -6% Unrest · -4% Spore)}]
    ~ delta_mist = -1
    ~ delta_disc = -6
    ~ delta_contam = -4
    -> DONE
+ [{lang_ko:시료 회수 후 조용히 예배만 묵인 (+포자 4% · 불만 -5% · 포자 연구)|Take sample & tolerate quiet vigils (+4% Spore · -5% Unrest · Spore Arc)}]
    ~ delta_contam = 4
    ~ delta_disc = -5
    ~ set_flag = "spore_sample"
    ~ set_flag_2 = "cult_tolerated"
    -> DONE

= cult_confront_raw
{lang_ko:
    설교자와의 대치 (2/2)
    설교자가 유리병을 건네며 속삭였다. "역장님, 경유는 곧 바닥납니다. 하지만 이 푸른 불빛은 영하 60도에서도 꺼지지 않아요." {banish_count >= 2:뒤편 주민이 중얼거린다. "또 쫓아내려는 거 아냐?"}
- else:
    Facing the Preacher (2/2)
    The preacher offers the glowing jar: "Diesel runs dry, Chief. This blue glow never freezes at -60°C." {banish_count >= 2:Someone in back mutters: "Going to cast us out too?"}
}
+ [{lang_ko:유리병 시료 압수 및 보관 (+포자 3% · 의사 합류·Day 9+ 연구 해금)|Confiscate & store specimen (+3% Spore · Requires Doctor & Day 9+)}]
    ~ delta_contam = 3
    ~ set_flag = "spore_sample"
    -> DONE
+ {mist >= 1} [{lang_ko:미스트 살포 및 진정 상담 (-미스트 1 · 불만 -6%)|Decon & counsel gently (-1 Mist · -6% Unrest)}]
    ~ delta_mist = -1
    ~ delta_disc = -6
    -> DONE
+ [{lang_ko:시료 보관 후 모임 묵인 (+포자 4% · 불만 -4% · 의사 합류·Day 9+ 연구)|Store sample & tolerate cult (+4% Spore · -4% Unrest · Doctor & Day 9+)}]
    ~ delta_contam = 4
    ~ delta_disc = -4
    ~ set_flag = "spore_sample"
    ~ set_flag_2 = "cult_tolerated"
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
    급격한 지반 결빙 때문에 메인 배수 파이프 이음새에서 빙하수가 새기 시작했다. {water >= 40:현재 수위가 {water}%에 달해 지체하면 침수 위험이 크다!|{eng_name}이(가) 렌치를 두드리며 외쳤다. "지금 막으면 경유 아낀다!"}
- else:
    B4 Sump Pipe Fracture
    Deep ground frost cracked a weld along the main sump pipe. {water >= 40:With water already at {water}%, delay risks flooding!|{eng_name} bangs his wrench: "Seal it now and save diesel!"}
}
+ {parts >= 1} [{lang_ko:{eng_name}과(와) 부품 교체 완전 보수 (-부품 1 · 수위 -10% · {eng_name} +1)|Patch weld with {eng_name} (-1 Part · -10% Water · {eng_name} +1)}]
    ~ delta_parts = -1
    ~ delta_water = -10
    ~ delta_trust_eng = 1
    -> DONE
+ {fuel >= 90} [{lang_ko:토치 해빙·임시 용접 (-경유 90L · 수위 -7%)|Torch-thaw and seal (-90L Fuel · -7% Water)}]
    ~ delta_fuel = -90
    ~ delta_water = -7
    -> DONE
+ [{lang_ko:주민 교대 퍼내기 작업 (수위 -3% · 불만 +7% · {eng_name} -1)|Bucket brigade by hand (-3% Water · +7% Unrest · {eng_name} -1)}]
    ~ delta_water = -3
    ~ delta_disc = 7
    ~ delta_trust_eng = -1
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
    B3 배관 뒤 비밀 암시장 적발 (1/2)
    소등 시간대 B3 배관 뒤에서 일부 주민이 배터리와 출처 불명의 약품, 비축 식량을 거래하다 적발됐다.
    {policy_strict:엄격 배급 탓에 통조림 하나가 금값으로 뛰었다. }
    {flag_thief_spared:거래 천막 구석에 앞서 식량 도난 때 훈방했던 얼굴이 끼어 있다! }
- else:
    B3 Pipe Black Market Caught (1/2)
    After lights-out, residents are caught trading batteries, unlabeled meds, and tucked-away rations behind B3's pipes.
    {policy_strict:Strict rationing has pushed black-market tins to sky-high prices. }
    {flag_thief_spared:In the corner stands the very person you pardoned during the pantry theft! }
}
+ [{lang_ko:거래 주선자를 독대해 출처 추궁|Pull the market broker aside and interrogate their supply}]
    -> market_step2
+ [{lang_ko:물자 전량 압수 및 국유화 (+식량 6 · 불만 +8% · {guard_name} +1)|Confiscate everything immediately (+6 Food · +8% Unrest · {guard_name} +1)}]
    ~ delta_food = 6
    ~ delta_disc = 8
    ~ delta_trust_guard = 1
    -> DONE

= market_step2
{lang_ko:
    암시장 주선자와의 독대 (2/2)
    주선자가 씩 웃으며 속삭인다. "역장님, 외부 터널 상인들과 선이 닿아 있습니다. 눈감아 주시면 수수료로 경유와 부품을 바치죠."
    {has_doctor and trust_doc >= 1:{doc_name}이(가) 약병을 들어 보고 경고했다. "이 치료제, 포자에 오염된 불량품이에요!" }
    {trust_guard <= -1:장부 구석에는 {guard_name}에게 건넨 '야간 셔터 통행료' 기록까지 적혀 있다! }
- else:
    Broker's Offer (2/2)
    The broker grins: "Chief, we have tunnel contacts outside. Look the other way and we'll pay diesel and parts as a cut."
    {has_doctor and trust_doc >= 1:{doc_name} inspects a vial and warns: "These meds are spore-tainted fakes!" }
    {trust_guard <= -1:Their ledger even lists hush payments to {guard_name} for night shutter access! }
}
+ {has_doctor and trust_doc >= 1} [{lang_ko:{doc_name} 감별: 오염 약품 폐기 · 정상 물자만 압수 (+식량 6 · 포자 -3% · {doc_name} +1)|{doc_name} Audit: Burn fake meds & seize rations (+6 Food · -3% Spore · {doc_name} +1)}]
    ~ delta_food = 6
    ~ delta_contam = -3
    ~ delta_trust_doc = 1
    -> DONE
+ {not (has_doctor and trust_doc >= 1)} [{lang_ko:물자 전량 압수 및 폐쇄 (+식량 6 · +치료제 1 · 불만 +6% · 포자 +3%)|Confiscate all stock & shut it down (+6 Food · +1 Meds · +6% Unrest · +3% Spore)}]
    ~ delta_food = 6
    ~ delta_meds = 1
    ~ delta_disc = 6
    ~ delta_contam = 3
    -> DONE
+ [{lang_ko:통행세 징수 및 암시장 묵인 (+부품 1 · +경유 100L · {guard_name} -1 · 외부 거래선)|Tax & formalize backroom market (+1 Part · +100L Fuel · {guard_name} -1)}]
    ~ delta_parts = 1
    ~ delta_fuel = 100
    ~ delta_trust_guard = -1
    ~ set_flag = "black_market"
    -> DONE
+ [{lang_ko:공식 자치 장터로 전환해 투명화 (불만 -8%)|Convert into transparent community barter (-8% Unrest)}]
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
    전임 역장의 비밀 금고 (1/2)
    관제실 바닥 패널 아래에서 전임 역장이 8년 전 봉인해 둔 금고와 녹음테이프가 발견됐다. {water >= 30:바닥에 고인 지하수 때문에 잠금장치가 녹슬어 있다.|금고 옆에는 B3 비상 회로도와 같은 일련번호가 각인돼 있다.}
- else:
    Former Stationmaster's Safe (1/2)
    Under the console floorplate rests a safe sealed eight years ago with a cassette tape. {water >= 30:Seeping groundwater has rusted the dial tight.|Its serial matches B3's emergency circuit schematics.}
}
+ {has_engineer} [{lang_ko:{eng_name}과(와) 함께 회로도 대조 무손실 해독|Decode lock cleanly with {eng_name} using B3 schematics}]
    -> old_sm_tape
+ {not has_engineer} [{lang_ko:망치로 금고 강제 파쇄 (+경유 140L · 포자 +4%)|Smash safe open (+140L Fuel · +4% Spore)}]
    ~ delta_fuel = 140
    ~ delta_contam = 4
    -> old_sm_tape
+ [{lang_ko:불길한 과거는 덮고 재봉인 (불만 -4%)|Leave the past sealed (-4% Unrest)}]
    ~ delta_disc = -4
    -> DONE

= old_sm_tape
{lang_ko:
    8년 전 마지막 녹취 (2/2)
    테이프에서 잡음 너머로 경고음이 울렸다. "521-X는 폐역이 아니라 제0노선 격리 시험장이었다… {line0_anomaly >= 1:자정 화차가 이미 오고 있다면 절대 빈 객실을 열지 마라.}"
    {trust_eng >= 1:{eng_name}이(가) 숨겨 둔 두 번째 테이프까지 꺼내 놓았다. "전임 역장님 마지막 통화요. 역장님께만 맡기겠습니다."}
- else:
    Final Tape From 8 Years Ago (2/2)
    Through tape hiss rings a warning: "521-X wasn't abandoned—it was Line 0's isolation testbed... {line0_anomaly >= 1:If the midnight car is already arriving, never open the empty coach.}"
    {trust_eng >= 1:{eng_name} pulls a second hidden cassette from his jacket: "His final call. You earned the right to hear it."}
}
+ [{lang_ko:진실을 주민들에게 투명 공표 (+부품 2 · 불만 +4% · {eng_name} +1 · 제0노선 +1)|Disclose truth to crew (+2 Parts · +4% Unrest · {eng_name} +1 · Line 0 +1)}]
    ~ delta_parts = 2
    ~ delta_disc = 4
    ~ delta_line0 = 1
    ~ delta_trust_eng = 1
    ~ set_flag = "ghost_note"
    ~ set_flag_2 = "old_truth_public"
    -> DONE
+ [{lang_ko:도면과 미스트만 챙기고 기록은 역장 금고에 은폐 (+부품 1 · +미스트 1 · 불만 -4%)|Keep blueprint & mist, hide tape (+1 Part · +1 Mist · -4% Unrest)}]
    ~ delta_parts = 1
    ~ delta_mist = 1
    ~ delta_disc = -4
    ~ set_flag = "ghost_note"
    -> DONE
+ [{lang_ko:테이프 즉시 폐기 및 설비 부품만 회수 (+부품 2 · {eng_name} -1)|Destroy tape & keep parts only (+2 Parts · {eng_name} -1)}]
    ~ delta_parts = 2
    ~ delta_trust_eng = -1
    -> DONE


=== DECK_MUTINY_WHISPER ===
{lang_ko:
    역내 불만 세력 밀담 포착 (1/2)
    {policy_strict:엄격 배급 통제에 반발한 주민들이 B1 계단 뒤에서 배급 키 탈취를 모의하고 있다!|지친 주민 일부가 B2 뒤편에서 역장의 권한을 문제 삼으며 모의하고 있다.}
    {banish_count >= 2:"다음엔 우리 차례야!" — 거듭된 추방에 공포가 분노로 바뀌었다. }
    {trust_eng <= -2:{eng_name}이(가) 자리를 비운 틈에 B3 밸브 차단 도면까지 누군가 복사해 갔다! }
- else:
    Whispers of Mutiny (1/2)
    {policy_strict:Furious under strict rationing, residents huddle by B1 stairs plotting to seize the pantry keys!|Exhausted residents near the stairwell whisper about replacing your command.}
    {banish_count >= 2:"We're next outside the shutter!"—fear from banishments has turned to fury. }
    {trust_eng <= -2:Someone even copied B3's main valve cutoff diagram while {eng_name} looked away! }
}
+ {has_guard and trust_guard >= 1} [{lang_ko:{guard_name}의 무혈 사전 제압 — 주동자만 단독 분리|{guard_name}'s Bloodless Intercept — isolate ringleaders quietly}]
    -> mutiny_standoff_calm
+ {not (has_guard and trust_guard >= 1)} [{lang_ko:역장이 직접 계단 앞으로 나가 정면 대치|Step into the stairwell and face them head-on}]
    -> mutiny_standoff_hot
+ {food >= 5} [{lang_ko:즉석 특식 배급으로 밀담 자체를 선제 와해 (-식량 5 · 불만 -12%)|Serve emergency feast to defuse plot (-5 Food · -12% Unrest)}]
    ~ delta_food = -5
    ~ delta_disc = -12
    -> DONE

= mutiny_standoff_calm
{lang_ko:
    무혈 대치 마무리 (2/2)
    {guard_name}이(가) 출구를 소리 없이 막아 서자 주동자들이 쇠파이프를 내려놓았다. "유혈 없이 정리했습니다. 처분을 내리십시오, 역장님."
- else:
    Bloodless Standoff (2/2)
    With {guard_name} silently blocking both exits, the plotters drop their pipes. "Contained without blood, Chief. Your orders."
}
+ [{lang_ko:주동자 B1 구금 및 노역 처분 (불만 -8% · +부품 1 · {guard_name} +1)|Detain ringleaders on B1 work shift (-8% Unrest · +1 Part · {guard_name} +1)}]
    ~ delta_disc = -8
    ~ delta_parts = 1
    ~ delta_trust_guard = 1
    -> DONE
+ [{lang_ko:공개 대화로 불만 수용 및 사면 (불만 -10% · {guard_name} -1)|Hold open grievance talk & pardon (-10% Unrest · {guard_name} -1)}]
    ~ delta_disc = -10
    ~ delta_trust_guard = -1
    -> DONE

= mutiny_standoff_hot
{lang_ko:
    계단 앞 정면 대치 (2/2)
    {disc >= 50:군중의 눈빛이 붉게 달아올랐다! "우리도 살 권리가 있어!"|주동자가 배급 장부를 흔들며 외친다. "언제까지 역장 혼자 다 결정합니까?"}
    {trust_guard <= -2:{guard_name}조차 셔터 옆에 기댄 채 차갑게 지켜볼 뿐 움직이지 않는다.}
- else:
    Stairwell Standoff (2/2)
    {disc >= 50:Angry voices surge across the landing: "We're not dying quietly in the dark!"|The ringleader waves the ration ledger: "Why does one person decide who lives?"}
    {trust_guard <= -2:Even {guard_name} leans coldly against the shutter, refusing to step in.}
}
+ {food >= 4} [{lang_ko:비상 식량 4단위 개방 및 공개 타협 (-식량 4 · 불만 -12%)|Open 4 Food & strike public compromise (-4 Food · -12% Unrest)}]
    ~ delta_food = -4
    ~ delta_disc = -12
    -> DONE
+ [{lang_ko:비상 경유 할당 약속과 강경 연설 (+경유 100L · 불만 -4% · {guard_name} +1)|Stern speech & fuel pledge (+100L Fuel · -4% Unrest · {guard_name} +1)}]
    ~ delta_fuel = 100
    ~ delta_disc = -4
    ~ delta_trust_guard = 1
    -> DONE
+ [{lang_ko:역장 권한으로 강제 해산 명령 (불만 +6% · +부품 1 · {guard_name} -1)|Force dispersal by command (+6% Unrest · +1 Part · {guard_name} -1)}]
    ~ delta_disc = 6
    ~ delta_parts = 1
    ~ delta_trust_guard = -1
    -> DONE


=== DECK_COLD_DREAM ===
{lang_ko:
    극한 한파 속 집단 환청
    연이은 저온과 어둠 속에서 여러 주민이 밤마다 터널 너머에서 종소리와 안내방송이 들린다며 불면증을 호소한다.
    {line0_anomaly >= 2:심지어 그 종소리가 자정 화차의 출발음과 똑같다고 증언한다. }
    {contam >= 30:{doc_name}은(는) 높아진 포자 농도({contam}%)가 환각을 부추겼을 가능성을 지적한다. }
    {disc >= 45:누적된 피로와 불만({disc}%) 때문에 대합실의 신경이 극도로 날카롭다. }
- else:
    Sleepless Tunnel Echoes
    Days in freezing gloom wear minds thin. Residents swear they hear chimes and departure calls past midnight.
    {line0_anomaly >= 2:Several swear it is the exact chime of the 00:00 Ghost Train. }
    {contam >= 30:{doc_name} warns elevated spores ({contam}%) may be amplifying the hallucinations. }
    {disc >= 45:With unrest at {disc}%, nerves across B2 are frayed raw. }
}
+ {meds >= 1} [{lang_ko:진정제·비타민 집중 처방 (-치료제 1 · 불만 -12% · {doc_name} +1)|Issue sedatives & vitamins (-1 Meds · -12% Unrest · {doc_name} +1)}]
    ~ delta_meds = -1
    ~ delta_disc = -12
    ~ delta_trust_doc = 1
    -> DONE
+ {has_doctor} [{lang_ko:{doc_name} 주도의 집단 심리 상담 진행 (불만 -8% · {doc_name} +1)|{doc_name}-led group counseling (-8% Unrest · {doc_name} +1)}]
    ~ delta_disc = -8
    ~ delta_trust_doc = 1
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
    [구조기 루트 2단계 — 1/2] 마커스의 조건부 교신
    {flag_met_marcus:송정에서 도운 마커스의 목소리가 121.5MHz 너머로 선명히 터져 나왔다!|극지 C-130 호출 암호 너머로 항공 정비사 마커스가 응답했다.}
    {flag_marcus_courier:앞서 보낸 연락병 덕분에 주파수 오차도 잡혔다. }
    하지만 {guard_name}이(가) 무전기를 노려보며 끼어들었다. "역장님, 배경음의 엔진 소리가 너무 작습니다. 함정이거나 선별 탑승 조건을 걸 겁니다."
- else:
    [Airlift Arc 2/3 — 1/2] Marcus's Conditional Signal
    {flag_met_marcus:Marcus's voice cuts clean through 121.5MHz static!|Aviation mechanic Marcus answers across the polar C-130 band.}
    {flag_marcus_courier:His runner's frequency card locked the signal steady. }
    Yet {guard_name} eyes the radio coldly: "Rotor noise is faint, Chief. Watch for a trap—or selective boarding terms."
}
+ [{lang_ko:{guard_name}의 경고를 참고해 마커스의 숨은 조건 확인|Heed {guard_name} and press Marcus for his real terms}]
    -> airlift_decode_terms
+ [{lang_ko:시간이 없다 — 즉시 암호 동기화 채널 개방 ({guard_name} -1)|No time to doubt—open cipher sync immediately ({guard_name} -1)}]
    ~ delta_trust_guard = -1
    -> airlift_decode_terms

= airlift_decode_terms
{lang_ko:
    [구조기 루트 2단계 — 2/2] 마커스의 청구서
    마커스가 솔직히 털어놓는다. "수송기 정원이 빠듯해. {flag_black_market:게다가 B3 암시장 소문까지 돌던데, }정식으로 전원 탑승 슬롯을 확보하려면 송신 암호 동기화가 필수야."
    {banish_count >= 2:{guard_name}이(가) 낮게 읊조린다. "이미 문 밖으로 내몬 사람들이 있는데, 지상에서도 선별당하면 역이 무너집니다." }
    {flag_airlift_signal:512 김포 활주로까지 선로를 뚫어 두면 착륙 창이 열린다.}
- else:
    [Airlift Arc 2/3 — 2/2] Marcus's Price
    Marcus comes clean: "Cargo seats are tight. {flag_black_market:And word of your B3 black market didn't help. }Lock the transponder cipher if you want every resident manifest-cleared."
    {banish_count >= 2:{guard_name} mutters: "After the banishments we've already made, another selection could tear B2 apart." }
    {flag_airlift_signal:Breach the rail to 512 Gimpo and the landing window opens.}
}
+ {has_engineer} [{lang_ko:{eng_name} 즉시 암호 동기화 (무소모 · {eng_name} +1 · 구조기 최종 해금)|{eng_name} syncs cipher cleanly (Free · {eng_name} +1 · Unlock Airlift)}]
    ~ delta_trust_eng = 1
    ~ set_flag = "airlift_cipher"
    -> DONE
+ {not has_engineer and parts >= 1} [{lang_ko:송신 부품 투입해 코드 해독 (-부품 1 · 구조기 최종 해금)|Wire spare part to decode (-1 Part · Unlock Airlift)}]
    ~ delta_parts = -1
    ~ set_flag = "airlift_cipher"
    -> DONE
+ {not has_engineer and parts < 1 and fuel >= 100} [{lang_ko:발전기 최대 출력 송신 (-경유 100L · 구조기 최종 해금)|Max power broadcast (-100L Fuel · Unlock Airlift)}]
    ~ delta_fuel = -100
    ~ set_flag = "airlift_cipher"
    -> DONE
+ [{lang_ko:선별 구조는 거부 — 암호 폐기 (불만 -3% · {guard_name} +1)|Refuse selective airlift & abort (-3% Unrest · {guard_name} +1)}]
    ~ delta_disc = -3
    ~ delta_trust_guard = delta_trust_guard + 1
    ~ set_flag = "airlift_aborted"
    -> DONE


=== ARC_AIRLIFT_LAUNCH ===
{lang_ko:
    [구조기 루트 최종 — 1/2] 신호탄의 밤
    {flag_opened_512 and flag_airlift_cipher:512 김포공항 83m 승강장이 열렸고, 해독 암호에 응답한 극지 C-130이 화산재 폭풍 위를 선회 중이다! }
    B1 계단 앞에 전 주민이 몰려들었다. {trust_guard <= -1:{guard_name}이(가) 셔터 레버를 붙잡고 멈춰 섰다. "제가 마지막까지 남아 뒤를 막아야 합니까? 믿을 수 있는지 대답하십시오."|{guard_name}이(가) 무전기를 쥐고 섰다. "유도등 점화 순간 외부 약탈단도 몰려듭니다. 전원 탑승까지 제가 후미를 맡겠습니다."}
- else:
    [Airlift Finale — 1/2] Night of Crimson Flares
    {flag_opened_512 and flag_airlift_cipher:512 Gimpo is open and the polar C-130 circles through the ash storm on your locked cipher! }
    Survivors crowd B1's stairs. {trust_guard <= -1:{guard_name} grips the shutter lever: "You expect me to hold the rear alone? Give me a reason to trust this call."|{guard_name} checks his mag: "Flares will draw raiders too. I'll hold the shutter until everyone boards."}
}
+ [{lang_ko:활주로 점화 작전 개시 — 최종 결단|Proceed to runway ignition — final call}]
    -> airlift_launch_final

= airlift_launch_final
{lang_ko:
    [구조기 루트 최종 — 2/2] 김포공항 활주로 착륙 임박!
    마커스가 다급히 외친다. "연료 350L로 활주로 유도등만 밝혀! 3분 안에 전원 태우고 이륙한다!"
- else:
    [Airlift Finale — 2/2] Polar Transport Overhead!
    Marcus shouts through static: "Burn 350L on the runway flares! Three minutes to load every soul and lift off!"
}
+ {fuel >= 350} [{lang_ko:유도등 점화 · 전원 수송기 탑승 (-경유 350L) → 구조기 엔딩|Ignite Runway & Evacuate ALL (-350L Fuel) → Airlift Ending}]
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
    [자치연맹 루트 2단계 — 1/2] 서윤의 공동위원회 제안
    {flag_envoy_visited:앞서 B1 관문을 찾았던 오목교 대표 서윤이 정식 연맹 헌장을 들고 돌아왔다.|오목교 대표 서윤과 인근 역 사절단이 B1 관문 너머로 지하 공화국 수립을 제안해 왔다.}
    {policy_strict:서윤은 무장 호위대를 대동한 채 날카롭게 묻는다. "양화나루의 엄격 통제가 우리 시민에게도 적용되진 않겠죠?"|서윤이 미소 지으며 악수를 청한다. "양화나루의 자치 정신이라면 서울 지하의 수도가 될 자격이 충분합니다."}
- else:
    [Republic Arc 2/3 — 1/2] Seoyun's Confederation Charter
    {flag_envoy_visited:Representative Seoyun returns to B1 carrying the formal Line 5 Confederation Charter.|Representative Seoyun and neighboring delegates propose founding a permanent underground capital.}
    {policy_strict:Flanked by armed escorts, Seoyun asks sharply: "Will your iron rationing rule our people too?"|Seoyun extends a hand warmly: "With Yanghwa's spirit, you can anchor western Seoul underground."}
}
+ [{lang_ko:{eng_name}·{guard_name}과(와) 함께 헌장의 숨은 조항 검토|Review the charter's hidden clauses with {eng_name} and {guard_name}}]
    -> republic_pact_clause

= republic_pact_clause
{lang_ko:
    [자치연맹 루트 2단계 — 2/2] 숨은 청구서 — B3 전력 공유
    {eng_name}이(가) 조항을 짚었다. "결국 우리 B3 발전기와 송전망을 인근 역까지 끌어다 쓰겠다는 거요."
    {flag_thief_spared:게다가 서윤은 이미 양화나루 내부의 불만 세력 동향까지 꿰뚫고 있다. }
    서윤이 차분히 답한다. "대신 모든 거점의 부품과 인력을 합칩니다. 굶주린 고립인가, 연대하는 생존인가 — 선택하십시오."
- else:
    [Republic Arc 2/3 — 2/2] The Hidden Clause — B3 Grid Sharing
    {eng_name} taps paragraph four: "They want our B3 generators feeding neighboring platforms."
    {flag_thief_spared:Worse, Seoyun already knows about the disgruntled factions whispering inside Yanghwa. }
    Seoyun replies calmly: "In exchange, every depot pools parts and hands. Hungry isolation, or shared survival—choose."
}
+ {food >= 6} [{lang_ko:환영 회담 및 대등 연대 서명 (-식량 6 · 불만 -8% · {eng_name} +1 · 건국 해금)|Host summit & sign equal pact (-6 Food · -8% Unrest · {eng_name} +1 · Unlock Republic)}]
    ~ delta_food = -6
    ~ delta_disc = -8
    ~ delta_trust_eng = 1
    ~ set_flag = "republic_pact"
    -> DONE
+ {fuel >= 120} [{lang_ko:합동 송전 시험 경유 지원 (-경유 120L · 불만 -6% · 건국 해금)|Donate grid test diesel (-120L Fuel · -6% Unrest · Unlock Republic)}]
    ~ delta_fuel = -120
    ~ delta_disc = -6
    ~ set_flag = "republic_pact"
    -> DONE
+ [{lang_ko:자치권 양보 거절 — 한강 돌파 유지 (불만 +3% · {guard_name} +1)|Decline charter — stay sovereign (+3% Unrest · {guard_name} +1)}]
    ~ delta_disc = 3
    ~ delta_trust_guard = 1
    ~ set_flag = "republic_aborted"
    -> DONE


=== ARC_REPUBLIC_FOUND ===
{lang_ko:
    [자치연맹 루트 최종 — 1/2] 5호선 지하 의회 소집
    {flag_republic_pact and (flag_opened_512 or flag_opened_526):대형 변전 거점까지 직결된 지금, 오목교·신길·여의도 생존자들이 양화나루 깃발 아래 모였다! }
    {guard_name}이(가) 마지막으로 묻는다. "한강 너머 강북으로 가는 길을 접고, 여기를 새 수도로 못 박는 겁니다. 후회 없으십니까?"
- else:
    [Republic Finale — 1/2] Line 5 Assembly Convenes
    {flag_republic_pact and (flag_opened_512 or flag_opened_526):With a major substation tied in, survivors from Omokgyo, Singil, and Yeouido rally beneath Yanghwa! }
    {guard_name} asks one last time: "We drop the river crossing and make this our permanent capital. No regrets, Chief?"
}
+ [{lang_ko:건국 선포식 단상으로 올라가기|Step onto the platform to address the assembly}]
    -> republic_found_final

= republic_found_final
{lang_ko:
    [자치연맹 루트 최종 — 2/2] 서울 지하 공화국 건국 선포식
    서윤과 {eng_name}이(가) 중앙 중계반 앞에 섰다. 합동 방송망 점등에 설비 부품 2개가 필요하다!
- else:
    [Republic Finale — 2/2] Proclaim the Underground Republic
    Seoyun and {eng_name} stand by the central relay. Spend 2 Parts to light the confederation broadcast!
}
+ {parts >= 2} [{lang_ko:중앙 방송망 점등 · 지하 공화국 건국 (-부품 2) → 건국 엔딩|Found the Line 5 Republic (-2 Parts) → Republic Ending}]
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
    [포자 공생 루트 2단계 — 1/2] 첫 내한성 변이 발견
    {flag_spore_sample and has_doctor:{doc_name}이(가) B2 의무실 유리벽 너머에서 차분히 보고했다. "시료에 노출됐던 환자가 영하의 공기에서도 동상 반응을 보이지 않아요."}
    {flag_cult_tolerated:소문을 들은 포자 교단 주민들이 의무실 문 앞에 모여들었고, }{has_engineer:{eng_name}은(는) "공조기 필터가 통째로 먹힐 거요!"라며 격렬히 반대한다.|정비반 내부에서도 공조기 필터 오염을 우려하는 거센 반발이 터져 나왔다.}
- else:
    [Symbiosis Arc 2/3 — 1/2] The First Cold-Adapted Survivor
    {flag_spore_sample and has_doctor:Behind B2's glass, {doc_name} reports evenly: "A patient exposed to our strain shows zero frostbite response in sub-zero air."}
    {flag_cult_tolerated:Spore cultists gather outside the infirmary door, }{has_engineer:while {eng_name} shouts: "That mold will chew straight through B3's filters!"|and worried voices warn the mold could eat straight through B3's filters!}
}
+ [{lang_ko:B2 공개 공청회 소집 — {doc_name}·{eng_name} 입장 조율|Hold an open B2 hearing between {doc_name} and {eng_name}}]
    -> spore_trial_hearing

= spore_trial_hearing
{lang_ko:
    [포자 공생 루트 2단계 — 2/2] 내한성 면역 혈청 배양
    {contam >= 35:역내 오염도({contam}%)가 높아 공기가 달큰하게 진동한다. }
    {trust_doc >= 1:{doc_name}이(가) 고개를 끄덕였다. "치료제 1단위만 결합하면 희생 없는 완충 혈청을 만들 수 있어요."|{doc_name}이(가) 냉정히 쏘아붙였다. "윤리는 난방이 돌 때나 따지세요. 결단하시죠."}
- else:
    [Symbiosis Arc 2/3 — 2/2] Cold-Adapted Serum Trial
    {contam >= 35:With station spores at {contam}%, the air hums with a sweet fungal chill. }
    {trust_doc >= 1:{doc_name} nods steadily: "Bind one medkit dose and I can buffer a clean serum with zero casualties."|{doc_name} replies coldly: "Ethics are for heated rooms. Make the call."}
}
+ {has_doctor and meds >= 1} [{lang_ko:{doc_name} 주도 정밀 합성 (-치료제 1 · {doc_name} +1 · {eng_name} -1 · 공생 해금)|{doc_name} clean synthesis (-1 Meds · {doc_name} +1 · {eng_name} -1 · Unlock Symbiosis)}]
    ~ delta_meds = -1
    ~ delta_trust_doc = 1
    ~ delta_trust_eng = -1
    ~ set_flag = "spore_serum"
    -> DONE
+ {not has_doctor and meds >= 1} [{lang_ko:약품 투입 강행 합성 (-치료제 1 · 포자 +5% · 공생 해금)|Force synthesis (-1 Meds · +5% Spore · Unlock Symbiosis)}]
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
+ [{lang_ko:위험하다 — 시료 즉시 소각 (포자 -8% · {eng_name} +1 · {doc_name} -1)|Too dangerous — incinerate sample (-8% Spore · {eng_name} +1 · {doc_name} -1)}]
    ~ delta_contam = -8
    ~ delta_trust_eng = 1
    ~ delta_trust_doc = -1
    ~ set_flag = "spore_rejected"
    -> DONE


=== ARC_SPORE_BLOOM_END ===
{lang_ko:
    [포자 공생 루트 최종 — 1/2] 살아 숨 쉬는 콘크리트
    {flag_spore_serum:푸르게 빛나는 균사체 온실이 양화나루 벽면을 감싸며 난방 없이도 온기를 유지하고 있다! }
    {doc_name}이(가) 마지막 주사기를 들어 올렸다. "한 번 접종하면 우린 더 이상 지상 인간으로 돌아갈 수 없습니다. 그래도 이 추위를 끝내시겠습니까?"
- else:
    [Symbiosis Finale — 1/2] Living Concrete
    {flag_spore_serum:Bioluminescent mycelia warm Yanghwa's walls without a single drop of diesel! }
    {doc_name} raises the final syringe: "Once we inoculate everyone, there is no going back to surface humanity. End the freeze anyway?"
}
+ [{lang_ko:최종 접종 여부 결단|Make the final choice on inoculation}]
    -> spore_bloom_final

= spore_bloom_final
{lang_ko:
    [포자 공생 루트 최종 — 2/2] 심부 공생 정착 선언
    치료제 1단위로 최종 안정화를 마치면 영하 60도의 공포는 영원히 끝난다.
- else:
    [Symbiosis Finale — 2/2] Seal the Living Station
    One final medkit dose stabilizes the serum for every resident forever.
}
+ {meds >= 1} [{lang_ko:전원 면역 혈청 접종 · 공생 정착 (-치료제 1) → 공생 엔딩|Inoculate ALL & Settle (-1 Meds) → Symbiosis Ending}]
    ~ delta_meds = -1
    ~ trigger_ending = "SYMBIOSIS"
    -> DONE
+ {meds < 1} [{lang_ko:촉매 약품 부족 (1개 필요) — 배양기 유지 대기 (+포자 3%)|Need 1 Meds — keep incubator running (+3% Spore)}]
    ~ delta_contam = 3
    -> DONE
+ [{lang_ko:중단 — 혈청 소각 후 기존 탈출 계속 (포자 -10%)|Abort & incinerate serum (-10% Spore)}]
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
    {trust_eng >= 1:{eng_name}은(는) 강북 발전소 보일러를 두드리며 "양화나루 펌프만 못하네"라고 껄껄 웃었다. |{eng_name}은(는) 말없이 공구함을 챙겨 강북 정비동으로 흩어졌다. }
    {trust_doc >= 1:{doc_name}은(는) 강북 중앙 의무실에서 양화나루의 방역 기록을 새 표준으로 채택했다. }
    {trust_guard >= 1:{guard_name}은(는) 새 방폭문 앞에서도 묵묵히 당신의 곁을 지켰다. }
    {banish_count == 0:단 한 명도 내쫓지 않은 양화나루의 기록은 긴 겨울의 전설이 됐다.|차가운 생존의 대가로 {banish_count}명이 셔터 밖으로 떠난 기록은 역장의 일지에 조용히 남았다.}
- else:
    Beneath Gangbuk Grid's warm fluorescent lights, all {survivors} survivors shed their coats after {day} grueling days.
    {flag_has_cat:Cheese the tunnel cat purred loudly atop the warm exhaust grate. }
    {flag_saved_captive:The captive you spared once met you at the gate with steaming canned coffee. }
    {flag_helped_locals:Radio greetings from Omokgyo echoed softly across the dispatch speaker. }
    {flag_met_marcus:Marcus from Songjeong shook your hand warmly beside the Gangbuk hangar crew. }
    {trust_eng >= 1:{eng_name} tapped Gangbuk's boiler with a grin: "Still doesn't beat Yanghwa's pumps." |{eng_name} packed his wrench quietly and vanished into the maintenance bays. }
    {trust_doc >= 1:{doc_name} turned Yanghwa's quarantine logs into Gangbuk's new medical protocol. }
    {trust_guard >= 1:{guard_name} stood watch beside the new blast gate, steady at your flank. }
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
    {trust_eng >= 1:{eng_name}이(가) 마지막 셔틀 끝칸에서 엔진음을 지키며 "한 명도 안 빼놓고 데려왔소"라고 외쳤다. }
    {trust_doc >= 1:{doc_name}은(는) 2차 탑승객 전원의 체온을 끝까지 확인한 뒤에야 코트를 벗었다. }
    {trust_guard >= 1:{guard_name}은(는) 44톤 방수문이 다시 닫히기 직전 마지막으로 몸을 실었다. }
    모두를 데려오겠다는 약속을 지킨 역장의 이름이 5호선 새 노선도 맨 위에 새겨졌다.
- else:
    After two harrowing shuttle runs beneath the frozen Han River, all {survivors} survivors crossed Mapo's blast gate on Day {day}.
    {flag_has_cat:Cheese rode shotgun on the final shuttle run, greeting every last passenger. }
    {flag_saved_captive:Old mercies paid forward lit the return route like lanterns in the dark. }
    {flag_helped_locals:Grateful voices from Omokgyo crackled in over the Gangbuk welcome frequency. }
    {flag_met_marcus:Marcus's anti-gel valves kept the second shuttle's hydraulics running in brutal cold. }
    {trust_eng >= 1:{eng_name} rode in the rear cab keeping the engine purring until every last soul crossed. }
    {trust_doc >= 1:{doc_name} checked every returning survivor's pulse before shedding her own coat. }
    {trust_guard >= 1:{guard_name} boarded dead last, just as the 44-ton floodgate sealed behind them. }
    Your vow to leave no one behind now crowns Seoul's reborn Line 5 map.
}
-> DONE


=== EPILOGUE_ESCAPE_EIGHT ===
{lang_ko:
    선발대 8명은 {day}일 만에 강북의 빛에 닿았으나, 닫힌 44톤 방수문 뒤편에 남은 이들의 무전은 곧 눈보라 소리에 묻혔다.
    {flag_has_cat:빈 셔터 안쪽에서 마지막까지 들려온 건 작은 고양이의 울음소리뿐이었다. }
    {policy_strict:엄격 통제 아래 살아남은 이들은 침묵 속에서 서로의 시선을 피했다. }
    {flag_helped_locals:먼 오목교에서조차 서윤의 무전이 멈추며 긴 탄식이 이어졌다. }
    {trust_eng <= -1:{eng_name}은(는) 마지막 무전에서 "결국 배를 버렸군"이라는 짧은 한마디만 남겼다. }
    살아남는다는 것이 언제나 구원을 뜻하지는 않았다.
- else:
    Eight reached Gangbuk's warmth on Day {day}, yet the radio voices left behind the 44-ton gate faded swiftly into static and snow.
    {flag_has_cat:Among the last fading sounds inside Yanghwa was a lone cat meowing by the dark heater. }
    {policy_strict:Hardened by strict rationing, the survivors avoided each other's eyes in heavy silence. }
    {flag_helped_locals:Even Seoyun's radio at Omokgyo fell silent upon hearing Yanghwa's final call. }
    {trust_eng <= -1:{eng_name} left only one terse line on the log: "You abandoned ship after all." }
    Survival did not always feel like salvation.
}
-> DONE


=== EPILOGUE_LINE0_HIDDEN ===
{lang_ko:
    은색 무인 화차의 출입문이 닫히자 -60°C의 한파도, 화산재도, 포자의 냄새도 기적처럼 사라졌다.
    {flag_has_cat:치즈 역시 은색 객실 창가에 얌전히 앉아 떨어지는 흰 눈을 올려다봤다. }
    {flag_ghost_note:당신이 8년 전 써 내려간 필체 그대로, 마지막 송장에 [귀환 완료] 도장이 찍혔다. }
    {flag_line0_key:복제해 둔 접속 키가 창밖의 깨끗한 흰 눈 속에서 조용히 녹아내렸다. }
    {trust_eng >= 1:{eng_name}은(는) 끝까지 고개를 저으면서도 당신 맞은편 좌석에 렌치를 내려놓았다. }
    서울 지하철 어느 공식 지도에도 적히지 않은 제0노선은 {day}일간의 기억과 {survivors}명의 승객을 태우고 영원히 다음 역으로 향한다.
- else:
    As the silver doors sealed shut, the -60°C cold, volcanic ash, and smell of spores vanished like waking from a fever dream.
    {flag_has_cat:Even Cheese sat quietly by the frost-free window watching clean snow drift by. }
    {flag_ghost_note:On the final manifest, stamped in handwriting eight years ahead of its time, appeared two words: RETURN COMPLETE. }
    {flag_line0_key:Your cloned access key dissolved quietly into clean white snow along the glass. }
    {trust_eng >= 1:Shaking his head to the last, {eng_name} still set his wrench down across from you. }
    Unlisted on any Seoul map, Line 0 glides onward through the silent night carrying {survivors} passengers and {day} days of memory.
}
-> DONE


=== EPILOGUE_AIRLIFT ===
{lang_ko:
    김포공항 활주로에 붉은 신호탄이 솟아오르자 거대한 쇄빙 수송기가 화산재 구름을 가르고 내려앉았다.
    {survivors}명의 생존자는 {day}일 만에 지하 어둠을 벗어나 남부 온대 안전 기지로 날아올랐다.
    {flag_met_marcus:마커스는 부조종석에서 활주로 유도등 스위치를 끝까지 지켰다. }
    {trust_guard >= 1:{guard_name}이(가) 화물 램프가 닫히는 순간까지 활주로 외곽을 엄호한 뒤 마지막으로 뛰어올랐다. }
    {flag_has_cat:치즈는 역장의 코트 품 속에서 처음으로 진짜 구름 위를 날았다. }
    한강 하저터널을 열지 않고도 모두를 살려낸 극적인 기적이었다.
- else:
    As crimson flares erupted across Gimpo's runway, a towering ice-breaker transport tore through the ash clouds.
    After {day} days underground, all {survivors} survivors soared toward the southern temperate zone.
    {flag_met_marcus:Marcus held the runway lighting controls steady until the very last passenger boarded. }
    {trust_guard >= 1:{guard_name} held the perimeter until the cargo ramp rose, leaping aboard dead last. }
    {flag_has_cat:Tucked warm inside your coat, Cheese flew above the clouds for the first time. }
    No floodgate breached — yet every soul escaped alive.
}
-> DONE


=== EPILOGUE_REPUBLIC ===
{lang_ko:
    양화나루 521-X의 중앙 방송망이 켜지자 오목교의 서윤과 신길, 여의도의 지하 거점들이 동시에 응답했다.
    {day}일간의 시련 끝에 {survivors}명의 시민들은 강북으로 도망치는 대신 서부 서울 지하에 불을 밝혔다.
    {trust_eng >= 1:{eng_name}은(는) 5호선 통합 송전청의 첫 초대 설비국장으로 취임했다. }
    {flag_saved_captive:당신이 풀어주었던 포로는 새 자치연맹의 첫 평화 교섭관이 됐다. }
    {flag_has_cat:치즈는 지하 공화국 공식 1호 마스코트로 노선도 한가운데 새겨졌다. }
    훗날 지상 눈보라가 멎었을 때, 사람들은 서울이 지하에서 다시 태어났다고 기억했다.
- else:
    When Yanghwa's central broadcast flickered green, Seoyun at Omokgyo, Singil, and Yeouido answered in unison.
    After {day} grueling days, {survivors} citizens chose not to flee, relighting western Seoul from beneath the frost.
    {trust_eng >= 1:{eng_name} became the Confederation's founding Chief Grid Engineer across Line 5. }
    {flag_saved_captive:The captive you once spared became the new Confederation's first envoy. }
    {flag_has_cat:Cheese was immortalized as the Republic's official mascot right beside the seal. }
    When the blizzard finally broke years later, history remembered Seoul as reborn underground.
}
-> DONE


=== EPILOGUE_SYMBIOSIS ===
{lang_ko:
    면역 혈청이 효력을 발휘하자 영하 60도의 공포는 더 이상 양화나루의 적이 아니었다.
    발광 균사체가 벽면을 감싼 온실 아래, {survivors}명은 {day}일 만에 경유와 난방 걱정 없이 숨을 쉬기 시작했다.
    {trust_doc >= 1:{doc_name}은(는) 푸른 빛 아래 새 호흡 기록을 적으며 처음으로 희미하게 미소 지었다. }
    {flag_has_cat:푸른 포자 불빛 아래서 치즈도 고른 숨을 내쉬며 평온히 잠들었다. }
    강북도, 지상도 아닌 깊은 어둠 속에서 인류는 전혀 다른 계절을 열었다.
- else:
    Once the symbiotic serum took hold, the -60°C freeze lost its grip over Yanghwa forever.
    Beneath softly glowing mycelial arches, all {survivors} survivors breathed warm air after {day} days without burning a drop of diesel.
    {trust_doc >= 1:Beneath the blue glow, {doc_name} logged the first stable vitals and finally allowed herself a quiet smile. }
    {flag_has_cat:Even Cheese slumbered peacefully under the gentle blue light of the living tunnel. }
    Neither Gangbuk nor the ash-choked sky claimed them — deep below, humanity began a strange new season.
}
-> DONE
