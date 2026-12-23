using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace MeoShip.Online
{
    /// <summary>
    /// The real list, in Cloud Firestore, reached with plain web requests (REST) instead of the Firestore SDK:
    /// no extra native code in the app, and the same code runs on the iPhone, in the Editor and on the Mac.
    ///
    /// Collection "scores", one document per player: { name, score }. The document id is the id of an anonymous
    /// Firebase account, made the first time the player contacts the server. The security rules
    /// (firebase/firestore.rules) let an account write only the document with its own id.
    /// </summary>
    public class FirestoreBackend : ILeaderboardBackend
    {
        private const int TimeoutSeconds = 10;
        private const float WaitForFirebase = 5f;

        private readonly Func<FirebaseAddress> findAddress;
        private readonly LeaderboardSave save;
        private FirebaseAddress address;
        private string idToken; // kept in memory only
        private DateTime idTokenEnds;

        public string PlayerId => save.playerId;

        /// <param name="findAddress">Returns null until the address is known.</param>
        public FirestoreBackend(Func<FirebaseAddress> findAddress, LeaderboardSave save)
        {
            this.findAddress = findAddress;
            this.save = save;
        }

        public IEnumerator Send(string name, int score, Action<bool> done)
        {
            bool signedIn = false;
            yield return SignIn(ok => signedIn = ok);
            if (!signedIn) { done(false); yield break; }

            // PATCH on a document = write it, and create it when it is not there yet.
            Answer answer = default;
            yield return Call("PATCH", address.Documents + "/scores/" + save.playerId, FirestoreJson.Row(name, score), a => answer = a);
            done(answer.ok);
        }

        public IEnumerator Load(int top, int myScore, Action<LeaderboardSnapshot> done)
        {
            bool signedIn = false;
            yield return SignIn(ok => signedIn = ok);
            if (!signedIn) { done(null); yield break; }

            Answer rows = default, count = default;
            yield return Call("POST", address.Documents + ":runQuery", FirestoreJson.TopQuery(top), a => rows = a);
            if (rows.ok) yield return Call("POST", address.Documents + ":runAggregationQuery", FirestoreJson.CountAboveQuery(myScore), a => count = a);

            var list = new LeaderboardSnapshot
            {
                rows = FirestoreJson.ParseRows(rows.body),
                playersAbove = FirestoreJson.ParseCount(count.body),
                loadedAt = DateTime.UtcNow.Ticks,
            };
            done(rows.ok && count.ok && list.rows != null && list.playersAbove >= 0 ? list : null);
        }

        /// <summary>Makes sure there is a valid ID token: keep it, renew it, or make a new anonymous account.</summary>
        private IEnumerator SignIn(Action<bool> done)
        {
            if (idToken != null && DateTime.UtcNow < idTokenEnds) { done(true); yield break; }
            idToken = null;

            // Right after launch the Firebase SDK is still starting and does not know the address yet.
            float giveUpAt = Time.realtimeSinceStartup + WaitForFirebase;
            while ((address = findAddress()) == null && Time.realtimeSinceStartup < giveUpAt) yield return null;
            if (address == null) { done(false); yield break; }

            Answer answer = default;
            if (!string.IsNullOrEmpty(save.refreshToken))
            {
                string form = "grant_type=refresh_token&refresh_token=" + UnityWebRequest.EscapeURL(save.refreshToken);
                yield return Call("POST", address.Token, form, a => answer = a, "application/x-www-form-urlencoded");
                if (answer.ok) { done(Accept(FirestoreJson.ParseRefresh(answer.body))); yield break; }
                if (!AccountIsGone(answer)) { done(false); yield break; } // no network: keep the account for next time
                save.ForgetAccount();
            }

            yield return Call("POST", address.SignUp, "{\"returnSecureToken\":true}", a => answer = a);
            done(answer.ok && Accept(FirestoreJson.ParseSignUp(answer.body)));
        }

        private bool Accept(SignInAnswer account)
        {
            if (account == null) return false;
            idToken = account.idToken;
            idTokenEnds = DateTime.UtcNow.AddSeconds(account.seconds - 60); // renew a minute early
            save.playerId = account.playerId;
            save.refreshToken = account.refreshToken;
            return true;
        }

        /// <summary>The account was deleted on the server. A disabled account is not "gone": it stays blocked.</summary>
        private static bool AccountIsGone(Answer answer) =>
            answer.code == 400 && answer.body != null &&
            (answer.body.Contains("USER_NOT_FOUND") || answer.body.Contains("TOKEN_EXPIRED") || answer.body.Contains("INVALID_REFRESH_TOKEN"));

        private struct Answer
        {
            public bool ok;
            public long code; // HTTP status, 0 = the server was not reached
            public string body;
        }

        /// <summary>One web request. It runs in the background; the game keeps its frame rate while it waits.</summary>
        private IEnumerator Call(string method, string url, string body, Action<Answer> done, string contentType = "application/json")
        {
            using (var request = new UnityWebRequest(url, method))
            {
                request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body)) { contentType = contentType };
                request.downloadHandler = new DownloadHandlerBuffer();
                request.timeout = TimeoutSeconds;
                if (idToken != null) request.SetRequestHeader("Authorization", "Bearer " + idToken);
                yield return request.SendWebRequest();

                bool ok = request.result == UnityWebRequest.Result.Success;
                if (request.responseCode == 401) idToken = null; // sign in again next time
                // Never log the address or the body: they contain the API key and the tokens.
                if (!ok) Debug.LogWarning($"[Leaderboard] {method} failed: {request.responseCode} {request.error}");
                done(new Answer { ok = ok, code = request.responseCode, body = request.downloadHandler.text });
            }
        }
    }
}
