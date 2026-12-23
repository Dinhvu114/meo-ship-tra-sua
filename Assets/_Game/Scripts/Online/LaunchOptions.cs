using System;
using System.Collections.Generic;

namespace MeoShip.Online
{
    /// <summary>Which leaderboard the game talks to.</summary>
    public enum LeaderboardSource
    {
        Live,     // the real list in Firebase
        Sample,   // a made-up list in memory
        Emulator, // the Firebase emulator on this computer
    }

    /// <summary>
    /// The words the game was started with, such as "-autoplay" for the test bot.
    /// On an iPhone, Unity gives C# only the program name, so the words may also come from the environment
    /// variable MEOSHIP_ARGS, the same one AutoPilot reads.
    /// </summary>
    public class LaunchOptions
    {
        public static readonly LaunchOptions Current =
            new LaunchOptions(Environment.GetCommandLineArgs(), Environment.GetEnvironmentVariable("MEOSHIP_ARGS"));

        private readonly List<string> words;

        public LaunchOptions(string[] commandLine, string environment)
        {
            words = new List<string>(commandLine);
            if (!string.IsNullOrEmpty(environment)) words.AddRange(environment.Split(' '));
        }

        public bool Has(string option) => words.Contains(option);

        /// <summary>The word after the option, or null.</summary>
        public string Value(string option)
        {
            int i = words.IndexOf(option);
            return i >= 0 && i + 1 < words.Count ? words[i + 1] : null;
        }

        /// <summary>True when a test bot plays instead of a person. Its scores must stay away from the player's own.</summary>
        public bool BotPlays => Has("-autoplay") || Has("-leaderboardTest");

        /// <summary>Only a person playing on an iPhone gets the real list.</summary>
        public LeaderboardSource Leaderboard(bool iPhone)
        {
            if (Has("-leaderboardEmulator")) return LeaderboardSource.Emulator;
            return iPhone && !BotPlays ? LeaderboardSource.Live : LeaderboardSource.Sample;
        }
    }
}
