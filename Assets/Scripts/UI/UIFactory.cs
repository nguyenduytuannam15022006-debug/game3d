using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SunnyFarm
{
    public static class UIF
    {
        public static Font FRegular, FSemi, FBold;
        public static Action ClickHook;

        public static readonly Color Ink = new Color(.31f, .19f, .09f, 1f);
        public static readonly Color Cream = new Color(1f, .95f, .82f, 1f);
        public static readonly Color CreamDark = new Color(.91f, .84f, .66f, 1f);
        public static readonly Color Wood = new Color(.58f, .34f, .15f, 1f);
        public static readonly Color WoodDark = new Color(.36f, .21f, .09f, 1f);
        public static readonly Color Green = new Color(.38f, .66f, .24f, 1f);
        public static readonly Color GreenDark = new Color(.24f, .48f, .15f, 1f);
        public static readonly Color Gold = new Color(1f, .78f, .24f, 1f);
        public static readonly Color GoldDark = new Color(.81f, .55f, .12f, 1f);
        public static readonly Color Red = new Color(.87f, .28f, .20f, 1f);
        public static readonly Color RedDark = new Color(.63f, .17f, .12f, 1f);
        public static readonly Color Blue = new Color(.24f, .59f, .79f, 1f);
        public static readonly Color TextDark = new Color(.31f, .20f, .10f, 1f);
        public static readonly Color TextCream = new Color(1f, .96f, .84f, 1f);

        public static void Init()
        {
            if (FRegular != null) return;
            FRegular = Resources.Load<Font>("Fonts/BeVietnamPro-Regular");
            FSemi = Resources.Load<Font>("Fonts/BeVietnamPro-SemiBold");
            FBold = Resources.Load<Font>("Fonts/BeVietnamPro-ExtraBold");
            if (FRegular == null) FRegular = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (FSemi == null) FSemi = FRegular;
            if (FBold == null) FBold = FRegular;
        }

        public static RectTransform Node(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static RectTransform Stretch(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offMin, Vector2 offMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offMin;
            rt.offsetMax = offMax;
            return rt;
        }

        public static Image AddImage(Transform parent, string name, Sprite sprite, Color color, bool sliced = true)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.sprite = sprite; img.color = color;
            img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            img.raycastTarget = false;
            return img;
        }

        public static Image ImageAt(Transform parent, string name, Sprite sprite, Color color, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, bool sliced = false)
        {
            var rt = Node(parent, name, anchor, anchor, pivot, pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite; img.color = color;
            img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            img.raycastTarget = false;
            return img;
        }

        public static Text Label(Transform parent, string name, string text, int size, Color color, TextAnchor align, Vector2 anchorMin, Vector2 anchorMax, Vector2 offMin, Vector2 offMax, bool bold = false)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.offsetMin = offMin; rt.offsetMax = offMax;
            var t = go.GetComponent<Text>();
            t.font = bold ? FBold : FSemi;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.text = text;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.supportRichText = true;
            t.raycastTarget = false;
            t.lineSpacing = 1.05f;
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(.20f, .12f, .05f, .28f);
            sh.effectDistance = new Vector2(0, -2);
            return t;
        }

        public static Text LabelAt(Transform parent, string name, string text, int size, Color color, TextAnchor align, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 sz, bool bold = false)
        {
            var rt = Node(parent, name, anchor, anchor, pivot, pos, sz);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = bold ? FBold : FSemi;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.text = text;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.supportRichText = true;
            t.raycastTarget = false;
            t.lineSpacing = 1.05f;
            var sh = rt.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(.20f, .12f, .05f, .28f);
            sh.effectDistance = new Vector2(0, -2);
            return t;
        }

        public static Image Card(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Color fill, Color? border = null, bool shadow = true)
        {
            var root = Node(parent, name, anchor, anchor, pivot, pos, size);
            var rootImg = root.gameObject.AddComponent<Image>();
            rootImg.sprite = Art.Rounded;
            rootImg.type = Image.Type.Sliced;
            rootImg.color = border ?? WoodDark;
            rootImg.raycastTarget = true;
            if (shadow)
            {
                var sh = ImageAt(root, "shadow", Art.Rounded, new Color(.20f, .10f, .03f, .28f), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(0, -10), size, true);
                sh.transform.SetAsFirstSibling();
            }
            var inner = ImageAt(root, "fill", Art.Rounded, fill, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, size - Vector2.one * 8f, true);
            inner.raycastTarget = false;
            return inner;
        }

        public static Button Button(Transform parent, string name, string label, string icon, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Color fill, Color textColor, Action action, int fontSize = 24)
        {
            var border = fill * .62f; border.a = 1f;
            var fillImg = Card(parent, name, anchor, pivot, pos, size, fill, border, true);
            var root = fillImg.transform.parent;
            var btn = root.gameObject.AddComponent<Button>();
            btn.targetGraphic = fillImg;
            btn.transition = Selectable.Transition.ColorTint;
            var cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1f, 1f, 1f, 1f);
            cb.pressedColor = new Color(.86f, .86f, .86f, 1f);
            cb.selectedColor = Color.white;
            cb.disabledColor = new Color(.62f, .60f, .55f, 1f);
            cb.fadeDuration = .08f;
            btn.colors = cb;
            btn.onClick.AddListener(() =>
            {
                ClickHook?.Invoke();
                action?.Invoke();
            });

            float iconSize = Mathf.Min(size.y * .58f, 52f);
            bool hasIcon = !string.IsNullOrEmpty(icon);
            if (hasIcon)
            {
                ImageAt(root, "icon", Art.Icon(icon), Color.white, new Vector2(.5f, .5f), new Vector2(.5f, .5f),
                    new Vector2(-size.x * .5f + iconSize * .72f + 10f, 0), new Vector2(iconSize, iconSize));
            }
            var txt = Label(root, "label", label, fontSize, textColor, TextAnchor.MiddleCenter,
                Vector2.zero, Vector2.one, new Vector2(hasIcon ? iconSize + 18 : 12, 4), new Vector2(-14, -4), true);
            if (hasIcon && label.Length <= 8) txt.alignment = TextAnchor.MiddleLeft;
            root.gameObject.AddComponent<ButtonJuice>();
            return btn;
        }

        public static Button IconButton(Transform parent, string name, string icon, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Color fill, Action action, string label = null)
        {
            var btn = Button(parent, name, label ?? "", icon, anchor, pivot, pos, size, fill, TextCream, action, 20);
            if (!string.IsNullOrEmpty(label))
            {
                var labelText = btn.transform.Find("label")?.GetComponent<Text>();
                if (labelText != null) labelText.fontSize = 16;
            }
            return btn;
        }

        public static Text PillLabel(Transform parent, string name, string txt, Vector2 anchor, Vector2 pos, Vector2 size, Color bg, Color col, int fontSize = 24)
        {
            var fill = Card(parent, name, anchor, new Vector2(.5f, .5f), pos, size, bg, bg * .55f, true);
            var label = Label(fill.transform.parent, "text", txt, fontSize, col, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(10, 2), new Vector2(-10, -2), true);
            return label;
        }

        public static void FitRect(Text text, string value)
        {
            text.text = value;
        }
    }

    public class ButtonJuice : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
    {
        Vector3 target = Vector3.one;
        RectTransform rt;
        bool hover;

        void Awake() { rt = transform as RectTransform; }

        void Update()
        {
            if (rt == null) return;
            float speed = 16f;
            rt.localScale = Vector3.Lerp(rt.localScale, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
        }

        public void OnPointerDown(PointerEventData e) { target = Vector3.one * .94f; }
        public void OnPointerUp(PointerEventData e) { target = hover ? Vector3.one * 1.025f : Vector3.one; }
        public void OnPointerEnter(PointerEventData e) { hover = true; target = Vector3.one * 1.025f; }
        public void OnPointerExit(PointerEventData e) { hover = false; target = Vector3.one; }
    }

    public class PulseUI : MonoBehaviour
    {
        public float speed = 3f;
        public float amount = .035f;
        Vector3 baseScale;
        void Awake() { baseScale = transform.localScale; }
        void Update()
        {
            float s = 1f + Mathf.Sin(Time.unscaledTime * speed) * amount;
            transform.localScale = baseScale * s;
        }
    }

    public class RotateSlow : MonoBehaviour
    {
        public float speed = 12f;
        void Update() { transform.Rotate(0, 0, speed * Time.deltaTime); }
    }

    public class Bobber : MonoBehaviour
    {
        public float amplitude = .08f;
        public float speed = 2f;
        public float phase;
        Vector3 start;
        void Start() { start = transform.localPosition; }
        void Update()
        {
            var p = start;
            p.y += Mathf.Sin(Time.time * speed + phase) * amplitude;
            transform.localPosition = p;
        }
    }

    public class FadeGroup : MonoBehaviour
    {
        public CanvasGroup Group;
        public void SetAlpha(float a) { if (Group != null) Group.alpha = a; }
    }
}
