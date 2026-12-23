using System;
using System.Collections;
using System.Collections.Generic;
namespace MeoShip.Online
{
    public class LeaderboardClient
    {
        public const int MaxScore = 100000;
        public event Action Changed;
        public LeaderboardStatus Status { get; private set; }
        public string Name => throw new NotImplementedException();
        public bool HasUnsent => throw new NotImplementedException();
        public List<LeaderboardLine> Top => throw new NotImplementedException();
        public LeaderboardLine Me => throw new NotImplementedException();
        public LeaderboardClient(ILeaderboardBackend backend, LeaderboardSave save) { }
        public void ReportBest(int best) => throw new NotImplementedException();
        public bool Rename(string typed) => throw new NotImplementedException();
        public IEnumerator Sync(bool loadList) { Changed?.Invoke(); throw new NotImplementedException(); }
    }
}
