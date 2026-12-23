using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace MeoShip.Online
{
    /// <summary>
    /// A made-up list in memory. Used in the Unity Editor, in the Mac test build, by the test bot and by the
    /// edit-mode tests, so that no test run ever touches the real list.
    /// </summary>
    public class SampleBackend : ILeaderboardBackend
    {
        public readonly List<LeaderboardRow> Rows;
        public bool Broken;            // tests: behave as if there was no network
        public Action DuringNextSend;  // tests: something that happens while a score is on its way
        public int SendCount, LoadCount;

        public string PlayerId => "me";

        public SampleBackend(params LeaderboardRow[] rows) => Rows = rows.ToList();

        /// <summary>Twelve made-up players, so the screen has something to show.</summary>
        public static SampleBackend WithPlayers()
        {
            string[] names = { "Trân Châu", "Mèo Mun", "Bơ", "Shipper 99", "Cá Cơm", "Bánh Mì", "Hẻm 42", "Trà Đào", "Mướp", "Cún", "Sữa Tươi", "Bắp" };
            int[] scores = { 4820, 3960, 3410, 2750, 2380, 1940, 1620, 1290, 980, 760, 540, 310 };
            return new SampleBackend(names.Select((name, i) => new LeaderboardRow("sample" + i, name, scores[i])).ToArray());
        }

        public IEnumerator Send(string name, int score, Action<bool> done)
        {
            yield return null; // a real server never answers in the same frame
            SendCount++;
            Action during = DuringNextSend;
            DuringNextSend = null;
            during?.Invoke();
            if (!Broken)
            {
                Rows.RemoveAll(row => row.id == PlayerId);
                Rows.Add(new LeaderboardRow(PlayerId, name, score));
            }
            done(!Broken);
        }

        public IEnumerator Load(int top, int myScore, Action<LeaderboardSnapshot> done)
        {
            yield return null;
            LoadCount++;
            done(Broken ? null : new LeaderboardSnapshot
            {
                rows = Rows.OrderByDescending(row => row.score).Take(top).ToList(),
                playersAbove = Rows.Count(row => row.score > myScore),
                loadedAt = DateTime.UtcNow.Ticks,
            });
        }
    }
}
