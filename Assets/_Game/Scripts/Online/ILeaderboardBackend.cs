using System;
using System.Collections;

namespace MeoShip.Online
{
    /// <summary>
    /// Where the list lives. The game only knows this interface, so the real server (FirestoreBackend) and the
    /// made-up list for tests (SampleBackend) can be swapped. Both methods are coroutines and never throw:
    /// a missing network is reported through the callback.
    /// </summary>
    public interface ILeaderboardBackend
    {
        /// <summary>The player's id in the list, empty before the first contact with the server.</summary>
        string PlayerId { get; }

        /// <summary>Stores the player's row. done(true) once the server has it.</summary>
        IEnumerator Send(string name, int score, Action<bool> done);

        /// <summary>Loads the first rows and counts the players above myScore. done(null) when it failed.</summary>
        IEnumerator Load(int top, int myScore, Action<LeaderboardSnapshot> done);
    }
}
