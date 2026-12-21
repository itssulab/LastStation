using System.Collections.Generic;
using UnityEngine;

namespace LastStation
{
    /// <summary>
    /// 60 Seconds!-style delayed consequence ("Echo") queue and Morning Survival Journal helper.
    /// Decisions made today return 2-3 days later with concrete, named consequences.
    /// </summary>
    public static class EchoSystem
    {
        public static void AddJournalEntry(GameState s, int priority, string textKo, string textEn, int severity = 0)
        {
            if (s == null) return;
            if (s.morningJournal == null) s.morningJournal = new List<JournalEntry>();
            s.morningJournal.Add(new JournalEntry
            {
                priority = priority,
                severity = severity,
                textKo = textKo,
                textEn = textEn
            });
        }

        public static void ScheduleEcho(GameState s, int delayDays, string echoId, string actorKo, string actorEn)
        {
            if (s == null || string.IsNullOrEmpty(echoId)) return;
            if (s.echoQueue == null) s.echoQueue = new List<PendingEcho>();
            s.echoQueue.Add(new PendingEcho
            {
                triggerDay = s.day + Mathf.Max(1, delayDays),
                originDay = s.day,
                echoId = echoId,
                actorNameKo = actorKo ?? "",
                actorNameEn = actorEn ?? ""
            });
        }

        public static void ProcessDueEchoes(GameState s)
        {
            if (s == null || s.echoQueue == null || s.echoQueue.Count == 0) return;

            for (int i = s.echoQueue.Count - 1; i >= 0; i--)
            {
                var echo = s.echoQueue[i];
                if (echo == null || echo.triggerDay > s.day) continue;
                s.echoQueue.RemoveAt(i);
                ResolveEcho(s, echo);
            }
        }

        private static void ResolveEcho(GameState s, PendingEcho echo)
        {
            int daysAgo = Mathf.Max(1, s.day - echo.originDay);
            string actorKo = string.IsNullOrEmpty(echo.actorNameKo) ? "그 방문자" : echo.actorNameKo;
            string actorEn = string.IsNullOrEmpty(echo.actorNameEn) ? "that visitor" : echo.actorNameEn;

            switch (echo.echoId)
            {
                case "rejected_revenge":
                {
                    int fuelLost = Mathf.Min(s.fuel, 140);
                    s.fuel -= fuelLost;
                    s.discontent = Mathf.Clamp(s.discontent + 6f, 0f, 100f);
                    string ko = $"{daysAgo}일 전 셔터 밖으로 내몬 [{actorKo}]이(가) 외부 환기구 약점을 약탈단에 넘겼다! 야간 침입 소동으로 경유 {fuelLost}L가 유출됐다.";
                    string en = $"{daysAgo}d after you turned away [{actorEn}], they sold our vent shaft layout to raiders! Overnight sabotage drained {fuelLost}L diesel.";
                    AddJournalEntry(s, 85, ko, en, 2);
                    FacilitySystem.AddScadaLog(s, $"[인과 회수] {ko}", $"[ECHO] {en}");
                    break;
                }
                case "admitted_cough_burst":
                {
                    s.contamination = Mathf.Clamp(s.contamination + 9f, 0f, 100f);
                    string ko = $"{daysAgo}일 전 격리 없이 들인 [{actorKo}] 쪽 침상에서 밤새 심한 기침이 터졌다. B2 공기가 달큰한 포자 냄새로 무거워졌다.";
                    string en = $"Violent coughing erupted overnight near the bunk of [{actorEn}] (admitted {daysAgo}d ago unquarantined). A sweet fungal tang hangs over B2.";
                    AddJournalEntry(s, 82, ko, en, 2);
                    FacilitySystem.AddScadaLog(s, $"[인과 회수] {ko}", $"[ECHO] {en}");
                    break;
                }
                case "captive_gift":
                {
                    s.fuel = Mathf.Min(s.maxFuel, s.fuel + 150);
                    s.food += 6;
                    s.discontent = Mathf.Max(0f, s.discontent - 5f);
                    string ko = $"{daysAgo}일 전 터널에서 풀어 준 포로가 새벽 B1 셔터 앞에 방수 보급함(경유 +150L · 식량 +6)과 감사 쪽지를 두고 떠났다.";
                    string en = $"The captive you freed {daysAgo}d ago left a waterproof crate (+150L Fuel · +6 Food) and a thank-you note outside B1 before dawn.";
                    AddJournalEntry(s, 72, ko, en, 0);
                    FacilitySystem.AddScadaLog(s, $"[인과 회수] {ko}", $"[ECHO] {en}");
                    break;
                }
                case "overclock_crack":
                {
                    s.waterLevel = Mathf.Clamp(s.waterLevel + 10f, 0f, 100f);
                    FacilitySystem.ModifyTrust(s, -1, 0, 0);
                    string engKo = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Engineer, true);
                    string engEn = FacilitySystem.GetSpecialistDisplayName(s, SpecialistRole.Engineer, false);
                    string ko = $"{daysAgo}일 전 발전기를 무리하게 과출력한 여파로 B3 배수관 이음새에 균열이 갔다! {engKo}이(가) 혀를 찼다. (수위 +10%)";
                    string en = $"The generator overclock from {daysAgo}d ago finally cracked a B3 sump weld! {engEn} curses under breath. (+10% Water)";
                    AddJournalEntry(s, 78, ko, en, 1);
                    FacilitySystem.AddScadaLog(s, $"[인과 회수] {ko}", $"[ECHO] {en}");
                    break;
                }
                case "mystery_reveal":
                {
                    int outcome = GameRng.NextInt(s, 4);
                    ResidentData stranger = null;
                    if (s.residents != null)
                    {
                        for (int i = 0; i < s.residents.Count; i++)
                        {
                            if (s.residents[i].isMystery && (s.residents[i].nameKo == actorKo || s.residents[i].nameEn == actorEn))
                            {
                                stranger = s.residents[i];
                                break;
                            }
                        }
                    }

                    if (outcome == 0)
                    {
                        // Benefactor: Unlock an unowned Protocol Chip or drop +320L Fuel & +2 Parts + cure 1 sick/injured
                        string bonusKo, bonusEn;
                        string grantedChipNameKo = "", grantedChipNameEn = "";
                        for (int i = 0; i < ContentDatabase.Chips.Count; i++)
                        {
                            var chip = ContentDatabase.Chips[i];
                            if (chip != null && !FacilitySystem.HasChip(s, chip.chipId))
                            {
                                s.unlockedChips.Add(chip.chipId);
                                grantedChipNameKo = chip.nameKo;
                                grantedChipNameEn = chip.nameEn;
                                break;
                            }
                        }
                        if (!string.IsNullOrEmpty(grantedChipNameKo))
                        {
                            bonusKo = $"프로토콜 칩 [{grantedChipNameKo}] 획득";
                            bonusEn = $"Protocol Chip [{grantedChipNameEn}] unlocked";
                        }
                        else
                        {
                            s.fuel = Mathf.Min(s.maxFuel, s.fuel + 320);
                            s.parts += 2;
                            bonusKo = "경유 +320L · 부품 +2";
                            bonusEn = "+320L Fuel · +2 Parts";
                        }

                        if (s.residents != null)
                        {
                            for (int i = 0; i < s.residents.Count; i++)
                            {
                                var r = s.residents[i];
                                if (r.injuryDaysLeft > 0 || r.isConfirmedInfected || r.isQuarantined)
                                {
                                    r.injuryDaysLeft = 0;
                                    r.sporeStage = SporeStage.Clean;
                                    r.isConfirmedInfected = false;
                                    r.isInfectedLatent = false;
                                    r.isQuarantined = false;
                                    r.isObservationOnly = false;
                                    r.quarantineDaysLeft = 0;
                                    bonusKo += $" · {r.nameKo} 완치";
                                    bonusEn += $" · {r.nameEn} cured";
                                    break;
                                }
                            }
                        }
                        if (stranger != null) stranger.isMystery = false;
                        string ko = $"{daysAgo}일 전 들어온 정체불명의 [{actorKo}]이(가) 새벽에 관제실에 귀중한 선물을 남기고 정체를 밝혔다! ({bonusKo})";
                        string en = $"The mysterious [{actorEn}] revealed their true nature at dawn with a rare gift! ({bonusEn})";
                        AddJournalEntry(s, 86, ko, en, 0);
                        FacilitySystem.AddScadaLog(s, $"[미지의 방문자] {ko}", $"[MYSTERY] {en}");
                    }
                    else if (outcome == 1)
                    {
                        // Mad Oddball: +10% contamination, +10% discontent, turns Feral or vanishes
                        s.contamination = Mathf.Clamp(s.contamination + 10f, 0f, 100f);
                        s.discontent = Mathf.Clamp(s.discontent + 10f, 0f, 100f);
                        if (stranger != null)
                        {
                            if (GameRng.NextInt(s, 2) == 0)
                            {
                                stranger.sanity = SanityState.Feral;
                                stranger.isMystery = false;
                            }
                            else
                            {
                                FacilitySystem.ClearFloorSlotsFor(s, stranger.id);
                                s.residents.Remove(stranger);
                            }
                        }
                        string ko = $"{daysAgo}일 전 합류한 [{actorKo}]이(가) 밤새 알 수 없는 기호를 벽에 그리며 배기구에 오물을 쏟았다! (포자 +10% · 불만 +10%)";
                        string en = $"[{actorEn}] snapped overnight—scrawling cryptic runes and fouling a vent shaft! (+10% Spore · +10% Unrest)";
                        AddJournalEntry(s, 88, ko, en, 2);
                        FacilitySystem.AddScadaLog(s, $"[미지의 방문자] {ko}", $"[MYSTERY] {en}");
                    }
                    else if (outcome == 2)
                    {
                        // Cryptic Savant: +2 Medkits, +2 Mist, +1 Line 0 anomaly, vanishes
                        s.meds += 2;
                        s.mist += 2;
                        s.line0AnomalyCount++;
                        if (stranger != null)
                        {
                            FacilitySystem.ClearFloorSlotsFor(s, stranger.id);
                            s.residents.Remove(stranger);
                        }
                        string ko = $"[{actorKo}]이(가) 흔적도 없이 사라졌다. 빈 침상 위엔 치료제 2개, 미스트 2통, 그리고 '제0노선에서 다시 만나자'는 쪽지만 남았다.";
                        string en = $"[{actorEn}] vanished without opening a shutter. On the empty bunk sit 2 Medkits, 2 Mist, and a note: 'See you on Line 0.'";
                        AddJournalEntry(s, 84, ko, en, 1);
                        FacilitySystem.AddScadaLog(s, $"[미지의 방문자] {ko}", $"[MYSTERY] {en}");
                    }
                    else
                    {
                        // Quiet Survivor: -5% discontent, -4% contam, settles in as normal citizen
                        s.discontent = Mathf.Max(0f, s.discontent - 5f);
                        s.contamination = Mathf.Max(0f, s.contamination - 4f);
                        if (stranger != null) stranger.isMystery = false;
                        string ko = $"수상해 보였던 [{actorKo}]은(는) 사실 말수 적은 평범한 피난민이었다. 묵묵히 배관 청소를 도와 역내 분위기가 차분해졌다. (불만 -5% · 포자 -4%)";
                        string en = $"Turned out [{actorEn}] was just a quiet, traumatized survivor. They quietly scrubbed the filters and eased B2's tension. (-5% Unrest · -4% Spore)";
                        AddJournalEntry(s, 68, ko, en, 0);
                        FacilitySystem.AddScadaLog(s, $"[미지의 방문자] {ko}", $"[MYSTERY] {en}");
                    }
                    break;
                }
                case "thief_leak":
                {
                    int foodLost = Mathf.Min(s.food, 4);
                    s.food -= foodLost;
                    s.discontent = Mathf.Clamp(s.discontent + 5f, 0f, 100f);
                    string ko = $"{daysAgo}일 전 식량 도난을 눈감아 준 뒤 창고에서 또 통조림 {foodLost}개가 사라졌다. 주민들 사이 수군거림이 커졌다.";
                    string en = $"{daysAgo}d after pardoning the pantry thief, another {foodLost} rations vanished overnight. Angry whispers spread through B2.";
                    AddJournalEntry(s, 75, ko, en, 1);
                    FacilitySystem.AddScadaLog(s, $"[인과 회수] {ko}", $"[ECHO] {en}");
                    break;
                }
            }
        }
    }
}
