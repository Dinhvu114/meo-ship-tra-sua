using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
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
    /// When the upgrade picker opens (every 50 m), it screenshots it and clicks the first card (the real button).
    /// </summary>
    public class AutoPilot : MonoBehaviour
    {
        bool active, noSteer;   // noSteer ("-nosteer"): never press anything, measures how far auto-bounce alone gets
        float quitAt, nextShot;
        float killAfter = -1f, runStartedAt = -1f; // "-killAfter <s>": force a death s seconds into each run
        string shotDir;
        static int shotIndex, deaths;
        static int errors;
        float bestHeight;
        PlayerController player;

        // The scene reloads on every Retry (and this bot with it), so launch-wide state is static.
        static float launchQuitAt = -1f;
        float pickerSeenAt = -1f; bool pickerShot;
        static int runIndex;

        // "-record <dir> -recordSeconds N": once the game is Playing, save every frame as a PNG at a fixed 30 fps
        // (Time.captureFramerate), so a video can be made with ffmpeg. Static: keeps counting across Retry.
        static string recordDir;

        // Store screenshots: "-shotScale 3" saves shots at 3x the window size (430x932 window -> 1290x2796),
        // "-shotEvery 1.5" sets the seconds between shots, "-preferCard Jetpack" picks that card when it is offered.
        static int shotScale = 1;
        static float shotEvery = 4f;
        static string preferCard;
        static int recordFrame, recordFrames;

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
                if (args[i] == "-shotScale") int.TryParse(args[i + 1], out shotScale);
                if (args[i] == "-shotEvery") float.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out shotEvery);
                if (args[i] == "-preferCard") preferCard = args[i + 1];
                if (args[i] == "-killAfter") float.TryParse(args[i + 1], out killAfter);
                if (args[i] == "-record" && recordDir == null) { recordDir = args[i + 1]; Directory.CreateDirectory(recordDir); }
                if (args[i] == "-recordSeconds" && recordFrames == 0 && float.TryParse(args[i + 1], out float rs)) recordFrames = Mathf.RoundToInt(rs * 30f);
            }
            if (launchQuitAt < 0f) launchQuitAt = Time.realtimeSinceStartup + seconds;
            quitAt = launchQuitAt;
            runIndex++;

            nextShot = Time.realtimeSinceStartup + 1.5f;   // first shot = main menu
            if (!string.IsNullOrEmpty(shotDir)) Directory.CreateDirectory(shotDir);
            Application.logMessageReceived += OnLog;
            GameEvents.PlayerDied += OnDied;
            Invoke(nameof(StartGame), 3f);
        }

        // Logged in Start, after GameManager.Awake has cleared the cards for the new run.
        void Start()
        {
            if (active) Debug.Log($"[AutoPilot] run {runIndex} starts, cards:{CardLevels()}");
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

        static string CardLevels()
        {
            var levels = "";
            foreach (var c in Upgrades.All) levels += $" {c.Type}={Upgrades.Level(c.Type)}";
            return levels;
        }

        /// <summary>
        /// Picker open (game paused): screenshot it after 0.6 s (cards have popped in), click the first card after 0.9 s,
        /// then log the card levels and the live effects.
        /// </summary>
        void HandlePicker()
        {
            var card = GameObject.Find("Card0");
            bool open = card != null && Time.timeScale == 0f;
            if (!open) { pickerSeenAt = -1f; pickerShot = false; return; }

            if (pickerSeenAt < 0f)
            {
                pickerSeenAt = Time.realtimeSinceStartup;
                Debug.Log($"[AutoPilot] picker opened at height {(player ? player.HighestY : 0):F1}");
            }
            float since = Time.realtimeSinceStartup - pickerSeenAt;
            if (!pickerShot && since > 0.6f && shotDir != null)
            {
                ScreenCapture.CaptureScreenshot(Path.Combine(shotDir, $"shot_{shotIndex++:00}_picker.png"), Mathf.Max(1, shotScale));
                pickerShot = true;
            }
            if (since < 0.9f) return;

            if (!string.IsNullOrEmpty(preferCard))
                for (int c = 0; c < 3; c++)
                {
                    var other = GameObject.Find("Card" + c);
                    if (other == null) continue;
                    foreach (var t in other.GetComponentsInChildren<Text>())
                        if (t.text.IndexOf(preferCard, StringComparison.OrdinalIgnoreCase) >= 0) { card = other; break; }
                }
            card.GetComponent<Button>().onClick.Invoke();
            var health = player ? player.GetComponent<PlayerHealth>() : null;
            Debug.Log($"[AutoPilot] picked a card:{CardLevels()} | resumed={Time.timeScale == 1f} jumpX={Upgrades.JumpMultiplier:F2} " +
                      $"hp={(health ? health.CurrentHp : 0)}/{(health ? health.maxHp : 0)} shield+{Upgrades.ShieldBonusSeconds:F1}s " +
                      $"bobaX={Upgrades.BobaMultiplier} magnet={Upgrades.MagnetRadiusNow:F1} flying={(player && player.IsFlying)}");
        }

        void StartGame()
        {
            var gm = MeoShip.UI.GameManager.Instance;
            if (gm != null && gm.State != GameState.Playing) gm.StartGame();
        }

        void Restart() => MeoShip.UI.GameManager.Instance?.Restart();

        void LateUpdate()
        {
            if (recordDir == null || recordFrame >= recordFrames) return;
            var gm = MeoShip.UI.GameManager.Instance;
            if (recordFrame == 0 && (gm == null || gm.State != GameState.Playing)) return;
            Time.captureFramerate = 30;
            ScreenCapture.CaptureScreenshot(Path.Combine(recordDir, $"frame_{recordFrame:0000}.png"));
            if (++recordFrame >= recordFrames) { Time.captureFramerate = 0; Debug.Log($"[AutoPilot] recorded {recordFrame} frames"); }
        }

        void Update()
        {
            if (!active) return;
            if (player == null) player = FindAnyObjectByType<PlayerController>();
            if (player != null) bestHeight = Mathf.Max(bestHeight, player.HighestY);

            HandlePicker();
            if (!noSteer) Steer();
            ForceDeathIfDue();

            if (shotDir != null && Time.realtimeSinceStartup >= nextShot)
            {
                ScreenCapture.CaptureScreenshot(Path.Combine(shotDir, $"shot_{shotIndex++:00}.png"), Mathf.Max(1, shotScale));
                nextShot = Time.realtimeSinceStartup + shotEvery;
                Debug.Log($"[AutoPilot] t={Time.realtimeSinceStartup:F0}s state={MeoShip.UI.GameManager.Instance?.State} y={(player ? player.transform.position.y : 0):F1} best={bestHeight:F1}");
            }

            if (Time.realtimeSinceStartup >= quitAt)
            {
                Debug.Log($"[AutoPilot] SUMMARY bestHeight={bestHeight:F1} deaths={deaths} errors={errors} flying={(player != null && player.IsFlying)}");
                Application.Quit();
            }
        }

        /// <summary>"-killAfter": kills the cat a fixed time into each run, to exercise Game Over + the upgrade picker.</summary>
        void ForceDeathIfDue()
        {
            if (killAfter <= 0f || player == null) return;
            if (MeoShip.UI.GameManager.Instance?.State != GameState.Playing) return;
            if (runStartedAt < 0f) runStartedAt = Time.realtimeSinceStartup;
            if (Time.realtimeSinceStartup - runStartedAt < killAfter) return;
            var health = player.GetComponent<PlayerHealth>();
            if (health != null && !health.IsDead)
            {
                Debug.Log($"[AutoPilot] forced death, maxHp={health.maxHp} invincibleTime={health.invincibleTime:F1}");
                health.Kill();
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
