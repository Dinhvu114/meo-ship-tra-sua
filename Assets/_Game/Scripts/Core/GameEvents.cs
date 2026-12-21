using System;
using UnityEngine;

namespace MeoShip.Core
{
    public enum GameState { Menu, Playing, GameOver }

    /// <summary>Anything that can take damage (the player, later maybe breakable objects).</summary>
    public interface IDamageable
    {
        /// <param name="amount">HP to remove.</param>
        /// <param name="sourcePosition">World position of the damage source, used for knockback direction.</param>
        void TakeDamage(int amount, Vector2 sourcePosition);
    }

    /// <summary>
    /// Central event bus. Systems talk to each other through these events instead of direct references,
    /// so Player / World / Enemies / UI / Audio stay decoupled.
    /// Every subscriber must unsubscribe in OnDisable/OnDestroy.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<GameState> GameStateChanged;
        /// <summary>(currentHp, maxHp)</summary>
        public static event Action<int, int> PlayerHealthChanged;
        public static event Action PlayerDied;
        public static event Action PlayerJumped;
        /// <summary>(platform transform, platform width in world units). Raised by PlatformSpawner.</summary>
        public static event Action<Transform, float> PlatformSpawned;
        /// <summary>(value) Raised when a boba cup is collected.</summary>
        public static event Action<int> CollectiblePicked;
        /// <summary>(position) Raised when the player stomps an enemy.</summary>
        public static event Action<Vector3> EnemyStomped;
        /// <summary>(position, width) Raised when a breakable platform breaks under the player.</summary>
        public static event Action<Vector3, float> PlatformBroken;
        /// <summary>(score) Raised by ScoreManager whenever the score changes.</summary>
        public static event Action<int> ScoreChanged;

        public static void RaiseGameStateChanged(GameState s) => GameStateChanged?.Invoke(s);
        public static void RaisePlayerHealthChanged(int cur, int max) => PlayerHealthChanged?.Invoke(cur, max);
        public static void RaisePlayerDied() => PlayerDied?.Invoke();
        public static void RaisePlayerJumped() => PlayerJumped?.Invoke();
        public static void RaisePlatformSpawned(Transform t, float width) => PlatformSpawned?.Invoke(t, width);
        public static void RaiseCollectiblePicked(int value) => CollectiblePicked?.Invoke(value);
        public static void RaiseEnemyStomped(Vector3 pos) => EnemyStomped?.Invoke(pos);
        public static void RaiseScoreChanged(int score) => ScoreChanged?.Invoke(score);
        public static void RaisePlatformBroken(Vector3 pos, float width) => PlatformBroken?.Invoke(pos, width);

        /// <summary>Clears all listeners. Needed when "Enter Play Mode Options" disables domain reload.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetAll()
        {
            GameStateChanged = null; PlayerHealthChanged = null; PlayerDied = null; PlayerJumped = null;
            PlatformSpawned = null; CollectiblePicked = null; EnemyStomped = null; ScoreChanged = null;
            PlatformBroken = null;
        }
    }

    /// <summary>Shared helpers for screen bounds in world units (portrait, orthographic camera).</summary>
    public static class ScreenBounds
    {
        public static Camera Cam => Camera.main;
        public static float HalfWidth => Cam ? Cam.orthographicSize * Cam.aspect : 4.5f;
        public static float HalfHeight => Cam ? Cam.orthographicSize : 8f;
        public static float Top => Cam ? Cam.transform.position.y + HalfHeight : 8f;
        public static float Bottom => Cam ? Cam.transform.position.y - HalfHeight : -8f;
    }
}
