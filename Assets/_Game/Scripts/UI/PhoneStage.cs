using MeoShip.World;
using UnityEngine;
using UnityEngine.UI;

namespace MeoShip.UI
{
    /// <summary>
    /// A screen that was drawn for one phone, 390 x 844 points (iPhone 14), and is fitted to every other screen.
    /// Everything on it is placed in points from the top-left corner of that phone, the same numbers as in the
    /// design pictures, so a picture and the game can be compared directly.
    /// </summary>
    public class PhoneStage : MonoBehaviour
    {
        private const float Width = 390f, Height = 844f;
        /// <summary>Canvas units in one point: the canvas is 979 x 2118 units on that phone.</summary>
        private const float Point = 2.51f;

        private float coreTop, coreBottom;  // points: this part is never cut off
        private bool cover;                 // true = grow until the picture is as wide as the screen

        /// <summary>Creates a stage that fills the parent. On short screens only the parts above coreTop and below coreBottom are cut.</summary>
        public static PhoneStage Create(Transform parent, string name, float coreTop, float coreBottom, bool cover)
        {
            RectTransform rt = UIFactory.CreateRect(parent, name);
            UIFactory.Place(rt, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(Width, Height) * Point);
            var stage = rt.gameObject.AddComponent<PhoneStage>();
            stage.coreTop = coreTop;
            stage.coreBottom = coreBottom;
            stage.cover = cover;
            return stage;
        }

        /// <summary>Every frame: the canvas does not know its real size right after a scene load, and an iPad window can change.</summary>
        private void LateUpdate()
        {
            Rect screen = ((RectTransform)transform.parent).rect;
            if (screen.width <= 0f || screen.height <= 0f) return;

            float acrossScale = screen.width / (Width * Point), downScale = screen.height / (Height * Point);
            float scale = cover ? Mathf.Max(acrossScale, downScale) : Mathf.Min(acrossScale, 1f);
            scale = Mathf.Min(scale, screen.height / ((coreBottom - coreTop) * Point));

            // Points that do not fit: cut them above and below the core, in proportion to the room there.
            float cut = Height - screen.height / (Point * scale);
            float cutAbove = cut * coreTop / (coreTop + Height - coreBottom);
            transform.localScale = new Vector3(scale, scale, 1f);
            ((RectTransform)transform).anchoredPosition = new Vector2(0f, cutAbove * Point * scale);
        }

        // ---- Placing things. x and y are points from the top-left corner of the parent. ----

        /// <summary>Places a box by its left and top edge and its size. The pivot is in the middle, for turning and scaling.</summary>
        public static void Put(RectTransform rt, float x, float y, float width, float height)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(x + width * 0.5f, -(y + height * 0.5f)) * Point;
            rt.sizeDelta = new Vector2(width, height) * Point;
        }

        /// <summary>Places a line of text by the middle of the line and its baseline (the line the letters stand on).</summary>
        public static void PutText(Text text, float centerX, float baseline, float width)
        {
            // How far the middle of a line is above its baseline, for a font size of 1 (from the font files).
            float middle = text.font == UIFactory.TitleFont ? 0.4125f : 0.3675f;
            float height = text.fontSize * 1.4f / Point;
            Put(text.rectTransform, centerX - width * 0.5f, baseline - middle * text.fontSize / Point - height * 0.5f, width, height);
        }

        /// <summary>A picture from Resources/GameArt. turn = degrees, counterclockwise.</summary>
        public static Image Picture(Transform parent, string name, string art, float x, float y, float width, float height, float turn = 0f)
        {
            Image image = UIFactory.CreateImage(parent, name, Color.white, Vector2.zero);
            image.sprite = GameArt.Get(art);
            image.enabled = image.sprite != null;
            Put(image.rectTransform, x, y, width, height);
            image.rectTransform.localRotation = Quaternion.Euler(0f, 0f, turn);
            return image;
        }
    }
}
