using System;
using System.Collections.Generic;
using System.Linq;

namespace MeoShip.Online
{
    /// <summary>
    /// Turns the last loaded list and the player's own score into ranked lines for the screen.
    /// The player's own row is merged in, so a new best score shows at once, even before the server has it.
    /// </summary>
    public static class Ranking
    {
        /// <summary>How many rows the list shows.</summary>
        public const int TopCount = 10;

        /// <summary>The first rows, best score first. Empty when no list was ever loaded.</summary>
        public static List<LeaderboardLine> Top(LeaderboardSnapshot list, LeaderboardRow me)
        {
            if (!list.WasLoaded) return new List<LeaderboardLine>();
            List<LeaderboardRow> all = Merge(list, me);
            return all.Take(TopCount).Select(row => Line(row, RankIn(all, row.score), me)).ToList();
        }

        /// <summary>The player's own line, also when it is below the first rows. Null without a score.</summary>
        public static LeaderboardLine Mine(LeaderboardSnapshot list, LeaderboardRow me)
        {
            List<LeaderboardRow> all = Merge(list, me);
            int index = all.FindIndex(row => row.id == me.id);
            if (index < 0) return null;

            // Inside the loaded rows (or when every player is loaded) the rank can be counted here.
            // Below them only the server knows how many players are above.
            bool everyoneIsLoaded = list.WasLoaded && list.rows.Count < TopCount;
            bool inTop = list.WasLoaded && index < TopCount;
            int rank = inTop || everyoneIsLoaded ? RankIn(all, all[index].score) : list.playersAbove + 1;
            return Line(all[index], rank, me);
        }

        /// <summary>All known rows with the player's own row once, with the higher of the local and the online score.</summary>
        private static List<LeaderboardRow> Merge(LeaderboardSnapshot list, LeaderboardRow me)
        {
            int myScore = me.score;
            var rows = new List<LeaderboardRow>();
            foreach (LeaderboardRow row in list.rows)
            {
                if (row.id == me.id) myScore = Math.Max(myScore, row.score);
                else rows.Add(row);
            }
            if (myScore > 0) rows.Add(new LeaderboardRow(me.id, me.name, myScore));
            return rows.OrderByDescending(row => row.score).ToList(); // equal scores keep their order
        }

        /// <summary>1 + the number of players with a higher score, so equal scores share a rank (1, 2, 2, 4).</summary>
        private static int RankIn(List<LeaderboardRow> rows, int score) => 1 + rows.Count(row => row.score > score);

        private static LeaderboardLine Line(LeaderboardRow row, int rank, LeaderboardRow me) =>
            new LeaderboardLine { rank = rank, name = row.name, score = row.score, isMe = row.id == me.id };
    }
}
