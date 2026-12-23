using System.Collections;
using MeoShip.Online;
using NUnit.Framework;

namespace MeoShip.Tests
{
    /// <summary>The offline queue: what is sent, when, and what stays waiting. Runs against the in-memory list.</summary>
    public class LeaderboardClientTests
    {
        private SampleBackend server;
        private LeaderboardSave save;
        private LeaderboardClient client;

        [SetUp]
        public void SetUp()
        {
            server = new SampleBackend(new LeaderboardRow("a", "An", 900), new LeaderboardRow("b", "Bơ", 300));
            save = new LeaderboardSave { nickname = "Bé Ba" };
            client = new LeaderboardClient(server, save);
        }

        /// <summary>Runs a coroutine to its end, including the ones it waits for.</summary>
        private static void Run(IEnumerator routine)
        {
            while (routine.MoveNext())
                if (routine.Current is IEnumerator inner) Run(inner);
        }

        private int ScoreOnServer() => server.Rows.Find(r => r.id == server.PlayerId)?.score ?? 0;
        private string NameOnServer() => server.Rows.Find(r => r.id == server.PlayerId)?.name;

        [Test]
        public void A_player_without_a_score_sends_nothing()
        {
            client.ReportBest(0);
            Run(client.Sync(false));
            Assert.AreEqual(0, server.SendCount);
            Assert.IsNull(client.Me);
        }

        [Test]
        public void The_best_score_already_on_the_phone_is_the_first_entry()
        {
            client.ReportBest(1234);
            Assert.IsTrue(client.HasUnsent);
            Run(client.Sync(false));
            Assert.AreEqual(1234, ScoreOnServer());
            Assert.AreEqual("Bé Ba", NameOnServer());
            Assert.IsFalse(client.HasUnsent);
            Assert.AreEqual(1, client.Me.rank);
            Assert.AreEqual(LeaderboardStatus.Online, client.Status);
        }

        [Test]
        public void Without_a_network_the_score_waits_and_is_sent_later()
        {
            server.Broken = true;
            client.ReportBest(500);
            Run(client.Sync(false));
            Assert.AreEqual(LeaderboardStatus.Offline, client.Status);
            Assert.IsTrue(client.HasUnsent);

            server.Broken = false;
            Run(client.Sync(false));
            Assert.AreEqual(500, ScoreOnServer());
            Assert.IsFalse(client.HasUnsent);
        }

        [Test]
        public void Only_the_highest_waiting_score_is_sent()
        {
            server.Broken = true;
            client.ReportBest(500);
            Run(client.Sync(false));
            client.ReportBest(800);
            Run(client.Sync(false));
            client.ReportBest(700);
            server.Broken = false;
            int before = server.SendCount;
            Run(client.Sync(false));
            Assert.AreEqual(800, ScoreOnServer());
            Assert.AreEqual(1, server.SendCount - before);
        }

        [Test]
        public void The_same_or_a_lower_score_is_not_sent_again()
        {
            client.ReportBest(500);
            Run(client.Sync(false));
            client.ReportBest(500);
            client.ReportBest(400);
            Run(client.Sync(false));
            Assert.AreEqual(1, server.SendCount);
        }

        [Test]
        public void A_waiting_score_survives_closing_the_app()
        {
            server.Broken = true;
            client.ReportBest(500);
            Run(client.Sync(false));

            // Next launch: a new client with the saved state; the game reports its saved best score again.
            var nextLaunch = new LeaderboardClient(server, save);
            nextLaunch.ReportBest(500);
            Assert.IsTrue(nextLaunch.HasUnsent);
            server.Broken = false;
            Run(nextLaunch.Sync(false));
            Assert.AreEqual(500, ScoreOnServer());

            var thirdLaunch = new LeaderboardClient(server, save);
            thirdLaunch.ReportBest(500);
            Assert.IsFalse(thirdLaunch.HasUnsent);
        }

        [Test]
        public void A_new_nickname_is_sent_without_a_new_score()
        {
            client.ReportBest(500);
            Run(client.Sync(false));
            Assert.IsTrue(client.Rename("  Trà   Đá "));
            Assert.AreEqual("Trà Đá", client.Name);
            Assert.IsTrue(client.HasUnsent);
            Run(client.Sync(false));
            Assert.AreEqual("Trà Đá", NameOnServer());
            Assert.AreEqual(500, ScoreOnServer());
        }

        [Test]
        public void An_unusable_nickname_keeps_the_old_one()
        {
            Assert.IsFalse(client.Rename("😺"));
            Assert.AreEqual("Bé Ba", client.Name);
        }

        [Test]
        public void A_first_launch_gets_a_ready_made_nickname()
        {
            var first = new LeaderboardClient(server, new LeaderboardSave());
            Assert.IsNotEmpty(first.Name);
            Assert.AreEqual(first.Name, Nickname.Clean(first.Name));
        }

        [Test]
        public void Offline_shows_the_last_list_with_my_new_score_in_it()
        {
            client.ReportBest(100);
            Run(client.Sync(true));
            Assert.AreEqual(3, client.Me.rank);

            server.Broken = true;
            client.ReportBest(400);
            Run(client.Sync(true));
            Assert.AreEqual(LeaderboardStatus.Offline, client.Status);
            Assert.AreEqual(3, client.Top.Count);
            Assert.AreEqual(2, client.Me.rank);
            Assert.AreEqual(400, client.Me.score);
        }

        [Test]
        public void A_score_made_while_sending_is_sent_right_after()
        {
            client.ReportBest(500);
            server.DuringNextSend = () => client.ReportBest(600);
            Run(client.Sync(false));
            Assert.AreEqual(600, ScoreOnServer());
            Assert.IsFalse(client.HasUnsent);
        }

        [Test]
        public void A_second_sync_does_not_run_beside_the_first()
        {
            client.ReportBest(500);
            server.DuringNextSend = () => Run(client.Sync(true));
            Run(client.Sync(false));
            Assert.AreEqual(1, server.SendCount);
            Assert.AreEqual(LeaderboardStatus.Online, client.Status);
        }

        [Test]
        public void With_nothing_to_do_the_network_is_not_used()
        {
            client.ReportBest(500);
            Run(client.Sync(false));
            int sends = server.SendCount, loads = server.LoadCount;
            Run(client.Sync(false));
            Assert.AreEqual(sends, server.SendCount);
            Assert.AreEqual(loads, server.LoadCount);
        }

        [Test]
        public void A_score_above_the_limit_of_the_rules_is_sent_as_the_limit()
        {
            client.ReportBest(LeaderboardClient.MaxScore + 50);
            Run(client.Sync(false));
            Assert.AreEqual(LeaderboardClient.MaxScore, ScoreOnServer());
            Assert.IsFalse(client.HasUnsent);
        }

        [Test]
        public void Changed_is_raised_when_loading_starts_and_when_it_ends()
        {
            var seen = new System.Collections.Generic.List<LeaderboardStatus>();
            client.Changed += () => seen.Add(client.Status);
            Run(client.Sync(true));
            CollectionAssert.AreEqual(new[] { LeaderboardStatus.Loading, LeaderboardStatus.Online }, seen);
        }
    }
}
