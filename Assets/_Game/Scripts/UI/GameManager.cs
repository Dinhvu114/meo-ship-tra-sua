using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using MeoShip.Core;

namespace MeoShip.UI
{
    /// <summary>
    /// Owns the game flow: Menu → Playing → GameOver → (Restart | BackToMenu).
    /// Singleton per scene (NOT DontDestroyOnLoad): Restart simply reloads the scene,
    /// which rebuilds every object fresh. Every state change is broadcast with GameEvents.RaiseGameStateChanged.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private const int TargetFps = 60;

        /// <summary>The single GameManager of the loaded scene.</summary>
        public static GameManager Instance { get; private set; }

        /// <summary>Current state of the game flow. Starts in Menu.</summary>
        public GameState State { get; private set; } = GameState.Menu;

        [Tooltip("Seconds between the player's death and the Game Over screen (real time).")]
        [SerializeField] private float gameOverDelay = 0.6f;

        /// <summary>
        /// Static, so it survives the scene reload. Restart() sets it so the reloaded scene skips the menu.
        /// </summary>
        private static bool skipMenuOnLoad;

        /// <summary>Resets the static flag when domain reload is disabled in Enter Play Mode Options.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            skipMenuOnLoad = false;
            Instance = null;
        }

        private void Awake()
        {
            // Singleton: keep the first one, remove any duplicate component.
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;

            // Every scene load is a new run: no upgrade cards yet, and never start paused.
            Upgrades.ResetAll();
            Time.timeScale = 1f;

            // Phones run at 30 FPS unless asked for more (on desktop VSync decides instead).
            Application.targetFrameRate = TargetFps;
        }

        private void OnEnable()
        {
            if (Instance != this) return;
            GameEvents.PlayerDied += OnPlayerDied;
        }

        private void OnDisable()
        {
            GameEvents.PlayerDied -= OnPlayerDied;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>
        /// Decide the first state in Start (after every Awake/OnEnable, so all listeners are subscribed).
        /// After Restart() we jump straight into Playing; otherwise we show the menu.
        /// </summary>
        private void Start()
        {
            if (Instance != this) return;

            if (skipMenuOnLoad)
            {
                skipMenuOnLoad = false;
                SetState(GameState.Playing);
            }
            else
            {
                SetState(GameState.Menu);
            }
        }

        /// <summary>Menu → Playing. Called by the Play button.</summary>
        public void StartGame()
        {
            if (State != GameState.Menu) return;
            SetState(GameState.Playing);
        }

        /// <summary>Playing → GameOver. Called automatically (with a short delay) when the player dies.</summary>
        public void GameOver()
        {
            if (State != GameState.Playing) return;
            SetState(GameState.GameOver);
        }

        /// <summary>Reloads the active scene and goes straight to Playing (used by the Retry button).</summary>
        public void Restart()
        {
            skipMenuOnLoad = true;
            ReloadScene();
        }

        /// <summary>Reloads the active scene and shows the main menu (used by the Menu button).</summary>
        public void BackToMenu()
        {
            skipMenuOnLoad = false;
            ReloadScene();
        }

        /// <summary>Changes the state and tells everybody through the event bus.</summary>
        private void SetState(GameState newState)
        {
            State = newState;
            GameEvents.RaiseGameStateChanged(newState);
        }

        private void OnPlayerDied()
        {
            StartCoroutine(GameOverAfterDelay());
        }

        /// <summary>Waits a moment (real time, so it works even if timeScale changes) so the death is visible.</summary>
        private IEnumerator GameOverAfterDelay()
        {
            yield return new WaitForSecondsRealtime(gameOverDelay);
            GameOver();
        }

        private static void ReloadScene()
        {
            Scene active = SceneManager.GetActiveScene();
            if (active.buildIndex >= 0) SceneManager.LoadScene(active.buildIndex);
            else SceneManager.LoadScene(active.name);
        }
    }
}
