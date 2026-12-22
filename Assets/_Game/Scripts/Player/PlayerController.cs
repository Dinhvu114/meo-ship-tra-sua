using MeoShip.Core;
using UnityEngine;

namespace MeoShip.Player
{
    /// <summary>
    /// Moves the cat: left/right steering, auto-bounce (called by platforms/enemies), keeping the cat inside
    /// the screen edges,
    /// sprite flip, invincibility blink, squash-and-stretch and the "fell below the camera" death check.
    /// HOW: horizontal speed is written straight into Rigidbody2D.linearVelocity.x every physics step
    /// (snappy arcade feel); vertical speed comes only from Bounce() and gravity.
    /// The body is frozen (simulated = false) unless the game state is Playing.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Tooltip("Horizontal speed in units per second.")]
        public float moveSpeed = 7f;
        [Tooltip("Upward velocity applied by Bounce(1f).")]
        public float jumpVelocity = 14f;

        [Tooltip("Upward speed while the Jetpack card is flying the cat.")]
        public float jetpackSpeed = 16f;
        [Tooltip("How long steering is disabled after a knockback, so the push is visible.")]
        [SerializeField] private float knockbackLockTime = 0.25f;
        [Tooltip("Blink speed (on/off switches per second) while invincible.")]
        [SerializeField] private float blinkRate = 12f;
        [Tooltip("Duration of the squash-and-stretch effect after a bounce.")]
        [SerializeField] private float squashTime = 0.15f;

        /// <summary>Cached Rigidbody2D of the player.</summary>
        public Rigidbody2D Body { get; private set; }
        /// <summary>True while moving downwards (used by platforms and enemies to detect landing/stomp).</summary>
        public bool IsFalling => Body.linearVelocity.y < 0f;
        /// <summary>Highest y position reached this run (ScoreManager uses it for the score).</summary>
        public float HighestY { get; private set; }
        /// <summary>True while the Jetpack card is flying the cat up (start of a run).</summary>
        public bool IsFlying => jetpackTimer > 0f;

        /// <summary>True from the moment the cat dies (the Game Over screen follows a little later).</summary>
        public bool IsDead => health != null && health.IsDead;

        private SpriteRenderer sprite;
        private Collider2D bodyCollider; // its half width keeps the whole cat on screen
        private PlayerHealth health;
        private Vector3 baseScale;
        private bool isPlaying;        // true while GameState == Playing
        private float moveInput;       // -1, 0, +1 read in Update, used in FixedUpdate
        private float knockbackTimer;  // > 0 → steering ignored
        private float squashTimer;     // > 0 → squash animation running
        private float jetpackTimer;    // > 0 → flying straight up (Jetpack card)

        /// <summary>Caches components and freezes the body until the game is Playing.</summary>
        private void Awake()
        {
            Body = GetComponent<Rigidbody2D>();
            sprite = GetComponentInChildren<SpriteRenderer>();
            health = GetComponent<PlayerHealth>();
            bodyCollider = GetComponent<Collider2D>();
            baseScale = transform.localScale;
            HighestY = transform.position.y;
            Body.simulated = false;
            if (GetComponent<PlayerSkin>() == null) gameObject.AddComponent<PlayerSkin>(); // poses from GameArt
        }

        private void OnEnable()
        {
            GameEvents.GameStateChanged += OnGameStateChanged;
            Upgrades.Picked += OnUpgradePicked;
        }

        private void OnDisable()
        {
            GameEvents.GameStateChanged -= OnGameStateChanged;
            Upgrades.Picked -= OnUpgradePicked;
        }

        /// <summary>Jetpack card: start flying as soon as it is picked.</summary>
        private void OnUpgradePicked(UpgradeType type, int level)
        {
            if (type == UpgradeType.Jetpack && isPlaying) StartJetpack(Upgrades.JetpackSeconds(level));
        }

        /// <summary>
        /// The GameManager may have switched to Playing before we subscribed (e.g. after Restart),
        /// so we also read the current state once here.
        /// </summary>
        private void Start()
        {
            var gm = MeoShip.UI.GameManager.Instance;
            if (gm != null) OnGameStateChanged(gm.State);
        }

        /// <summary>Freezes the player outside Playing; on entering Playing unfreezes and does the first jump.</summary>
        private void OnGameStateChanged(GameState state)
        {
            if (state == GameState.Playing)
            {
                if (isPlaying) return; // already playing → don't bounce twice
                isPlaying = true;
                Body.simulated = true;
                Bounce(1f);
            }
            else
            {
                isPlaying = false;
                StopJetpack();
                Body.linearVelocity = Vector2.zero;
                Body.simulated = false;
            }
        }

        /// <summary>Per-frame logic: input, flip, blink, squash, highest point, fall death.</summary>
        private void Update()
        {
            UpdateBlink();
            UpdateSquash();

            if (!isPlaying || (health != null && health.IsDead))
            {
                moveInput = 0f;
                return;
            }

            moveInput = PlayerInputReader.ReadHorizontal();

            // Face the direction we are moving (sprite looks right by default).
            if (sprite != null && moveInput != 0f) sprite.flipX = moveInput < 0f;

            if (transform.position.y > HighestY) HighestY = transform.position.y;

            // Fell below the bottom of the camera → dead.
            if (transform.position.y < ScreenBounds.Bottom - 1f && health != null)
                health.Kill();
        }

        /// <summary>Physics step: set horizontal velocity directly, then keep the cat inside the screen.</summary>
        private void FixedUpdate()
        {
            if (!isPlaying) return;

            if (jetpackTimer > 0f)
            {
                jetpackTimer -= Time.fixedDeltaTime;
                Body.linearVelocity = new Vector2(Body.linearVelocity.x, jetpackSpeed);
                if (jetpackTimer <= 0f) StopJetpack();
            }

            if (knockbackTimer > 0f)
            {
                knockbackTimer -= Time.fixedDeltaTime; // let the knockback push play out
            }
            else
            {
                Vector2 v = Body.linearVelocity;
                v.x = moveInput * moveSpeed;
                Body.linearVelocity = v;
            }

            ClampInsideScreen(); // runs during knockback too, so a push can't throw the cat off screen
        }

        /// <summary>
        /// Stops the cat at the left/right screen edges (no wrap).
        /// HOW: the allowed x range is ±(ScreenBounds.HalfWidth − half the collider width). If the cat is
        /// past an edge it is put back on it, and any velocity pushing further into that edge is zeroed,
        /// so holding a direction against the wall doesn't jitter.
        /// </summary>
        private void ClampInsideScreen()
        {
            float halfCat = bodyCollider != null ? bodyCollider.bounds.extents.x : 0f;
            float limit = Mathf.Max(0f, ScreenBounds.HalfWidth - halfCat);

            Vector2 pos = Body.position;
            Vector2 v = Body.linearVelocity;

            if (pos.x >= limit)
            {
                pos.x = limit;
                if (v.x > 0f) v.x = 0f;
            }
            else if (pos.x <= -limit)
            {
                pos.x = -limit;
                if (v.x < 0f) v.x = 0f;
            }
            else return; // not touching a wall → nothing to do

            Body.position = pos;
            Body.linearVelocity = v;
        }

        /// <summary>
        /// Launches the cat upwards: vertical velocity = jumpVelocity * multiplier.
        /// Called by platforms (landing), enemies (stomp) and on game start. Raises PlayerJumped.
        /// </summary>
        public void Bounce(float multiplier)
        {
            Vector2 v = Body.linearVelocity;
            v.y = jumpVelocity * multiplier * Upgrades.JumpMultiplier; // Super Jump card
            Body.linearVelocity = v;
            squashTimer = squashTime;
            GameEvents.RaisePlayerJumped();
        }

        /// <summary>
        /// Jetpack card: fly straight up at jetpackSpeed for <paramref name="seconds"/>, invincible meanwhile
        /// (plus half a second to land safely). Steering still works. 0 seconds = no jetpack.
        /// </summary>
        public void StartJetpack(float seconds)
        {
            if (seconds <= 0f) return;
            jetpackTimer = seconds;
            if (health != null) health.GrantInvincibility(seconds + 0.5f); // PlayerSkin shows the jetpack pose
        }

        private void StopJetpack()
        {
            jetpackTimer = 0f;
        }

        /// <summary>
        /// Pushes the cat (used by PlayerHealth when hit). Resets the current velocity, adds the impulse
        /// and briefly disables steering so the push is not cancelled immediately.
        /// </summary>
        public void ApplyKnockback(Vector2 impulse)
        {
            Body.linearVelocity = Vector2.zero;
            Body.AddForce(impulse, ForceMode2D.Impulse);
            knockbackTimer = knockbackLockTime;
        }

        /// <summary>Blinks the sprite on/off while PlayerHealth is invincible; always visible otherwise.</summary>
        private void UpdateBlink()
        {
            if (sprite == null) return;
            bool invincible = health != null && health.IsInvincible && !health.IsDead && !IsFlying;
            sprite.enabled = !invincible || Mathf.FloorToInt(Time.time * blinkRate) % 2 == 0;
        }

        /// <summary>
        /// Squash-and-stretch: right after a bounce the cat is stretched tall and thin,
        /// then eases back to its normal scale over squashTime seconds.
        /// </summary>
        private void UpdateSquash()
        {
            if (squashTimer <= 0f) return;
            squashTimer -= Time.deltaTime;
            float t = 1f - Mathf.Clamp01(squashTimer / squashTime); // 0 → 1
            Vector3 stretched = new Vector3(baseScale.x * 0.8f, baseScale.y * 1.25f, baseScale.z);
            transform.localScale = Vector3.Lerp(stretched, baseScale, t);
        }
    }
}
