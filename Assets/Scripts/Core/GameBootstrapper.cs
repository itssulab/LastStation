using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace LastStation
{
    public static class GameBootstrapper
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Camera.main != null)
            {
                Camera.main.backgroundColor = UITheme.BgConcrete;
            }

            if (Object.FindAnyObjectByType<EventSystem>() == null)
            {
                var esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                Object.DontDestroyOnLoad(esGo);
            }

            var gm = Object.FindAnyObjectByType<GameManager>();
            if (gm == null)
            {
                var gmGo = new GameObject("GameManager");
                gm = gmGo.AddComponent<GameManager>();
            }

            if (Object.FindAnyObjectByType<AudioManager>() == null)
            {
                var audioGo = new GameObject("AudioManager");
                audioGo.AddComponent<AudioManager>();
            }

            var ui = Object.FindAnyObjectByType<PrototypeUIController>();
            if (ui == null)
            {
                var canvasGo = new GameObject("LastStationCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                ui = canvasGo.AddComponent<PrototypeUIController>();
            }

            Loc.LoadSavedLanguage();
            ui.Initialize(gm, showTitleScreen: true);
        }
    }
}
