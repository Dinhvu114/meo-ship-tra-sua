using UnityEngine;
using UnityEngine.SceneManagement;

namespace MeoShip.World
{
    /// <summary>
    /// Background that follows the camera and changes with height: street → rooftops at sunset → above the
    /// clouds → space (GameArt.ZoneStarts). Near each zone start the next picture fades in over FadeHeight.
    /// The pictures are taller than the screen and slide down slowly while the cat climbs through their zone,
    /// so the houses and the clouds look far away.
    /// It adds itself to the main camera every time a scene loads, so the scene file does not change.
    /// </summary>
    public class ZoneBackground : MonoBehaviour
    {
        private const float FadeHeight = 20f;   // world units over which one zone fades into the next
        private const float LastZoneHeight = 250f; // the last zone has no end: its picture stops sliding after this climb
        private const float MinSlide = 0.25f;   // a picture is at least this much taller than the screen
        private const float Depth = 20f;        // in front of the camera's near plane, behind everything else

        private Camera cam;
        private SpriteRenderer back, front;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            AttachToMainCamera();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => AttachToMainCamera();

        private static void AttachToMainCamera()
        {
            Camera main = Camera.main;
            if (main == null || main.GetComponentInChildren<ZoneBackground>() != null) return;
            if (GameArt.Get(GameArt.ZoneBackgrounds[0]) == null) return; // no art: keep the plain color
            var go = new GameObject("ZoneBackground");
            go.transform.SetParent(main.transform, false);
            go.transform.localPosition = new Vector3(0f, 0f, Depth);
            go.AddComponent<ZoneBackground>().cam = main;
        }

        private void Awake()
        {
            back = NewLayer("Back", -101);
            front = NewLayer("Front", -100);
        }

        private SpriteRenderer NewLayer(string name, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = order;
            return sr;
        }

        private void LateUpdate()
        {
            if (cam == null) return;
            float y = cam.transform.position.y;
            int zone = GameArt.ZoneAt(y);
            Show(back, zone, y, 1f);

            // Fade in the next zone during the last FadeHeight units before it starts.
            float fade = 0f;
            int next = zone + 1;
            if (next < GameArt.ZoneStarts.Length)
                fade = Mathf.Clamp01((y - (GameArt.ZoneStarts[next] - FadeHeight)) / FadeHeight);
            front.enabled = fade > 0f;
            if (front.enabled) Show(front, next, y, fade);
        }

        /// <summary>Sets the picture, makes it wide and tall enough, and slides it to match the height of the camera.</summary>
        private void Show(SpriteRenderer sr, int zone, float y, float alpha)
        {
            Sprite sprite = GameArt.Get(GameArt.ZoneBackgrounds[zone]);
            if (sr.sprite != sprite) sr.sprite = sprite;
            if (sprite == null) return;
            sr.color = new Color(1f, 1f, 1f, alpha);

            float viewH = cam.orthographicSize * 2f;
            float viewW = viewH * cam.aspect;
            Vector2 size = sprite.bounds.size;
            float scale = Mathf.Max(viewW / size.x, viewH * (1f + MinSlide) / size.y);
            sr.transform.localScale = new Vector3(scale, scale, 1f);

            // 0 when the zone starts to fade in (we see the bottom of the picture), 1 at the end of the zone (its top).
            float from = zone == 0 ? 0f : GameArt.ZoneStarts[zone] - FadeHeight;
            float to = zone + 1 < GameArt.ZoneStarts.Length ? GameArt.ZoneStarts[zone + 1] : from + LastZoneHeight;
            float hidden = size.y * scale - viewH;
            sr.transform.localPosition = new Vector3(0f, hidden * (0.5f - Mathf.InverseLerp(from, to, y)), 0f);
        }
    }
}
