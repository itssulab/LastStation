using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace LastStation
{
    public static class SaveSystem
    {
        public const int CurrentSaveVersion = 3;
        private static string SavePath => Path.Combine(Application.persistentDataPath, "laststation_save.json");

        public static bool HasSave()
        {
            return File.Exists(SavePath);
        }

        public static void Save(GameState state)
        {
            if (state == null) return;
            try
            {
                state.saveVersion = CurrentSaveVersion;
                string json = JsonUtility.ToJson(state, true);
                File.WriteAllText(SavePath, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to save: {ex.Message}");
            }
        }

        public static GameState Load()
        {
            if (!HasSave()) return null;
            try
            {
                string json = File.ReadAllText(SavePath, Encoding.UTF8);
                var loaded = JsonUtility.FromJson<GameState>(json);
                if (loaded == null || loaded.saveVersion < CurrentSaveVersion)
                {
                    DeleteSave();
                    return null;
                }
                return loaded;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to load: {ex.Message}");
                return null;
            }
        }

        public static void DeleteSave()
        {
            try
            {
                if (File.Exists(SavePath))
                    File.Delete(SavePath);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to delete save: {ex.Message}");
            }
        }
    }
}
