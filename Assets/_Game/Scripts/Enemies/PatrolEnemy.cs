using UnityEngine;

namespace MeoShip.Enemies
{
    /// <summary>
    /// Dog enemy. WHAT: walks left and right on top of one platform.
    /// HOW: keeps a local x offset relative to the platform center and ping-pongs it between the platform edges.
    /// Because its position is always "platform position + offset", it automatically follows moving platforms.
    /// </summary>
    public class PatrolEnemy : EnemyBase
    {
        protected override string ArtName => "dog";

        /// <summary>Walking speed in world units per second.</summary>
        public float speed = 1.5f;
        /// <summary>Distance kept from the platform edges so the dog doesn't hang over them.</summary>
        public float edgeMargin = 0.3f;
        /// <summary>Vertical distance from the platform center to the dog's center (so it stands on top).</summary>
        public float standHeight = 0.5f;

        private Transform platform;
        private float platformWidth;
        private float localX;          // offset from the platform center along x
        private float direction = 1f;  // +1 = walking right, -1 = walking left
        private float lastPlatformY;   // used to detect the platform being recycled to another place

        /// <summary>Called by EnemySpawner right after taking the dog from the pool.</summary>
        public void Init(Transform platform, float platformWidth)
        {
            this.platform = platform;
            this.platformWidth = platformWidth;
            localX = 0f;
            direction = Random.value < 0.5f ? -1f : 1f;
            lastPlatformY = platform != null ? platform.position.y : 0f;

            // Snap onto the platform immediately (no one-frame "pop").
            Vector2 start = GetTargetPosition();
            transform.position = start;
            body.position = start;
        }

        /// <summary>Clears the platform link when reused from the pool.</summary>
        public override void ResetEnemy()
        {
            base.ResetEnemy();
            platform = null;
        }

        /// <summary>Physics step: move along the platform, turn around at the edges.</summary>
        private void FixedUpdate()
        {
            if (IsDead || platform == null) return;

            // Platform broke or was recycled by the PlatformSpawner → the dog disappears with it.
            bool platformGone = !platform.gameObject.activeInHierarchy;
            bool platformTeleported = Mathf.Abs(platform.position.y - lastPlatformY) > 1f; // pooled & reused elsewhere
            if (platformGone || platformTeleported)
            {
                Despawn();
                return;
            }
            lastPlatformY = platform.position.y;

            // Patrol: move, and reverse direction when reaching an edge.
            float limit = Mathf.Max(0f, platformWidth * 0.5f - edgeMargin);
            localX += direction * speed * Time.fixedDeltaTime;
            if (localX > limit) { localX = limit; direction = -1f; }
            else if (localX < -limit) { localX = -limit; direction = 1f; }

            body.MovePosition(GetTargetPosition());

            // Sprite is drawn facing right; flip it when walking left.
            if (spriteRenderer != null) spriteRenderer.flipX = direction < 0f;
        }

        /// <summary>World position = platform position + local offset + stand height.</summary>
        private Vector2 GetTargetPosition()
        {
            if (platform == null) return transform.position;
            Vector3 p = platform.position;
            return new Vector2(p.x + localX, p.y + standHeight);
        }
    }
}
