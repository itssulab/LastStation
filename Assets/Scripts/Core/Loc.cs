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
        public static GameLang Current = GameLang.KO;
        public static event Action OnLanguageChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            OnLanguageChanged = null;
        }

        public static void Toggle()
        {
            Current = Current == GameLang.KO ? GameLang.EN : GameLang.KO;
            OnLanguageChanged?.Invoke();
        }

        public static string T(string ko, string en)
        {
            return Current == GameLang.KO ? ko : en;
        }
    }
}
