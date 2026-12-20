// LAST STATION -60C : Persistent Ink Memory ({stopping}, {&...}, {knot > 1})
// State JSON is saved in GameState.ambientInkStateJson across the entire run!
// Output format uses ":::" to keep KO and EN permanently synchronized.

VAR line0_anomaly = 0
VAR visit_count = 0

-> MIDNIGHT_WHISPER

=== MIDNIGHT_WHISPER ===
{stopping:
- 은색 화차 외벽에 성에 한 점 없다. 송장 날짜가 오늘이 아니다.:::Not a speck of frost touches the silver hull. The manifest date is wrong.
- {MIDNIGHT_WHISPER > 1:또 찾아왔다. }화차 바닥에서 521-X 양화나루 개통 전 도면 냄새가 난다.:::Again it waits. The steel deck smells of concrete sealed before 521-X opened.
- {line0_anomaly >= 2:객실 안쪽에서 역장 본인의 낡은 보온병이 희미하게 빛난다.|제0노선 차내 방송이 꺼진 스피커 너머로 이름 없는 역을 부른다.}:::{line0_anomaly >= 2:Inside sits your own old thermos gleaming frost-free.|A dead speaker inside calls out a station that never existed.}
- 빈 객실 하나가 완전히 열려 있다. 이제는 송장 없이도 당신을 기다린다.:::One empty carriage stands open. It no longer waits for a manifest—it waits for you.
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
