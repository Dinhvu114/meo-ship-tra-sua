using System;
using System.Collections;
using System.Collections.Generic;
namespace MeoShip.Online
{
    public class SampleBackend : ILeaderboardBackend
    {
        public bool Broken;
        public Action DuringNextSend;
        public int SendCount, LoadCount;
        public readonly List<LeaderboardRow> Rows = new List<LeaderboardRow>();
        public string PlayerId => "me";
        public SampleBackend(params LeaderboardRow[] rows) { }
        public IEnumerator Send(string name, int score, Action<bool> done) => throw new NotImplementedException();
        public IEnumerator Load(int top, int myScore, Action<LeaderboardSnapshot> done) => throw new NotImplementedException();
    }
}
