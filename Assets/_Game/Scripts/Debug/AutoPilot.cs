using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using MeoShip.Core;
using MeoShip.Player;
using MeoShip.World;

namespace MeoShip.DebugTools
{
    /// <summary>
    /// Lead's smoke-test bot. Does nothing unless the game is launched with "-autoplay".
    /// It starts the game, steers the cat toward the next platform by faking keyboard input
    /// (so the real PlayerController input path is tested), takes screenshots ("-shots &lt;dir&gt;"),
    /// logs a summary and quits after "-autoplaySeconds &lt;n&gt;" (default 30).
    /// </summary>
    public class AutoPilot : MonoBehaviour
    {
        bool active, noSteer;   // noSteer ("-nosteer"): never press anything, measures how far auto-bounce alone gets
        float quitAt, nextShot;
        string shotDir;
        int shotIndex, errors, deaths;
        float bestHeight;
        PlayerController player;

        void Awake()
        {
            var args = Environment.GetCommandLineArgs();
            active = Array.IndexOf(args, "-autoplay") >= 0;
            noSteer = Array.IndexOf(args, "-nosteer") >= 0;
            if (!active) { enabled = false; return; }
            float seconds = 30f;
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "-autoplaySeconds") float.TryParse(args[i + 1], out seconds);
                if (args[i] == "-shots") shotDir = args[i + 1];
            }
            quitAt = Time.realtimeSinceStartup + seconds;
            nextShot = Time.realtimeSinceStartup + 1.5f;   // first shot = main menu
            if (!string.IsNullOrEmpty(shotDir)) Directory.CreateDirectory(shotDir);
            Application.logMessageReceived += OnLog;
            GameEvents.PlayerDied += OnDied;
            Invoke(nameof(StartGame), 3f);
        }

        void OnDestroy()
        {
            Application.logMessageReceived -= OnLog;
            GameEvents.PlayerDied -= OnDied;
        }

        void OnLog(string msg, string stack, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors++;
        }

        void OnDied()
        {
            deaths++;
            Debug.Log($"[AutoPilot] died at height {bestHeight:F1}");
            Invoke(nameof(Restart), 2.5f);
        }

        void StartGame()
        {
            var gm = MeoShip.UI.GameManager.Instance;
            if (gm != null && gm.State != GameState.Playing) gm.StartGame();
        }

        void Restart() => MeoShip.UI.GameManager.Instance?.Restart();

        void Update()
        {
            if (!active) return;
            if (player == null) player = FindAnyObjectByType<PlayerController>();
            if (player != null) bestHeight = Mathf.Max(bestHeight, player.HighestY);

            if (!noSteer) Steer();

            if (shotDir != null && Time.realtimeSinceStartup >= nextShot)
            {
                ScreenCapture.CaptureScreenshot(Path.Combine(shotDir, $"shot_{shotIndex++:00}.png"));
                nextShot = Time.realtimeSinceStartup + 4f;
                Debug.Log($"[AutoPilot] t={Time.realtimeSinceStartup:F0}s state={MeoShip.UI.GameManager.Instance?.State} y={(player ? player.transform.position.y : 0):F1} best={bestHeight:F1}");
            }

            if (Time.realtimeSinceStartup >= quitAt)
            {
                Debug.Log($"[AutoPilot] SUMMARY bestHeight={bestHeight:F1} deaths={deaths} errors={errors}");
                Application.Quit();
            }
        }

        /// <summary>
        /// Holds A or D toward the highest platform the cat can still land on:
        /// below its predicted jump apex (y + v²/2g) and not far below the cat.
        /// </summary>
        void Steer()
        {
            var kb = Keyboard.current;
            if (kb == null || player == null || player.Body == null) return;

            float y = player.transform.position.y;
            float vy = Mathf.Max(0f, player.Body.linearVelocity.y);
            float g = Mathf.Abs(Physics2D.gravity.y) * player.Body.gravityScale;
            float apex = y + vy * vy / (2f * g);

            Key key = Key.None;
            Platform best = null; float bestY = float.MinValue;
            foreach (var p in FindObjectsByType<Platform>())
            {
                if (!p.isActiveAndEnabled || p.Type == PlatformType.Breakable) continue;
                float py = p.transform.position.y;
                if (py < apex - 0.6f && py > y - 3f && py > bestY) { bestY = py; best = p; }
            }
            if (best != null)
            {
                float dx = best.transform.position.x - player.transform.position.x;
                if (dx > 0.3f) key = Key.D; else if (dx < -0.3f) key = Key.A;
            }
            var state = key == Key.None ? new KeyboardState() : new KeyboardState(key);
            InputSystem.QueueStateEvent(kb, state);
        }
    }
}
