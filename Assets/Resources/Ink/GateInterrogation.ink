// LAST STATION -60C : B1 Airlock Interrogation (* Once-Only Choice Loop)
// Uses native Ink once-only choices (*) so each asked question disappears cleanly!

VAR lang_ko = true
VAR is_infected = false
VAR is_spy = false
VAR is_group = false
VAR has_guard = false
VAR has_doctor = false
VAR questions_left = 2
VAR clue_level = 0
VAR verdict_code = 0

-> GATE_INTERROGATE

=== GATE_INTERROGATE ===
{lang_ko:
    B1 에어락 인터콤 심문 — 질문 2회 가능
    방폭셔터 너머의 방문자에게 직접 질문해 진술 모순을 확인하십시오. 질문한 항목은 다시 묻지 않습니다.
- else:
    B1 Airlock Intercom Check — 2 Questions Allowed
    Probe the visitor through the shutter intercom to catch contradictions. Each question can be asked once.
}
-> ask_loop

= ask_loop
* {questions_left > 0} [{lang_ko:출발 경로 추궁: 어느 역에서 왔지?|Route Check: Which station did you come from?}]
    ~ questions_left = questions_left - 1
    ~ clue_level = clue_level + 1
    {is_spy:
        {lang_ko:
            "영등포역에서 1호선 지상 열차를 타고 왔다"고 답했다. -60°C 눈보라 속에서 지상 열차가 운행될 리 없다! (모순 포착)
        - else:
            Claims they rode an above-ground Line 1 train through the -60°C blizzard—impossible! (Contradiction!)
        }
    - else:
        {is_infected:
            {lang_ko:
                눈을 피하며 침수된 환승 갱도를 지나왔다고 얼버무린다. "이상하게 달큰한 곰팡내"를 언급했다.
            - else:
                Looks away and admits cutting through a flooded transfer shaft smelling "strangely sweet."
            }
        - else:
            {lang_ko:
                지하상가 계단과 대피 통로를 따라 걸어온 경로가 실제 기상·침수 상황과 정확히 일치한다.
            - else:
                Their route through frozen mall stairs and shelters matches actual surface conditions cleanly.
            }
        }
    }
    -> ask_loop
* {questions_left > 0} [{lang_ko:소지품·장갑 확인: 배낭과 손을 CCTV에 비춰 봐|Pack Check: Hold your bag and gloves to CCTV}]
    ~ questions_left = questions_left - 1
    ~ clue_level = clue_level + 1
    {is_spy:
        {lang_ko:
            옷깃 아래 숨긴 단파 이어피스와 산소 절단기 점화기가 CCTV에 스쳤다! (첩자 물증!)
        - else:
            CCTV catches a clipped radio earpiece and oxy-torch striker tucked beneath their collar! (Spy gear!)
        }
    - else:
        {is_infected:
            {lang_ko:
                장갑 소매 틈새에 연녹색 심부 포자 분진이 미세하게 묻어 있다. {has_doctor:의사가 즉시 양성 징후로 판독했다!}
            - else:
                Faint lime-green spore dust clings to their cuff seams. {has_doctor:Doctor flags likely bio-exposure!}
            }
        - else:
            {lang_ko:
                갈라진 동상 손등과 밀봉된 캔 식량뿐이다. 수상한 장비나 포자 흔적은 보이지 않는다.
            - else:
                Only frostbitten knuckles and sealed tins. Zero trace of spores or contraband.
            }
        }
    }
    -> ask_loop
* {questions_left > 0} [{lang_ko:증상 교차 심문: 그 기침과 발열은 언제부터지?|Symptoms: When did that fever start?}]
    ~ questions_left = questions_left - 1
    ~ clue_level = clue_level + 1
    {is_spy:
        {lang_ko:
            일부러 몸을 떠는 기색이 역력하다. 호흡이 지나치게 고르다! {has_guard:경호원이 셔터 잠금장치를 힐끗 보는 시선을 잡아냈다!}
        - else:
            Their shivering looks staged and breathing stays razor-steady! {has_guard:Guard spots them eyeing the shutter lock!}
        }
    - else:
        {is_infected:
            {lang_ko:
                어제부터라고 했다가 금세 사흘 전이라며 말을 바꾼다. 마른기침 사이로 축축한 가래 소리가 섞여 있다.
            - else:
                Changes their story from yesterday to three days ago while hiding a wet rattle in their chest.
            }
        - else:
            {lang_ko:
                혹한에 노출된 지 얼마 안 돼 이가 부딪히며 떨고 있다. 전형적인 저체온·동상 반응이다.
            - else:
                Teeth chattering steadily from acute windchill—classic harmless frostbite chills.
            }
        }
    }
    -> ask_loop
+ {questions_left < 2} [{lang_ko:심문 종료 및 판정 기록|End Check & Log Verdict}]
    -> verdict

= verdict
{is_spy:
    ~ verdict_code = 3
    {lang_ko:
        판정: 약탈단 첩자 의심 최고조! [카드 정지] 시 휴대 부품을 노획할 수 있습니다.
    - else:
        VERDICT: Probable raider scout! [Revoke Pass] to seize contraband safely.
    }
- else:
    {is_infected:
        ~ verdict_code = 2
        {lang_ko:
            판정: 포자 은폐 모순 적발! [음압 격리 입역]을 강력 권장합니다.
        - else:
            VERDICT: Spore concealment suspected! [Admit & Quarantine] strongly advised.
        }
    - else:
        ~ verdict_code = 1
        {lang_ko:
            판정: 진술 일치 — 단순 동상 또는 정상 방문객으로 보입니다.
        - else:
            VERDICT: Consistent testimony—likely frostbite fever or clean survivor.
        }
    }
}
-> DONE
