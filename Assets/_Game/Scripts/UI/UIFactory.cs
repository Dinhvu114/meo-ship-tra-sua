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
        // ---- Colors, the same as in the game art (ArtSource/art/draw.js) ----
        /// <summary>Outlines, and text on light boxes.</summary>
        public static readonly Color Ink = new Color32(0x43, 0x23, 0x2f, 0xff);
        public static readonly Color Brown = Ink;
        public static readonly Color BrownLight = new Color32(0x8a, 0x62, 0x57, 0xff);
        public static readonly Color Cream = new Color32(0xff, 0xf6, 0xe4, 0xff);
        /// <summary>Second-choice buttons on a cream box, and the edge under light buttons.</summary>
        public static readonly Color Butter = new Color32(0xff, 0xf1, 0xcf, 0xff);
        private static readonly Color Sand = new Color32(0xdc, 0xbf, 0x8c, 0xff);
        public static readonly Color Pink = new Color32(0xe8, 0x55, 0x6f, 0xff);
        public static readonly Color Teal = new Color32(0x1f, 0x7f, 0x74, 0xff);
        /// <summary>Night color over the game while a screen is open on top of it.</summary>
        public static readonly Color DimOverlay = new Color32(0x27, 0x1c, 0x42, 0xa3);

        private const float MaxRadius = 40f;   // every box and button has the same corners, canvas units
        private const float ButtonEdge = 13f;  // height of the darker edge under a button

        // ---- Fonts (both have every Vietnamese letter; SIL Open Font License, see Resources/Fonts) ----
        private static Font textFont, titleFont;

        /// <summary>Be Vietnam Pro, for sentences and names.</summary>
        public static Font DefaultFont => textFont != null ? textFont : textFont = LoadFont("BeVietnamPro-SemiBold");

        /// <summary>Phudu, capitals like painted shop signs, for titles, buttons and big numbers.</summary>
        public static Font TitleFont => titleFont != null ? titleFont : titleFont = LoadFont("Phudu-Black");

        private static Font LoadFont(string name)
        {
            var font = Resources.Load<Font>("Fonts/" + name);
            return font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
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
                                      TextAnchor alignment = TextAnchor.MiddleCenter, Font font = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.font = font != null ? font : DefaultFont;
            text.text = content;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            text.rectTransform.sizeDelta = new Vector2(900f, fontSize * 1.4f);
            return text;
        }

        /// <summary>A title or a big number in the title font, on one line. outline = width of the dark border, 0 for none.</summary>
        public static Text CreateTitle(Transform parent, string name, string content, int fontSize, Color color,
                                       float outline = 0f, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            Text text = CreateText(parent, name, content, fontSize, color, alignment, TitleFont);
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            if (outline > 0f)
            {
                var border = text.gameObject.AddComponent<TextOutline>();
                border.color = Ink;
                border.width = outline;
            }
            return text;
        }

        /// <summary>
        /// A box like the game art: drop shadow, colored fill and a dark outline.
        /// <paramref name="radius"/> is the corner radius in canvas units, at most MaxRadius.
        /// Returns the fill Image (tint it with .color); the outline and shadow are its siblings.
        /// </summary>
        public static Image CreatePill(Transform parent, string name, Color fill, Vector2 size, float radius, float shadow = 12f)
        {
            var root = new GameObject(name, typeof(RectTransform));
            root.transform.SetParent(parent, false);
            ((RectTransform)root.transform).sizeDelta = size;

            if (shadow > 0f)
            {
                Image s = AddSliced(root.transform, "Shadow", "ui_fill", new Color(0.03f, 0.08f, 0.1f, 0.4f), radius);
                s.rectTransform.offsetMin = new Vector2(shadow * 0.4f, -shadow);
                s.rectTransform.offsetMax = new Vector2(shadow * 0.4f, -shadow);
            }
            Image face = AddSliced(root.transform, "Fill", "ui_fill", fill, radius);
            AddSliced(root.transform, "Line", "ui_line", Color.white, radius);
            return face;
        }

        /// <summary>A chunky button: a flat face with a darker edge under it. The face sinks while it is pressed.</summary>
        public static Button CreatePillButton(Transform parent, string name, string label, Vector2 size, Color fill,
                                              int fontSize, UnityAction onClick, Sprite icon = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            ((RectTransform)go.transform).sizeDelta = size;

            bool light = fill.grayscale > 0.75f;
            Color edge = light ? Sand : new Color(fill.r * 0.8f, fill.g * 0.65f, fill.b * 0.7f, 1f);
            Image under = AddSliced(go.transform, "Edge", "ui_fill", edge, MaxRadius);
            under.rectTransform.offsetMin = new Vector2(0f, -ButtonEdge);
            under.rectTransform.offsetMax = new Vector2(0f, -ButtonEdge);
            AddSliced(under.transform, "EdgeLine", "ui_line", Color.white, MaxRadius);

            RectTransform faceRoot = CreateRect(go.transform, "Face");
            Image face = AddSliced(faceRoot, "Fill", "ui_fill", fill, MaxRadius);
            Image gloss = AddSliced(faceRoot, "Gloss", "ui_fill", new Color(1f, 1f, 1f, 0.3f), 6f);
            gloss.rectTransform.anchorMin = new Vector2(0f, 1f);
            gloss.rectTransform.offsetMin = new Vector2(26f, -23f);
            gloss.rectTransform.offsetMax = new Vector2(-26f, -11f);
            AddSliced(faceRoot, "Line", "ui_line", Color.white, MaxRadius);

            if (!string.IsNullOrEmpty(label))
            {
                Text text = CreateIconRow(faceRoot, icon, fontSize * 0.8f, label, fontSize, light ? Ink : Cream);
                if (!light)
                {
                    var shadow = text.gameObject.AddComponent<Shadow>();
                    shadow.effectColor = new Color(edge.r * 0.7f, edge.g * 0.6f, edge.b * 0.7f, 1f);
                    shadow.effectDistance = new Vector2(0f, -fontSize * 0.06f);
                }
            }

            face.raycastTarget = true;
            var button = go.AddComponent<Button>();
            button.targetGraphic = face;
            button.transition = Selectable.Transition.None; // the sinking face is the feedback
            if (onClick != null) button.onClick.AddListener(onClick);
            go.AddComponent<PressSink>().face = faceRoot;
            return button;
        }

        /// <summary>
        /// An icon (may be null) and a text in the title font next to each other, in the middle of the parent.
        /// The row stays in the middle when the text changes. Returns the text.
        /// </summary>
        public static Text CreateIconRow(Transform parent, Sprite icon, float iconSize, string label, int fontSize, Color color)
        {
            var row = CreateRect(parent, "Row").gameObject.AddComponent<HorizontalLayoutGroup>();
            row.childAlignment = TextAnchor.MiddleCenter;
            row.spacing = fontSize * 0.16f;
            row.childControlHeight = false;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            if (icon != null)
            {
                Image image = CreateImage(row.transform, "Icon", Color.white, new Vector2(iconSize, iconSize));
                image.sprite = icon;
                image.gameObject.AddComponent<LayoutElement>().preferredWidth = iconSize;
            }
            Text text = CreateTitle(row.transform, "Label", label, fontSize, color, 0f, TextAnchor.UpperCenter);
            text.rectTransform.sizeDelta = new Vector2(0f, fontSize * 1.35f); // puts the middle of Phudu's capitals in the middle of the row
            return text;
        }

        /// <summary>An Image that is cut into 9 parts, so its round corners stay round at any size.</summary>
        public static Image AddSliced(Transform parent, string name, string sprite, Color color, float radius)
        {
            RectTransform rt = CreateRect(parent, name);
            var image = rt.gameObject.AddComponent<Image>();
            image.sprite = GameArt.Get(sprite);
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            // The sprite's border is 63 px at 100 px/unit; scale it so the corner radius matches.
            image.pixelsPerUnitMultiplier = 63f / Mathf.Clamp(radius, 1f, MaxRadius);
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

    /// <summary>Moves a button's face down onto its darker edge while it is pressed.</summary>
    public class PressSink : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public RectTransform face;
        private const float Depth = 11f;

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
