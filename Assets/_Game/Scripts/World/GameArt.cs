using System.Collections.Generic;
using UnityEngine;

namespace MeoShip.World
{
    /// <summary>
    /// In-game art (approved style A). The PNGs live in Assets/_Game/Resources/GameArt and are rendered from
    /// ArtSource/game-art.html by ArtSource/export.sh. Sprites are built here at runtime so the import
    /// settings never matter:
    ///   - characters and boba keep about the size of the old placeholders (see WidthUnits; prefab scales still apply);
    ///   - platforms ("plat_*") are 128 px per unit with 16 px end caps, so a SpriteRenderer in Tiled mode
    ///     can stretch them to any width; the 32 px plank on top lines up with the 0.25-unit collider;
    ///   - backgrounds ("bg_*") are 60 px per unit (960 px = 16 units, the camera height).
    /// Get returns null if a file is missing, so the old placeholder stays.
    /// </summary>
    public static class GameArt
    {
        /// <summary>Height zones: street, rooftops at sunset, above the clouds, space.</summary>
        public static readonly float[] ZoneStarts = { 0f, 100f, 250f, 500f };
        public static readonly string[] ZoneBackgrounds = { "bg_street", "bg_roof", "bg_sky", "bg_space" };
        private static readonly string[] ZonePlatforms = { "plat_street", "plat_roof", "plat_cloud", "plat_metal" };

        private const float PlatformPixelsPerUnit = 128f;
        private const float PlatformCap = 16f;      // px, left/right end caps that are never tiled
        private const float PlatformHeight = 48f;   // px: 32 px plank + 16 px decoration below
        private const float PlatformPlank = 32f;    // px, matches the 0.25-unit collider
        private const float BackgroundPixelsPerUnit = 60f;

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

        /// <summary>The normal-platform look for a height (awning, roof tiles, cloud, metal).</summary>
        public static Sprite NormalPlatformAt(float y) => Get(ZonePlatforms[ZoneAt(y)]);

        /// <summary>
        /// Width in world units before the prefab scale. The cat, dog and bird pictures include a backpack,
        /// tail or wings around the body, so they are drawn a bit wider than the old 1-unit placeholders
        /// to keep the body the same size. Colliders are not changed.
        /// </summary>
        private static float WidthUnits(string name) =>
            name.StartsWith("cat_") ? 1.45f : name == "dog" || name == "bird" ? 1.3f : 1f;

        public static Sprite Get(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (cache.TryGetValue(name, out Sprite cached)) return cached;

            var tex = Resources.Load<Texture2D>("GameArt/" + name);
            Sprite sprite = null;
            if (tex != null)
            {
                tex.wrapMode = TextureWrapMode.Clamp;
                var rect = new Rect(0f, 0f, tex.width, tex.height);
                if (name.StartsWith("plat_"))
                {
                    // Pivot at the middle of the plank (the top 32 px), so the plank sits on the collider.
                    float pivotY = (PlatformHeight - PlatformPlank * 0.5f) / PlatformHeight;
                    sprite = Sprite.Create(tex, rect, new Vector2(0.5f, pivotY), PlatformPixelsPerUnit, 0,
                        SpriteMeshType.FullRect, new Vector4(PlatformCap, 0f, PlatformCap, 0f));
                }
                else if (name == "ui_fill" || name == "ui_line")
                {
                    // UI pill parts: 9-sliced, the round ends stay round at any width (UIFactory.CreatePill).
                    sprite = Sprite.Create(tex, rect, new Vector2(0.5f, 0.5f), 100f, 0,
                        SpriteMeshType.FullRect, new Vector4(63f, 63f, 63f, 63f));
                }
                else if (name.StartsWith("bg_"))
                {
                    sprite = Sprite.Create(tex, rect, new Vector2(0.5f, 0.5f), BackgroundPixelsPerUnit, 0, SpriteMeshType.FullRect);
                }
                else
                {
                    sprite = Sprite.Create(tex, rect, new Vector2(0.5f, 0.5f), tex.width / WidthUnits(name), 0, SpriteMeshType.FullRect);
                }
                sprite.name = name;
            }
            cache[name] = sprite;
            return sprite;
        }
    }
}
