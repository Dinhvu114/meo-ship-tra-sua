using System;
using System.Collections;
using MeoShip.Core;
using MeoShip.Player;
using UnityEngine;

namespace MeoShip.World
{
    /// <summary>The three kinds of platform the spawner can create.</summary>
    public enum PlatformType { Normal, Moving, Breakable }

    /// <summary>
    /// A one-way platform the cat bounces on.
    /// HOW: a BoxCollider2D used by a PlatformEffector2D (one-way), so the cat passes through from below
    /// and lands from above. When the cat touches the top while falling (or resting), we call player.Bounce().
    /// Moving platforms ping-pong left/right inside the screen. Breakable platforms bounce once, then fall, fade and vanish.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(PlatformEffector2D))]
    public class Platform : MonoBehaviour
    {
        [Header("Bounce")]
        [Tooltip("Multiplier passed to PlayerController.Bounce (1 = normal jump).")]
        public float bounceMultiplier = 1f;

        [Header("Moving platform")]
        [Tooltip("Horizontal speed (units/second) of Moving platforms.")]
        public float moveSpeed = 1.5f;

        [Header("Breakable platform")]
        [Tooltip("How long (seconds) the break animation (fall + fade) lasts.")]
        public float breakDuration = 0.35f;
        [Tooltip("How fast (units/second) a broken platform falls while fading.")]
        public float breakFallSpeed = 6f;

        [Header("Colors per type")]
        public Color normalColor = new Color(0.55f, 0.85f, 0.45f);
        public Color movingColor = new Color(0.45f, 0.70f, 1.00f);
        public Color breakableColor = new Color(0.72f, 0.52f, 0.32f);

        /// <summary>Set by the spawner: returns this platform to the object pool. If null we just deactivate.</summary>
        public Action<Platform> ReleaseToPool;

        /// <summary>Width in world units = collider width * x scale (sprite and collider are 1 unit wide).</summary>
        public float Width => box.size.x * Mathf.Abs(transform.localScale.x);

        /// <summary>Current platform type (set by Setup).</summary>
        public PlatformType Type { get; private set; } = PlatformType.Normal;

        /// <summary>How far above the platform top the player's feet may be (or slightly below) to still count as "on top".</summary>
        const float TopTolerance = 0.15f;

        /// <summary>The platform art is drawn (and collides) twice as tall as the PNG: the approved look.</summary>
        const float ArtHeightScale = 2f;

        BoxCollider2D box;
        PlatformEffector2D effector;
        SpriteRenderer sr;
        float moveDir = 1f;   // +1 = moving right, -1 = moving left
        bool broken;          // true once a Breakable has been used

        /// <summary>Cache components and configure the one-way effector (added automatically by RequireComponent).</summary>
        void Awake()
        {
            box = GetComponent<BoxCollider2D>();
            effector = GetComponent<PlatformEffector2D>();
            sr = GetComponent<SpriteRenderer>();

            effector.useOneWay = true;
            effector.surfaceArc = 160f;
            box.usedByEffector = true;
        }

        /// <summary>
        /// Called by the spawner after taking the platform from the pool (position already set).
        /// Resets state, sets the type and the width (sprite and collider size; localScale.x only for the placeholder).
        /// </summary>
        public void Setup(PlatformType type, float width)
        {
            Type = type;
            broken = false;
            box.enabled = true;
            width = Mathf.Max(0.1f, width);
            moveDir = UnityEngine.Random.value < 0.5f ? -1f : 1f;

            // Final art: the sprite is tiled to the width (end caps stay sharp) and the collider is resized,
            // so the transform keeps x scale 1. Normal platforms change look with height (see GameArt zones).
            Sprite art = type == PlatformType.Moving ? GameArt.Get("plat_moving")
                       : type == PlatformType.Breakable ? GameArt.Get("plat_box")
                       : GameArt.NormalPlatformAt(transform.position.y);
            if (sr != null && art != null)
            {
                box.size = new Vector2(width, box.size.y);
                sr.sprite = art;
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.tileMode = SpriteTileMode.Continuous;
                sr.size = new Vector2(width, art.bounds.size.y);
                sr.color = Color.white;

                // Must stay after drawMode: leaving Simple mode makes Unity rescale the transform to fit the new sprite,
                // which left every newly created platform (and its collider) twice as wide as a recycled one.
                transform.localScale = new Vector3(1f, ArtHeightScale, 1f);
                return;
            }

            // Placeholder: 1-unit sprite stretched with localScale.x and tinted per type.
            box.size = new Vector2(1f, box.size.y);
            Vector3 s = transform.localScale;
            transform.localScale = new Vector3(width, s.y, s.z);

            if (sr != null)
            {
                Color c = type == PlatformType.Moving ? movingColor
                        : type == PlatformType.Breakable ? breakableColor
                        : normalColor;
                c.a = 1f;
                sr.color = c;
            }
        }

        /// <summary>Moving platforms walk left/right and turn around at the screen edges.</summary>
        void Update()
        {
            if (Type != PlatformType.Moving || broken) return;

            // Furthest x the platform center may reach so the whole platform stays on screen.
            float limit = Mathf.Max(0f, ScreenBounds.HalfWidth - Width * 0.5f);
            Vector3 p = transform.position;
            p.x += moveDir * moveSpeed * Time.deltaTime;

            if (p.x > limit) { p.x = limit; moveDir = -1f; }
            else if (p.x < -limit) { p.x = -limit; moveDir = 1f; }

            transform.position = p;
        }

        void OnCollisionEnter2D(Collision2D collision) => TryBounce(collision);

        /// <summary>Also check while touching, in case the player is resting on the platform without a new "enter".</summary>
        void OnCollisionStay2D(Collision2D collision) => TryBounce(collision);

        /// <summary>
        /// Bounce the player if: it is the PlayerController, it is not moving up (velocity.y &lt;= 0.1),
        /// and its feet (collider bottom) are at/above this platform's top.
        /// </summary>
        void TryBounce(Collision2D collision)
        {
            if (broken) return;

            PlayerController player = collision.collider.GetComponentInParent<PlayerController>();
            if (player == null || player.Body == null) return;

            if (player.Body.linearVelocity.y > 0.1f) return;   // still going up: ignore

            float playerBottom = collision.collider.bounds.min.y;
            float platformTop = box.bounds.max.y;
            if (playerBottom < platformTop - TopTolerance) return; // hit from the side/below

            player.Bounce(bounceMultiplier);

            if (Type == PlatformType.Breakable)
            {
                broken = true;
                box.enabled = false;            // no more collisions
                GameEvents.RaisePlatformBroken(transform.position, Width); // cardboard pieces fly (GameFx)
                StartCoroutine(BreakRoutine());
            }
        }

        /// <summary>Breakable: fall down and fade out over breakDuration, then go back to the pool.</summary>
        IEnumerator BreakRoutine()
        {
            Color start = sr != null ? sr.color : Color.white;
            float t = 0f;
            while (t < breakDuration)
            {
                t += Time.deltaTime;
                transform.position += Vector3.down * breakFallSpeed * Time.deltaTime;
                if (sr != null)
                {
                    Color c = start;
                    c.a = Mathf.Lerp(1f, 0f, t / breakDuration);
                    sr.color = c;
                }
                yield return null;
            }

            if (ReleaseToPool != null) ReleaseToPool(this);
            else gameObject.SetActive(false);
        }
    }
}
