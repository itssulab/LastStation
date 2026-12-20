// LAST STATION -60C : Station Narrative Interludes, Opening & Dynamic Epilogues (Ink)
// Auto-compiled by ink-unity-integration into an InkFile asset in Resources/Ink/

// Context variables injected by C# before knot entry
VAR lang_ko = true
VAR day = 1
VAR survivors = 1
VAR fuel = 3000
VAR food = 32
VAR banish_count = 0
VAR line0_anomaly = 0
VAR policy_strict = false
VAR policy_open = false
VAR flag_saved_captive = false
VAR flag_helped_locals = false
VAR flag_ghost_note = false
VAR flag_line0_key = false
VAR flag_met_marcus = false

// Outcome variables read by C# when interactive story ends
VAR delta_fuel = 0
VAR delta_parts = 0
VAR delta_food = 0
VAR delta_meds = 0
VAR delta_mist = 0
VAR delta_contam = 0
VAR delta_disc = 0
VAR delta_line0 = 0
VAR set_flag = ""

-> OPENING_INTRO

=== OPENING_INTRO ===
{lang_ko:
    제521-X 양화나루역 — 영하 60°C 대정전 D-DAY
    화산재가 서울의 하늘을 덮은 지 이레째. 지상 기온이 급락하고 5호선 본선 송전망이 차례로 꺼졌다. 지하 4층 비상 발전기 하나만이 521-X 양화나루를 지키고 있다.
- else:
    Station 521-X Yanghwa — Blackout D-DAY
    Seven days since volcanic ash blotted out Seoul's sky. Surface temperatures plunged as Line 5 substations went dark. Only one B4 diesel generator keeps Yanghwa alive.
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
+ [{lang_ko:SCADA 환기 필터 예열 및 역내 안정화 (포자 -5% · 불만 -4%)|Pre-heat SCADA filters & calm deck (-5% Spore · -4% Disc)}]
    ~ delta_contam = -5
    ~ delta_disc = -4
    ~ set_flag = "opening_seen"
    {lang_ko:
        공조 덕트를 예열하고 대피 안내 방송을 송출해 지하 역사 공기를 안정화했다.
    - else:
        Warmed the HVAC scrubbers and looped calming announcements through every floor.
    }
    -> DONE


=== INTERLUDE_DAY3_FREEZE ===
{lang_ko:
    Day 3 — 첫 번째 심층 한파 (-21°C)
    새벽녘 벽면 콘크리트 이음새에서 쩌적거리는 결빙음이 울렸다. B2 대피 구역에 모인 주민들이 얇은 담요를 여미며 불안하게 천장을 올려다본다.
- else:
    Day 3 — First Deep Freeze (-21C)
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
+ {fuel >= 120} [{lang_ko:임시 보조 난방 가동 (-경유 120L · 불만 -10%)|Run temporary auxiliary heaters (-120L Fuel · -10% Disc)}]
    ~ delta_fuel = -120
    ~ delta_disc = -10
    ~ set_flag = "interlude_day3"
    {lang_ko:
        B2 공기 중의 성에가 서서히 걷히자 웅성거리던 주민들이 안도하며 휴식을 취했다.
    - else:
        Frost faded along the B2 bunks. Murmurs gave way to quiet, grateful rest.
    }
    -> DONE
+ {food >= 4} [{lang_ko:따뜻한 야간 특식 배급 (-식량 4 · 불만 -8%)|Serve warm midnight soup ration (-4 Food · -8% Disc)}]
    ~ delta_food = -4
    ~ delta_disc = -8
    ~ set_flag = "interlude_day3"
    {lang_ko:
        작은 컵에 담긴 따뜻한 국물이 추위를 녹였다. 역장의 판단에 대한 신뢰가 높아졌다.
    - else:
        A single warm mug of broth pushed back the dread. Trust in your deck grew stronger.
    }
    -> DONE
+ [{lang_ko:절약 통제 연설 및 예비 배선 정비 (+부품 1 · 불만 +3%)|Strict rationing speech & salvage wiring (+1 Part · +3% Disc)}]
    ~ delta_parts = 1
    ~ delta_disc = 3
    ~ set_flag = "interlude_day3"
    {lang_ko:
        냉정한 현실을 알리고 유휴 배선을 회수했다. 불만은 남았지만 설비 여유가 생겼다.
    - else:
        Gave a blunt reality check and salvaged idle cable. Tensions rose, but parts grew.
    }
    -> DONE


=== INTERLUDE_DAY10_MIDPOINT ===
{lang_ko:
    Day 10 — 생존자 총회와 중반 점검
    {flag_helped_locals:오목교 지하상가 주민들과 나눈 온기가 무전망을 타고 양화나루의 평판을 지켰다. }
    {banish_count >= 2:하지만 거듭된 추방 기록 탓에 주민들의 시선에는 경계심이 짙다. }
    {policy_strict:엄격 배급 통제 아래 역사는 군기 있게 돌아가고 있으나 피로가 쌓여 간다. }
    {policy_open:개방 구호 체제 덕분에 공동체 의식은 강하지만 식량 소모가 만만치 않다. }
    현재 생존자 {survivors}명이 B2 대합실에 모여 앞으로의 돌파 전략을 묻고 있다.
- else:
    Day 10 — Midpoint Survivor Assembly
    {flag_helped_locals:Word of your diesel charity at Omokgyo spread along the rails. }
    {banish_count >= 2:Yet repeated banishments have left uneasy stares across the deck. }
    {policy_strict:Strict rationing keeps Yanghwa disciplined, though exhaustion weighs heavy. }
    {policy_open:Open rationing keeps morale warm, though pantry stocks run lean. }
    All {survivors} survivors gather on B2 asking how Yanghwa will break through.
}
+ [{lang_ko:중반 비상 운영 안건 표결 진행|Open midpoint strategy vote}]
    -> day10_choice

= day10_choice
{lang_ko:
    중반 돌파 우선 과제
    한강 하저터널 마포역 돌파까지 갈 길이 멀다. 총회에서 승인할 특별 조치를 결정하라.
- else:
    Midpoint Priority Directive
    The 44t Han River floodgate still stands ahead. Pick one special assembly directive.
}
+ [{lang_ko:대합실 폐철재 공동 분해 작업 (+부품 2 · 불만 -4%)|Community scrap salvage drive (+2 Parts · -4% Disc)}]
    ~ delta_parts = 2
    ~ delta_disc = -4
    ~ set_flag = "interlude_day10"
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
    ~ set_flag = "interlude_day10"
    {lang_ko:
        인근 역 생존자와 야간 드롭으로 식량과 방역 미스트를 맞교환했다.
    - else:
        Swapped diesel with a neighboring station runner for fresh rations and Mist.
    }
    -> DONE
+ [{lang_ko:보존 연료 강제 개봉 및 비상 할당 (+경유 180L · 불만 +6%)|Crack sealed emergency drum (+180L Fuel · +6% Disc)}]
    ~ delta_fuel = 180
    ~ delta_disc = 6
    ~ set_flag = "interlude_day10"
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
    ~ set_flag = "interlude_line0_truth"
    {lang_ko:
        신호기를 개방 상태로 유지했다. 10일 차 이후 자정 화차가 특별한 탑승 신호를 보낼 것이다.
    - else:
        Left the transponder active. After Day 10, the midnight train may answer your call.
    }
    -> DONE
+ [{lang_ko:도면만 백업하고 릴레이 부품 회수 (+부품 1 · 불만 -4%)|Archive schematic & salvage relay (+1 Part · -4% Disc)}]
    ~ delta_parts = 1
    ~ delta_disc = -4
    ~ set_flag = "interlude_line0_truth"
    {lang_ko:
        기록을 안전하게 보관하고 불필요한 설비를 정비 부품으로 돌렸다.
    - else:
        Backed up the schematic calmly and converted spare relays into 1 Part.
    }
    -> DONE
+ [{lang_ko:경보 로그를 삭제해 주민 동요 차단 (불만 -6%)|Purge alarm log to calm crew (-6% Disc)}]
    ~ delta_disc = -6
    ~ set_flag = "interlude_line0_truth"
    {lang_ko:
        SCADA 경고등을 끄고 정상 운행 안내를 내보내 대피민들의 공포를 가라앉혔다.
    - else:
        Silenced the eerie alert and steadied nerves across B2.
    }
    -> DONE


=== EPILOGUE_ESCAPE_ALL ===
{lang_ko:
    강북 통합 전력망의 따뜻한 형광등 아래 {survivors}명의 생존자가 {day}일 만에 처음 코트를 벗었다.
    {flag_saved_captive:신길에서 중재했던 포로가 먼저 다가와 따뜻한 커피 캔을 건넸다. }
    {flag_helped_locals:오목교 주민들이 보낸 무전 인사가 관제실 스피커에 잔잔히 울려 퍼졌다. }
    {flag_met_marcus:송정에서 도운 정비사 마커스가 강북 정비창의 수석 엔지니어로 당신의 손을 굳게 잡았다. }
    {banish_count == 0:단 한 명도 내쫓지 않은 양화나루의 기록은 긴 겨울의 전설이 됐다.|차가운 생존의 대가로 {banish_count}명이 셔터 밖으로 떠난 기록은 역장의 일지에 조용히 남았다.}
- else:
    Beneath Gangbuk Grid's warm fluorescent lights, all {survivors} survivors shed their coats after {day} grueling days.
    {flag_saved_captive:The captive you spared once met you at the gate with steaming canned coffee. }
    {flag_helped_locals:Radio greetings from Omokgyo echoed softly across the dispatch speaker. }
    {flag_met_marcus:Marcus from Songjeong shook your hand warmly beside the Gangbuk hangar crew. }
    {banish_count == 0:Not a single soul was cast out — Yanghwa became a legend of the long freeze.|The ledger quietly remembers the {banish_count} banished at the shutter to keep the rest alive.}
}
-> DONE


=== EPILOGUE_ESCAPE_TRUE ===
{lang_ko:
    두 차례의 목숨 건 하저터널 왕복 끝에 {survivors}명 전원이 {day}일 만에 마포 방폭문을 넘었다.
    {flag_saved_captive:선발대가 돌아오는 길목마다 과거 양화나루가 베풀었던 호의가 횃불처럼 길을 밝혔다. }
    {flag_helped_locals:오목교에서 보낸 감사의 무전이 끝없는 폭설을 뚫고 합류 방송에 실렸다. }
    {flag_met_marcus:마커스가 개조해 준 제빙 밸브 덕분에 2차 셔틀의 유압 장치는 끝까지 얼지 않았다. }
    모두를 데려오겠다는 약속을 지킨 역장의 이름이 5호선 새 노선도 맨 위에 새겨졌다.
- else:
    After two harrowing shuttle runs beneath the frozen Han River, all {survivors} survivors crossed Mapo's blast gate on Day {day}.
    {flag_saved_captive:Old mercies paid forward lit the return route like lanterns in the dark. }
    {flag_helped_locals:Grateful voices from Omokgyo crackled in over the Gangbuk welcome frequency. }
    {flag_met_marcus:Marcus's anti-gel valves kept the second shuttle's hydraulics running in brutal cold. }
    Your vow to leave no one behind now crowns Seoul's reborn Line 5 map.
}
-> DONE


=== EPILOGUE_ESCAPE_EIGHT ===
{lang_ko:
    선발대 8명은 {day}일 만에 강북의 빛에 닿았으나, 닫힌 44톤 방수문 뒤편에 남은 이들의 무전은 곧 눈보라 소리에 묻혔다.
    {policy_strict:엄격 통제 아래 살아남은 이들은 침묵 속에서 서로의 시선을 피했다. }
    {flag_helped_locals:먼 오목교에서조차 양화나루의 마지막 결정을 두고 긴 탄식이 이어졌다. }
    살아남는다는 것이 언제나 구원을 뜻하지는 않았다.
- else:
    Eight reached Gangbuk's warmth on Day {day}, yet the radio voices left behind the 44-ton gate faded swiftly into static and snow.
    {policy_strict:Hardened by strict rationing, the survivors avoided each other's eyes in heavy silence. }
    {flag_helped_locals:Even distant Omokgyo went quiet upon hearing Yanghwa's final call. }
    Survival did not always feel like salvation.
}
-> DONE


=== EPILOGUE_LINE0_HIDDEN ===
{lang_ko:
    은색 무인 화차의 출입문이 닫히자 -60°C의 한파도, 화산재도, 포자의 냄새도 기적처럼 사라졌다.
    {flag_ghost_note:당신이 8년 전 써 내려간 필체 그대로, 마지막 송장에 [귀환 완료] 도장이 찍혔다. }
    {flag_line0_key:복제해 둔 접속 키가 창밖의 깨끗한 흰 눈 속에서 조용히 녹아내렸다. }
    서울 지하철 어느 공식 지도에도 적히지 않은 제0노선은 {day}일간의 기억과 {survivors}명의 승객을 태우고 영원히 다음 역으로 향한다.
- else:
    As the silver doors sealed shut, the -60C cold, volcanic ash, and smell of spores vanished like waking from a fever dream.
    {flag_ghost_note:On the final manifest, stamped in handwriting eight years ahead of its time, appeared two words: RETURN COMPLETE. }
    {flag_line0_key:Your cloned access key dissolved quietly into clean white snow along the glass. }
    Unlisted on any Seoul map, Line 0 glides onward through the silent night carrying {survivors} passengers and {day} days of memory.
}
-> DONE
