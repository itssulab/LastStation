# LastStation (-60°C) — AGY 실행 지시서 Part 2 (작업 3 · 작업 5)

> **대상 에이전트**: `agy` (로컬 Unity 프로젝트 작업 에이전트)
> **선행 문서**: `/AGY_WORK_ORDER.md` (PR 1~3: 작업 2 버그 감사, 작업 4 난이도/칩, 작업 1 Ink·라디오·제0노선 엔딩)
> **범위**:
> - **PR 4 · [작업 3]** 스팀 글로벌 출시 대비 한/영 번역 일괄 검수 (SCADA 관제 터미널 톤 통일 + 누락/직역/포맷 버그 수정)
> - **PR 5 · [작업 5-A]** Step 4 오디오 시스템(`AudioManager.cs`) 구축 및 Kenney CC0 무료팩 SFX 매칭
> - **자료 5-B** Steam 상점 페이지 소개글 (한국어 / English + BBCode + 태그)
> - **자료 5-C** `UITheme.cs` 5대 시그널 컬러 기반 캡슐 아트 · 캐릭터 스프라이트 · B1~B4 단면도 아트 프롬프트

---

## 0. 권장 커밋 / PR 순서 (Part 2)

1. **PR 4 (`feat/lqa-scada-en`)**: 작업 3 — 영문 용어집 통일, C# enum 생출력/기호 버그 수정, `Stations.csv` · `Chips.csv` · `TunnelEvents.ink` · C# UI/시스템 영문 일괄 교정
2. **PR 5 (`feat/audio-sfx-kenney`)**: 작업 5-A — `AudioManager.cs` 추가, 28개 SFX + 3개 환경음 + 3개 BGM 트리거 연동, 슬라이더 쿨다운 및 볼륨 믹서 설정
3. *(문서/에셋 작업)* 자료 5-B(Steamworks 스토어 입력) · 자료 5-C(아트 생성 및 `ProceduralSprites.cs` 교체용 PNG 임포트)

---

## 1. [작업 3] 한/영 번역 일괄 검수 (Steam Global LQA)

### 1-1. 영문 톤 & 마스터 용어집 (SCADA Control Terminal Tone)
모든 영문 텍스트는 **냉정하고 간결한 지하철 관제 터미널(SCADA) + 생존 군용 무전** 톤으로 통일한다.

| 한국어 원문 | 기존 혼용 표기 (금지) | 확정 영문 (장문 / UI 단축) | 비고 |
| :--- | :--- | :--- | :--- |
| 경유 | Fuel / Diesel / L Fuel | **Diesel** / **Fuel** (HUD 숫자 옆 `3,000L`) | 내러티브·거래는 `Diesel`, HUD 라벨은 `Fuel` 통일 |
| 식량 | Food / Rations | **Rations** (서사) / **Food** (HUD) | 수치 표기는 `Food` 유지 |
| 항진균제 | Meds / Antifungals / antifungal vials | **Antifungals** / **Meds** (HUD) | 복수형 일관화 (`-1 Med` / `+2 Meds`) |
| 제독 미스트 | Mist / neutralizing mist / sterilizing mist | **Decon Mist** / **Mist** (HUD) | HUD·버튼은 `Mist`, 본문은 `Decon Mist` |
| 설비 부품 | Parts / Equipment Parts / 4P | **Parts** (`1 Part`, `4 Parts`, 단축 `4 Pt`) | `4P`는 4-Player로 오인되므로 `4 Pt`로 교체 |
| 불만도 | Discontent / Disc / Station Discontent | **Unrest** (전역 통일) | 6글자라 약어(`Disc`) 불필요. `Disc` 전면 제거 |
| 방폭셔터 | Blast Door / Door / blast shutter | **Blast Shutter** / **Shutter** | B1 물리 구조 명칭 통일 |
| 음압 격리 병상 | Quarantine Bed / observation bed | **Isolation Bed** / **Iso-Bed** | B2 의무실 용어 통일 |
| 약탈단 | Raiders / Scavengers / looters | **Raiders** (적대 세력) | 우호 교역단은 `Salvage Caravan`으로 구분 |
| 제0노선 | Line 0 Ghost Train / ghost train | **Line 0** / **00:00 Ghost Train** | SCADA 로그는 `UNLISTED LINE-0` |
| 온도 표기 | `-60C`, `36.5C`, `38.3C`, `-75C` | **`-60°C`**, **`36.5°C`**, **`38.3°C`**, **`-75°C`** | 영문 전체에 `°` 기호 복구 (`Galmuri11`/`D2Coding` 지원 확인) |

---

### 1-2. 코드 레벨 로컬라이징 버그 4건 (필수 수정)

1. **`Assets/Scripts/UI/PrototypeUIController.cs:538` — `CrisisType` Enum 생출력 버그**
   - **현재**: `(s.activeCrisis != CrisisType.None ? $"  [{s.activeCrisis}]" : "")`
   - **문제**: 한국어/영어 모두 `[ExtremeCold75]`, `[GroundwaterSurge]`, `[HeavyRaiderWave]`가 그대로 노출됨.
   - **수정**: `FacilitySystem.GetCrisisLabel(CrisisType c)` 헬퍼 추가:
     - `ExtremeCold75` → KO `"극한 한파 -75°C"` / EN `"POLAR VORTEX -75°C"`
     - `GroundwaterSurge` → KO `"지하수 역류"` / EN `"GROUNDWATER SURGE"`
     - `HeavyRaiderWave` → KO `"대규모 약탈단"` / EN `"HEAVY RAIDER WAVE"`

2. **역할명 Enum 생출력 통일 (`FacilitySystem.GetRoleName` 사용)**
   - **대상**:
     - `Assets/Scripts/Systems/QuarantineSystem.cs:79, 389, 394`
     - `Assets/Scripts/UI/PrototypeUIController.RouteMap.cs:445`
     - `Assets/Scripts/Systems/ExpeditionSystem.cs:489, 688`
   - **수정**: `{suspect.role}`, `{c.leadRole}`, `{rt.trappedSpecialist}` 대신 `FacilitySystem.GetRoleName(...)` 호출.

3. **단수/복수 및 단위 기호 정리**
   - `4P` / `{dCost}P` / `{pCost}P` / `{mCost}P` (`PrototypeUIController.cs:597, 681, 719, 744`, `PrototypeUIController.Modals.cs:199`, `PrototypeUIController.RouteMap.cs:451`) → `{cost} Pt`로 통일.
   - `8p / Range 3` (`PrototypeUIController.cs:714`) → `Cap 8 / Range 3`.
   - `-{workerSavePct:0}%F · +{workerDefBonus}D · +{workerFoodProd}Food/d` (`PrototypeUIController.cs:635`) → `-{workerSavePct:0}% Fuel · +{workerDefBonus} Def · +{workerFoodProd} Food/d`.
   - `°C` 누락 9곳 일괄 보정 (`PrototypeUIController.cs:537`, `QuarantineSystem.cs:54, 232, 297, 472, 474, 475, 480, 481`, `MidnightTrainSystem.cs:311`, `FacilitySystem.cs:632`).

4. **SCADA / 라디오 로그 언어 전환 시 과거 로그 혼용 방지 (권장 개선)**
   - **현재**: `FacilitySystem.AddScadaLog(s, Loc.T(ko, en))`가 단일 언어 문자열만 저장하므로 플레이 중 `KO ↔ EN` 전환 시 이전 로그가 구 언어로 남음.
   - **개선안**: `GameState.scadaLogs`를 유지하되 새 오버로드 `AddScadaLog(s, ko, en)`를 도입해 `List<LocalizedLogEntry>`(또는 `ko|en` 저장)로 리팩토링하거나, 최소한 PR 4 범위에서 신규 엔딩/라디오 로그부터 이중 언어 필드를 지원하도록 설계.

---

### 1-3. `Assets/DataSheets/Stations.csv` 영문 교정표

| Id | 기존 `ShortEn` / `NameEn` | 교정 `ShortEn` / `NameEn` |
| :--- | :--- | :--- |
| `512` | `Gimpo 83m` / `512 Gimpo 83m (Grid)` | `Gimpo 83m` / `512 Gimpo Airport (83m Grid)` |
| `514` | `Magok Hub` / `514 Magok Logistics` | `Magok Hub` / `514 Magok Logistics Hub` |
| `515` | `Balsan Med` / `515 Balsan Medical` | `Balsan Med` / `515 Balsan Medical (B6)` |
| `518` | `Kkachisan` / `518 Kkachisan (Branch)` | `Kkachisan` / `518 Kkachisan (Depot Jct)` |
| `234-3` | `Sinjeong` / `234-3 Sinjeong Depot` | `Depot 234-3` / `234-3 Sinjeong Rail Depot` |
| `521-X` | `Yanghwa★` / `521-X Yanghwa (Home Base)` | `Yanghwa★` / `521-X Yanghwa (Command)` |
| `522` | `Yangpyeong` / `522 Yangpyeong` | `Yangpyeong` / `522 Yangpyeong (Stream)` |
| `524` | `YDP Mkt*` / `524 YDP Market (Ghost)` | `YDP Mkt*` / `524 YDP Market (Ghost Platform)` |
| `526` | `Yeouido` / `526 Yeouido IFC (Grid)` | `Yeouido` / `526 Yeouido IFC (Grid)` *(유지)* |
| `527` | `Yeouinaru` / `527 Yeouinaru (44t Gate)` | `Yeouinaru` / `527 Yeouinaru (44t Floodgate)` |
| `528` | `Mapo[EXIT]` / `528 Mapo [ESCAPE GOAL]` | `Mapo [EXIT]` / `528 Mapo [HAN RIVER EXIT]` |

> 참고: 기존 `234-3`과 `519`의 `ShortEn`이 둘 다 `Sinjeong`으로 중복되어 노선도에서 혼동 발생 → `234-3`을 `Depot 234-3`으로 분리!

---

### 1-4. `Assets/DataSheets/Chips.csv` 영문 교정표 (기존 4종)

| Id | 기존 `NameEn` / `DescEn` | 교정 `NameEn` / `DescEn` |
| :--- | :--- | :--- |
| `CHIP_NIGHT_ECO` | `Night Waste-Heat Chip` / `Reduces heating power demand by 20% permanently.` | `Waste-Heat Recovery Chip` / `Permanently cuts B3 heating load by 20%.` |
| `CHIP_EXTRA_BED` | `Negative-Pressure Tent Chip` / `+1 Infirmary quarantine bed capacity at B2.` | `Neg-Pressure Isolation Chip` / `+1 B2 Infirmary isolation bed capacity.` |
| `CHIP_FAST_RAIL` | `Express Rail Override Chip` / `Cuts opened-segment transit diesel cost from 22L to 14L.` | `Express Track Override Chip` / `Cuts cleared-track transit fuel from 22L to 14L per segment.` |
| `CHIP_STRICT_GATE` | `High-Voltage Gate Chip` / `+20 B1 raid defense and +2 extra daily spore purge.` | `High-Voltage Turnstile Chip` / `+20 B1 defense and +2% extra nightly spore purge.` |

---

### 1-5. `Assets/Resources/Ink/TunnelEvents.ink` 기존 8종 영문 리라이트

| Knot | 기존 영문 (직역/어색함) | 교정 영문 (SCADA·포스트 아포칼립스 톤) |
| :--- | :--- | :--- |
| `EVT_H2S` 본문 | `The rotten-egg odor vanished abruptly — H2S has numbed your nose near explosive LEL levels. A faint emergency lamp blinks inside a wall valve room.` | `The sulfur stench cuts out dead—H2S saturation has paralyzed your olfactory nerves near explosive LEL. An amber beacon pulses inside a recessed valve bay.` |
| `EVT_H2S` 강행 | `Push: Kill lights and floor it (High loot · Blast/injury risk)` | `Push: Blackout run at full throttle (High haul · Ignition/injury risk)` |
| `EVT_H2S` 실패 | `A rail spark ignited the gas pocket! Blast wave threw the crew and stirred thick spores.` | `Wheel-rail spark ignited the pocket! The concussive blast floored the crew and kicked up dense spores.` |
| `h2s_valve_room` | `Secured 1 Equipment Part cleanly without risking exposure.` | `Extracted 1 Equipment Part cleanly with zero bio-exposure.` |
| `EVT_RATS` 본문 | `Thermal scopes pick up dozens of heat signatures across the flooded rail. Behind the swarm lies a derailed car packed with ration crates.` | `FLIR detects dozens of erratic heat signatures swarming the flooded ballast. Beyond them sits a derailed coach stacked with ration crates.` |
| `EVT_RATS` 강행 | `Push: Ram straight through (+2 Parts · Scratch/injury risk)` | `Push: Strobe headlights & ram through (+2 Parts · Bite/exposure risk)` |
| `EVT_AMBUSH` 본문 | `Armed scavengers dragged a bogie across the track and demand a diesel toll.` | `Armed raiders dragged a stripped bogie across the rails, demanding a diesel toll.` |
| `ambush_aftermath` | `Beside the fleeing raiders' supply cart sits a tied-up captive waving weakly.` | `Beside the raiders' abandoned handcart, a bound civilian waves weakly in the headlamp glare.` |
| `ambush_aftermath` 선택 | `Free the captive with rations (-6% Station Discontent)` | `Cut the captive loose with rations (-6% Unrest)` |
| `EVT_SHELTER` 본문 | `Behind a caved-in station office lie emergency diesel drums and relief crates under a cracked ceiling.` | `Past a collapsed stationmaster's office sit emergency diesel drums and relief pallets beneath a stress-fractured slab.` |
| `EVT_SURGE` 본문 | `Side-wall drain pipes burst after a tremor, flooding the rail bed rapidly.` | `An aftershock sheared the wall weep-pipes—black groundwater is surging across the track bed.` |
| `EVT_GHOST10` 본문 | `An old supply cache sits inside a forgotten transfer shaft thick with spores. The wall bears a faded stencil: LINE 0 — DO NOT ENTER.` | `Behind a half-jammed fire shutter lies an unmapped transfer shaft heavy with spores. Stenciled across the concrete: LINE 0 — DO NOT ENTER.` |
| `ghost_vault` | `A dust-free silver cargo box sits inside, tagged with the exact barcode seen on the 00:00 ghost train.` | `A spotless silver cargo case rests on the platform—bearing the exact barcode from the 00:00 Ghost Train's manifests.` |
| `EVT_MEDICAL_VAULT` 본문 | `The hospital sub-basement pharmacy door clings to its last 2% battery charge.` | `The hospital B6 cryo-pharmacy airlock flickers on 2% backup battery—one dead cell away from permanent lockdown.` |
| `EVT_LINE0_ECHO` 본문 | `The unmistakable rumble of the 00:00 ghost train echoes down the empty bore. A warm metal container sits beside fresh rail marks.` | `Steel-wheel resonance from the 00:00 Ghost Train reverberates through the empty bore. Beside fresh rail scoring sits a warm alloy container.` |
| `EVT_LINE0_ECHO` 결과 | `Inside sit frost-free diesel drums and parts. The manifest is addressed directly to: Stationmaster, Yanghwa.` | `Inside sit frost-free diesel drums and mint relays. The shipping tag reads: ATTN — STATIONMASTER, 521-X YANGHWA.` |

---

### 1-6. C# 시스템·UI 주요 영문 문구 교정표

| 파일 & 위치 | 기존 영문 | 교정 영문 |
| :--- | :--- | :--- |
| `GameManager.cs:134` | `[SCADA Boot] 521-X Yanghwa emergency generator online. Reserve: 3,000L.` | `[SCADA BOOT] 521-X Yanghwa auxiliary generator online. Diesel reserve: 3,000L.` |
| `GameManager.cs:138` | `[Radio] National grid down. Scout Line 5 tracks for diesel and equipment parts.` | `[SHORTWAVE] National grid collapse confirmed. Push down Line 5 to salvage diesel and parts.` |
| `FacilitySystem.cs:300` | `[BLACKOUT 1/2] Diesel short! Emergency battery active — secure fuel by tomorrow!` | `[BLACKOUT 1/2] Diesel depleted. Running on backup cells—secure fuel before next nightfall or freeze.` |
| `FacilitySystem.cs:314` | `[B2 Upkeep] Base workers stretched rations & hydroponics: +X Food.` | `[B2 UPKEEP] Active crew tended hydroponics & ration prep: +X Food.` |
| `FacilitySystem.cs:330` | `[ALERT] Food exhausted! Discontent surging (+24%)` | `[ALERT] Rations exhausted—Unrest spiking (+24%).` |
| `FacilitySystem.cs:405` | `[Infirmary] Active Doctor nursed X back to health without Meds!` | `[INFIRMARY] Attending Doctor stabilized X—full recovery achieved (0 Meds).` |
| `FacilitySystem.cs:442` | `[Night Ops] Fuel -XL, Food -Y. Water A% / Spore B% / Disc C%.` | `[NIGHT LOG] Fuel -XL, Food -Y | Water A% · Spore B% · Unrest C%.` |
| `FacilitySystem.cs:630-656` | `SPORE WIPEOUT — BIO-CONTAINMENT LOST` / `RIOT — STATIONMASTER OVERTHROWN` | `BIO-CONTAINMENT FAILURE — STATION OVERRUN` / `MUTINY — CONTROL DECK BREACHED` |
| `QuarantineSystem.cs:54` | `[Clear] All 36.5C / Normal breathing` | `[CLEAR] All 36.5°C · Clear respiration` |
| `QuarantineSystem.cs:85` | `Station crew member (Quarantine blocks spread for 0 Meds)` | `Station personnel (Isolation Bed halts spread · 0 Meds)` |
| `QuarantineSystem.cs:136` | `Insulated raiders with torches attack the B1 blast shutter. (Threat X)` | `Arctic-geared raiders with cutting torches are breaching B1 Blast Shutter. (Threat X)` |
| `QuarantineSystem.cs:211` | `Escaped a street pharmacy clutching antifungal boxes, coughing from volcanic ash.` | `Fled a surface pharmacy clutching crates of antifungals, hacking from volcanic ash.` |
| `QuarantineSystem.cs:341` | `An engineer pushing XL of emergency diesel on a cart, breathing heavily with a high fever!` | `An engineer hauling XL of emergency diesel by handcart—labored breathing and high fever.` |
| `QuarantineSystem.cs:472-481` | `38.4C`, `37.9C`, `36.5C`, `38.2C` | `38.4°C`, `37.9°C`, `36.5°C`, `38.2°C` + `Bed observation uses 0 Meds` → `Isolation Bed requires 0 Meds` |
| `MidnightTrainSystem.cs:162` | `Protocol Chip + 2 Mist (Invoice date corrupted)` | `1 Protocol Chip + 2 Decon Mist (Manifest date: 20██-██-██)` |
| `MidnightTrainSystem.cs:169` | `Bulk Cargo: +26 Food, +2 Parts (Clean white snow on car)` | `Bulk Drop: +26 Food, +2 Parts (Unblemished white frost coats the hull)` |
| `MidnightTrainSystem.cs:175` | `Shattered thermos & +450L fuel returned ([Out-of-spec cargo])` | `Shattered vacuum flask & +450L sub-zero diesel ([RETURN: OUT-OF-SPEC])` |
| `MidnightTrainSystem.cs:275` | `[Gangbuk Hub] Underground power grid restored. Breach Line 5 527->528 tunnel to evacuate!` | `[GANGBUK HUB] Northern underground grid partially online. Southern survivors: breach Line 5 527→528 under-river bore to link up.` |
| `PrototypeUIController.cs:566` | `Disc 10%` | `Unrest 10%` |
| `PrototypeUIController.cs:616` | `Morning Closed` | `Gate Sealed` |
| `PrototypeUIController.cs:770` | `Skip Exp -> Night Plant` | `Skip Expedition -> Night Ops` |
| `PrototypeUIController.cs:780` | `Wait Phase` | `Standby` |
| `PrototypeUIController.Quarantine.cs:165` | `Banish Fever Only (+15% Disc)` | `Expel Fevered Only (+15% Unrest)` |
| `PrototypeUIController.Quarantine.cs:168` | `Deny / Banish` | `Revoke Pass (Deny)` |
| `PrototypeUIController.RouteMap.cs:411` | `[Fatig]` / `[Quar]` | `[Tired]` / `[Iso]` |
| `PrototypeUIController.Modals.cs:172-179` | `Strict Elite Rationing` / `Open Citizen Rationing` | `Strict Ration Protocol` / `Open Shelter Charter` |

---

## 2. [작업 5-A] Step 4 사운드 아키텍처 & Kenney CC0 무료팩 매칭 리스트

### 2-1. `Assets/Scripts/Core/AudioManager.cs` 구현 스펙
- **구조**: `GameManager`와 함께 `GameBootstrapper.cs`에서 자동 생성되는 싱글톤 `AudioManager : MonoBehaviour` (`DontDestroyOnLoad`).
- **채널 구성 (4 AudioSource 풀)**:
  1. `_bgmSource` (Loop, Crossfade 1.5s, 기본 볼륨 `0.38`)
  2. `_ambientSources[3]` (Blizzard Wind / B3 Diesel Generator / Subterranean Sump Drip — 상태 연동 실시간 볼륨 보간)
  3. `_sfxPool[8]` (OneShot 라운드로빈 풀, 피치 랜덤 `0.94~1.06` 지원)
  4. `_uiSource` (피치 고정, 슬라이더 드래그 시 `0.08s` 쿨다운 스로틀링 필수)
- **에셋 경로 규칙**: `Assets/Resources/Audio/{BGM,Ambience,SFX}/<ClipId>.ogg` (미존재 시 조용히 무시해 NullReference 방지).
- **설정 저장**: `PlayerPrefs` (`LS_VolMaster`, `LS_VolBgm`, `LS_VolSfx`, `LS_Mute`) + Top HUD 우측에 음소거/볼륨 토글 버튼 1개 추가.

---

### 2-2. 전체 SFX 28종 + 환경음 3종 + BGM 3종 매칭표 (Kenney CC0 기준)

> **다운로드 소스 (전부 CC0 상업 무료)**:
> - Kenney `Interface Sounds` (`kenney_interface-sounds`)
> - Kenney `Sci-Fi Sounds` (`kenney_sci-fi-sounds`)
> - Kenney `Impact Sounds` (`kenney_impact-sounds`)
> - Kenney `Digital Audio` (`kenney_digital-audio`)
> - Kenney `RPG Audio` (`kenney_rpg-audio`)
> - 환경음/BGM은 Freesound CC0 또는 Sonniss GDC Free Bundle의 무저작권 루프 매칭

#### A. UI & SCADA 터미널 (8종)
| ClipId | 용도 / 트리거 위치 | Kenney 무료팩 추천 파일 | 볼륨 / 피치 |
| :--- | :--- | :--- | :--- |
| `SFX_UI_CLICK` | 일반 버튼 클릭 (`UITheme.CreateButton` onClick) | `Interface Sounds/click_002.ogg` | `0.55` / `0.97~1.03` |
| `SFX_UI_CONFIRM` | 주요 승인·단계 전환 (`EndDay`, `LaunchBtn`, `Policy`) | `Interface Sounds/confirmation_002.ogg` | `0.65` / `1.00` |
| `SFX_UI_DENY` | 자원 부족·잠금 클릭 / `Revoke Pass` | `Interface Sounds/error_006.ogg` | `0.60` / `0.95` |
| `SFX_UI_SLIDER_TICK` | B3 배수·환기·난방 슬라이더 드래그 (`OnSliderChanged`, 80ms 쿨다운) | `Interface Sounds/tick_001.ogg` | `0.30` / 값 비례 `0.85~1.25` |
| `SFX_UI_MODAL_OPEN` | 검역·노선도·자정 열차 모달 팝인 (`AnimateModalPopIn`) | `Interface Sounds/open_003.ogg` | `0.50` / `1.00` |
| `SFX_UI_MODAL_CLOSE` | 모달 닫기 (`CloseBtn`) | `Interface Sounds/close_003.ogg` | `0.45` / `1.00` |
| `SFX_SCADA_LOG` | 신규 SCADA 로그·경보 출력 (`AddScadaLog`) | `Digital Audio/pepSound2.ogg` | `0.35` / `1.00` |
| `SFX_RADIO_STATIC` | 비상 단파 라디오 수신 (`AddRadioLog`) | `Sci-Fi Sounds/computerNoise_003.ogg` | `0.50` / `0.92~1.05` |

#### B. B1 관문 · 검역 · 약탈전 (7종)
| ClipId | 용도 / 트리거 위치 | Kenney 무료팩 추천 파일 | 볼륨 / 피치 |
| :--- | :--- | :--- | :--- |
| `SFX_GATE_KNOCK` | 오전 방문객 도착 / 검역 모달 오픈 (`MorningGate`) | `Impact Sounds/impactMetal_heavy_001.ogg` | `0.70` / `0.88~0.96` |
| `SFX_CCTV_SCAN` | 열화상 스캔 결과 표시 (`RefreshCctv`) | `Sci-Fi Sounds/forceField_001.ogg` (앞 0.4s 트림) | `0.45` / `1.10` |
| `SFX_TURNSTILE_PASS` | 일반 입역 승인 (`ResolveSurvivorChoice(0)`) | `Interface Sounds/switch_004.ogg` | `0.65` / `1.00` |
| `SFX_AIRLOCK_HISS` | 음압 병상 격리 수용 (`ResolveSurvivorChoice(1)`, `TryIsolateResidentToBed`) | `Sci-Fi Sounds/thrusterFire_000.ogg` (0.5s 페이드) | `0.55` / `1.15` |
| `SFX_SHUTTER_SLAM` | 거부/추방 및 셔터 봉쇄 (`ResolveSurvivorChoice(2,3)`, `TryBanishSickResident`) | `Impact Sounds/impactMining_004.ogg` | `0.75` / `0.85` |
| `SFX_RAIDER_ALARM` | 약탈단 접근 경보 (`RefreshQuarantineModal` `isRaid`) | `Sci-Fi Sounds/lowFrequency_explosion_000.ogg` + `Digital Audio/highDown.ogg` | `0.75` / `1.00` |
| `SFX_RAIDER_CLASH` | 셔터 사수 / 기습 요격 (`ResolveRaider`) | `Impact Sounds/impactPlate_heavy_003.ogg` | `0.80` / `0.90~1.05` |

#### C. B2 거주 · B3 플랜트 · 업그레이드 (6종)
| ClipId | 용도 / 트리거 위치 | Kenney 무료팩 추천 파일 | 볼륨 / 피치 |
| :--- | :--- | :--- | :--- |
| `SFX_MED_INJECT` | 항진균제 투여 완치 (`TryAdministerMeds`) | `RPG Audio/handleCoins2.ogg` + `Interface Sounds/glass_004.ogg` | `0.60` / `1.10` |
| `SFX_MIST_SPRAY` | B3 공조 덕트 제독 미스트 분사 (`TrySprayStationMist`) | `Sci-Fi Sounds/thrusterFire_004.ogg` (고역필터) | `0.65` / `1.20` |
| `SFX_BUILD_UPGRADE` | B1/B3/B4 승급 & 모듈 제작 (`TryUpgrade*`, `TryCraftModule`) | `Impact Sounds/impactMetal_medium_002.ogg` | `0.75` / `0.95` |
| `SFX_SLOT_SWAP` | 전문가 배치 / 모터카 모듈 장착 교체 (`CycleFloorSpecialist`, `CycleEquippedModule`) | `Interface Sounds/toggle_002.ogg` | `0.55` / `1.00` |
| `SFX_BLACKOUT_DOWN` | 경유 고갈 비상 정전 진입 (`ResolveNightPlant` `fuelShort`) | `Digital Audio/powerDown2.ogg` | `0.85` / `0.80` |
| `SFX_BIO_ALERT` | 미격리 감염자 포자 발현 / 위기 발발 (`ResolveNightPlant`, `AdvanceToNextDay`) | `Sci-Fi Sounds/laserRetro_004.ogg` (저음 피치 `0.65`) | `0.75` / `0.65` |

#### D. B4 5호선 원정 · 00:00 자정 열차 · 엔딩 (7종)
| ClipId | 용도 / 트리거 위치 | Kenney 무료팩 추천 파일 | 볼륨 / 피치 |
| :--- | :--- | :--- | :--- |
| `SFX_TRAIN_DEPART` | 모터카 원정 출격 (`LaunchExpedition`) | `Sci-Fi Sounds/engineCircular_000.ogg` (1.2s 페이드아웃) | `0.70` / `0.85` |
| `SFX_EVENT_SUCCESS` | Ink 원정 이벤트 돌파 성공 / 거점 개통 | `Digital Audio/powerUp7.ogg` | `0.65` / `0.95` |
| `SFX_EVENT_HAZARD` | Ink 원정 폭발·낙반·부상·침수 피해 | `Impact Sounds/impactPunch_heavy_004.ogg` | `0.80` / `0.85` |
| `SFX_GHOST_TRAIN_HORN` | 00:00 제0노선 무인 화차 정차 (`EnterMidnightTrain`) | `Sci-Fi Sounds/spaceEngineLow_002.ogg` (2.5s 저음 울림) | `0.80` / `0.60` |
| `SFX_INVOICE_STAMP` | 자정 열차 송장 적재 승인 (`TryAcceptInvoice`) | `Impact Sounds/footstep_concrete_004.ogg` | `0.70` / `0.90` |
| `SFX_CHIP_UNLOCK` | 프로토콜 칩 해금 (`GrantRandomChip`) | `Digital Audio/threeTone2.ogg` | `0.75` / `1.00` |
| `SFX_FLOODGATE_BREACH` | 528 마포 44t 방수문 돌파 / 엔딩 진입 (`ResolveEscapeChoice`) | `Impact Sounds/impactMetal_heavy_004.ogg` + `Sci-Fi Sounds/doorOpen_002.ogg` | `0.90` / `0.75` |

#### E. 환경음 (Ambience, 3 레이어 실시간 연동) & BGM (3종)
| ClipId | 연동 공식 / 재생 조건 | 사운드 톤 |
| :--- | :--- | :--- |
| `AMB_BLIZZARD` | `Mathf.InverseLerp(-15f, -75f, temp)` 비례 볼륨 (`0.08~0.35`) | B1 지상 출입구 눈보라 저주파 바람 |
| `AMB_GENERATOR` | 정전(`blackoutDays > 0`) 시 `0`, 평소 `(heat+pump+vent)/3f` 비례 피치 `0.85~1.15` | B3 디젤 발전기 60Hz 중저음 맥동 |
| `AMB_SUMP_DRIP` | `waterLevel / 100f` 비례 볼륨 (`0.05~0.30`) | B3 집수정 지하수 낙수·배관 울림 |
| `BGM_STATION_DAY` | `MorningGate` / `AfternoonExpedition` / `NightPlant` 루프 | 미니멀 다크 앰비언트 + 희미한 메탈릭 패드 (72 BPM, D minor) |
| `BGM_MIDNIGHT_LINE0` | `MidnightTrain` / 제0노선 이벤트 시 크로스페이드 | 차가운 서브베이스 드론 + 먼 선로 공명음 |
| `BGM_CRISIS_CLIMAX` | `activeCrisis != None` 또는 `day >= 15` 또는 `528` 돌파 시 | 저현악 펄스 + SCADA 비프 리듬 긴장 트랙 |

---

## 3. [자료 5-B] Steam 상점 페이지 소개글 (한국어 / English)

### 3-1. 기본 정보 & 짧은 설명 (Steam Short Description, 300자 제한 준수)
- **타이틀**: `LAST STATION -60°C` *(한글 부제: 라스트 스테이션 -60°C)*
- **짧은 설명 (KO, 169자)**:
  > 지상 기온 -60°C. 전국 송전망이 무너진 서울, 지하철 5호선 521-X 양화나루역의 마지막 역장이 되십시오. B1 검역·B2 거주·B3 전력 배분·B4 5호선 터널 원정, 그리고 매일 00:00 막장 선로에 서는 정체불명의 '제0노선' 무인 화차 사이에서 44톤 한강 방수문을 넘어 탈출할 수 있을까요?
- **Short Description (EN, 274 chars)**:
  > Surface temperature: -60°C. The national grid is dead. Command 521-X Yanghwa Station on Seoul Subway Line 5—screen refugees at B1, balance B3 diesel power, dispatch motorcar expeditions down flooded tunnels, and trade with the unlisted 00:00 Ghost Train to breach the Han River floodgate.

---

### 3-2. Steam 상점 본문 — 한국어 (Steamworks BBCode 그대로 복사 가능)

```bbcode
[h2]지상 -60°C, 서울 5호선 지하 심부에서 버티는 마지막 관제실[/h2]
대정전과 극한 한파, 그리고 지하 깊숙이 번지는 균사체 포자.
당신은 서울 지하철 5호선 미개통 대피 거점 [b]521-X 양화나루역[/b]의 역장입니다.
남은 비상 경유는 단 3,000L. 매일 떨어지는 지상 기온과 차오르는 지하수, 그리고 방폭셔터 너머의 생존자와 약탈단 사이에서 역을 가동하고 [b]528 마포역(44톤 한강 방수문)[/b]을 돌파해 강북 통합 전력망에 합류하십시오.

[h2]한 화면에 펼쳐지는 B1~B4 지하 역사 단면도[/h2]
[list]
[*][b]B1 관문 · 열화상 검역[/b]: 매일 아침 셔터를 두드리는 피난민, 외부 교역단, 무장 약탈단을 CCTV 열화상으로 판독하십시오. 단순 동상 발열과 잠복 포자 감염자를 가려내고, 입역·음압 격리·분리 추방의 냉혹한 결정을 내려야 합니다.
[*][b]B2 거주 구역 · 음압 의무실[/b]: 시민과 전문가(경호원·의사·기술자)를 배치하고, Day 5에 [b]엄격 배급[/b]과 [b]개방 구호[/b] 중 역사의 영구 운영 방침을 선택하십시오.
[*][b]B3 플랜트 · 실시간 전력 배분[/b]: 배수·환기·난방 슬라이더로 매 밤 소모할 경유를 정밀 조율하십시오. 전력을 아끼면 수위와 포자, 불만도가 치솟고, 경유가 바닥나면 암흑 동결이 찾아옵니다.
[*][b]B4 본선 모터카 · 5호선 노선도 원정[/b]: 김포공항(지하 83m)에서 여의도 IFC, 신정차량기지, 여의나루 방수문까지 실제 서울 5호선 19개 역을 개척하십시오. 강철 장갑·배수 펌프·화물 적재함·UV-C 포탑을 조합해 2단계 분기 터널 이벤트를 돌파하십시오.
[/list]

[h2]00:00 — 관제 기록에 없는 '제0노선' 무인 화차[/h2]
매일 자정, 막장 인입선에 서리가 끼지 않은 은색 무인 화차가 정차합니다.
송장대로 물자를 실어 보내면 다음 날 자정 보급품과 [b]관제 프로토콜 칩[/b]이 반송됩니다. 하지만 규격 외 화물을 계속 주고받다 보면, 이 열차가 어디서 오는지에 대한 숨겨진 진실([b]제0노선 히든 엔딩[/b])에 다가가게 됩니다.

[h2]주요 특징[/h2]
[list]
[*]SCADA 산업 관제 패널 감성의 픽셀 디오라마 & 5대 시그널 컬러 UI
[*]3단계 난이도 모드(완화 / 표준 / 하드코어)와 14종의 관제 프로토콜 칩 빌드 시너지
[*]침수 타이머와 재탐색 이벤트로 매 판 달라지는 서울 5호선 19개 역 전략 루트
[*]잔류 유기 엔딩 · 전원 생환 진엔딩 · 제0노선 히든 엔딩 등 멀티 엔딩 지원
[*]한국어 · English 완벽 지원
[/list]
```

---

### 3-3. Steam Store Page — English (Steamworks BBCode Ready)

```bbcode
[h2]Surface -60°C. The Last Control Deck Beneath Seoul Subway Line 5.[/h2]
The national grid has flatlined. Volcanic winter locks the surface at -60°C while deep-bore fungal spores creep through the tunnels.
You are the Stationmaster of [b]521-X Yanghwa[/b], an underground shelter bunker on Seoul Subway Line 5. With only 3,000L of reserve diesel, rising groundwater, and desperate knocks at the blast shutter, you must keep four subterranean floors alive long enough to breach the [b]44-ton Han River Floodgate at 528 Mapo[/b] and reconnect with the Gangbuk Power Grid.

[h2]Four Floors. One Live Cutaway Station.[/h2]
[list]
[*][b]B1 Gate & Thermal Quarantine[/b]: Inspect refugees, salvage caravans, and arctic-geared raiders through the airlock CCTV. Separate harmless frostbite fevers from latent spore carriers—admit them, isolate them in negative-pressure beds, split the group, or seal the shutter.
[*][b]B2 Living Deck & Negative-Pressure Infirmary[/b]: Assign Guards, Doctors, and Engineers across floors, manage unrest and rations, and commit your shelter to either the [b]Strict Ration Protocol[/b] or the [b]Open Shelter Charter[/b] on Day 5.
[*][b]B3 Diesel Plant & Power Allocation[/b]: Tune Drainage, Ventilation, and Heating output sliders every night. Cut power to save diesel and watch groundwater, spores, or unrest spike; run dry and face a fatal blackout.
[*][b]B4 Track Bay & Seoul Line 5 Expeditions[/b]: Upgrade your armored rail motorcar and equip Steel Armor, Drain Pumps, Cargo Bays, or UV-C Turrets. Push across 19 real-inspired Line 5 stations—from 83m-deep Gimpo Airport to Sinjeong Rail Depot and Yeouido IFC—resolving multi-step branching tunnel events before flood timers hit zero.
[/list]

[h2]00:00 — The Unlisted 'Line 0' Ghost Train[/h2]
Every midnight, an unregistered, frost-free cargo car rolls onto your dead-end siding. Load its manifest tonight to receive rations, decon mist, or permanent [b]Control Protocol Chips[/b] at 00:00 tomorrow. Keep answering its out-of-spec anomalies, and uncover the hidden truth behind Line 0.

[h2]Key Features[/h2]
[list]
[*]Tactile SCADA terminal interface with a live B1–B4 pixel-art cutaway diorama
[*]3 Difficulty Modes (Relief / Standard / Hardcore) and 14 build-defining Control Protocol Chips
[*]Dynamic station flood countdowns, trapped specialists, and branching Ink tunnel encounters
[*]Multiple endings: Bittersweet Escape, All-Hands True Ending, and the hidden Line 0 Ending
[*]Full English and Korean localization
[/list]
```

### 3-4. 추천 Steam 태그 (상위 15개) & 권장 사양
- **Tags**: `Survival`, `Resource Management`, `Base Building`, `Post-apocalyptic`, `Strategy`, `Pixel Graphics`, `Choices Matter`, `Dystopian`, `Atmospheric`, `Trains`, `Underground`, `2D`, `Singleplayer`, `Indie`, `Replay Value`
- **Minimum Specs**: Windows 10 64-bit / macOS 12+, Dual Core 2.0 GHz, 4 GB RAM, OpenGL 3.3 / DirectX 11 GPU, 500 MB Storage.

---

## 4. [자료 5-C] `UITheme.cs` 5대 시그널 컬러 기반 아트 프롬프트 팩

### 4-1. 공통 컬러 바이블 (`Assets/Scripts/UI/UITheme.cs` 기준)
모든 생성 프롬프트에 아래 팔레트 제약 문구를 고정한다:
> **Palette Lock**: Brutalist wet concrete dark base (`#1B2028`, `#14181F`, `#0B0E13`), matte industrial slate (`#262D38`), accented strictly by 5 SCADA signal colors—Cold Cyan (`#38BDF8`, frost & telemetry), Warm Amber (`#F59E0B`, diesel stove & hazard stripes), Flood Blue (`#1D4ED8`, subterranean water), Spore Green (`#A3E635`, bio-spores & HEPA lamps), Alert Red (`#EF4444`, breach sirens), plus Seoul Subway Line 5 Purple (`#996CAC`). No rainbow neon, no glossy anime shading, no clean futuristic white sci-fi.

---

### 4-2. Steam 캡슐 아트 프롬프트 4종 (Midjourney v6.1 / Imagen 3)

1. **Main Capsule (`1232×706`, `--ar 16:9`) & Header Capsule (`920×430`)**
   > `Atmospheric dark pixel-art meets gritty industrial illustration of a subterranean Seoul subway station bunker during a -60C volcanic blizzard, cutaway composition. Left side: frost-covered concrete subway stairs descending into an armored blast shutter with glowing Cold Cyan (#38BDF8) bio-scanner beams and snow drifting in. Center: a weary Stationmaster in a dark navy coat with amber collar trim standing beside a glowing Warm Amber (#F59E0B) barrel stove and SCADA control monitors. Bottom tunnel: an armored purple-accented (#996CAC) rail motorcar with bright yellow headlights facing a dark flooded subway bore where faint Spore Green (#A3E635) spores drift. Palette strictly limited to dark concrete #1B2028, #14181F, Cyan #38BDF8, Amber #F59E0B, Line 5 Purple #996CAC. Leave clean dark negative space in upper-left third for game title logo. Crisp silhouettes, high contrast, Frostpunk meets Signalis industrial mood, no text, no watermark.`

2. **Vertical Library Capsule (`600×900`, `--ar 2:3`)**
   > `Vertical cutaway key art of a 4-story underground Seoul Metro survival bunker (B1 frosted blast gate at top, B2 warm amber shelter and cyan negative-pressure medical pod, B3 roaring diesel generator and flooded sump tank, B4 armored subway rail motorcar entering a dark Line 5 tunnel at bottom). Brutalist concrete tones #1B2028 and #0B0E13, stark lighting contrast between freezing Cyan (#38BDF8) top and warm Amber (#F59E0B) core, subtle Line 5 Purple (#996CAC) station stripe. Reserve clean dark top 22% for vertical title placement. Gritty semi-pixel indie game cover art, no text.`

3. **Library Hero Banner (`3840×1240`, `--ar 3:1`)**
   > `Ultra-wide panoramic subterranean Seoul subway tunnel at midnight in a -60C apocalypse. On the right track sits a motionless, frost-free silver ghost cargo train with eerie Cold Cyan (#38BDF8) twin headlights illuminating rusted purple-striped Line 5 concrete pillars (#996CAC). On the left platform stands a lone engineer holding a warm amber lantern (#F59E0B) beside a massive 44-ton steel floodgate. Deep charcoal shadows #0B0E13 and #1B2028, drifting snow dust and faint Spore Green (#A3E635) particles in the air. Keep center-left low-detail for Steam Library logo overlay. Cinematic lighting, no text.`

4. **Title Logo Treatment (투명 PNG 제작 가이드)**
   - 폰트 스타일: 스텐실 + 산업용 메트로 사인보드 (`LAST STATION` 굵은 산세리프 `#F1F5F9` + 하단 얇은 5호선 보라색 바 `#996CAC` + `-60°C` 아이스 시안 `#38BDF8` 모노스페이스).

---

### 4-3. 인게임 캐릭터 스프라이트 시트 프롬프트 (`ProceduralSprites.cs` 교체용)
> 규격: `32×48px` (기존 `16×24px`의 2배 해상도, `FilterMode.Point`, `PixelsPerUnit = 32`, 투명 배경, 4프레임: Idle1 / Idle2 / Walk1 / Alert)

| 캐릭터 | 색 코드 (`ProceduralSprites.cs` 일치) | 프롬프트 |
| :--- | :--- | :--- |
| **역장 (Stationmaster)** | 네이비 `#1E3A5F` + 골드 앰버 `#F59E0B` | `2D side-view pixel art sprite sheet of a Korean subway stationmaster commander in a heavy dark navy winter greatcoat (#1E3A5F) with warm amber (#F59E0B) officer cap brim and clipboard, 32x48 pixel art, crisp 1px dark outline (#0F172A), muted brutalist palette, 4 animation frames horizontally on solid magenta chroma background, no anti-aliasing.` |
| **경호원 (Guard)** | 택티컬 블루 `#2B4162` + 시안 바이저 `#38BDF8` | `2D pixel art sprite sheet of a subterranean transit security guard wearing dark tactical vest (#1E293B), blue winter parka (#2B4162), riot helmet with glowing cyan visor (#38BDF8), holding a steel shield baton, 32x48 crisp pixel art, 4 frames horizontal, flat solid background, no blur.` |
| **의사 (Doctor)** | 화이트 코트 `#DCE5EE` + 시안 십자 `#0EA5E9` | `2D pixel art sprite sheet of an emergency triage doctor in a weathered off-white parka coat (#DCE5EE), surgical respirator mask, cyan medical armband (#38BDF8), holding a bio-scanner tablet, 32x48 crisp pixel art, 4 frames horizontal, flat solid background.` |
| **기술자 (Engineer)** | 슬레이트 `#4A5568` + 앰버 안전모 `#F59E0B` | `2D pixel art sprite sheet of an underground subway plant engineer in slate work coveralls (#4A5568), bright amber hard hat (#F59E0B), brown leather tool belt holding a heavy pipe wrench, 32x48 crisp pixel art, 4 frames horizontal, flat solid background.` |
| **일반 시민 (Citizen)** | 차콜 `#475569` + 후드 `#334155` | `2D pixel art sprite sheet of a freezing subway refugee civilian in a padded charcoal winter parka (#475569) with fur hood and scarf, huddled posture, 32x48 crisp pixel art, 4 frames horizontal, flat solid background.` |
| **무장 약탈단 (Raider)** | 다크 버건디 `#3F2326` + 레드 고글 `#EF4444` | `2D pixel art sprite sheet of a hostile post-apocalyptic arctic raider in tattered dark maroon insulated coat (#3F2326), scrap steel shoulder pads, hooded gas mask with glowing red goggles (#EF4444), carrying an oxy-acetylene cutting torch, 32x48 crisp pixel art, 4 frames horizontal, flat solid background.` |

---

### 4-4. B1~B4 단면도 오브젝트 & 이벤트 일러스트 프롬프트

1. **B1~B4 단면도 프롭 시트 (`StationDioramaController.cs` 대응)**
   - **B1 방폭셔터 Lv.1~3 (`56×72px`)**: `2D side-view pixel art sprite sheet of 3 upgrade tiers of an underground subway blast shutter: Lv1 corrugated gray steel with yellow-black hazard bottom stripe, Lv2 reinforced X-braced steel beams, Lv3 heavy hydraulic amber pistons (#F59E0B) with ceiling cyan sensor turret (#38BDF8). Concrete palette #1B2028-#94A3B8, crisp 1px outline, transparent/solid background.`
   - **B2 음압 격리 포드 3상태 (`52×68px`)**: `2D pixel art sprite sheet of a portable hospital negative-pressure isolation tent pod in 3 states: empty with cyan HEPA light (#38BDF8), occupied observation patient under blue blanket, and spore-positive containment glowing faint lime Spore Green (#A3E635) behind tinted plastic glass. Dark slate frame #334155, crisp pixel art.`
   - **B3 디젤 발전기 Lv.1~3 & 배수펌프 (`80×60px`)**: `2D pixel art sprite sheet of an industrial subterranean diesel generator across 3 upgrade tiers: Lv1 boxy dark iron engine with amber gauge (#F59E0B), Lv2 added cyan turbo intercooler manifold (#38BDF8), Lv3 heavy twin-exhaust power plant with warning beacon. Gritty industrial pixel art, no anti-aliasing.`
   - **B4 원정 모터카 Lv.1~3 + 모듈 오버레이 4종 (`128×56px`)**: `2D side-view pixel art sprite sheet of an underground subway maintenance motorcar across 3 tiers (Lv1 small utility railcar, Lv2 extended armored cabin, Lv3 heavy Seoul Line 5 purple #996CAC breach train with front amber hydraulic ram #F59E0B) plus 4 separate snap-on module sprites: riveted Steel Armor plates, Flood Blue Drain Pump (#1D4ED8), Amber Cargo Bay container, and roof-mounted UV-C Spore Green turret (#A3E635).`

2. **Ink 터널 이벤트 터미널 카드 일러스트 (16:9, CRT/FLIR 감성)**
   > 공통 접두어: `Gritty monochrome-tinted SCADA monitor illustration with subtle scanlines, brutalist underground Seoul subway architecture, 16:9 aspect ratio, dark concrete #14181F base, single accent signal color, no text:`
   - **H2S 밸브실**: `...thick yellow-green gas haze inside a narrow subway wall valve room, blinking Warm Amber (#F59E0B) warning lamp, frost-crusted pressure gauges.`
   - **524 유령승강장 (제0노선)**: `...abandoned unfinished subway platform behind a half-open steel fire shutter, glowing Spore Green (#A3E635) mycelium tendrils along concrete pillars, a spotless silver cargo crate bathed in Cold Cyan (#38BDF8) beam.`
   - **527 여의나루 44톤 방수문**: `...colossal 44-ton steel Han River tunnel floodgate covered in icicles, hydraulic locking pins frozen solid, deep Flood Blue (#1D4ED8) seepage pooling along rail ties, faint Line 5 purple stripe (#996CAC).`
   - **00:00 자정 무인 화차**: `...unmanned windowless silver metro freight car stopped silently on a dead-end concrete siding, twin Cold Cyan (#38BDF8) headlamps cutting through tunnel mist, pristine white snow dusted over the roof despite being deep underground.`

---

## 5. 최종 검증 체크리스트 (PR 4 ~ PR 5)

- [ ] **PR 4 (LQA)**: 게임 실행 후 `KO ↔ EN` 토글 시 Top HUD, B1~B4, 노선도 19개 역, 검역 모달, 자정 열차, Day 5 방침, 탈출 분기에서 Enum 생문자열(`ExtremeCold75`, `Guard` 직결 등) 및 `°` 누락(`-60C` 등), `Disc`/`4P` 약어가 0건인지 확인.
- [ ] **PR 4 (Ink)**: `TunnelEvents.ink`가 `ink-unity-integration`으로 경고 0건 컴파일되고, `lang_ko = false` 상태에서 모든 이벤트가 자연스러운 영문으로 출력되는지 확인.
- [ ] **PR 5 (Audio)**: `Resources/Audio`가 비어 있을 때도 NullReference 예외 없이 정상 동작하며, Kenney `.ogg` 배치 시 B3 슬라이더 드래그에서 사운드 겹침(스패밍) 없이 80ms 스로틀이 작동하는지 확인.
- [ ] **PR 5 (Audio)**: 정전(`blackoutDays > 0`) 시 발전기 환경음이 0으로 페이드아웃되고 `SFX_BLACKOUT_DOWN`이 1회만 재생되는지 확인.
