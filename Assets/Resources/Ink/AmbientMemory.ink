// LAST STATION -60C : Persistent Ink Memory ({stopping}, {&...}, {knot > 1})
// State JSON is saved in GameState.ambientInkStateJson across the entire run!
// Output format uses ":::" to keep KO and EN permanently synchronized.

VAR line0_anomaly = 0
VAR visit_count = 0
VAR trust_eng = 0
VAR trust_doc = 0
VAR trust_guard = 0
VAR contam = 5
VAR flag_has_cat = false
VAR banish_count = 0
VAR eng_name_ko = "기술자"
VAR eng_name_en = "The Engineer"
VAR doc_name_ko = "의사"
VAR doc_name_en = "The Doctor"
VAR guard_name_ko = "경호원"
VAR guard_name_en = "The Guard"

-> MIDNIGHT_WHISPER

=== MIDNIGHT_WHISPER ===
{stopping:
- 은색 화차 외벽에 성에 한 점 없다. 송장 날짜가 오늘이 아니다.:::Not a speck of frost touches the silver hull. The manifest date is wrong.
- {MIDNIGHT_WHISPER > 1:또 찾아왔다. }화차 바닥에서 521-X 양화나루 개통 전 도면 냄새가 난다. {trust_eng >= 1:{eng_name_ko}이(가) 렌치를 쥔 채 말없이 고개를 저었다.|{eng_name_ko}이(가) 배관실 문을 굳게 닫아걸었다.}:::Again it waits. The steel deck smells of concrete sealed before 521-X opened. {trust_eng >= 1:{eng_name_en} grips the wrench and shakes silently.|{eng_name_en} bolts the pump room door shut.}
- {line0_anomaly >= 2:객실 안쪽에서 역장 본인의 낡은 보온병이 희미하게 빛난다.|제0노선 차내 방송이 꺼진 스피커 너머로 이름 없는 역을 부른다.}:::{line0_anomaly >= 2:Inside sits your own old thermos gleaming frost-free.|A dead speaker inside calls out a station that never existed.}
- 빈 객실 하나가 완전히 열려 있다. {flag_has_cat:치즈가 열린 문턱 앞에서 털을 곤두세웠다. }이제는 송장 없이도 당신을 기다린다.:::One empty carriage stands open. {flag_has_cat:Cheese bristles at the frost-free threshold. }It no longer waits for a manifest—it waits for you.
}
-> DONE

=== STATION_REVISIT ===
{visit_count <= 1:
처음 밟은 궤도에 동결된 침목 소리가 길게 울린다.:::Frost cracks loudly beneath the motorcar on this first push.
- else:
{&다시 돌아온 선로. 지난번에 남겨 둔 분필 화살표가 반대 방향을 가리키고 있다.|두 번째 이상 밟은 승강장. 바람이 멎은 터널에서 희미한 출입문 종소리가 들렸다.|익숙한 구간이다. 그런데 벽면 역명판의 글씨가 조금씩 옅어지고 있다.}:::{&Back on the same rail—your old chalk arrow now points the opposite way.|A second pass across the frozen platform echoes a faint door chime.|Familiar ballast ahead—yet the station plaque lettering looks slightly faded.}
}
-> DONE

=== RADIO_LINE0_GHOST ===
{&"지직… 들리십니까? 521-X 양화나루.":::"Static... do you copy? 521-X Yanghwa."|"…아직 거기 계십니까? 밤 열두 시에 뵙겠습니다.":::"...Still down there? We'll meet at midnight."|"이제 응답할 필요가 없습니다. 문은 열려 있습니다.":::"No need to reply anymore. The door is already open."}
-> DONE

=== STATION_AMBIENT_NOTE ===
{cycle:
- {trust_eng >= 1:B3 배관실에서 {eng_name_ko}이(가) 조용히 예비 밸브 패킹을 새로 갈아 두었다.|{trust_eng <= -1:B3 {eng_name_ko}의 공구함이 텅 비어 있다. 정비 일지에 날짜만 찍혀 있다.|B3 배관 너머로 {eng_name_ko}의 규칙적인 렌치 소리가 새벽 정적을 채운다.}}:::{trust_eng >= 1:Down in B3, {eng_name_en} quietly replaced a worn bypass gasket before dawn.|{trust_eng <= -1:{eng_name_en}'s B3 toolbox sits half-empty, log stamped without a note.|From B3 pipes, the steady clink of {eng_name_en}'s wrench fills the dawn silence.}}
- {contam >= 35:환기구에서 달큰한 곰팡내가 짙어졌다. {trust_doc >= 1:{doc_name_ko}이(가) 필터 교체 주기를 앞당겼다.|{doc_name_ko}이(가) 말없이 배양 기록지를 덮었다.}|{trust_doc >= 1:B2 의무실에서 {doc_name_ko}이(가) 밤새 격리 기록을 정리하며 따뜻한 차를 건넸다.|B2 의무실 형광등 아래 {doc_name_ko}의 차분한 발소리가 들린다.}}:::{contam >= 35:A sweet fungal tang thickens near the vents. {trust_doc >= 1:{doc_name_en} moves up the filter swap.|{doc_name_en} snaps the culture binder shut in silence.}|{trust_doc >= 1:At B2 Infirmary, {doc_name_en} finishes night triage and leaves you a warm mug.|Calm footsteps pace beneath B2 Infirmary's pale fluorescent tube.}}
- {banish_count >= 2:B1 셔터 앞에 선 {guard_name_ko}이(가) 잠금장치만 묵묵히 점검한다. "문 밖에선 아무 소리도 안 들립니다."|{trust_guard >= 1:{guard_name_ko}이(가) B1 열화상 시야 사각지대를 손수 보강해 두었다.|{guard_name_ko}이(가) 셔터 틈새로 눈보라를 응시하며 무게중심을 잡는다.}}:::{banish_count >= 2:At B1 Shutter, {guard_name_en} checks the bolts coldly. "Nothing left screaming outside."|{trust_guard >= 1:{guard_name_en} quietly patched a blind spot in B1's thermal CCTV arc.|{guard_name_en} watches the blizzard through the shutter seam, weight balanced.}}
- {flag_has_cat:고양이 치즈가 B2 온풍기 위에서 작은 발로 배관을 톡톡 두드리며 잠들었다.|어두운 B2 복도 끝에서 누군가 분필로 날짜를 하나 더 그어 넣었다.}:::{flag_has_cat:Cheese the cat curls atop B2's heater, tapping the warm pipe softly in sleep.|At the dark end of B2, someone chalked another tally mark onto the concrete.}
}
-> DONE
