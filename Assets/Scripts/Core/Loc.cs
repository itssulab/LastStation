using System;
using UnityEngine;

namespace LastStation
{
    public enum GameLang
    {
        KO,
        EN
    }

    public static class Loc
    {
        private const string PrefLang = "LS_Lang";
        public static GameLang Current = GameLang.KO;
        public static event Action OnLanguageChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            OnLanguageChanged = null;
            LoadSavedLanguage();
        }

        public static void LoadSavedLanguage()
        {
            int saved = PlayerPrefs.GetInt(PrefLang, (int)GameLang.KO);
            Current = saved == (int)GameLang.EN ? GameLang.EN : GameLang.KO;
        }

        public static void SetLanguage(GameLang lang)
        {
            if (Current == lang) return;
            Current = lang;
            PlayerPrefs.SetInt(PrefLang, (int)Current);
            PlayerPrefs.Save();
            OnLanguageChanged?.Invoke();
        }

        public static void Toggle()
        {
            SetLanguage(Current == GameLang.KO ? GameLang.EN : GameLang.KO);
        }

        public static string T(string ko, string en)
        {
            return Current == GameLang.KO ? ko : en;
        }
    }
}
