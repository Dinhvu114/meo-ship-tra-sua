using MeoShip.Online;
using NUnit.Framework;

namespace MeoShip.Tests
{
    public class LaunchOptionsTests
    {
        private static LaunchOptions Mac(string words) => new LaunchOptions(("Catship " + words).Trim().Split(' '), null);

        // An iPhone gives C# only the program name; the words come from the environment variable.
        private static LaunchOptions IPhone(string words) => new LaunchOptions(new[] { "Catship" }, words);

        [Test]
        public void Reads_an_option_and_its_value_from_the_command_line()
        {
            var options = Mac("-autoplay -shots pictures");
            Assert.IsTrue(options.Has("-autoplay"));
            Assert.AreEqual("pictures", options.Value("-shots"));
        }

        [Test]
        public void Reads_the_same_words_from_the_environment_variable()
        {
            var options = IPhone("-autoplay -shots pictures");
            Assert.IsTrue(options.Has("-autoplay"));
            Assert.AreEqual("pictures", options.Value("-shots"));
        }

        [Test]
        public void An_option_that_is_missing_or_last_has_no_value()
        {
            Assert.IsNull(Mac("-autoplay").Value("-shots"));
            Assert.IsNull(Mac("-autoplay -shots").Value("-shots"));
        }

        [TestCase("", false)]
        [TestCase("-autoplay", true)]
        [TestCase("-leaderboardTest online", true)]
        public void Knows_when_a_test_bot_plays(string words, bool bot)
        {
            Assert.AreEqual(bot, Mac(words).BotPlays);
            Assert.AreEqual(bot, IPhone(words).BotPlays);
        }

        [Test]
        public void Only_a_person_on_an_iPhone_uses_the_real_list()
        {
            Assert.AreEqual(LeaderboardSource.Live, IPhone("").Leaderboard(iPhone: true));
        }

        [TestCase("-autoplay")]
        [TestCase("-leaderboardTest online")]
        [TestCase("-autoplay -autoplaySeconds 62 -touchTest")]
        public void A_bot_on_an_iPhone_never_writes_to_the_real_list(string words)
        {
            Assert.AreEqual(LeaderboardSource.Sample, IPhone(words).Leaderboard(iPhone: true));
        }

        [TestCase("")]
        [TestCase("-autoplay")]
        public void The_editor_and_the_Mac_build_never_write_to_the_real_list(string words)
        {
            Assert.AreEqual(LeaderboardSource.Sample, Mac(words).Leaderboard(iPhone: false));
        }

        [Test]
        public void The_emulator_is_used_only_when_asked_for()
        {
            Assert.AreEqual(LeaderboardSource.Emulator, Mac("-autoplay -leaderboardEmulator").Leaderboard(iPhone: false));
        }
    }
}
