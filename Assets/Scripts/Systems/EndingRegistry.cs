using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastStation
{
    public struct EndingMeta
    {
        public string id;
        public bool isVictory;
        public string titleKo;
        public string titleEn;
        public string hintKo;
        public string hintEn;

        public EndingMeta(string id, bool isVictory, string titleKo, string titleEn, string hintKo, string hintEn)
        {
            this.id = id;
            this.isVictory = isVictory;
            this.titleKo = titleKo;
            this.titleEn = titleEn;
            this.hintKo = hintKo;
            this.hintEn = hintEn;
        }
    }

    /// <summary>
    /// Persistent archive of all 17 endings (7 Victory/Hidden + 10 Bad Endings) stored in PlayerPrefs.
    /// </summary>
    public static class EndingRegistry
    {
        private const string PrefKey = "LS_UnlockedEndings";

        public static readonly EndingMeta[] AllEndings =
        {
            // 7 Victory / Hidden Endings
            new EndingMeta("END_ESCAPE_ALL",   true,  "한강 돌파 (전원 탈출)",    "Han River Escape (All)",     "8명 이하로 528 마포 돌파",                  "Breach 528 Mapo with <=8 survivors"),
            new EndingMeta("END_ESCAPE_TRUE",  true,  "2차 왕복 전원 구출 (진엔딩)", "2nd Shuttle True Ending",    "9명 이상에서 2차 왕복 전원 생환",            "Run 2nd shuttle for 9+ survivors"),
            new EndingMeta("END_ESCAPE_EIGHT", true,  "선발대 8인 탈출",         "Vanguard 8 Escape",          "9명 이상에서 8명만 먼저 탈출",               "Evacuate 8 and leave others behind"),
            new EndingMeta("END_LINE0_HIDDEN", true,  "제0노선 탑승 (히든)",      "Line 0 Ghost Train",         "제0노선 공명 후 자정 화차 호출",             "Hail the 00:00 Ghost Train"),
            new EndingMeta("END_AIRLIFT",      true,  "김포 극지 수송기 탈출",    "Gimpo Polar Airlift",        "마커스 암호 해독 + 512 김포 활주로 점화",    "Decode cipher & light 512 Gimpo"),
            new EndingMeta("END_REPUBLIC",     true,  "5호선 지하 공화국 건국",   "Line 5 Underground Republic","서윤과 연맹 체결 + 대형 변전소 개통",        "Sign Seoyun's charter + substation"),
            new EndingMeta("END_SYMBIOSIS",    true,  "심부 포자 공생 정착",      "Bioluminescent Symbiosis",   "전담 의사의 면역 혈청 배양 및 접종",       "Stabilize & inoculate spore serum"),

            // 10 Diverse Bad Endings
            new EndingMeta("BE_PLAGUE",        false, "백색 침묵 (전염병 전멸)",  "White Silence (Plague)",     "포자 전염 방치로 역내 전원 감염·사망",       "Unchecked contagion claims everyone"),
            new EndingMeta("BE_COUP",          false, "양화나루의 반란 (쿠데타)", "Yanghwa Coup (Guard)",       "B1 경호원 생존 상태에서 극심한 불신/폭동",  "Guard seizes control deck"),
            new EndingMeta("BE_RIOT",          false, "무너진 지휘선 (폭동)",     "Broken Command (Riot)",      "불만 100% 돌파로 역장 축출",                 "Unrest hits 100% without Guard"),
            new EndingMeta("BE_MADNESS",       false, "포자 합창 (집단 광기)",    "Spore Chorus (Madness)",     "포자 광기(Feral) 생존자 과반/3명 이상",      "Feral madness overtakes the deck"),
            new EndingMeta("BE_FAMINE",        false, "얼어붙은 식탁 (기아 와해)", "Frozen Table (Famine)",      "식량 고갈 3일 지속으로 내부 붕괴",           "3 consecutive days of zero food"),
            new EndingMeta("BE_RAID",          false, "선로 위의 까마귀 (함락)",  "Crows on the Rail (Raid)",   "B1 약탈단 방어 2회 패배로 셔터 함락",        "Shutter falls after 2 raider breaches"),
            new EndingMeta("BE_ALONE",         false, "마지막 역장 (고독사)",     "The Last Stationmaster",     "모든 동료 상실 후 홀로 3일 버팀",            "Survive 3 days completely alone"),
            new EndingMeta("BE_SABOTAGE",      false, "멈춘 심장 (설비 태업)",    "Stopped Heart (Sabotage)",   "B3 기술자 신뢰 붕괴 + 침수/정전 위기",      "Engineer trust collapses in crisis"),
            new EndingMeta("BE_BLACKOUT",      false, "칠흑의 기관실 (암흑 동결)", "Pitch-Black Plant (Freeze)", "경유 고갈로 연속 정전 한계 도달",            "Exhaust blackout grace days"),
            new EndingMeta("BE_FLOOD",         false, "수몰된 승강장 (전면 침수)", "Submerged Platform (Flood)", "지하수 수위 100% 도달",                      "Station water reaches 100%")
        };

        private static HashSet<string> LoadSet()
        {
            var set = new HashSet<string>();
            string raw = PlayerPrefs.GetString(PrefKey, "");
            if (!string.IsNullOrEmpty(raw))
            {
                string[] parts = raw.Split('|');
                for (int i = 0; i < parts.Length; i++)
                {
                    if (!string.IsNullOrEmpty(parts[i]))
                        set.Add(parts[i]);
                }
            }
            return set;
        }

        public static void Unlock(string endingId)
        {
            if (string.IsNullOrEmpty(endingId)) return;
            var set = LoadSet();
            if (set.Add(endingId))
            {
                var list = new List<string>(set);
                PlayerPrefs.SetString(PrefKey, string.Join("|", list));
                PlayerPrefs.Save();
            }
        }

        public static bool IsUnlocked(string endingId)
        {
            if (string.IsNullOrEmpty(endingId)) return false;
            return LoadSet().Contains(endingId);
        }

        public static int GetUnlockedCount()
        {
            var set = LoadSet();
            int count = 0;
            for (int i = 0; i < AllEndings.Length; i++)
            {
                if (set.Contains(AllEndings[i].id)) count++;
            }
            return count;
        }
    }
}
