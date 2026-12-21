using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Coffee.UIEffects;
using Coffee.UIExtensions;
using LitMotion;
using UnityEngine;
using UnityEngine.UI;

namespace LastStation
{
    /// <summary>
    /// Centralized visual polish utilities powered by LitMotion, UIEffect, and ParticleEffectForUGUI.
    /// </summary>
    public static class UIVisualPolish
    {
        private static readonly Dictionary<int, MotionHandle> ActiveHandles = new Dictionary<int, MotionHandle>();
        private static Material _particleMat;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            ActiveHandles.Clear();
            _particleMat = null;
        }

        private static void TrackHandle(int key, MotionHandle handle)
        {
            if (ActiveHandles.TryGetValue(key, out var prev) && prev.IsActive())
                prev.TryCancel();
            ActiveHandles[key] = handle;
        }

        /// <summary>
        /// Smooth modal pop-in (scale + fade) using LitMotion.
        /// </summary>
        public static void AnimateModalPopIn(RectTransform box)
        {
            if (box == null) return;
            AudioManager.PlaySfx(AudioManager.SFX_UI_MODAL_OPEN);
            var cg = box.GetComponent<CanvasGroup>();
            if (cg == null) cg = box.gameObject.AddComponent<CanvasGroup>();

            box.localScale = new Vector3(0.93f, 0.93f, 1f);
            cg.alpha = 0f;

            int scaleKey = RuntimeHelpers.GetHashCode(box);
            var hScale = LMotion.Create(0.93f, 1f, 0.22f)
                .WithEase(Ease.OutBack)
                .Bind(v =>
                {
                    if (box != null) box.localScale = new Vector3(v, v, 1f);
                })
                .AddTo(box.gameObject);
            TrackHandle(scaleKey, hScale);

            int alphaKey = RuntimeHelpers.GetHashCode(cg);
            var hAlpha = LMotion.Create(0f, 1f, 0.18f)
                .WithEase(Ease.OutQuad)
                .Bind(a =>
                {
                    if (cg != null) cg.alpha = a;
                })
                .AddTo(box.gameObject);
            TrackHandle(alphaKey, hAlpha);
        }

        /// <summary>
        /// Horizontal slide-in from the right track for the 00:00 Midnight Ghost Train modal.
        /// </summary>
        public static void AnimateTrainSlideIn(RectTransform box)
        {
            if (box == null) return;
            var cg = box.GetComponent<CanvasGroup>();
            if (cg == null) cg = box.gameObject.AddComponent<CanvasGroup>();

            Vector2 targetPos = Vector2.zero;
            Vector2 startPos = new Vector2(180f, 0f);
            box.anchoredPosition = startPos;
            cg.alpha = 0f;

            int posKey = RuntimeHelpers.GetHashCode(box);
            var hPos = LMotion.Create(startPos, targetPos, 0.38f)
                .WithEase(Ease.OutCubic)
                .Bind(p =>
                {
                    if (box != null) box.anchoredPosition = p;
                })
                .AddTo(box.gameObject);
            TrackHandle(posKey, hPos);

            int alphaKey = RuntimeHelpers.GetHashCode(cg);
            var hAlpha = LMotion.Create(0f, 1f, 0.26f)
                .WithEase(Ease.OutQuad)
                .Bind(a =>
                {
                    if (cg != null) cg.alpha = a;
                })
                .AddTo(box.gameObject);
            TrackHandle(alphaKey, hAlpha);
        }

        /// <summary>
        /// Subtle tactile scale punch on button click using LitMotion.
        /// </summary>
        public static void PunchButton(RectTransform rt)
        {
            if (rt == null || !rt.gameObject.activeInHierarchy) return;
            int key = RuntimeHelpers.GetHashCode(rt);
            var h = LMotion.Create(0.95f, 1f, 0.14f)
                .WithEase(Ease.OutBack)
                .Bind(s =>
                {
                    if (rt != null) rt.localScale = new Vector3(s, s, 1f);
                })
                .AddTo(rt.gameObject);
            TrackHandle(key, h);
        }

        /// <summary>
        /// Horizontal alert shake for raids, blackouts, or danger thresholds.
        /// </summary>
        public static void ShakeRect(RectTransform rt, float strength = 10f, float duration = 0.32f)
        {
            if (rt == null || !rt.gameObject.activeInHierarchy) return;
            Vector2 origin = rt.anchoredPosition;
            int key = RuntimeHelpers.GetHashCode(rt) ^ 0x55AA;
            var h = LMotion.Shake.Create(origin, new Vector2(strength, 0f), duration)
                .Bind(p =>
                {
                    if (rt != null) rt.anchoredPosition = p;
                })
                .AddTo(rt.gameObject);
            TrackHandle(key, h);
        }

        /// <summary>
        /// Applies authentic monochrome/retro CCTV scan & chromatic aberration via UIEffect v5.
        /// Works directly inside ScreenSpaceOverlay canvases without extra cameras.
        /// </summary>
        public static void ApplyCctvEffect(Image target, bool isAlert)
        {
            if (target == null) return;
            var fx = target.GetComponent<UIEffect>();
            if (fx == null) fx = target.gameObject.AddComponent<UIEffect>();

            if (isAlert)
            {
                fx.toneFilter = ToneFilter.Grayscale;
                fx.toneIntensity = 0.45f;
                fx.samplingFilter = SamplingFilter.None;
                fx.samplingIntensity = 0f;
                fx.colorFilter = ColorFilter.Multiply;
                fx.color = new Color(1f, 0.52f, 0.52f, 1f);
                fx.colorIntensity = 0.65f;
            }
            else
            {
                fx.toneFilter = ToneFilter.Retro;
                fx.toneIntensity = 0.25f;
                fx.samplingFilter = SamplingFilter.None;
                fx.samplingIntensity = 0f;
                fx.colorFilter = ColorFilter.None;
                fx.colorIntensity = 0f;
            }
        }

        /// <summary>
        /// Smoothly tweens a filled gauge bar's fillAmount using LitMotion.
        /// </summary>
        public static void AnimateBarFill(Image fillImg, float targetRatio01)
        {
            if (fillImg == null) return;
            float target = targetRatio01 <= 0.001f ? 0f : Mathf.Max(0.04f, Mathf.Clamp01(targetRatio01));
            float start = fillImg.fillAmount;
            if (Mathf.Abs(start - target) < 0.002f)
            {
                fillImg.fillAmount = target;
                return;
            }

            int key = RuntimeHelpers.GetHashCode(fillImg);
            var h = LMotion.Create(start, target, 0.28f)
                .WithEase(Ease.OutCubic)
                .Bind(v =>
                {
                    if (fillImg != null) fillImg.fillAmount = v;
                })
                .AddTo(fillImg.gameObject);
            TrackHandle(key, h);
        }

        /// <summary>
        /// Reveals the newest top line of SCADA logs with a typewriter effect while keeping history visible.
        /// </summary>
        public static void AnimateTypewriter(Text target, string fullText, int highlightLineLen)
        {
            if (target == null) return;
            if (string.IsNullOrEmpty(fullText) || highlightLineLen <= 0 || highlightLineLen > fullText.Length)
            {
                target.text = fullText;
                return;
            }

            string rest = fullText.Length > highlightLineLen ? fullText.Substring(highlightLineLen) : "";
            string firstLine = fullText.Substring(0, highlightLineLen);
            int key = RuntimeHelpers.GetHashCode(target);
            var h = LMotion.Create(0, firstLine.Length, 0.35f)
                .WithEase(Ease.Linear)
                .Bind(len =>
                {
                    if (target != null)
                        target.text = firstLine.Substring(0, Mathf.Clamp(len, 0, firstLine.Length)) + rest;
                })
                .AddTo(target.gameObject);
            TrackHandle(key, h);
        }

        /// <summary>
        /// Glides the B4 motorcar sprite down the rail into the tunnel portal on dispatch.
        /// </summary>
        public static void AnimateMotorcarLaunch(RectTransform motorcarRt)
        {
            if (motorcarRt == null || !motorcarRt.gameObject.activeInHierarchy) return;
            Vector2 start = motorcarRt.anchoredPosition;
            Vector2 end = start + new Vector2(140f, 0f);
            int key = RuntimeHelpers.GetHashCode(motorcarRt);
            var h = LMotion.Create(start, end, 0.45f)
                .WithEase(Ease.InCubic)
                .WithOnComplete(() =>
                {
                    if (motorcarRt != null) motorcarRt.anchoredPosition = start;
                })
                .Bind(p =>
                {
                    if (motorcarRt != null) motorcarRt.anchoredPosition = p;
                })
                .AddTo(motorcarRt.gameObject);
            TrackHandle(key, h);
        }

        /// <summary>
        /// Applies icy cyan frost tint & subtle blur during -75C extreme cold fronts.
        /// </summary>
        public static void ApplyFrostEffect(Image target, bool extremeCold)
        {
            if (target == null) return;
            var fx = target.GetComponent<UIEffect>();
            if (!extremeCold)
            {
                if (fx != null)
                {
                    fx.colorFilter = ColorFilter.None;
                    fx.colorIntensity = 0f;
                    fx.samplingFilter = SamplingFilter.None;
                    fx.samplingIntensity = 0f;
                }
                return;
            }
            if (fx == null) fx = target.gameObject.AddComponent<UIEffect>();
            fx.colorFilter = ColorFilter.Multiply;
            fx.color = new Color(0.68f, 0.88f, 1f, 1f);
            fx.colorIntensity = 0.70f;
            fx.samplingFilter = SamplingFilter.BlurFast;
            fx.samplingIntensity = 0.22f;
        }

        /// <summary>
        /// Applies green chromatic aberration warning when spore contamination hits 60%+.
        /// </summary>
        public static void ApplySporeAlertEffect(Image target, float contamination)
        {
            if (target == null) return;
            var fx = target.GetComponent<UIEffect>();
            if (contamination < 60f)
            {
                if (fx != null)
                {
                    fx.samplingFilter = SamplingFilter.None;
                    fx.samplingIntensity = 0f;
                    fx.colorFilter = ColorFilter.None;
                    fx.colorIntensity = 0f;
                }
                return;
            }
            if (fx == null) fx = target.gameObject.AddComponent<UIEffect>();
            float t = Mathf.Clamp01((contamination - 60f) / 40f);
            fx.samplingFilter = SamplingFilter.None;
            fx.samplingIntensity = 0f;
            fx.colorFilter = ColorFilter.Multiply;
            fx.color = new Color(0.84f, 1f, 0.72f, 1f);
            fx.colorIntensity = Mathf.Lerp(0.20f, 0.45f, t);
        }

        /// <summary>
        /// Applies retro + RGB shift glitch effect for Line 0 anomalies and hidden ending UI.
        /// </summary>
        public static void ApplyLine0Glitch(Image target, bool active)
        {
            if (target == null) return;
            var fx = target.GetComponent<UIEffect>();
            if (!active)
            {
                if (fx != null)
                {
                    fx.toneFilter = ToneFilter.None;
                    fx.toneIntensity = 0f;
                    fx.samplingFilter = SamplingFilter.None;
                    fx.samplingIntensity = 0f;
                }
                return;
            }
            if (fx == null) fx = target.gameObject.AddComponent<UIEffect>();
            fx.toneFilter = ToneFilter.Retro;
            fx.toneIntensity = 0.35f;
            fx.samplingFilter = SamplingFilter.None;
            fx.samplingIntensity = 0f;
        }

        /// <summary>
        /// Applies grayscale blackout desaturation to a floor backdrop image via UIEffect v5.
        /// </summary>
        public static void SetBlackoutEffect(Image target, bool active)
        {
            if (target == null) return;
            var fx = target.GetComponent<UIEffect>();
            if (!active)
            {
                if (fx != null)
                {
                    fx.toneFilter = ToneFilter.None;
                    fx.toneIntensity = 0f;
                }
                return;
            }

            if (fx == null) fx = target.gameObject.AddComponent<UIEffect>();
            fx.toneFilter = ToneFilter.Grayscale;
            fx.toneIntensity = 0.85f;
        }

        private static Material GetSoftParticleMaterial()
        {
            if (_particleMat != null) return _particleMat;

            var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            tex.hideFlags = HideFlags.HideAndDontSave;
            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    float dx = (x - 7.5f) / 7.5f;
                    float dy = (y - 7.5f) / 7.5f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - dist);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
                }
            }
            tex.Apply();

            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("UI/Default");

            _particleMat = new Material(shader);
            _particleMat.hideFlags = HideFlags.HideAndDontSave;
            _particleMat.mainTexture = tex;
            return _particleMat;
        }

        /// <summary>
        /// Attaches a ParticleEffectForUGUI (UIParticle) snow blizzard emitter to B1 stairwell.
        /// </summary>
        public static ParticleSystem CreateBlizzardUIParticle(RectTransform parent)
        {
            var uiPart = CreateUIParticleHost(parent, "BlizzardFX", 0.02f, 0.10f, 0.42f, 0.98f, 18f);
            var ps = CreateChildParticleSystem(uiPart.transform, "SnowPS", new Color(0.75f, 0.93f, 1f, 0.72f), 0.16f, 2.2f, 24f);

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(14f, 1f, 0.1f);
            shape.position = new Vector3(0f, 3.5f, 0f);

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(1.8f, 3.5f);
            vel.y = new ParticleSystem.MinMaxCurve(-3.5f, -2.0f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            uiPart.RefreshParticles();
            return ps;
        }

        /// <summary>
        /// Attaches floating yellow-green spore motes to B2 using UIParticle.
        /// </summary>
        public static ParticleSystem CreateSporeUIParticle(RectTransform parent)
        {
            var uiPart = CreateUIParticleHost(parent, "SporeFX", 0.02f, 0.05f, 0.98f, 0.95f, 16f);
            var ps = CreateChildParticleSystem(uiPart.transform, "SporePS", new Color(0.64f, 0.90f, 0.21f, 0.65f), 0.20f, 3.2f, 0f);

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(26f, 5f, 0.1f);

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);
            vel.y = new ParticleSystem.MinMaxCurve(0.2f, 0.7f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            uiPart.RefreshParticles();
            return ps;
        }

        /// <summary>
        /// Attaches warm amber generator sparks to B3 plant using UIParticle.
        /// </summary>
        public static ParticleSystem CreateSparkUIParticle(RectTransform parent)
        {
            var uiPart = CreateUIParticleHost(parent, "SparkFX", 0.28f, 0.10f, 0.58f, 0.90f, 14f);
            var ps = CreateChildParticleSystem(uiPart.transform, "SparkPS", new Color(0.98f, 0.68f, 0.12f, 0.85f), 0.14f, 0.8f, 4f);

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 35f;
            shape.radius = 0.6f;

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(-1.2f, 1.2f);
            vel.y = new ParticleSystem.MinMaxCurve(1.0f, 2.4f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            uiPart.RefreshParticles();
            return ps;
        }

        /// <summary>
        /// Creates a non-looping one-shot burst UIParticle emitter for tactile click/event feedback.
        /// </summary>
        public static ParticleSystem CreateBurstUIParticle(RectTransform parent, string name, Color col, float size, float speed, float lifetime, float scale)
        {
            var uiPart = CreateUIParticleHost(parent, name, 0.05f, 0.05f, 0.95f, 0.95f, scale);
            var ps = CreateChildParticleSystem(uiPart.transform, $"{name}_PS", col, size, lifetime, 0f);
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.startSpeed = speed;
            main.maxParticles = 40;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.8f;

            uiPart.RefreshParticles();
            return ps;
        }

        public static void EmitBurst(ParticleSystem ps, int count = 24)
        {
            if (ps != null) ps.Emit(count);
        }

        private static UIParticle CreateUIParticleHost(RectTransform parent, string name, float minX, float minY, float maxX, float maxY, float scale)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(UIParticle));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            UITheme.SetAnchors(rt, minX, minY, maxX, maxY, 0f);

            var uiPart = go.GetComponent<UIParticle>();
            uiPart.raycastTarget = false;
            uiPart.scale = scale;
            return uiPart;
        }

        private static ParticleSystem CreateChildParticleSystem(Transform parent, string name, Color col, float size, float lifetime, float rateOverTime)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(ParticleSystem));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;

            var ps = go.GetComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startLifetime = lifetime;
            main.startSpeed = 0.2f;
            main.startSize = size;
            main.startColor = col;
            main.maxParticles = 60;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = rateOverTime;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = GetSoftParticleMaterial();

            ps.Play();
            return ps;
        }
    }
}
