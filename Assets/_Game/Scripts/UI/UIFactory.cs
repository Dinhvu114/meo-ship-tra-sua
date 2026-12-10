using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MeoShip.UI
{
    /// <summary>
    /// Small static helpers that create uGUI objects in code (panels, texts, buttons, images),
    /// so UIManager reads like a layout description instead of boilerplate.
    /// </summary>
    public static class UIFactory
    {
        private static Font cachedFont;

        /// <summary>Unity's built-in font (no asset needed).</summary>
        public static Font DefaultFont
        {
            get
            {
                if (cachedFont == null) cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return cachedFont;
            }
        }

        /// <summary>Creates an empty RectTransform child (no graphic). Stretches to fill its parent.</summary>
        public static RectTransform CreateRect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            Stretch(rt);
            return rt;
        }

        /// <summary>Creates a full-size colored panel (Image) that fills its parent.</summary>
        public static Image CreatePanel(Transform parent, string name, Color color)
        {
            RectTransform rt = CreateRect(parent, name);
            var image = rt.gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        /// <summary>Creates a plain colored rectangle of a given size (centered on its parent by default).</summary>
        public static Image CreateImage(Transform parent, string name, Color color, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false; // decorative: don't block clicks
            image.rectTransform.sizeDelta = size;
            return image;
        }

        /// <summary>Creates a legacy uGUI Text. Text never blocks clicks (raycastTarget = false).</summary>
        public static Text CreateText(Transform parent, string name, string content, int fontSize, Color color,
                                      TextAnchor alignment = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.font = DefaultFont;
            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.color = color;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            text.rectTransform.sizeDelta = new Vector2(900f, fontSize * 1.4f);
            return text;
        }

        /// <summary>Creates a colored button with a centered label and wires the click callback.</summary>
        public static Button CreateButton(Transform parent, string name, string label, Vector2 size,
                                          Color background, Color labelColor, int fontSize, UnityAction onClick)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            ((RectTransform)go.transform).sizeDelta = size;

            var image = go.AddComponent<Image>();
            image.color = background;

            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            if (onClick != null) button.onClick.AddListener(onClick);

            Text text = CreateText(go.transform, "Label", label, fontSize, labelColor, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(text.rectTransform);
            return button;
        }

        /// <summary>Places a RectTransform: anchor + pivot on the same point, then offset and size.</summary>
        public static void Place(RectTransform rt, Vector2 anchor, Vector2 anchoredPosition, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = anchoredPosition;
            rt.sizeDelta = size;
        }

        /// <summary>Makes a RectTransform fill its parent completely.</summary>
        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
