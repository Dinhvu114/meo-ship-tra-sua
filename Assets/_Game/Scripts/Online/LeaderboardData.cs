using System;
using System.Collections.Generic;

namespace MeoShip.Online
{
    /// <summary>One player in the online list.</summary>
    [Serializable]
    public class LeaderboardRow
    {
        public string id;    // random account id made by Firebase, not a device id
        public string name;  // nickname
        public int score;    // highest score

        public LeaderboardRow() { }

        public LeaderboardRow(string id, string name, int score)
        {
            this.id = id;
            this.name = name;
            this.score = score;
        }
    }

    /// <summary>The server's last answer. Kept on the phone, so the list can be shown without a network.</summary>
    [Serializable]
    public class LeaderboardSnapshot
    {
        public List<LeaderboardRow> rows = new List<LeaderboardRow>();
        public int playersAbove = -1; // players with a higher score than ours at that moment, -1 = not counted
        public long loadedAt;         // DateTime.UtcNow.Ticks, 0 = never loaded

        public bool WasLoaded => loadedAt != 0;
    }

    /// <summary>Everything the leaderboard keeps on the phone between launches (saved as JSON in PlayerPrefs).</summary>
    [Serializable]
    public class LeaderboardSave
    {
        public string nickname = "";
        public string sentName = "";  // what the server already has; differs from the current values = still to send
        public int sentScore;
        public string playerId = "";  // anonymous Firebase account
        public string refreshToken = "";
        public LeaderboardSnapshot list = new LeaderboardSnapshot();

        /// <summary>The account no longer exists on the server: the next one starts without a row, so send again.</summary>
        public void ForgetAccount()
        {
            playerId = refreshToken = sentName = "";
            sentScore = 0;
        }
    }

    /// <summary>One line on the screen: a row with its rank.</summary>
    public class LeaderboardLine
    {
        public int rank; // 1 = first, 0 = not known yet
        public string name;
        public int score;
        public bool isMe;
    }

    public enum LeaderboardStatus { Idle, Loading, Online, Offline }
}
