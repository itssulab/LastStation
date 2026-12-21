using UnityEngine;
using UnityEngine.UI;

namespace LastStation
{
    public class UIBorder : MonoBehaviour
    {
        private Image[] _edges;

        public void Init(Color color, float thickness)
        {
            if (_edges == null)
            {
                _edges = new Image[4];
                string[] names = { "Border_Top", "Border_Bottom", "Border_Left", "Border_Right" };
                for (int i = 0; i < 4; i++)
                {
                    var go = new GameObject(names[i], typeof(RectTransform), typeof(Image));
                    go.transform.SetParent(transform, false);
                    var img = go.GetComponent<Image>();
                    img.sprite = UITheme.WhiteSprite;
                    img.raycastTarget = false;
                    _edges[i] = img;
                }
            }

            SetThickness(thickness);
            SetColor(color);
        }

        public void SetThickness(float t)
        {
            if (_edges == null) return;
            t = Mathf.Max(1f, t);

            // Top
            var rt = _edges[0].rectTransform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.offsetMin = new Vector2(0f, -t);
            rt.offsetMax = Vector2.zero;

            // Bottom
            rt = _edges[1].rectTransform;
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = new Vector2(0f, t);

            // Left
            rt = _edges[2].rectTransform;
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = new Vector2(t, 0f);

            // Right
            rt = _edges[3].rectTransform;
            rt.anchorMin = new Vector2(1f, 0f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.offsetMin = new Vector2(-t, 0f);
            rt.offsetMax = Vector2.zero;
        }

        public void SetColor(Color c)
        {
            if (_edges == null) return;
            for (int i = 0; i < 4; i++)
            {
                if (_edges[i] != null)
                {
                    _edges[i].color = c;
                    _edges[i].transform.SetAsLastSibling();
                }
            }
        }
    }

    public static class UITheme
    {
        // GDD v1.3 5-Signal Palette + Concrete Background
        public static readonly Color BgConcrete   = Hex("#1B2028");
        public static readonly Color StageBackdrop = Hex("#0B0E13");
        public static readonly Color PanelSlate   = Hex("#262D38");
        public static readonly Color PanelDark    = Hex("#14181F");
        public static readonly Color BorderLight  = Hex("#3A4454");
        public static readonly Color ColdCyan     = Hex("#38BDF8");
        public static readonly Color WarmAmber    = Hex("#F59E0B");
        public static readonly Color FloodBlue    = Hex("#1D4ED8");
        public static readonly Color SporeGreen   = Hex("#A3E635");
        public static readonly Color AlertRed     = Hex("#EF4444");
        public static readonly Color Line5Purple  = Hex("#996CAC");
        public static readonly Color TextLight    = Hex("#F1F5F9");
        public static readonly Color TextMuted    = Hex("#94A3B8");

        // High-contrast dark-mode button fills (paired with crisp white TextLight)
        public static readonly Color BtnNormal     = Hex("#2B3544");
        public static readonly Color BtnPrimary    = Hex("#1B4D6E");
        public static readonly Color BtnSuccess    = Hex("#1F543D");
        public static readonly Color BtnAmber      = Hex("#7A4610");
        public static readonly Color BtnPurple     = Hex("#58356E");
        public static readonly Color BtnDanger     = Hex("#7A1F24");
        public static readonly Color BtnDisabledBg = Hex("#1B212B");
        public static readonly Color BtnDisabledText = Hex("#64748B");
        public static readonly Color BorderDisabled = Hex("#262E3B");

        private static Sprite _whiteSprite;
        private static Font _uiFont;
        private static Font _displayFont;
        private static Font _monoFont;

        public static Sprite WhiteSprite
        {
            get
            {
                if (_whiteSprite == null)
                {
                    var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    tex.hideFlags = HideFlags.HideAndDontSave;
                    var cols = new[] { Color.white, Color.white, Color.white, Color.white };
                    tex.SetPixels(cols);
                    tex.Apply();
                    _whiteSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f));
                    _whiteSprite.hideFlags = HideFlags.HideAndDontSave;
                    _whiteSprite.name = "UITheme_WhiteSprite";
                }
                return _whiteSprite;
            }
        }

        public static Font DefaultFont
        {
            get
            {
                if (_uiFont == null)
                {
                    // Use crisp vector D2Coding as primary UI font so Korean/English never smears at non-11px sizes
                    _uiFont = Resources.Load<Font>("Fonts/D2Coding");
                    if (_uiFont == null)
                        _uiFont = Resources.Load<Font>("Fonts/Galmuri11");
                    if (_uiFont == null)
                        _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                }
                return _uiFont;
            }
        }

        public static Font DisplayFont
        {
            get
            {
                if (_displayFont == null)
                {
                    // Retro pixel title font — always pair with FontStyle.Normal to avoid synthetic double-bold blur
                    _displayFont = Resources.Load<Font>("Fonts/Galmuri11-Bold");
                    if (_displayFont == null)
                        _displayFont = DefaultFont;
                }
                return _displayFont;
            }
        }

        public static Font BoldFont => DefaultFont;

        public static Font MonoFont
        {
            get
            {
                if (_monoFont == null)
                {
                    _monoFont = Resources.Load<Font>("Fonts/D2Coding");
                    if (_monoFont == null)
                        _monoFont = DefaultFont;
                }
                return _monoFont;
            }
        }

        public static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.white;
        }

        public static RectTransform CreatePanel(Transform parent, string name, Color bgColor, bool maskChildren = true)
        {
            var go = maskChildren
                ? new GameObject(name, typeof(RectTransform), typeof(Image), typeof(RectMask2D))
                : new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = WhiteSprite;
            img.color = bgColor;
            return go.GetComponent<RectTransform>();
        }

        public static UIBorder GetOrAddBorder(Transform target, Color color, float thickness = 2f)
        {
            if (target == null) return null;
            var border = target.GetComponent<UIBorder>();
            if (border == null) border = target.gameObject.AddComponent<UIBorder>();
            border.Init(color, thickness);
            return border;
        }

        public static void SetAnchors(RectTransform rt, float minX, float minY, float maxX, float maxY, float pad = 0f)
        {
            rt.anchorMin = new Vector2(minX, minY);
            rt.anchorMax = new Vector2(maxX, maxY);
            rt.offsetMin = new Vector2(pad, pad);
            rt.offsetMax = new Vector2(-pad, -pad);
        }

        public static Text CreateText(
            Transform parent, string name, string content, int fontSize,
            TextAnchor align = TextAnchor.MiddleLeft, Color? color = null, FontStyle style = FontStyle.Normal,
            bool bestFit = true, bool monospace = false)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.font = monospace ? MonoFont : DefaultFont;
            t.text = content;
            t.fontSize = fontSize;
            t.alignment = align;
            t.color = color ?? TextLight;
            t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.supportRichText = true;
            if (bestFit)
            {
                t.resizeTextForBestFit = true;
                t.resizeTextMinSize = 10;
                t.resizeTextMaxSize = fontSize;
            }
            return t;
        }

        public static Button CreateButton(
            Transform parent, string name, string label, Color bgColor, int fontSize = 15, Color? textColor = null)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = WhiteSprite;
            img.color = bgColor;

            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            var cols = btn.colors;
            cols.normalColor = Color.white;
            cols.highlightedColor = new Color(0.90f, 0.95f, 1f, 1f);
            cols.pressedColor = new Color(0.78f, 0.82f, 0.88f, 1f);
            cols.selectedColor = Color.white;
            cols.disabledColor = Color.white;
            cols.colorMultiplier = 1f;
            btn.colors = cols;

            var txt = CreateText(go.transform, "Label", label, fontSize, TextAnchor.MiddleCenter, textColor ?? TextLight, FontStyle.Bold, true);
            SetAnchors(txt.rectTransform, 0f, 0f, 1f, 1f, 4f);

            GetOrAddBorder(go.transform, BorderLight, 1.5f);
            var btnRt = go.GetComponent<RectTransform>();
            btn.onClick.AddListener(() =>
            {
                UIVisualPolish.PunchButton(btnRt);
                AudioManager.PlayUiClick();
            });
            return btn;
        }

        public static void StyleButton(Button btn, bool interactable, Color activeBg, Color? borderColor = null)
        {
            if (btn == null) return;
            btn.interactable = interactable;

            var img = btn.GetComponent<Image>();
            if (img != null)
                img.color = interactable ? activeBg : BtnDisabledBg;

            var txt = btn.GetComponentInChildren<Text>();
            if (txt != null)
                txt.color = interactable ? TextLight : BtnDisabledText;

            var border = btn.GetComponent<UIBorder>();
            if (border != null)
                border.SetColor(interactable ? (borderColor ?? BorderLight) : BorderDisabled);
        }

        public static Image CreateFilledBar(Transform parent, string name, Color trackColor, Color fillColor, out Text labelText)
        {
            var frame = CreatePanel(parent, name, BorderLight, false);
            SetAnchors(frame, 0f, 0f, 1f, 1f, 0f);

            var track = CreatePanel(frame, "Track", trackColor, false);
            SetAnchors(track, 0f, 0f, 1f, 1f, 1.5f);

            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(track, false);
            var fillRt = fillGo.GetComponent<RectTransform>();
            SetAnchors(fillRt, 0f, 0f, 1f, 1f, 1.5f);

            var fillImg = fillGo.GetComponent<Image>();
            fillImg.sprite = WhiteSprite;
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillOrigin = 0;
            fillImg.fillAmount = 0.5f;
            fillImg.color = fillColor;

            labelText = CreateText(track, "Text", "", 14, TextAnchor.MiddleCenter, TextLight, FontStyle.Bold, true);
            SetAnchors(labelText.rectTransform, 0f, 0f, 1f, 1f, 2f);
            var shadow = labelText.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.80f);
            shadow.effectDistance = new Vector2(1f, -1f);

            return fillImg;
        }

        public static void SetBarValue(Image fillImg, float ratio01)
        {
            if (fillImg == null) return;
            fillImg.fillAmount = ratio01 <= 0.001f ? 0f : Mathf.Max(0.04f, Mathf.Clamp01(ratio01));
        }

        public static Slider CreateSlider(Transform parent, string name, Color fillColor, float minVal, float maxVal, float initial)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Slider));
            root.transform.SetParent(parent, false);
            var slider = root.GetComponent<Slider>();
            slider.minValue = minVal;
            slider.maxValue = maxVal;
            slider.value = initial;

            var bg = CreatePanel(root.transform, "Background", PanelDark, false);
            SetAnchors(bg, 0f, 0.25f, 1f, 0.75f, 0f);

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(root.transform, false);
            SetAnchors(fillArea.GetComponent<RectTransform>(), 0f, 0.25f, 1f, 0.75f, 0f);

            var fill = CreatePanel(fillArea.transform, "Fill", fillColor, false);
            SetAnchors(fill, 0f, 0f, 1f, 1f, 0f);
            slider.fillRect = fill;

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(root.transform, false);
            SetAnchors(handleArea.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f, 0f);

            var handle = CreatePanel(handleArea.transform, "Handle", TextLight, false);
            handle.sizeDelta = new Vector2(14f, 0f);
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();

            return slider;
        }
    }
}
