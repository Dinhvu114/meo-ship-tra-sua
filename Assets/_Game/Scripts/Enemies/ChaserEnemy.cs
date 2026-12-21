using MeoShip.Core;
using MeoShip.Player;
using UnityEngine;

namespace MeoShip.Enemies
{
    /// <summary>The two "moods" of the bird. This is the whole AI, a tiny finite state machine.</summary>
    public enum ChaserState
    {
        /// <summary>Player is far: just hover in place.</summary>
        Idle,
        /// <summary>Player is close: fly horizontally toward the player's x.</summary>
        Chase
    }

    /// <summary>
    /// Bird enemy. WHAT: hovers with a sine-wave bob; when the player comes within detectRange it drifts toward the player's x.
    /// HOW: each physics step (1) picks a state from the distance to the player, (2) moves according to that state,
    /// (3) clamps to the screen and flips the sprite to face where it moves.
    /// </summary>
    public class ChaserEnemy : EnemyBase
    {
        protected override string ArtName => "bird";

        /// <summary>Horizontal chase speed in world units per second.</summary>
        public float speed = 2.5f;
        /// <summary>Distance at which the bird notices the player (Idle → Chase).</summary>
        public float detectRange = 6f;
        /// <summary>The bird gives up when the player is farther than detectRange * this (Chase → Idle).
        /// Slightly bigger than 1 so the bird doesn't flicker between states at the border.</summary>
        public float loseRangeMultiplier = 1.25f;
        /// <summary>Height of the up/down hover bob.</summary>
        public float bobAmplitude = 0.3f;
        /// <summary>Speed of the hover bob (radians per second).</summary>
        public float bobFrequency = 3f;
        /// <summary>Distance kept from the screen sides.</summary>
        public float screenMargin = 0.5f;

        /// <summary>Current AI state (visible for debugging / explaining).</summary>
        public ChaserState State { get; private set; } = ChaserState.Idle;

        private static PlayerController cachedPlayer; // shared by all birds, found once
        private PlayerHealth playerHealth;
        private float spawnY;      // center of the hover bob
        private float bobPhase;    // random offset so birds don't bob in sync

        /// <summary>Called by EnemySpawner after taking the bird from the pool: places it and sets the hover center.</summary>
        public void Init(Vector3 spawnPosition)
        {
            transform.position = spawnPosition;
            body.position = spawnPosition;
            spawnY = spawnPosition.y;
        }

        /// <summary>Back to Idle with a new bob phase when reused from the pool.</summary>
        public override void ResetEnemy()
        {
            base.ResetEnemy();
            State = ChaserState.Idle;
            spawnY = transform.position.y;
            bobPhase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void FixedUpdate()
        {
            if (IsDead) return;

            PlayerController player = FindPlayer();
            UpdateState(player);

            Vector2 current = body.position;
            float newX = current.x;

            // Act according to the state.
            switch (State)
            {
                case ChaserState.Idle:
                    break; // stay at the same x, only bob
                case ChaserState.Chase:
                    newX = Mathf.MoveTowards(current.x, player.transform.position.x, speed * Time.fixedDeltaTime);
                    break;
            }

            // Stay inside the visible screen.
            float halfWidth = Mathf.Max(0f, ScreenBounds.HalfWidth - screenMargin);
            newX = Mathf.Clamp(newX, -halfWidth, halfWidth);

            // Sine bob around the spawn height.
            float newY = spawnY + Mathf.Sin(Time.time * bobFrequency + bobPhase) * bobAmplitude;

            // Face the movement direction (sprite drawn facing right).
            float dx = newX - current.x;
            if (spriteRenderer != null && Mathf.Abs(dx) > 0.001f) spriteRenderer.flipX = dx < 0f;

            body.MovePosition(new Vector2(newX, newY));
        }

        /// <summary>
        /// State transitions:
        /// Idle  → Chase when the player is within detectRange.
        /// Chase → Idle  when the player is farther than detectRange * loseRangeMultiplier, or is dead/missing.
        /// </summary>
        private void UpdateState(PlayerController player)
        {
            bool playerValid = player != null && player.gameObject.activeInHierarchy &&
                               (playerHealth == null || !playerHealth.IsDead);
            if (!playerValid)
            {
                State = ChaserState.Idle;
                return;
            }

            float distance = Vector2.Distance(body.position, player.transform.position);
            switch (State)
            {
                case ChaserState.Idle:
                    if (distance <= detectRange) State = ChaserState.Chase;
                    break;
                case ChaserState.Chase:
                    if (distance > detectRange * loseRangeMultiplier) State = ChaserState.Idle;
                    break;
            }
        }

        /// <summary>Finds the player once (FindAnyObjectByType is slow, so we cache it).</summary>
        private PlayerController FindPlayer()
        {
            if (cachedPlayer == null) cachedPlayer = FindAnyObjectByType<PlayerController>();
            if (cachedPlayer != null && playerHealth == null) playerHealth = cachedPlayer.GetComponent<PlayerHealth>();
            return cachedPlayer;
        }

        /// <summary>Draws the detect range in the Scene view (editor only helper).</summary>
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectRange);
        }
    }
}
