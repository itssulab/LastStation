#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LastStation
{
    public static class LastStationEditorMenu
    {
        [MenuItem("LastStation/Generate Sample ScriptableObject Assets")]
        public static void GenerateAssets()
        {
            ContentDatabase.EnsureInit();
            const string folder = "Assets/Resources/SO";
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            foreach (var st in ContentDatabase.Stations)
            {
                CreateOrUpdateAsset(Object.Instantiate(st), $"{folder}/Station_{st.stationId}.asset");
            }
            foreach (var evt in ContentDatabase.Events)
            {
                CreateOrUpdateAsset(Object.Instantiate(evt), $"{folder}/Event_{evt.eventId}.asset");
            }
            foreach (var chip in ContentDatabase.Chips)
            {
                CreateOrUpdateAsset(Object.Instantiate(chip), $"{folder}/Chip_{chip.chipId}.asset");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[LastStation] Generated ScriptableObject assets under Assets/Resources/SO/");
        }

        [MenuItem("LastStation/Delete Save File")]
        public static void DeleteSave()
        {
            SaveSystem.DeleteSave();
            Debug.Log("[LastStation] Deleted local save file.");
        }

        private static void CreateOrUpdateAsset(Object asset, string path)
        {
            if (File.Exists(path))
            {
                AssetDatabase.DeleteAsset(path);
            }
            AssetDatabase.CreateAsset(asset, path);
        }
    }
}
#endif
