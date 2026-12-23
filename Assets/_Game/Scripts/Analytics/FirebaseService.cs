using System;
using Firebase;
using Firebase.Analytics;
using Firebase.Crashlytics;
using MeoShip.Core;
using MeoShip.Online;
using MeoShip.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MeoShip.Analytics
{
    /// <summary>
    /// Firebase Crashlytics (crash reports) and Analytics (play numbers for the report and the school event).
    /// Starts by itself on the first scene load. If Firebase can't start (for example the
    /// GoogleService-Info.plist is missing, which is normal in the Mac test build), the game runs on without it.
    ///
    /// Events sent:
    ///   game_start                                     a run begins
    ///   game_over  score, height, boba, seconds, cards a run ends
    ///   upgrade_picked  card, level                    a card is picked mid-run
    /// </summary>
    public class FirebaseService : MonoBehaviour
    {
        private static FirebaseService instance;
        private bool ready;
        private float runStart;
        private int cardsThisRun;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (instance != null) return;
            var go = new GameObject("FirebaseService");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<FirebaseService>();
        }

        private void Start()
        {
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
            {
                if (task.Result != DependencyStatus.Available)
                {
                    Debug.LogWarning("[Firebase] not available: " + task.Result);
                    return;
                }
                try
                {
                    FirebaseApp app = FirebaseApp.DefaultInstance;
                    Crashlytics.ReportUncaughtExceptionsAsFatal = true;
                    FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                    ready = true;
                    Debug.Log("[Firebase] ready: " + app.Name);
                    // The leaderboard uses the same Firebase project, but talks to it with its own web requests.
                    LeaderboardService.UseFirebase(app.Options.ProjectId, app.Options.ApiKey);
                }
                catch (Exception e)
                {
                    Debug.LogWarning("[Firebase] could not start: " + e.Message);
                }
            });
#else
            // Editor and desktop test builds: no Firebase (the desktop native library is not in the repo).
            Debug.Log("[Firebase] off on this platform");
#endif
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

        private void OnGameStateChanged(GameState state)
        {
            if (state == GameState.Playing)
            {
                runStart = Time.realtimeSinceStartup;
                cardsThisRun = 0;
                Log("game_start");
            }
            else if (state == GameState.GameOver && ready) // check first: building a Parameter already calls Firebase
            {
                var score = FindAnyObjectByType<ScoreManager>();
                var player = FindAnyObjectByType<MeoShip.Player.PlayerController>();
                Log("game_over",
                    new Parameter("score", score != null ? score.Score : 0),
                    new Parameter("height", player != null ? Mathf.RoundToInt(player.HighestY) : 0),
                    new Parameter("boba", score != null ? score.BobaCount : 0),
                    new Parameter("seconds", Mathf.RoundToInt(Time.realtimeSinceStartup - runStart)),
                    new Parameter("cards", cardsThisRun));
            }
        }

        private void OnUpgradePicked(UpgradeType type, int level)
        {
            cardsThisRun++;
            if (ready) Log("upgrade_picked", new Parameter("card", type.ToString()), new Parameter("level", level));
        }

        private void Log(string name, params Parameter[] parameters)
        {
            if (!ready) return;
            try { FirebaseAnalytics.LogEvent(name, parameters); }
            catch (Exception e) { Debug.LogWarning("[Firebase] " + name + ": " + e.Message); }
        }
    }
}
