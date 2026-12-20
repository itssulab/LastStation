using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace LastStation
{
    public static class SaveSystem
    {
        public const int CurrentSaveVersion = 5;
        private static string SavePath => Path.Combine(Application.persistentDataPath, "laststation_save.json");
        private static string TmpPath => SavePath + ".tmp";
        private static string BakPath => SavePath + ".bak";

        public static bool HasSave()
        {
            return File.Exists(SavePath) || File.Exists(BakPath);
        }

        public static void Save(GameState state)
        {
            if (state == null) return;
            try
            {
                state.saveVersion = CurrentSaveVersion;
                string json = JsonUtility.ToJson(state, true);
                File.WriteAllText(TmpPath, json, Encoding.UTF8);

                if (File.Exists(SavePath))
                {
                    File.Replace(TmpPath, SavePath, BakPath, true);
                }
                else
                {
                    File.Move(TmpPath, SavePath);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Atomic save failed, falling back: {ex.Message}");
                try
                {
                    if (File.Exists(TmpPath))
                    {
                        File.Copy(TmpPath, SavePath, true);
                        File.Delete(TmpPath);
                    }
                }
                catch (Exception fallbackEx)
                {
                    Debug.LogWarning($"[SaveSystem] Fallback save failed: {fallbackEx.Message}");
                }
            }
        }

        public static GameState Load()
        {
            if (!HasSave()) return null;

            GameState primary = TryLoadFile(SavePath);
            if (primary != null) return primary;

            GameState backup = TryLoadFile(BakPath);
            if (backup != null)
            {
                Debug.LogWarning("[SaveSystem] Primary save corrupted or outdated; recovered from backup.");
                return backup;
            }

            DeleteSave();
            return null;
        }

        private static GameState TryLoadFile(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json)) return null;
                var loaded = JsonUtility.FromJson<GameState>(json);
                if (loaded == null || loaded.saveVersion < CurrentSaveVersion)
                    return null;
                return loaded;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to parse '{path}': {ex.Message}");
                return null;
            }
        }

        public static void DeleteSave()
        {
            TryDelete(SavePath);
            TryDelete(TmpPath);
            TryDelete(BakPath);
        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to delete '{path}': {ex.Message}");
            }
        }
    }
}
