using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using MeoShip.Core;
using MeoShip.Online;
using MeoShip.UI;

namespace MeoShip.DebugTools
{
    /// <summary>
    /// Presses through the leaderboard like a player. Does nothing unless the game is launched with
    /// "-leaderboardTest online" or "-leaderboardTest offline" (what the network is expected to be).
    /// Opens the screen from the menu button, waits for the list, changes the nickname, goes back, and checks after
    /// the first Game Over that the new best score was sent (online) or is waiting (offline).
    /// Runs beside AutoPilot ("-autoplay"), which starts the run after 3 s. Saves pictures with "-shots &lt;dir&gt;".
    /// Writes "[LeaderboardBot] PASS ..." or "[LeaderboardBot] FAIL ..." lines; a FAIL is logged as an error.
    /// </summary>
    public class LeaderboardBot : MonoBehaviour
    {
        private const string NewName = "  Bé   Ba!!  ", CleanName = "Bé Ba";

        private bool expectOnline;
        private string shotDir;
        private int shotScale = 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            string expected = Argument("-leaderboardTest");
            if (expected == null) return;
            var go = new GameObject("LeaderboardBot");
            DontDestroyOnLoad(go);
            var bot = go.AddComponent<LeaderboardBot>();
            bot.expectOnline = expected != "offline";
            bot.shotDir = Argument("-shots");
            int.TryParse(Argument("-shotScale") ?? "1", out bot.shotScale);
        }

        private static string Argument(string name) => LaunchOptions.Current.Value(name);

        private IEnumerator Start()
        {
            yield return new WaitForSecondsRealtime(0.5f);
            Press("LeaderboardButton");
            yield return Answered();
            Check(GameObject.Find("LeaderboardPanel") != null, "opens from the menu button");
            Check(Client.Status == Expected, $"status is {Client.Status} (want {Expected})");
            if (expectOnline) Check(Client.Top.Count > 0 || Client.Me == null, $"list has {Client.Top.Count} rows");
            yield return Shot("leaderboard_list");

            Press("EditName");
            GameObject.Find("NameInput").GetComponent<InputField>().text = NewName;
            yield return Shot("leaderboard_name");
            Press("SaveName");
            yield return Answered();
            Check(Client.Name == CleanName, $"nickname is \"{Client.Name}\" (want \"{CleanName}\")");
            Check(GameObject.Find("NameWindow") == null, "the nickname window closes");
            Press("BackButton");
            yield return null;
            Check(GameObject.Find("LeaderboardPanel") == null, "goes back to the menu");

            // Then AutoPilot plays. Look again after the first Game Over.
            while (GameManager.Instance == null || GameManager.Instance.State != GameState.GameOver) yield return null;
            yield return null;
            yield return Answered();
            bool scored = FindAnyObjectByType<ScoreManager>().BestScore > 0;
            Check(Client.Status == Expected, $"status after Game Over is {Client.Status} (want {Expected})");
            Check(Client.HasUnsent == (scored && !expectOnline), $"after Game Over unsent={Client.HasUnsent}");
            string rank = GameObject.Find("RankLine")?.GetComponent<Text>().text;
            Check(rank == (expectOnline && scored ? "Rank #" + Client.Me.rank : ""), $"rank line is \"{rank}\"");
            yield return Shot("leaderboard_gameover");
            Debug.Log("[LeaderboardBot] done");
        }

        private static LeaderboardClient Client => LeaderboardService.Client;
        private LeaderboardStatus Expected => expectOnline ? LeaderboardStatus.Online : LeaderboardStatus.Offline;

        /// <summary>Waits until the server has answered or failed, at most 2 s.</summary>
        private static IEnumerator Answered()
        {
            float giveUpAt = Time.realtimeSinceStartup + 2f;
            do yield return null;
            while (Client.Status == LeaderboardStatus.Loading && Time.realtimeSinceStartup < giveUpAt);
        }

        private static void Press(string button)
        {
            GameObject go = GameObject.Find(button);
            Check(go != null, $"\"{button}\" is on the screen");
            if (go != null) go.GetComponent<Button>().onClick.Invoke();
        }

        private IEnumerator Shot(string name)
        {
            if (shotDir == null) yield break;
            Directory.CreateDirectory(shotDir);
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(shotDir, name + ".png"), Mathf.Max(1, shotScale));
            yield return null;
        }

        private static void Check(bool ok, string what)
        {
            if (ok) Debug.Log("[LeaderboardBot] PASS " + what);
            else Debug.LogError("[LeaderboardBot] FAIL " + what);
        }
    }
}
