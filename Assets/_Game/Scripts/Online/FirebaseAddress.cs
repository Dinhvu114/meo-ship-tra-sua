namespace MeoShip.Online
{
    /// <summary>
    /// The web addresses the leaderboard talks to. The project ID and the API key are never written in the code
    /// (the repo is public): on the iPhone they come from the Firebase SDK, which reads GoogleService-Info.plist.
    /// </summary>
    public class FirebaseAddress
    {
        public readonly string SignUp;    // makes an anonymous account
        public readonly string Token;     // gives a new ID token for an account
        public readonly string Documents; // the Firestore database

        private FirebaseAddress(string auth, string token, string firestore, string projectId, string apiKey)
        {
            SignUp = auth + "/v1/accounts:signUp?key=" + apiKey;
            Token = token + "/v1/token?key=" + apiKey;
            Documents = firestore + "/v1/projects/" + projectId + "/databases/(default)/documents";
        }

        public static FirebaseAddress Live(string projectId, string apiKey) => new FirebaseAddress(
            "https://identitytoolkit.googleapis.com", "https://securetoken.googleapis.com",
            "https://firestore.googleapis.com", projectId, apiKey);

        /// <summary>The Firebase emulator on this computer (see firebase/README.md). Nothing leaves the computer.</summary>
        public static FirebaseAddress Emulator() => new FirebaseAddress(
            "http://127.0.0.1:9099/identitytoolkit.googleapis.com", "http://127.0.0.1:9099/securetoken.googleapis.com",
            "http://127.0.0.1:8080", "demo-catship", "emulator");
    }
}
