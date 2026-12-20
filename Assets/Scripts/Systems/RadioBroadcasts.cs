namespace LastStation
{
    public static class RadioBroadcasts
    {
        private static readonly (string ko, string en)[] DailyMessages =
        {
            // Day 1 (index 0)
            ("[단파 146.5MHz] 전국 송전망 붕괴 확인. 5호선 선로를 개척해 연료와 부품을 확보하십시오.",
             "[SW 146.5MHz] National grid down. Scout Line 5 tracks for diesel and equipment parts."),
            // Day 2
            ("[서울교통공사 자동송출] 지상 기온 급강하 중. 얕은 역의 배수 펌프부터 순차 정지가 예상됩니다.",
             "[Seoul Metro Auto] Surface temp plunging. Shallow station sump pumps expected to fail first."),
            // Day 3
            ("[521 오목교 잔류신호] \"안양천 쪽 522 양평역 수위가 심상치 않습니다. 서쪽 노선이 아직 안전합니다...\"",
             "[521 Omokgyo Relay] \"Water rising fast near 522 Yangpyeong. Westbound tracks still dry...\""),
            // Day 4
            ("[기상청 비상채널] 성층권 화산재 확산 완료. 지상 영하 25°C 돌파 — 방폭셔터 단열 보강 권고.",
             "[KMA Emergency] Ash veil complete. Surface past -25°C — reinforce B1 Blast Shutter insulation."),
            // Day 5
            ("[민방위 잔여방송] \"각 거점 지휘관은 장기 배급 방침을 확정하십시오. 인원 과밀은 폭동으로 이어집니다.\"",
             "[Civil Defense] \"Stationmasters: lock long-term rationing policy now. Overcrowding sparks riots.\""),
            // Day 6
            ("[강북 통합 거점] 지하 전력구 국지 복구 완료. 남단 생존자는 5호선 527->528 하저터널을 개통해 합류하라!",
             "[GANGBUK HUB] Northern underground grid partially online. Southern survivors: breach Line 5 527→528 under-river bore to link up."),
            // Day 7
            ("[지상 감시망] 기온 -40°C 진입. 일반 피난민 이동이 끊겼습니다. 내일부터 외부 무장 약탈단을 경계하십시오.",
             "[Surface Watch] Temp hitting -40°C. Civilian foot traffic halted. Expect armed raiders tomorrow."),
            // Day 8
            ("[미확인 교신] \"524 영등포시장 아래 닫혀 있던 10호선 승강장 셔터가 저절로 열렸다. 아무도 들어가지 마...\"",
             "[Unidentified] \"Sealed Line 10 shutter at 524 YDP Market opened on its own. Stay out...\""),
            // Day 9
            ("[518 까치산 구조비콘] \"신정지선 분기기만 해빙하면 234-3 차량기지에 중장비와 배수 펌프 설계도가 있다.\"",
             "[518 Beacon] \"Thaw the branch switch — 234-3 Sinjeong Depot holds heavy parts and Drain Pump blueprints.\""),
            // Day 10
            ("[여의도 전력구 자동신호] \"526 여의도 IFC · 512 김포공항 83m 변전 모선 잔류전압 감지. 직결 시 본진 경유 대폭 절감.\"",
             "[Grid Telemetry] \"Residual bus voltage at 526 Yeouido IFC & 512 Gimpo 83m. Link to slash base diesel burn.\""),
            // Day 11
            ("[단파 잡음 — 00:00 녹음] \"…양화나루 521-X, 송장 번호 일치. 반송 화차는 존재하지 않는 노선에서 출발했습니다…\"",
             "[00:00 Tape Loop] \"...521-X Yanghwa manifest verified. Return car departed from an unlisted track...\""),
            // Day 12
            ("[515 발산 의료팀] \"심부 균사체 포자는 단순 동상 발열과 초기 증상이 같습니다. 무턱대고 약을 낭비하지 마십시오.\"",
             "[515 Med Team] \"Early spore fever mimics frostbite. Use an Isolation Bed before burning Meds.\""),
            // Day 13
            ("[강북 통합 거점] \"527 여의나루 44톤 방수문은 모터카 Lv.3와 배수 펌프 없이는 유압 해제가 불가능합니다.\"",
             "[GANGBUK HUB] \"527 Yeouinaru's 44t floodgate cannot be breached without Motorcar Lv.3 and Drain Pump.\""),
            // Day 14
            ("[기압 관측 경고] 내일부터 극한 한파(-75°C)·지하수 역류·대규모 약탈 파동이 교차 발생합니다. SCADA 경보를 주시하세요.",
             "[Barometer Alert] Extreme -75°C fronts, surges, and heavy raids begin tomorrow. Watch SCADA alerts."),
            // Day 15
            ("[서부 터널 잔향] \"김포 83m 암반층이 서울에서 유일하게 얼지 않는 곳이다. 하지만 우리 목표는 강북 합류다.\"",
             "[West Bore Echo] \"Gimpo's 83m bedrock is the only unfrozen shelter left — yet Gangbuk remains our way out.\""),
            // Day 16
            ("[527 여의나루 센서] \"한강 수면 완전 결빙. 하저터널 외벽 수압은 안정적이나 내부 침수 배수가 관건입니다.\"",
             "[527 Sensor] \"Han River frozen solid. Tunnel walls hold, but internal track drainage is critical.\""),
            // Day 17
            ("[미확인 단파 — 제0노선] \"…역장님, 마포 방수문 너머로 가지 않아도 됩니다. 자정 화차의 빈 객실은 늘 열려 있습니다…\"",
             "[Line 0 Whisper] \"...Stationmaster, you need not breach Mapo. The 00:00 train always leaves one car empty...\""),
            // Day 18
            ("[강북 통합 거점] \"영하 60°C 장기화 확인. 모터카 정원 초과 시 2차 왕복용 경유와 부품을 반드시 비축하십시오.\"",
             "[GANGBUK HUB] \"Sustained -60°C confirmed. Stockpile extra fuel and parts for a 2nd shuttle if over 8 survivors.\""),
            // Day 19
            ("[SCADA 역내 도청 경보] B4 막장 인입선에서 00:00 이전에도 미약한 레일 진동이 감지됩니다. 발신지: 미등록.",
             "[SCADA Track Tap] Faint rail vibration detected on B4 dead-end siding before 00:00. Origin: UNLISTED."),
            // Day 20
            ("[강북 통합 거점 최종 교신] \"남단 관제 주파수 유지 중. 521-X 양화나루, 응답하라. 마포 방폭문은 열려 있다.\"",
             "[Gangbuk Final Call] \"Holding southern rescue band. 521-X Yanghwa, respond. Mapo blast gate stands open.\"")
        };

        public static void EmitForDay(GameState s)
        {
            if (s == null) return;

            var radioSheet = GameSheetLoader.LoadSynchronously()?.Radio;
            if (radioSheet != null && radioSheet.Count > 0)
            {
                foreach (var row in radioSheet)
                {
                    if (row != null && row.Day == s.day)
                    {
                        FacilitySystem.AddRadioLog(s, row.TextKo, row.TextEn);
                        return;
                    }
                }
            }

            int idx = s.day - 1;
            if (idx < 0 || idx >= DailyMessages.Length) return;
            var msg = DailyMessages[idx];
            FacilitySystem.AddRadioLog(s, msg.ko, msg.en);
        }
    }
}
