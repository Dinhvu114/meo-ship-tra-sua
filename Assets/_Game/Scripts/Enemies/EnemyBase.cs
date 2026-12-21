using System;
using System.Collections;
using MeoShip.Core;
using MeoShip.Player;
using UnityEngine;

namespace MeoShip.Enemies
{
    /// <summary>
    /// Shared logic for every enemy (dog, bird).
    /// WHAT: handles touching the player — either the player stomps us (we die) or we hurt the player.
    /// HOW: a kinematic Rigidbody2D + trigger collider; subclasses only decide how the enemy moves.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class EnemyBase : MonoBehaviour
    {
        /// <summary>HP removed from the player on a side/bottom hit.</summary>
        [Header("Combat")]
        public int contactDamage = 1;
        /// <summary>Bounce strength given to the player after a stomp (1 = normal jump).</summary>
        public float stompBounceMultiplier = 1.2f;
        /// <summary>The player must be at least this far above our center to count as a stomp.</summary>
        public float stompHeightOffset = 0.2f;
        /// <summary>How long the "squash" death animation lasts (seconds).</summary>
        public float squashDuration = 0.15f;

        /// <summary>
        /// Set by EnemySpawner: gives this enemy back to its ObjectPool.
        /// If null (enemy placed by hand in the scene), Despawn just deactivates the object.
        /// </summary>
        internal Action<EnemyBase> Release;

        /// <summary>True after a stomp, while the squash animation plays. Dead enemies don't move or hit.</summary>
        protected bool IsDead { get; private set; }

        protected Rigidbody2D body;
        protected Collider2D hitbox;
        protected SpriteRenderer spriteRenderer;

        private Vector3 originalScale;
        private Coroutine squashRoutine;

        /// <summary>Caches components and forces the physics setup every enemy needs.</summary>
        protected virtual void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic; // moved by code, not by gravity/forces
            body.gravityScale = 0f;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;

            hitbox = GetComponent<Collider2D>();
            if (hitbox == null) hitbox = gameObject.AddComponent<BoxCollider2D>(); // auto-sizes to the sprite
            hitbox.isTrigger = true; // we only detect overlaps, we never push the player physically

            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            originalScale = transform.localScale;

            // Final art (style A) when it exists; the placeholder from the prefab otherwise.
            Sprite art = MeoShip.World.GameArt.Get(ArtName);
            if (spriteRenderer != null && art != null) spriteRenderer.sprite = art;
        }

        /// <summary>Name of the sprite in Resources/GameArt (faces right; flipX turns it left).</summary>
        protected virtual string ArtName => null;

        /// <summary>Called every time the pool re-activates this enemy.</summary>
        protected virtual void OnEnable()
        {
            ResetEnemy();
        }

        /// <summary>Puts the enemy back into a fresh "alive" state so a pooled object can be reused.</summary>
        public virtual void ResetEnemy()
        {
            IsDead = false;
            squashRoutine = null;
            transform.localScale = originalScale;
            if (hitbox != null) hitbox.enabled = true;
            if (spriteRenderer != null) spriteRenderer.flipX = false;
        }

        private void OnTriggerEnter2D(Collider2D other) => HandlePlayerContact(other);

        /// <summary>Stay is needed too: if the player was invincible when it entered, it can still be hit later.</summary>
        private void OnTriggerStay2D(Collider2D other) => HandlePlayerContact(other);

        /// <summary>
        /// Decides stomp vs damage.
        /// Stomp = player is falling AND its center is above our center (+ offset). Otherwise the player gets hurt.
        /// </summary>
        private void HandlePlayerContact(Collider2D other)
        {
            if (IsDead) return; // guard: no double hit / double stomp in the same frame

            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null) return;

            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null && health.IsDead) return;

            bool isAbove = player.transform.position.y > transform.position.y + stompHeightOffset;
            if (player.IsFalling && isAbove)
            {
                Stomp(player);
            }
            else if (health != null)
            {
                health.TakeDamage(contactDamage, transform.position); // PlayerHealth ignores it while invincible
            }
        }

        /// <summary>Player landed on us: notify the game, bounce the player, play the squash death.</summary>
        private void Stomp(PlayerController player)
        {
            IsDead = true;
            if (hitbox != null) hitbox.enabled = false;

            GameEvents.RaiseEnemyStomped(transform.position); // score/audio/fx listen to this
            player.Bounce(stompBounceMultiplier);

            squashRoutine = StartCoroutine(SquashAndDespawn());
        }

        /// <summary>Flattens the sprite vertically over squashDuration, then removes the enemy.</summary>
        private IEnumerator SquashAndDespawn()
        {
            Vector3 flat = new Vector3(originalScale.x * 1.3f, originalScale.y * 0.1f, originalScale.z);
            float t = 0f;
            while (t < squashDuration)
            {
                t += Time.deltaTime;
                transform.localScale = Vector3.Lerp(originalScale, flat, t / squashDuration);
                yield return null;
            }
            squashRoutine = null;
            Despawn();
        }

        /// <summary>Removes the enemy: back to the pool if it came from one, otherwise just deactivate.</summary>
        public void Despawn()
        {
            if (!gameObject.activeSelf) return; // already despawned (avoids releasing twice to the pool)

            if (squashRoutine != null)
            {
                StopCoroutine(squashRoutine);
                squashRoutine = null;
            }

            if (Release != null) Release(this);
            else gameObject.SetActive(false);
        }
    }
}
