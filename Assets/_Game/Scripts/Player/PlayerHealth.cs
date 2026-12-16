using MeoShip.Core;
using UnityEngine;

namespace MeoShip.Player
{
    /// <summary>
    /// The cat's hit points. WHAT: takes damage from enemies, knocks the cat back, gives a short
    /// invincibility window and kills the player at 0 HP.
    /// HOW: an invincibility countdown timer; the UI/Audio learn about changes through GameEvents
    /// (PlayerHealthChanged, PlayerDied) instead of direct references.
    /// </summary>
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        public int maxHp = 3;
        [Tooltip("Seconds of invincibility after being hit.")]
        public float invincibleTime = 1f;

        [Tooltip("Knockback impulse: x = sideways push (away from the enemy), y = upward push.")]
        [SerializeField] private Vector2 knockbackImpulse = new Vector2(6f, 6f);

        /// <summary>HP left.</summary>
        public int CurrentHp { get; private set; }
        /// <summary>True while the post-hit invincibility timer is running.</summary>
        public bool IsInvincible => invincibleTimer > 0f;
        /// <summary>True after Kill() until ResetHealth().</summary>
        public bool IsDead { get; private set; }

        private float invincibleTimer;
        private int baseMaxHp;
        private PlayerController controller;

        private void Awake()
        {
            controller = GetComponent<PlayerController>();
            baseMaxHp = maxHp;
        }

        private void OnEnable() => Upgrades.Picked += OnUpgradePicked;
        private void OnDisable() => Upgrades.Picked -= OnUpgradePicked;

        /// <summary>Extra Heart card: one more max heart, and heal one.</summary>
        private void OnUpgradePicked(UpgradeType type, int level)
        {
            if (type != UpgradeType.ExtraHeart || IsDead) return;
            maxHp = baseMaxHp + Upgrades.ExtraHearts;
            CurrentHp = Mathf.Min(maxHp, CurrentHp + 1);
            GameEvents.RaisePlayerHealthChanged(CurrentHp, maxHp);
        }

        /// <summary>Starts at full HP and tells the HUD (via PlayerHealthChanged).</summary>
        private void Start()
        {
            ResetHealth();
        }

        /// <summary>Counts the invincibility timer down.</summary>
        private void Update()
        {
            if (invincibleTimer > 0f) invincibleTimer -= Time.deltaTime;
        }

        /// <summary>
        /// Removes HP. Ignored while invincible or dead. Pushes the cat away from the damage source,
        /// raises PlayerHealthChanged, and calls Kill() when HP reaches 0.
        /// </summary>
        public void TakeDamage(int amount, Vector2 sourcePosition)
        {
            if (IsDead || IsInvincible || amount <= 0) return;

            CurrentHp = Mathf.Max(0, CurrentHp - amount);
            GameEvents.RaisePlayerHealthChanged(CurrentHp, maxHp);

            if (CurrentHp == 0)
            {
                Kill();
                return;
            }

            invincibleTimer = invincibleTime + Upgrades.ShieldBonusSeconds; // Long Shield card

            // Direction away from the source: +1 if the enemy is on our left, -1 if on our right.
            float dir = transform.position.x >= sourcePosition.x ? 1f : -1f;
            if (controller != null)
                controller.ApplyKnockback(new Vector2(dir * knockbackImpulse.x, knockbackImpulse.y));
        }

        /// <summary>Makes the cat invincible for at least <paramref name="seconds"/> (used by the Jetpack card).</summary>
        public void GrantInvincibility(float seconds)
        {
            if (IsDead) return;
            invincibleTimer = Mathf.Max(invincibleTimer, seconds);
        }

        /// <summary>Marks the player dead and raises PlayerDied. Safe to call many times (only the first call counts).</summary>
        public void Kill()
        {
            if (IsDead) return;
            IsDead = true;
            invincibleTimer = 0f;
            GameEvents.RaisePlayerDied();
        }

        /// <summary>Back to full HP, alive, not invincible. Raises PlayerHealthChanged so the HUD updates.</summary>
        public void ResetHealth()
        {
            maxHp = baseMaxHp + Upgrades.ExtraHearts;
            CurrentHp = maxHp;
            IsDead = false;
            invincibleTimer = 0f;
            GameEvents.RaisePlayerHealthChanged(CurrentHp, maxHp);
        }
    }
}
