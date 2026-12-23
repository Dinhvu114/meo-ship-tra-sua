using UnityEngine;
using MeoShip.Core;
using MeoShip.Online;
using MeoShip.Player;

namespace MeoShip.UI
{
    /// <summary>
    /// Computes the score: floor(highest height) * 10 + boba * 50.
    /// Raises GameEvents.ScoreChanged only when the value changes, and saves the best score
    /// in PlayerPrefs ("best_score") at Game Over. The best score is also reported to the online leaderboard.
    /// </summary>
    public class ScoreManager : MonoBehaviour
    {
        // The test bot keeps its own best score: the player's one goes to the online leaderboard.
        private static readonly string BestKey = LaunchOptions.Current.BotPlays ? "best_score_bot" : "best_score";
        private const int PointsPerUnit = 10;
        private const int PointsPerBoba = 50;

        /// <summary>Score of the current run.</summary>
        public int Score { get; private set; }

        /// <summary>Best score ever (loaded from / saved to PlayerPrefs "best_score").</summary>
        public int BestScore { get; private set; }

        /// <summary>Boba cups collected this run.</summary>
        public int BobaCount { get; private set; }

        private PlayerController player;
        private int bobaPoints; // boba bonus, counted when each cup is picked (Double Boba counts from the pick on)

        private void Awake()
        {
            BestScore = PlayerPrefs.GetInt(BestKey, 0);
        }

        private void OnEnable()
        {
            GameEvents.CollectiblePicked += OnCollectiblePicked;
            GameEvents.GameStateChanged += OnGameStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.CollectiblePicked -= OnCollectiblePicked;
            GameEvents.GameStateChanged -= OnGameStateChanged;
        }

        private void Start()
        {
            if (player == null) player = FindAnyObjectByType<PlayerController>();
        }

        /// <summary>Each frame while Playing: recompute the score, raise the event only if it changed.</summary>
        private void Update()
        {
            if (!IsPlaying()) return;
            RecalculateScore();
        }

        private void OnCollectiblePicked(int value)
        {
            if (!IsPlaying()) return;
            BobaCount += value;
            bobaPoints += value * PointsPerBoba * Upgrades.BobaMultiplier;
        }

        private void OnGameStateChanged(GameState state)
        {
            if (state == GameState.Playing)
            {
                // New run: reset counters.
                if (player == null) player = FindAnyObjectByType<PlayerController>();
                BobaCount = 0;
                bobaPoints = 0;
                Score = 0;
                GameEvents.RaiseScoreChanged(Score);
            }
            else
            {
                if (state == GameState.GameOver) SaveBestIfBeaten();
                // Only at the menu and at Game Over, so there is no network work during a run.
                // At the menu this sends a best score from before the leaderboard existed, or one made offline.
                LeaderboardService.ReportBest(BestScore);
            }
        }

        /// <summary>score = floor(max(0, HighestY)) * 10 + boba * 50 (x2 with the Double Boba card).</summary>
        private void RecalculateScore()
        {
            float height = player != null ? Mathf.Max(0f, player.HighestY) : 0f;
            int newScore = Mathf.FloorToInt(height) * PointsPerUnit + bobaPoints;
            if (newScore == Score) return;

            Score = newScore;
            GameEvents.RaiseScoreChanged(Score);
        }

        private void SaveBestIfBeaten()
        {
            if (Score <= BestScore) return;
            BestScore = Score;
            PlayerPrefs.SetInt(BestKey, BestScore);
            PlayerPrefs.Save();
        }

        private static bool IsPlaying()
        {
            return GameManager.Instance != null && GameManager.Instance.State == GameState.Playing;
        }
    }
}
