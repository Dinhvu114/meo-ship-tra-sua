using System;
using System.Collections;
using System.Collections.Generic;

namespace MeoShip.Online
{
    /// <summary>
    /// The leaderboard logic without any Unity object, so it can be tested in edit mode.
    ///
    /// Offline queue: only the highest score matters, so the "queue" is one number. The phone remembers what the
    /// server already has (sentScore, sentName). While that differs from the current values, something is unsent,
    /// and every Sync tries again. Sending the same row twice does no harm.
    /// </summary>
    public class LeaderboardClient
    {
        /// <summary>Highest score the server accepts. Keep in step with firebase/firestore.rules.</summary>
        public const int MaxScore = 100000;

        private readonly ILeaderboardBackend backend;
        private readonly LeaderboardSave save;
        private int best;
        private bool wantList;

        /// <summary>Raised when the list, the nickname or the status changed.</summary>
        public event Action Changed;

        public LeaderboardStatus Status { get; private set; } = LeaderboardStatus.Idle;
        public string Name => save.nickname;
        public DateTime LoadedAt => new DateTime(save.list.loadedAt, DateTimeKind.Utc);
        public bool HasList => save.list.WasLoaded;
        public bool HasUnsent => best > 0 && (best > save.sentScore || save.nickname != save.sentName);

        /// <summary>The first rows, with the player's own score merged in.</summary>
        public List<LeaderboardLine> Top => Ranking.Top(save.list, MyRow);

        /// <summary>The player's own line, null before the first score.</summary>
        public LeaderboardLine Me => Ranking.Mine(save.list, MyRow);

        private LeaderboardRow MyRow => new LeaderboardRow(backend.PlayerId, save.nickname, best);

        public LeaderboardClient(ILeaderboardBackend backend, LeaderboardSave save)
        {
            this.backend = backend;
            this.save = save;
            if (string.IsNullOrEmpty(save.nickname)) save.nickname = Nickname.MakeDefault(new Random());
        }

        /// <summary>Tells the leaderboard the best score of this phone. Sent by the next Sync if it is new.</summary>
        public void ReportBest(int score) => best = Math.Max(best, Math.Min(score, MaxScore));

        /// <summary>Changes the nickname. False (and no change) when nothing usable was typed.</summary>
        public bool Rename(string typed)
        {
            string name = Nickname.Clean(typed);
            if (name.Length == 0) return false;
            save.nickname = name;
            Changed?.Invoke();
            return true;
        }

        /// <summary>
        /// Coroutine: sends what is unsent, then loads the list (always after a send, because the rank changed).
        /// Stops at the first failure and leaves the rest for the next call. Only one runs at a time;
        /// work that arrives in the meantime is picked up by the loop.
        /// </summary>
        public IEnumerator Sync(bool loadList)
        {
            wantList |= loadList;
            if (Status == LeaderboardStatus.Loading || (!HasUnsent && !wantList)) yield break;
            SetStatus(LeaderboardStatus.Loading);

            bool ok = true;
            while (ok && (HasUnsent || wantList))
            {
                if (HasUnsent)
                {
                    string name = save.nickname;
                    int score = best;
                    yield return backend.Send(name, score, sent => ok = sent);
                    if (!ok) break;
                    save.sentName = name;
                    save.sentScore = score;
                    wantList = true;
                }
                else
                {
                    LeaderboardSnapshot loaded = null;
                    yield return backend.Load(Ranking.TopCount, best, list => loaded = list);
                    ok = loaded != null;
                    if (ok) save.list = loaded;
                    wantList = false;
                }
            }
            wantList = false;
            SetStatus(ok ? LeaderboardStatus.Online : LeaderboardStatus.Offline);
        }

        private void SetStatus(LeaderboardStatus status)
        {
            Status = status;
            Changed?.Invoke();
        }
    }
}
