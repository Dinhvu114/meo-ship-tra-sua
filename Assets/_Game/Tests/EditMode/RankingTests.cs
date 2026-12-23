using System.Collections.Generic;
using System.Linq;
using MeoShip.Online;
using NUnit.Framework;

namespace MeoShip.Tests
{
    public class RankingTests
    {
        private const string Me = "me";

        private static LeaderboardSnapshot List(int playersAbove, params int[] scores)
        {
            var rows = scores.Select((score, i) => new LeaderboardRow("p" + i, "Player " + i, score)).ToList();
            return new LeaderboardSnapshot { rows = rows, playersAbove = playersAbove, loadedAt = 1 };
        }

        private static LeaderboardRow Mine(int score) => new LeaderboardRow(Me, "Bé Ba", score);

        private static int[] Scores(List<LeaderboardLine> lines) => lines.Select(l => l.score).ToArray();
        private static int[] Ranks(List<LeaderboardLine> lines) => lines.Select(l => l.rank).ToArray();

        [Test]
        public void Sorts_from_the_highest_score()
        {
            var top = Ranking.Top(List(-1, 100, 300, 200), Mine(0));
            CollectionAssert.AreEqual(new[] { 300, 200, 100 }, Scores(top));
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, Ranks(top));
        }

        [Test]
        public void Equal_scores_share_a_rank_and_the_next_rank_is_skipped()
        {
            var top = Ranking.Top(List(-1, 300, 200, 200, 100), Mine(0));
            CollectionAssert.AreEqual(new[] { 1, 2, 2, 4 }, Ranks(top));
        }

        [Test]
        public void My_first_score_enters_a_short_list_before_the_server_has_it()
        {
            var top = Ranking.Top(List(1, 300, 100), Mine(200));
            CollectionAssert.AreEqual(new[] { 300, 200, 100 }, Scores(top));
            Assert.IsTrue(top[1].isMe);
            Assert.AreEqual(2, Ranking.Mine(List(1, 300, 100), Mine(200)).rank);
        }

        [Test]
        public void A_better_local_score_replaces_my_online_score()
        {
            var list = List(2, 300, 200, 100);
            list.rows[2].id = Me;
            var top = Ranking.Top(list, Mine(250));
            CollectionAssert.AreEqual(new[] { 300, 250, 200 }, Scores(top));
            Assert.AreEqual(1, top.Count(l => l.isMe));
            Assert.AreEqual(2, Ranking.Mine(list, Mine(250)).rank);
        }

        [Test]
        public void A_better_online_score_wins_over_the_local_one()
        {
            var list = List(0, 300, 200);
            list.rows[0].id = Me;
            Assert.AreEqual(300, Ranking.Mine(list, Mine(50)).score);
            Assert.AreEqual(1, Ranking.Mine(list, Mine(50)).rank);
        }

        [Test]
        public void Shows_my_current_nickname_even_if_the_server_has_the_old_one()
        {
            var list = List(0, 300, 200);
            list.rows[0].id = Me;
            Assert.AreEqual("Bé Ba", Ranking.Top(list, Mine(300))[0].name);
        }

        [Test]
        public void Below_the_top_my_rank_comes_from_the_server_count()
        {
            var list = List(24, 1000, 900, 800, 700, 600, 500, 400, 300, 200, 100);
            Assert.AreEqual(Ranking.TopCount, Ranking.Top(list, Mine(50)).Count);
            Assert.IsFalse(Ranking.Top(list, Mine(50)).Any(l => l.isMe));
            var mine = Ranking.Mine(list, Mine(50));
            Assert.AreEqual(25, mine.rank);
            Assert.AreEqual(50, mine.score);
            Assert.IsTrue(mine.isMe);
        }

        [Test]
        public void Entering_a_full_top_pushes_the_last_row_out()
        {
            var list = List(24, 1000, 900, 800, 700, 600, 500, 400, 300, 200, 100);
            var top = Ranking.Top(list, Mine(650));
            CollectionAssert.AreEqual(new[] { 1000, 900, 800, 700, 650, 600, 500, 400, 300, 200 }, Scores(top));
            Assert.AreEqual(5, Ranking.Mine(list, Mine(650)).rank);
        }

        [Test]
        public void A_tie_with_the_last_row_keeps_the_server_order()
        {
            var list = List(9, 1000, 900, 800, 700, 600, 500, 400, 300, 200, 100);
            Assert.IsFalse(Ranking.Top(list, Mine(100)).Any(l => l.isMe));
            Assert.AreEqual(10, Ranking.Mine(list, Mine(100)).rank);
        }

        [Test]
        public void My_rank_is_unknown_when_the_server_never_counted()
        {
            var list = List(-1, 1000, 900, 800, 700, 600, 500, 400, 300, 200, 100);
            Assert.AreEqual(0, Ranking.Mine(list, Mine(50)).rank);
        }

        [Test]
        public void Without_a_loaded_list_nobody_is_ranked()
        {
            var never = new LeaderboardSnapshot();
            Assert.IsEmpty(Ranking.Top(never, Mine(500)));
            Assert.AreEqual(0, Ranking.Mine(never, Mine(500)).rank);
            Assert.AreEqual(500, Ranking.Mine(never, Mine(500)).score);
        }

        [Test]
        public void Without_a_score_I_have_no_row()
        {
            Assert.IsNull(Ranking.Mine(List(-1, 300), Mine(0)));
            Assert.AreEqual(1, Ranking.Top(List(-1, 300), Mine(0)).Count);
        }
    }
}
