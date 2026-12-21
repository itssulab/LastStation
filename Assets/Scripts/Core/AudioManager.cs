using System.Collections.Generic;
using UnityEngine;

namespace LastStation
{
    /// <summary>
    /// Centralized audio manager supporting dual-source BGM crossfade,
    /// 3 live state-linked ambience layers, 8-channel round-robin SFX pool,
    /// and 80ms throttled UI slider ticks. Safely no-ops when .ogg clips are absent.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        // A. UI & SCADA Terminal (8)
        public const string SFX_UI_CLICK = "SFX_UI_CLICK";
        public const string SFX_UI_CONFIRM = "SFX_UI_CONFIRM";
        public const string SFX_UI_DENY = "SFX_UI_DENY";
        public const string SFX_UI_SLIDER_TICK = "SFX_UI_SLIDER_TICK";
        public const string SFX_UI_MODAL_OPEN = "SFX_UI_MODAL_OPEN";
        public const string SFX_UI_MODAL_CLOSE = "SFX_UI_MODAL_CLOSE";
        public const string SFX_SCADA_LOG = "SFX_SCADA_LOG";
        public const string SFX_RADIO_STATIC = "SFX_RADIO_STATIC";

        // B. B1 Gate / Quarantine / Raiders (7)
        public const string SFX_GATE_KNOCK = "SFX_GATE_KNOCK";
        public const string SFX_CCTV_SCAN = "SFX_CCTV_SCAN";
        public const string SFX_TURNSTILE_PASS = "SFX_TURNSTILE_PASS";
        public const string SFX_AIRLOCK_HISS = "SFX_AIRLOCK_HISS";
        public const string SFX_SHUTTER_SLAM = "SFX_SHUTTER_SLAM";
        public const string SFX_RAIDER_ALARM = "SFX_RAIDER_ALARM";
        public const string SFX_RAIDER_CLASH = "SFX_RAIDER_CLASH";

        // C. B2 Living / B3 Plant / Upgrades (6)
        public const string SFX_MED_INJECT = "SFX_MED_INJECT";
        public const string SFX_MIST_SPRAY = "SFX_MIST_SPRAY";
        public const string SFX_BUILD_UPGRADE = "SFX_BUILD_UPGRADE";
        public const string SFX_SLOT_SWAP = "SFX_SLOT_SWAP";
        public const string SFX_BLACKOUT_DOWN = "SFX_BLACKOUT_DOWN";
        public const string SFX_BIO_ALERT = "SFX_BIO_ALERT";

        // D. B4 Line 5 / 00:00 Midnight Train / Endings (7)
        public const string SFX_TRAIN_DEPART = "SFX_TRAIN_DEPART";
        public const string SFX_EVENT_SUCCESS = "SFX_EVENT_SUCCESS";
        public const string SFX_EVENT_HAZARD = "SFX_EVENT_HAZARD";
        public const string SFX_GHOST_TRAIN_HORN = "SFX_GHOST_TRAIN_HORN";
        public const string SFX_INVOICE_STAMP = "SFX_INVOICE_STAMP";
        public const string SFX_CHIP_UNLOCK = "SFX_CHIP_UNLOCK";
        public const string SFX_FLOODGATE_BREACH = "SFX_FLOODGATE_BREACH";

        // E. Ambience (3) & BGM (3)
        public const string AMB_BLIZZARD = "AMB_BLIZZARD";
        public const string AMB_GENERATOR = "AMB_GENERATOR";
        public const string AMB_SUMP_DRIP = "AMB_SUMP_DRIP";
        public const string BGM_STATION_DAY = "BGM_STATION_DAY";
        public const string BGM_MIDNIGHT_LINE0 = "BGM_MIDNIGHT_LINE0";
        public const string BGM_CRISIS_CLIMAX = "BGM_CRISIS_CLIMAX";

        private const string PrefVolMaster = "LS_VolMaster";
        private const string PrefVolBgm = "LS_VolBgm";
        private const string PrefVolSfx = "LS_VolSfx";
        private const string PrefMute = "LS_Mute";

        private struct SfxProfile
        {
            public float vol;
            public float minPitch;
            public float maxPitch;
            public SfxProfile(float v, float pMin = 1f, float pMax = 1f)
            {
                vol = v;
                minPitch = pMin;
                maxPitch = pMax;
            }
        }

        private static readonly Dictionary<string, SfxProfile> SfxProfiles = new Dictionary<string, SfxProfile>
        {
            { SFX_UI_CLICK,         new SfxProfile(0.55f, 0.97f, 1.03f) },
            { SFX_UI_CONFIRM,       new SfxProfile(0.65f) },
            { SFX_UI_DENY,          new SfxProfile(0.60f, 0.95f, 0.95f) },
            { SFX_UI_SLIDER_TICK,   new SfxProfile(0.30f, 0.85f, 1.25f) },
            { SFX_UI_MODAL_OPEN,    new SfxProfile(0.50f) },
            { SFX_UI_MODAL_CLOSE,   new SfxProfile(0.45f) },
            { SFX_SCADA_LOG,        new SfxProfile(0.35f) },
            { SFX_RADIO_STATIC,     new SfxProfile(0.50f, 0.92f, 1.05f) },
            { SFX_GATE_KNOCK,       new SfxProfile(0.70f, 0.88f, 0.96f) },
            { SFX_CCTV_SCAN,        new SfxProfile(0.45f, 1.10f, 1.10f) },
            { SFX_TURNSTILE_PASS,   new SfxProfile(0.65f) },
            { SFX_AIRLOCK_HISS,     new SfxProfile(0.55f, 1.15f, 1.15f) },
            { SFX_SHUTTER_SLAM,     new SfxProfile(0.75f, 0.85f, 0.85f) },
            { SFX_RAIDER_ALARM,     new SfxProfile(0.75f) },
            { SFX_RAIDER_CLASH,     new SfxProfile(0.80f, 0.90f, 1.05f) },
            { SFX_MED_INJECT,       new SfxProfile(0.60f, 1.10f, 1.10f) },
            { SFX_MIST_SPRAY,       new SfxProfile(0.65f, 1.20f, 1.20f) },
            { SFX_BUILD_UPGRADE,    new SfxProfile(0.75f, 0.95f, 0.95f) },
            { SFX_SLOT_SWAP,        new SfxProfile(0.55f) },
            { SFX_BLACKOUT_DOWN,    new SfxProfile(0.85f, 0.80f, 0.80f) },
            { SFX_BIO_ALERT,        new SfxProfile(0.75f, 0.65f, 0.65f) },
            { SFX_TRAIN_DEPART,     new SfxProfile(0.70f, 0.85f, 0.85f) },
            { SFX_EVENT_SUCCESS,    new SfxProfile(0.65f, 0.95f, 0.95f) },
            { SFX_EVENT_HAZARD,     new SfxProfile(0.80f, 0.85f, 0.85f) },
            { SFX_GHOST_TRAIN_HORN, new SfxProfile(0.80f, 0.60f, 0.60f) },
            { SFX_INVOICE_STAMP,    new SfxProfile(0.70f, 0.90f, 0.90f) },
            { SFX_CHIP_UNLOCK,      new SfxProfile(0.75f) },
            { SFX_FLOODGATE_BREACH, new SfxProfile(0.90f, 0.75f, 0.75f) }
        };

        private AudioSource _bgmActive;
        private AudioSource _bgmFadeOut;
        private readonly AudioSource[] _ambientSources = new AudioSource[3];
        private readonly AudioSource[] _sfxPool = new AudioSource[8];
        private AudioSource _uiSource;
        private int _sfxCursor;

        private readonly Dictionary<string, AudioClip> _clipCache = new Dictionary<string, AudioClip>();
        private string _currentBgmId = "";
        private float _bgmFadeTimer = 1.5f;
        private const float BgmCrossfadeSec = 1.5f;
        private const float BgmBaseVol = 0.38f;
        private const float SliderCooldownSec = 0.08f;
        private float _lastSliderTickTime = -1f;

        private float _masterVol = 1f;
        private float _bgmVol = 0.85f;
        private float _sfxVol = 0.95f;
        private bool _muted;

        public static bool IsMuted => Instance != null && Instance._muted;
        public static float MasterVolume => Instance != null ? Instance._masterVol : 1f;
        public static float BgmVolume => Instance != null ? Instance._bgmVol : 0.85f;
        public static float SfxVolume => Instance != null ? Instance._sfxVol : 0.95f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            Instance = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _masterVol = PlayerPrefs.GetFloat(PrefVolMaster, 1f);
            _bgmVol = PlayerPrefs.GetFloat(PrefVolBgm, 0.85f);
            _sfxVol = PlayerPrefs.GetFloat(PrefVolSfx, 0.95f);
            _muted = PlayerPrefs.GetInt(PrefMute, 0) != 0;

            _bgmActive = CreateChannel("BGM_A", true);
            _bgmFadeOut = CreateChannel("BGM_B", true);

            string[] ambIds = { AMB_BLIZZARD, AMB_GENERATOR, AMB_SUMP_DRIP };
            for (int i = 0; i < 3; i++)
            {
                _ambientSources[i] = CreateChannel(ambIds[i], true);
                var clip = LoadClip("Ambience", ambIds[i]);
                if (clip != null)
                {
                    _ambientSources[i].clip = clip;
                    _ambientSources[i].volume = 0f;
                    _ambientSources[i].Play();
                }
            }

            for (int i = 0; i < _sfxPool.Length; i++)
                _sfxPool[i] = CreateChannel($"SFX_{i}", false);

            _uiSource = CreateChannel("UI_Source", false);
        }

        private AudioSource CreateChannel(string childName, bool loop)
        {
            var go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.loop = loop;
            src.spatialBlend = 0f;
            return src;
        }

        private AudioClip LoadClip(string folder, string clipId)
        {
            if (string.IsNullOrEmpty(clipId)) return null;
            string path = $"Audio/{folder}/{clipId}";
            if (_clipCache.TryGetValue(path, out var cached))
                return cached;
            var clip = Resources.Load<AudioClip>(path);
            _clipCache[path] = clip; // Cache null too so missing .ogg files never thrash Resources.Load
            return clip;
        }

        private void Update()
        {
            float muteMult = _muted ? 0f : _masterVol;
            var s = GameManager.Instance != null ? GameManager.Instance.State : null;

            // 1. Auto-route BGM based on game phase / crisis
            if (s != null)
            {
                bool line0Mode = s.phase == DayPhase.MidnightTrain
                                 || s.activeStoryKnot == "INTERLUDE_LINE0_TRUTH"
                                 || (s.pendingExpedition != null && s.pendingExpedition.active && s.pendingExpedition.eventId != null && s.pendingExpedition.eventId.StartsWith("EVT_LINE0"));
                bool crisisMode = s.activeCrisis != CrisisType.None
                                  || s.day >= 15
                                  || (s.pendingExpedition != null && s.pendingExpedition.active && s.pendingExpedition.targetStationId == "528");
                string targetBgm = line0Mode ? BGM_MIDNIGHT_LINE0 : (crisisMode ? BGM_CRISIS_CLIMAX : BGM_STATION_DAY);
                if (targetBgm != _currentBgmId)
                    CrossfadeBgm(targetBgm);
            }

            // 2. Smooth BGM crossfade
            if (_bgmFadeTimer < BgmCrossfadeSec)
            {
                _bgmFadeTimer += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(_bgmFadeTimer / BgmCrossfadeSec);
                if (_bgmActive != null && _bgmActive.clip != null)
                    _bgmActive.volume = BgmBaseVol * _bgmVol * muteMult * t;
                if (_bgmFadeOut != null && _bgmFadeOut.clip != null)
                    _bgmFadeOut.volume = BgmBaseVol * _bgmVol * muteMult * (1f - t);
                if (t >= 1f && _bgmFadeOut != null && _bgmFadeOut.isPlaying)
                    _bgmFadeOut.Stop();
            }
            else if (_bgmActive != null && _bgmActive.clip != null)
            {
                _bgmActive.volume = BgmBaseVol * _bgmVol * muteMult;
            }

            // 3. State-linked 3-layer Ambience
            if (s != null)
            {
                float temp = FacilitySystem.GetSurfaceTemp(s);
                float blizzardTarget = Mathf.Lerp(0.08f, 0.35f, Mathf.InverseLerp(-15f, -75f, temp)) * muteMult * _sfxVol;
                float avgLoad = (s.pumpRatio + s.ventRatio + s.heatRatio) / 3f;
                float genTarget = s.blackoutDays > 0 ? 0f : 0.24f * muteMult * _sfxVol;
                float genPitch = Mathf.Lerp(0.85f, 1.15f, Mathf.Clamp01(avgLoad / 1.2f));
                float sumpTarget = Mathf.Lerp(0.05f, 0.30f, s.waterLevel / 100f) * muteMult * _sfxVol;

                float dt = Time.unscaledDeltaTime * 2.5f;
                if (_ambientSources[0] != null) _ambientSources[0].volume = Mathf.Lerp(_ambientSources[0].volume, blizzardTarget, dt);
                if (_ambientSources[1] != null)
                {
                    _ambientSources[1].volume = Mathf.Lerp(_ambientSources[1].volume, genTarget, dt);
                    _ambientSources[1].pitch = Mathf.Lerp(_ambientSources[1].pitch, genPitch, dt);
                }
                if (_ambientSources[2] != null) _ambientSources[2].volume = Mathf.Lerp(_ambientSources[2].volume, sumpTarget, dt);
            }
        }

        private void CrossfadeBgm(string bgmId)
        {
            _currentBgmId = bgmId;
            var clip = LoadClip("BGM", bgmId);
            if (clip == null || _bgmActive == null || _bgmFadeOut == null) return;

            var prev = _bgmActive;
            _bgmActive = _bgmFadeOut;
            _bgmFadeOut = prev;

            _bgmActive.clip = clip;
            _bgmActive.volume = 0f;
            _bgmActive.Play();
            _bgmFadeTimer = 0f;
        }

        private void PlayInternal(string clipId, float? overridePitch = null)
        {
            if (_muted || string.IsNullOrEmpty(clipId)) return;
            var clip = LoadClip("SFX", clipId);
            if (clip == null) return;

            var profile = SfxProfiles.TryGetValue(clipId, out var p) ? p : new SfxProfile(0.6f);
            float vol = profile.vol * _sfxVol * _masterVol;
            float pitch = overridePitch ?? (Mathf.Approximately(profile.minPitch, profile.maxPitch)
                ? profile.minPitch
                : Random.Range(profile.minPitch, profile.maxPitch));

            if (clipId == SFX_UI_SLIDER_TICK || clipId == SFX_UI_CLICK)
            {
                if (_uiSource == null) return;
                _uiSource.pitch = pitch;
                _uiSource.PlayOneShot(clip, vol);
                return;
            }

            if (_sfxPool.Length == 0) return;
            var src = _sfxPool[_sfxCursor];
            _sfxCursor = (_sfxCursor + 1) % _sfxPool.Length;
            if (src == null) return;
            src.pitch = pitch;
            src.PlayOneShot(clip, vol);
        }

        public static void PlaySfx(string clipId)
        {
            if (Instance == null) return;
            Instance.PlayInternal(clipId);
        }

        public static void PlayUiClick()
        {
            if (Instance == null) return;
            Instance.PlayInternal(SFX_UI_CLICK);
        }

        public static void PlaySliderTick(float normalizedValue0To12)
        {
            if (Instance == null) return;
            float now = Time.unscaledTime;
            if (now - Instance._lastSliderTickTime < SliderCooldownSec) return;
            Instance._lastSliderTickTime = now;
            float pitch = Mathf.Lerp(0.85f, 1.25f, Mathf.InverseLerp(0f, 1.2f, normalizedValue0To12));
            Instance.PlayInternal(SFX_UI_SLIDER_TICK, pitch);
        }

        public static void ToggleMute()
        {
            if (Instance == null) return;
            Instance._muted = !Instance._muted;
            PlayerPrefs.SetInt(PrefMute, Instance._muted ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static void SetVolumes(float master, float bgm, float sfx)
        {
            if (Instance == null) return;
            Instance._masterVol = Mathf.Clamp01(master);
            Instance._bgmVol = Mathf.Clamp01(bgm);
            Instance._sfxVol = Mathf.Clamp01(sfx);
            PlayerPrefs.SetFloat(PrefVolMaster, Instance._masterVol);
            PlayerPrefs.SetFloat(PrefVolBgm, Instance._bgmVol);
            PlayerPrefs.SetFloat(PrefVolSfx, Instance._sfxVol);
            PlayerPrefs.Save();
        }
    }
}
