using System;
using UnityEngine;

namespace MeoShip.Online
{
    /// <summary>
    /// The one object that keeps the leaderboard alive across scene reloads and runs its web requests as coroutines.
    /// It makes itself the first time somebody uses it. The game calls ReportBest at the menu and at Game Over
    /// (never during a run), the leaderboard screen calls Refresh and Rename.
    ///
    /// Only a person playing on an iPhone gets the real list (see LaunchOptions.Leaderboard). The Editor, the Mac build
    /// and the test bot, also on an iPhone, get a made-up one in memory or, on request, the Firebase emulator.
    /// </summary>
    public class LeaderboardService : MonoBehaviour
    {
        private const float ReloadAfter = 15f; // seconds; opening the screen again sooner shows the list already loaded

        private static LeaderboardService instance;
        private static FirebaseAddress liveAddress;

        private LeaderboardClient client;
        private LeaderboardSave save;
        private LeaderboardSource source;
        private string saveKey;
        private float reloadAt;

        /// <summary>Raised when the list, the nickname or the status changed.</summary>
        public static event Action Changed;

        public static LeaderboardClient Client => Instance.client;

        /// <summary>True when the list is made up (Editor, Mac build, test bot).</summary>
        public static bool IsSample => Instance.source == LeaderboardSource.Sample;

        private static LeaderboardService Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("LeaderboardService");
                    DontDestroyOnLoad(go);
                    instance = go.AddComponent<LeaderboardService>();
                }
                return instance;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            instance = null;
            liveAddress = null;
            Changed = null;
        }

        /// <summary>Called by FirebaseService once Firebase has started. May come from another thread, so it only stores the address.</summary>
        public static void UseFirebase(string projectId, string apiKey) => liveAddress = FirebaseAddress.Live(projectId, apiKey);

        /// <summary>The best score of this phone. Sends it if the server does not have it yet, otherwise does nothing.</summary>
        public static void ReportBest(int best)
        {
            Client.ReportBest(best);
            Instance.StartCoroutine(Client.Sync(false));
        }

        /// <summary>The leaderboard screen was opened: send what is waiting and load the list.</summary>
        public static void Refresh()
        {
            bool old = Client.Status != LeaderboardStatus.Online || Time.realtimeSinceStartup >= Instance.reloadAt;
            Instance.StartCoroutine(Client.Sync(old));
        }

        /// <summary>Changes the nickname and sends it. False when nothing usable was typed.</summary>
        public static bool Rename(string typed)
        {
            if (!Client.Rename(typed)) return false;
            Instance.StartCoroutine(Client.Sync(false));
            return true;
        }

        private void Awake()
        {
            source = LaunchOptions.Current.Leaderboard(Application.platform == RuntimePlatform.IPhonePlayer);
            saveKey = "leaderboard_" + source.ToString().ToLowerInvariant(); // each list has its own account and nickname
            save = JsonUtility.FromJson<LeaderboardSave>(PlayerPrefs.GetString(saveKey, "{}"));
            client = new LeaderboardClient(Backend(), save);
            client.Changed += OnChanged;
        }

        private ILeaderboardBackend Backend()
        {
            switch (source)
            {
                case LeaderboardSource.Live: return new FirestoreBackend(() => liveAddress, save);
                case LeaderboardSource.Emulator: return new FirestoreBackend(FirebaseAddress.Emulator, save);
                default: return SampleBackend.WithPlayers();
            }
        }

        private void OnChanged()
        {
            if (client.Status == LeaderboardStatus.Online) reloadAt = Time.realtimeSinceStartup + ReloadAfter;
            PlayerPrefs.SetString(saveKey, JsonUtility.ToJson(save));
            Changed?.Invoke();
        }

        /// <summary>iOS may close an app in the background without telling it, so write to disk when it is left.</summary>
        private void OnApplicationPause(bool paused)
        {
            if (paused) PlayerPrefs.Save();
        }
    }
}
