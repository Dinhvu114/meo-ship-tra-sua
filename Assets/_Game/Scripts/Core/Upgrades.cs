using System;
using System.Collections.Generic;
using UnityEngine;

namespace MeoShip.Core
{
    /// <summary>The six upgrade cards (see docs/SCOPE.md).</summary>
    public enum UpgradeType { Jetpack, LongShield, DoubleBoba, SuperJump, ExtraHeart, BobaMagnet }

    /// <summary>Static description of one card: name, max level and the text shown for each level.</summary>
    public sealed class UpgradeCard
    {
        public readonly UpgradeType Type;
        public readonly string Title;
        public readonly int MaxLevel;
        private readonly Func<int, string> describe;

        public UpgradeCard(UpgradeType type, string title, int maxLevel, Func<int, string> describe)
        {
            Type = type;
            Title = title;
            MaxLevel = maxLevel;
            this.describe = describe;
        }

        /// <summary>What the card does at the given level (1..MaxLevel).</summary>
        public string Describe(int level) => describe(Mathf.Clamp(level, 1, MaxLevel));
    }

    /// <summary>
    /// Roguelite upgrades. WHAT: after each run the player picks 1 of 3 random cards; each pick raises that
    /// card's level by one, and levels are kept between runs (saved in PlayerPrefs "upgrade_&lt;Type&gt;").
    /// HOW: gameplay code reads the effect values below (JumpMultiplier, ExtraHearts, ...) at the start of a run,
    /// so a card never changes the current run, only the next ones.
    /// </summary>
    public static class Upgrades
    {
        // ---- Effect tuning ----
        public const float JumpBonusPerLevel = 0.10f;      // Super Jump: +10% bounce per level
        public const float JetpackBaseSeconds = 0.5f;      // Jetpack: 1.5 s / 2.5 s / 3.5 s
        public const float JetpackSecondsPerLevel = 1f;
        public const float ShieldBonusPerLevel = 0.5f;     // Long Shield: +0.5 s invincibility per level
        public const float MagnetBaseRadius = 1.5f;        // Boba Magnet: 2.5 / 3.5 / 4.5 units
        public const float MagnetRadiusPerLevel = 1f;

        private const string KeyPrefix = "upgrade_";

        /// <summary>All cards, in a fixed order.</summary>
        public static readonly IReadOnlyList<UpgradeCard> All = new[]
        {
            new UpgradeCard(UpgradeType.Jetpack, "Jetpack", 3,
                lv => $"Fly straight up for {JetpackSeconds(lv):0.#} s at the start of each run"),
            new UpgradeCard(UpgradeType.LongShield, "Long Shield", 3,
                lv => $"Invincible for {1f + lv * ShieldBonusPerLevel:0.#} s after a hit"),
            new UpgradeCard(UpgradeType.DoubleBoba, "Double Boba", 1,
                lv => "Every boba cup is worth x2 points"),
            new UpgradeCard(UpgradeType.SuperJump, "Super Jump", 3,
                lv => $"Bounce {lv * JumpBonusPerLevel * 100f:0}% higher"),
            new UpgradeCard(UpgradeType.ExtraHeart, "Extra Heart", 2,
                lv => $"Start with {3 + lv} hearts"),
            new UpgradeCard(UpgradeType.BobaMagnet, "Boba Magnet", 3,
                lv => $"Pull boba cups from {MagnetRadius(lv):0.#} units away"),
        };

        /// <summary>Raised after a card is picked (type, new level).</summary>
        public static event Action<UpgradeType, int> Picked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Picked = null;

        public static UpgradeCard Get(UpgradeType type)
        {
            foreach (var card in All) if (card.Type == type) return card;
            throw new ArgumentOutOfRangeException(nameof(type));
        }

        // ---- Levels (saved) ----

        public static int Level(UpgradeType type) => PlayerPrefs.GetInt(KeyPrefix + type, 0);

        public static bool IsMaxed(UpgradeType type) => Level(type) >= Get(type).MaxLevel;

        /// <summary>Raises the card's level by one (capped at MaxLevel), saves it and raises Picked.</summary>
        public static int Pick(UpgradeType type)
        {
            int level = Mathf.Min(Level(type) + 1, Get(type).MaxLevel);
            PlayerPrefs.SetInt(KeyPrefix + type, level);
            PlayerPrefs.Save();
            Picked?.Invoke(type, level);
            return level;
        }

        /// <summary>Back to level 0 on every card (menu "Reset upgrades" button).</summary>
        public static void ResetAll()
        {
            foreach (var card in All) PlayerPrefs.DeleteKey(KeyPrefix + card.Type);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Up to <paramref name="count"/> different cards that are not maxed yet, in random order.
        /// Returns fewer (or none) when most cards are maxed.
        /// </summary>
        public static List<UpgradeType> RollChoices(int count, System.Random rng = null)
        {
            rng ??= new System.Random();
            var pool = new List<UpgradeType>();
            foreach (var card in All) if (!IsMaxed(card.Type)) pool.Add(card.Type);

            for (int i = pool.Count - 1; i > 0; i--) // Fisher–Yates shuffle
            {
                int j = rng.Next(i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }
            if (pool.Count > count) pool.RemoveRange(count, pool.Count - count);
            return pool;
        }

        // ---- Effects (read at the start of a run) ----

        public static float JumpMultiplier => 1f + Level(UpgradeType.SuperJump) * JumpBonusPerLevel;
        public static int ExtraHearts => Level(UpgradeType.ExtraHeart);
        public static float ShieldBonusSeconds => Level(UpgradeType.LongShield) * ShieldBonusPerLevel;
        public static int BobaMultiplier => Level(UpgradeType.DoubleBoba) > 0 ? 2 : 1;
        public static float MagnetRadiusNow => MagnetRadius(Level(UpgradeType.BobaMagnet));
        public static float JetpackSecondsNow => JetpackSeconds(Level(UpgradeType.Jetpack));

        public static float JetpackSeconds(int level) =>
            level <= 0 ? 0f : JetpackBaseSeconds + level * JetpackSecondsPerLevel;

        public static float MagnetRadius(int level) =>
            level <= 0 ? 0f : MagnetBaseRadius + level * MagnetRadiusPerLevel;

        /// <summary>Most hearts the HUD ever needs (3 + Extra Heart max level).</summary>
        public static int MaxHearts => 3 + Get(UpgradeType.ExtraHeart).MaxLevel;
    }
}
