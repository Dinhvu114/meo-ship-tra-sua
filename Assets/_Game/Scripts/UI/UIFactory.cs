using MeoShip.World;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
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
        private static bool customFont;

        /// <summary>
        /// Baloo 2 ExtraBold (round, has every Vietnamese letter; SIL Open Font License, see Resources/Fonts)
        /// when present, otherwise Unity's built-in font.
        /// </summary>
        public static Font DefaultFont
        {
            get
            {
                if (cachedFont == null)
                {
                    cachedFont = Resources.Load<Font>("Fonts/Baloo2-ExtraBold");
                    customFont = cachedFont != null;
                    if (!customFont) cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                }
                return cachedFont;
            }
        }

        /// <summary>Ink color of every outline (same brown as the game art).</summary>
        public static readonly Color Ink = new Color(0.29f, 0.18f, 0.13f, 1f);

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
            text.fontStyle = customFont ? FontStyle.Normal : style; // Baloo 2 is already extra bold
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

        /// <summary>
        /// A cream-style "pill" box like the game art: drop shadow, colored fill and a brown outline.
        /// <paramref name="radius"/> is the corner radius in canvas units (half the height = fully round ends).
        /// Returns the fill Image (tint it with .color); the outline and shadow are its siblings.
        /// </summary>
        public static Image CreatePill(Transform parent, string name, Color fill, Vector2 size, float radius, float shadow = 12f)
        {
            var root = new GameObject(name, typeof(RectTransform));
            root.transform.SetParent(parent, false);
            ((RectTransform)root.transform).sizeDelta = size;

            if (shadow > 0f)
            {
                Image s = AddSliced(root.transform, "Shadow", "ui_fill", new Color(Ink.r, Ink.g, Ink.b, 0.35f), radius);
                s.rectTransform.offsetMin = new Vector2(0f, -shadow);
                s.rectTransform.offsetMax = new Vector2(0f, -shadow);
            }
            Image face = AddSliced(root.transform, "Fill", "ui_fill", fill, radius);
            AddSliced(root.transform, "Line", "ui_line", Color.white, radius);
            return face;
        }

        /// <summary>A pill-shaped button (see CreatePill) whose face sinks a little while pressed.</summary>
        public static Button CreatePillButton(Transform parent, string name, string label, Vector2 size, Color fill,
                                              int fontSize, UnityAction onClick, Sprite icon = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            ((RectTransform)go.transform).sizeDelta = size;
            float radius = size.y * 0.5f;

            // Darker shade of the fill under the face = the "3D" edge you press down.
            Color edge = Color.Lerp(fill, Ink, 0.25f);
            Image under = AddSliced(go.transform, "Edge", "ui_fill", edge, radius);
            under.rectTransform.offsetMin = new Vector2(0f, -14f);
            under.rectTransform.offsetMax = new Vector2(0f, -14f);
            AddSliced(under.transform, "EdgeLine", "ui_line", Color.white, radius);

            RectTransform faceRoot = CreateRect(go.transform, "Face");
            Image face = AddSliced(faceRoot, "Fill", "ui_fill", fill, radius);
            AddSliced(faceRoot, "Line", "ui_line", Color.white, radius);

            RectTransform content = CreateRect(faceRoot, "Content");
            var row = content.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.childAlignment = TextAnchor.MiddleCenter;
            row.spacing = fontSize * 0.25f;
            row.childControlWidth = row.childControlHeight = false;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            if (icon != null)
            {
                Image i = CreateImage(content, "Icon", Color.white, new Vector2(fontSize * 0.9f, fontSize * 0.9f));
                i.sprite = icon;
                i.preserveAspect = true;
            }
            if (!string.IsNullOrEmpty(label))
            {
                Text t = CreateText(content, "Label", label, fontSize, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
                t.horizontalOverflow = HorizontalWrapMode.Overflow;
                t.rectTransform.sizeDelta = new Vector2(t.preferredWidth, fontSize * 1.3f);
                t.gameObject.AddComponent<Shadow>().effectColor = new Color(Ink.r, Ink.g, Ink.b, 0.35f);
            }

            face.raycastTarget = true;
            var button = go.AddComponent<Button>();
            button.targetGraphic = face;
            button.transition = Selectable.Transition.None; // the sinking face is the feedback
            if (onClick != null) button.onClick.AddListener(onClick);
            go.AddComponent<PressSink>().face = faceRoot;
            return button;
        }

        private static Image AddSliced(Transform parent, string name, string sprite, Color color, float radius)
        {
            RectTransform rt = CreateRect(parent, name);
            var image = rt.gameObject.AddComponent<Image>();
            image.sprite = GameArt.Get(sprite);
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            // The sprite's border is 63 px at 100 px/unit; scale it so the corner radius matches.
            image.pixelsPerUnitMultiplier = 63f / Mathf.Max(1f, radius);
            return image;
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

    /// <summary>Moves a button's face down while it is pressed (the "3D" press of the pill buttons).</summary>
    public class PressSink : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public RectTransform face;
        private const float Depth = 12f;

        public void OnPointerDown(PointerEventData e) => SetDown(true);
        public void OnPointerUp(PointerEventData e) => SetDown(false);
        public void OnPointerExit(PointerEventData e) => SetDown(false);

        private void OnDisable() => SetDown(false);

        private void SetDown(bool down)
        {
            if (face == null) return;
            face.offsetMin = new Vector2(0f, down ? -Depth : 0f);
            face.offsetMax = new Vector2(0f, down ? -Depth : 0f);
        }
    }
}
