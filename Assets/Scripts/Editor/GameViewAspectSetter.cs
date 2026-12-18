#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace LastStation.EditorTools
{
    [InitializeOnLoad]
    public static class GameViewAspectSetter
    {
        static GameViewAspectSetter()
        {
            EditorApplication.delayCall += TrySwitchFreeAspectTo16x9;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode || state == PlayModeStateChange.EnteredPlayMode)
                EditorApplication.delayCall += TrySwitchFreeAspectTo16x9;
        }

        public static void TrySwitchFreeAspectTo16x9()
        {
            try
            {
                var gvType = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
                if (gvType == null) return;

                var windows = Resources.FindObjectsOfTypeAll(gvType);
                if (windows == null || windows.Length == 0) return;

                var selIdxProp = gvType.GetProperty("selectedSizeIndex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                var currentGroupProp = gvType.GetProperty("currentGameViewSizeGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (selIdxProp == null) return;

                for (int w = 0; w < windows.Length; w++)
                {
                    var gv = windows[w] as EditorWindow;
                    if (gv == null) continue;

                    int curIdx = (int)selIdxProp.GetValue(gv, null);
                    if (curIdx != 0) continue; // Only override if currently Free Aspect (index 0)

                    int targetIdx = Find16x9Index(currentGroupProp != null ? currentGroupProp.GetValue(gv, null) : null);
                    if (targetIdx > 0)
                    {
                        selIdxProp.SetValue(gv, targetIdx, null);
                        gv.Repaint();
                    }
                }
            }
            catch
            {
                // Ignore Unity internal API differences safely
            }
        }

        private static int Find16x9Index(object sizeGroup)
        {
            if (sizeGroup == null) return 1;
            var groupType = sizeGroup.GetType();
            var getTotalCount = groupType.GetMethod("GetTotalCount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            var getGameViewSize = groupType.GetMethod("GetGameViewSize", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (getTotalCount == null || getGameViewSize == null) return 1;

            int count = (int)getTotalCount.Invoke(sizeGroup, null);
            int fallback16x9 = -1;
            for (int i = 1; i < count; i++)
            {
                object sz = getGameViewSize.Invoke(sizeGroup, new object[] { i });
                if (sz == null) continue;
                var szType = sz.GetType();
                string disp = szType.GetProperty("displayText", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(sz, null) as string ?? "";
                if (disp.Contains("1920") && disp.Contains("1080")) return i;
                if (fallback16x9 < 0 && disp.Contains("16:9")) fallback16x9 = i;
            }
            return fallback16x9 > 0 ? fallback16x9 : (count > 1 ? 1 : -1);
        }
    }
}
#endif
