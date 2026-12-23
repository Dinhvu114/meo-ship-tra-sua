using System.Collections.Generic;
using UnityEngine;

namespace MeoShip.World
{
    /// <summary>
    /// Loads the pictures of the game from Resources/GameArt. They are drawn in code in ArtSource/art/*.js and
    /// exported by ArtSource/export.sh (import settings: Editor/ArtImportSettings.cs).
    /// The sprites are built here at runtime, so this file decides how big a picture is in the world and where its
    /// pivot is: the pivot is always the center of the collider, so the drawing lines up with the physics.
    /// Get returns null if a file is missing, so the old placeholder stays.
    /// </summary>
    public static class GameArt
    {
        /// <summary>Height zones: street, rooftops at sunset, above the clouds, space.</summary>
        public static readonly float[] ZoneStarts = { 0f, 100f, 250f, 500f };
        public static readonly string[] ZoneBackgrounds = { "bg_street", "bg_roof", "bg_sky", "bg_space" };
        private static readonly string[] ZonePlatforms = { "plat_street", "plat_roof", "plat_cloud", "plat_space" };

        // The art is drawn in points of a 390 x 844 phone screen, where the camera shows 16 world units.
        private const float PointsPerUnit = 844f / 16f;

        // A platform picture ("plat_*") holds the same platform in three widths, one above the other, short on top.
        private static readonly float[] PlatformWidths = { 62f, 82f, 102f };  // points
        private const float PlatformPicture = 108f, PlatformRow = 44f;        // points: picture width, height of one row
        private const float PlatformSide = 3f;                                // points: room for the outline on each side
        private const float LandingLine = 6f;                                 // points from the top of a row to where the cat lands
        private const float ColliderHalfHeight = 0.25f;                       // world units (see Platform.Setup)
        private const float StartPlatformMinWidth = 5f;                       // world units: only the first platform is this wide

        private const float RoundBorder = 63f;  // px: ui_fill and ui_line are circles cut into 9 parts

        private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => cache.Clear();

        /// <summary>Zone index (0..3) for a world height.</summary>
        public static int ZoneAt(float y)
        {
            int zone = 0;
            for (int i = 1; i < ZoneStarts.Length; i++) if (y >= ZoneStarts[i]) zone = i;
            return zone;
        }

        /// <summary>A whole picture as a sprite.</summary>
        public static Sprite Get(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (cache.TryGetValue(name, out Sprite cached)) return cached;

            Sprite sprite = null;
            var tex = Resources.Load<Texture2D>("GameArt/" + name);
            if (tex != null)
            {
                var full = new Rect(0f, 0f, tex.width, tex.height);
                Vector4 border = name == "ui_fill" || name == "ui_line" ? Vector4.one * RoundBorder : Vector4.zero;
                if (!Character(name, out float width, out Vector2 pivot)) { width = tex.width / 100f; pivot = new Vector2(0.5f, 0.5f); }
                sprite = Sprite.Create(tex, full, pivot, tex.width / width, 0, SpriteMeshType.FullRect, border);
                sprite.name = name;
            }
            cache[name] = sprite;
            return sprite;
        }

        /// <summary>
        /// Width of a picture in world units (before the scale of its prefab) and its pivot (0..1 from the lower left).
        /// The pictures have tails, ears and wings around the body, so they are wider than the collider.
        /// </summary>
        private static bool Character(string name, out float width, out Vector2 pivot)
        {
            if (name.StartsWith("cat_")) { width = 1.62f; pivot = new Vector2(0.455f, 0.357f); return true; } // chest: the paws touch the platform
            if (name == "dog") { width = 1.43f; pivot = new Vector2(0.5f, 0.222f); return true; }             // paws on the platform
            if (name == "bird") { width = 1.43f; pivot = new Vector2(0.477f, 0.403f); return true; }          // middle of the body
            if (name == "boba") { width = 1.3f; pivot = new Vector2(0.5f, 0.406f); return true; }
            width = 0f; pivot = Vector2.zero;
            return false;
        }

        /// <summary>
        /// The drawing of a platform that is <paramref name="width"/> world units wide, and the size to draw it at.
        /// Normal platforms change with height: awning, roof tiles, cloud, solar panel. The first platform is the tea shop.
        /// Of the three widths in the picture we take the closest one, so it is stretched by 17% at most.
        /// </summary>
        public static Sprite Platform(PlatformType type, float y, float width, out Vector2 size)
        {
            string name = type == PlatformType.Moving ? "plat_moving" : type == PlatformType.Breakable ? "plat_box" : ZonePlatforms[ZoneAt(y)];
            bool start = type == PlatformType.Normal && width >= StartPlatformMinWidth;
            int row = 0;
            for (int i = 1; i < PlatformWidths.Length; i++)
                if (Mathf.Abs(PlatformWidths[i] - width * PointsPerUnit) < Mathf.Abs(PlatformWidths[row] - width * PointsPerUnit)) row = i;

            Sprite sprite = start ? StartPlatform() : PlatformRowSprite(name, row);
            size = Vector2.zero;
            if (sprite == null) return null;
            size = sprite.bounds.size;
            if (start) size *= width / size.x;                                    // keeps its shape: jars and lamps stay round
            else size.x *= width * PointsPerUnit / PlatformWidths[row];           // only wider or narrower
            return sprite;
        }

        private static Sprite PlatformRowSprite(string name, int row)
        {
            string key = name + "/" + row;
            if (cache.TryGetValue(key, out Sprite cached)) return cached;

            Sprite sprite = null;
            var tex = Resources.Load<Texture2D>("GameArt/" + name);
            if (tex != null)
            {
                float px = tex.width / PlatformPicture; // pixels per point
                float w = PlatformWidths[row] + 2f * PlatformSide;
                var rect = new Rect((PlatformPicture - w) * 0.5f * px, (PlatformWidths.Length - 1 - row) * PlatformRow * px, w * px, PlatformRow * px);
                var pivot = new Vector2(0.5f, 1f - (LandingLine + ColliderHalfHeight * PointsPerUnit) / PlatformRow);
                sprite = Sprite.Create(tex, rect, pivot, px * PointsPerUnit, 0, SpriteMeshType.FullRect);
                sprite.name = key;
            }
            cache[key] = sprite;
            return sprite;
        }

        private static Sprite StartPlatform()
        {
            const string name = "plat_start";
            if (cache.TryGetValue(name, out Sprite cached)) return cached;

            Sprite sprite = null;
            var tex = Resources.Load<Texture2D>("GameArt/" + name);
            if (tex != null)
            {
                float px = tex.width / 390f;
                var pivot = new Vector2(0.5f, 1f - (LandingLine + ColliderHalfHeight * PointsPerUnit) * px / tex.height);
                sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), pivot, px * PointsPerUnit, 0, SpriteMeshType.FullRect);
                sprite.name = name;
            }
            cache[name] = sprite;
            return sprite;
        }
    }
}
