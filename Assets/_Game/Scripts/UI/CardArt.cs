using System;
using System.Collections.Generic;
using MeoShip.Core;
using UnityEngine;

namespace MeoShip.UI
{
    /// <summary>
    /// Pictures for the upgrade cards.
    /// WHAT: one icon per card, a soft badge color per card, and shared rounded-corner sprites for the card frame.
    /// HOW: if the artist puts a sprite at Resources/CardArt/&lt;UpgradeType&gt; (e.g. Assets/_Game/Resources/CardArt/Jetpack.png)
    /// it is used; otherwise the icon is painted in code from simple shapes (signed distance functions, anti-aliased).
    /// Everything is generated once and cached.
    /// </summary>
    public static class CardArt
    {
        private const int IconSize = 192;

        private static readonly Dictionary<UpgradeType, Sprite> icons = new Dictionary<UpgradeType, Sprite>();
        private static Sprite roundedSprite, circleSprite;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            icons.Clear();
            roundedSprite = null;
            circleSprite = null;
        }

        // ---- Palette ----
        private static readonly Color Ink = new Color(0.36f, 0.23f, 0.15f, 1f);
        private static readonly Color White = Color.white;
        private static readonly Color Steel = new Color(0.62f, 0.67f, 0.74f, 1f);
        private static readonly Color SteelDark = new Color(0.42f, 0.47f, 0.55f, 1f);
        private static readonly Color Flame = new Color(1f, 0.55f, 0.18f, 1f);
        private static readonly Color FlameCore = new Color(1f, 0.86f, 0.30f, 1f);
        private static readonly Color Shield = new Color(0.33f, 0.62f, 0.90f, 1f);
        private static readonly Color ShieldDark = new Color(0.20f, 0.44f, 0.72f, 1f);
        private static readonly Color Tea = new Color(0.86f, 0.68f, 0.48f, 1f);
        private static readonly Color Pearl = new Color(0.25f, 0.16f, 0.11f, 1f);
        private static readonly Color Straw = new Color(0.96f, 0.45f, 0.55f, 1f);
        private static readonly Color Lid = new Color(1f, 1f, 1f, 0.85f);
        private static readonly Color Spring = new Color(0.55f, 0.58f, 0.64f, 1f);
        private static readonly Color Arrow = new Color(0.36f, 0.74f, 0.42f, 1f);
        private static readonly Color Heart = new Color(0.92f, 0.33f, 0.42f, 1f);
        private static readonly Color Magnet = new Color(0.90f, 0.30f, 0.32f, 1f);

        /// <summary>Light background color of the round badge behind each icon.</summary>
        public static Color BadgeColor(UpgradeType type)
        {
            switch (type)
            {
                case UpgradeType.Jetpack: return new Color(1f, 0.88f, 0.72f, 1f);
                case UpgradeType.LongShield: return new Color(0.80f, 0.90f, 1f, 1f);
                case UpgradeType.DoubleBoba: return new Color(0.96f, 0.90f, 0.80f, 1f);
                case UpgradeType.SuperJump: return new Color(0.82f, 0.95f, 0.82f, 1f);
                case UpgradeType.ExtraHeart: return new Color(1f, 0.85f, 0.88f, 1f);
                default: return new Color(0.95f, 0.85f, 0.90f, 1f);
            }
        }

        /// <summary>Icon for a card: the artist's sprite if present, else a painted one.</summary>
        public static Sprite Icon(UpgradeType type)
        {
            if (icons.TryGetValue(type, out var cached) && cached != null) return cached;

            Sprite sprite = Resources.Load<Sprite>("CardArt/" + type);
            if (sprite == null) sprite = Paint(type);
            icons[type] = sprite;
            return sprite;
        }

        /// <summary>White rounded rectangle, 9-sliced (Image.type = Sliced), tint it with Image.color.</summary>
        public static Sprite Rounded
        {
            get
            {
                if (roundedSprite != null) return roundedSprite;
                const int size = 96, radius = 36;
                var tex = NewTexture(size);
                Fill(tex, p => RoundBox(p, new Vector2(size / 2f, size / 2f), new Vector2(size / 2f, size / 2f), radius), White, 1f);
                tex.Apply();
                roundedSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                                              SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
                return roundedSprite;
            }
        }

        /// <summary>White filled circle (badges, level dots).</summary>
        public static Sprite Circle
        {
            get
            {
                if (circleSprite != null) return circleSprite;
                const int size = 128;
                var tex = NewTexture(size);
                Fill(tex, p => (p - new Vector2(size / 2f, size / 2f)).magnitude - size / 2f + 1f, White, 1f);
                tex.Apply();
                circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
                return circleSprite;
            }
        }

        // =====================================================================
        //  Painted icons (coordinates in a 0..1 box, y up)
        // =====================================================================

        private static Sprite Paint(UpgradeType type)
        {
            var tex = NewTexture(IconSize);
            switch (type)
            {
                case UpgradeType.Jetpack: PaintJetpack(tex); break;
                case UpgradeType.LongShield: PaintShield(tex); break;
                case UpgradeType.DoubleBoba: PaintBoba(tex); break;
                case UpgradeType.SuperJump: PaintSpring(tex); break;
                case UpgradeType.ExtraHeart: PaintHeart(tex); break;
                case UpgradeType.BobaMagnet: PaintMagnet(tex); break;
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, IconSize, IconSize), new Vector2(0.5f, 0.5f));
        }

        private static void PaintJetpack(Texture2D t)
        {
            // Flames under the two tanks.
            foreach (float x in new[] { 0.36f, 0.64f })
            {
                Layer(t, p => Poly(p, V(x - 0.09f, 0.32f), V(x + 0.09f, 0.32f), V(x, 0.08f)), Flame);
                Layer(t, p => Poly(p, V(x - 0.05f, 0.32f), V(x + 0.05f, 0.32f), V(x, 0.17f)), FlameCore);
            }
            // Strap between the tanks, then the two tanks with outlines and nozzles.
            Layer(t, p => RoundBox(p, V(0.5f, 0.60f), V(0.10f, 0.05f), 0.02f), Ink);
            foreach (float x in new[] { 0.36f, 0.64f })
            {
                Layer(t, p => RoundBox(p, V(x, 0.58f), V(0.12f, 0.24f), 0.11f), Ink);
                Layer(t, p => RoundBox(p, V(x, 0.58f), V(0.095f, 0.215f), 0.09f), Steel);
                Layer(t, p => RoundBox(p, V(x - 0.035f, 0.62f), V(0.02f, 0.12f), 0.02f), new Color(1f, 1f, 1f, 0.55f));
                Layer(t, p => RoundBox(p, V(x, 0.33f), V(0.07f, 0.035f), 0.015f), SteelDark);
            }
        }

        private static void PaintShield(Texture2D t)
        {
            Func<Vector2, float> outer = p => Union(RoundBox(p, V(0.5f, 0.66f), V(0.30f, 0.20f), 0.06f),
                                                    Poly(p, V(0.20f, 0.56f), V(0.80f, 0.56f), V(0.5f, 0.10f)));
            Layer(t, p => outer(p) - 0.03f, Ink);
            Layer(t, outer, Shield);
            Layer(t, p => Union(RoundBox(p, V(0.5f, 0.66f), V(0.20f, 0.13f), 0.04f),
                                Poly(p, V(0.30f, 0.56f), V(0.70f, 0.56f), V(0.5f, 0.22f))), ShieldDark);
            Layer(t, p => Star(p, V(0.5f, 0.56f), 0.15f, 0.065f), White);
        }

        private static void PaintBoba(Texture2D t)
        {
            Layer(t, p => Segment(p, V(0.56f, 0.70f), V(0.66f, 0.94f), 0.035f), Straw);
            Func<Vector2, float> cup = p => Poly(p, V(0.28f, 0.72f), V(0.72f, 0.72f), V(0.64f, 0.12f), V(0.36f, 0.12f));
            Layer(t, p => cup(p) - 0.025f, Ink);
            Layer(t, cup, Tea);
            Layer(t, p => RoundBox(p, V(0.5f, 0.74f), V(0.25f, 0.035f), 0.03f), Lid);
            Vector2[] pearls = { V(0.42f, 0.20f), V(0.50f, 0.21f), V(0.58f, 0.20f), V(0.46f, 0.28f), V(0.55f, 0.28f), V(0.50f, 0.35f) };
            foreach (var c in pearls) Layer(t, p => (p - c).magnitude - 0.04f, Pearl);
            Layer(t, p => RoundBox(p, V(0.36f, 0.50f), V(0.02f, 0.14f), 0.02f), new Color(1f, 1f, 1f, 0.45f));
        }

        private static void PaintSpring(Texture2D t)
        {
            // Up arrow on top.
            Layer(t, p => Union(Poly(p, V(0.5f, 0.95f), V(0.28f, 0.70f), V(0.72f, 0.70f)),
                                RoundBox(p, V(0.5f, 0.64f), V(0.08f, 0.08f), 0.02f)), Arrow);
            // Coils: stacked slanted capsules.
            for (int i = 0; i < 4; i++)
            {
                float y = 0.20f + i * 0.09f;
                Layer(t, p => Segment(p, V(0.30f, y), V(0.70f, y + 0.04f), 0.032f), Ink);
                Layer(t, p => Segment(p, V(0.30f, y), V(0.70f, y + 0.04f), 0.020f), Spring);
            }
            Layer(t, p => RoundBox(p, V(0.5f, 0.12f), V(0.26f, 0.04f), 0.02f), Ink);
        }

        private static void PaintHeart(Texture2D t)
        {
            Func<Vector2, float> heart = p => Union(Union((p - V(0.37f, 0.60f)).magnitude - 0.17f,
                                                         (p - V(0.63f, 0.60f)).magnitude - 0.17f),
                                                   Poly(p, V(0.21f, 0.55f), V(0.79f, 0.55f), V(0.5f, 0.16f)));
            Layer(t, p => heart(p) - 0.03f, Ink);
            Layer(t, heart, Heart);
            Layer(t, p => (p - V(0.36f, 0.66f)).magnitude - 0.05f, new Color(1f, 1f, 1f, 0.55f));
            // Plus sign in the corner.
            Layer(t, p => (p - V(0.78f, 0.78f)).magnitude - 0.13f, Ink);
            Layer(t, p => Union(RoundBox(p, V(0.78f, 0.78f), V(0.08f, 0.025f), 0.01f),
                                RoundBox(p, V(0.78f, 0.78f), V(0.025f, 0.08f), 0.01f)), White);
        }

        private static void PaintMagnet(Texture2D t)
        {
            Vector2 c = V(0.5f, 0.52f);
            const float r = 0.22f, w = 0.09f;
            Func<Vector2, float> arch = p => Mathf.Max(Mathf.Abs((p - c).magnitude - r) - w, c.y - p.y);
            Func<Vector2, float> legs = p => Union(RoundBox(p, V(c.x - r, 0.36f), V(w, 0.16f), 0.01f),
                                                   RoundBox(p, V(c.x + r, 0.36f), V(w, 0.16f), 0.01f));
            Func<Vector2, float> magnet = p => Union(arch(p), legs(p));
            Layer(t, p => magnet(p) - 0.025f, Ink);
            Layer(t, magnet, Magnet);
            // Silver tips.
            Layer(t, p => Union(RoundBox(p, V(c.x - r, 0.25f), V(w, 0.05f), 0.01f),
                                RoundBox(p, V(c.x + r, 0.25f), V(w, 0.05f), 0.01f)), Steel);
            // Pull lines under the magnet.
            foreach (float x in new[] { 0.36f, 0.5f, 0.64f })
                Layer(t, p => Segment(p, V(x, 0.06f), V(x, 0.13f), 0.015f), Ink);
        }

        // =====================================================================
        //  Tiny SDF painter
        // =====================================================================

        private static Vector2 V(float x, float y) => new Vector2(x, y);

        private static Texture2D NewTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var clear = new Color32[size * size];
            tex.SetPixels32(clear);
            return tex;
        }

        /// <summary>Draws one shape (distance in 0..1 units) over the icon with 1-pixel anti-aliasing.</summary>
        private static void Layer(Texture2D tex, Func<Vector2, float> sdf, Color color)
        {
            float size = tex.width;
            Fill(tex, p => sdf(p / size) * size, color, 1f);
        }

        /// <summary>Alpha-blends color wherever the distance (in pixels) is below zero.</summary>
        private static void Fill(Texture2D tex, Func<Vector2, float> sdfPixels, Color color, float softness)
        {
            int size = tex.width;
            Color[] pixels = tex.GetPixels();
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = sdfPixels(new Vector2(x + 0.5f, y + 0.5f));
                float a = Mathf.Clamp01(0.5f - d / softness) * color.a;
                if (a <= 0f) continue;
                int i = y * size + x;
                Color dst = pixels[i];
                float outA = a + dst.a * (1f - a);
                Color rgb = (color * a + dst * dst.a * (1f - a)) / Mathf.Max(outA, 1e-5f);
                rgb.a = outA;
                pixels[i] = rgb;
            }
            tex.SetPixels(pixels);
        }

        private static float Union(float a, float b) => Mathf.Min(a, b);

        private static float RoundBox(Vector2 p, Vector2 center, Vector2 half, float radius)
        {
            Vector2 q = new Vector2(Mathf.Abs(p.x - center.x), Mathf.Abs(p.y - center.y)) - half + new Vector2(radius, radius);
            return Vector2.Max(q, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
        }

        private static float Segment(Vector2 p, Vector2 a, Vector2 b, float radius)
        {
            Vector2 pa = p - a, ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Vector2.Dot(ba, ba));
            return (pa - ba * h).magnitude - radius;
        }

        /// <summary>Signed distance to a polygon (any vertex order).</summary>
        private static float Poly(Vector2 p, params Vector2[] v)
        {
            float d = Vector2.Dot(p - v[0], p - v[0]);
            float s = 1f;
            for (int i = 0, j = v.Length - 1; i < v.Length; j = i, i++)
            {
                Vector2 e = v[j] - v[i];
                Vector2 w = p - v[i];
                Vector2 b = w - e * Mathf.Clamp01(Vector2.Dot(w, e) / Vector2.Dot(e, e));
                d = Mathf.Min(d, Vector2.Dot(b, b));
                bool c1 = p.y >= v[i].y, c2 = p.y < v[j].y, c3 = e.x * w.y > e.y * w.x;
                if ((c1 && c2 && c3) || (!c1 && !c2 && !c3)) s = -s;
            }
            return s * Mathf.Sqrt(d);
        }

        /// <summary>Five-pointed star as a 10-vertex polygon.</summary>
        private static float Star(Vector2 p, Vector2 center, float outer, float inner)
        {
            var v = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float angle = Mathf.PI / 2f + i * Mathf.PI / 5f;
                float r = i % 2 == 0 ? outer : inner;
                v[i] = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r;
            }
            return Poly(p, v);
        }
    }
}
