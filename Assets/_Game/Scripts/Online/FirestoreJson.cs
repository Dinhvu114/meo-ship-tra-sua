using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace MeoShip.Online
{
    /// <summary>
    /// Writes the requests for Firebase and reads the answers. Firestore wraps every value in its type
    /// ({"integerValue":"900"}), and the small classes at the bottom mirror that shape for JsonUtility.
    /// Every Parse method returns null (or -1) when the text is not a proper answer.
    /// </summary>
    public static class FirestoreJson
    {
        private const string From = "\"from\":[{\"collectionId\":\"scores\"}]";

        /// <summary>The player's row: exactly the two fields the security rules allow.</summary>
        public static string Row(string name, int score) => JsonUtility.ToJson(new RowBody
        {
            fields = new Fields
            {
                name = new TextValue { stringValue = name },
                score = new NumberValue { integerValue = score.ToString(CultureInfo.InvariantCulture) },
            },
        });

        /// <summary>Query: the first rows, highest score first.</summary>
        public static string TopQuery(int count) =>
            "{\"structuredQuery\":{" + From +
            ",\"orderBy\":[{\"field\":{\"fieldPath\":\"score\"},\"direction\":\"DESCENDING\"}]" +
            ",\"limit\":" + count + "}}";

        /// <summary>Query: how many players have a higher score. The server only sends the number, not the rows.</summary>
        public static string CountAboveQuery(int score) =>
            "{\"structuredAggregationQuery\":{\"structuredQuery\":{" + From +
            ",\"where\":{\"fieldFilter\":{\"field\":{\"fieldPath\":\"score\"},\"op\":\"GREATER_THAN\",\"value\":{\"integerValue\":\"" + score + "\"}}}}" +
            ",\"aggregations\":[{\"alias\":\"above\",\"count\":{}}]}}";

        public static List<LeaderboardRow> ParseRows(string json)
        {
            RowAnswer[] items = ParseArray<RowList>(json)?.items;
            if (items == null) return null;

            var rows = new List<LeaderboardRow>();
            foreach (RowAnswer item in items)
            {
                string path = item.document?.name; // ".../documents/scores/<player id>", empty when there are no rows
                if (string.IsNullOrEmpty(path)) continue;
                if (!TryNumber(item.document.fields?.score, out int score)) continue;
                rows.Add(new LeaderboardRow(path.Substring(path.LastIndexOf('/') + 1), item.document.fields.name?.stringValue, score));
            }
            return rows;
        }

        public static int ParseCount(string json)
        {
            CountAnswer[] items = ParseArray<CountList>(json)?.items;
            if (items == null || items.Length == 0) return -1;
            return TryNumber(items[0].result?.aggregateFields?.above, out int count) ? count : -1;
        }

        /// <summary>Answer of accounts:signUp (a new anonymous account).</summary>
        public static SignInAnswer ParseSignUp(string json)
        {
            var a = Parse<SignUpBody>(json);
            return a == null ? null : SignInAnswer.OrNull(a.idToken, a.refreshToken, a.localId, a.expiresIn);
        }

        /// <summary>Answer of the token service (a new ID token for an account we already have).</summary>
        public static SignInAnswer ParseRefresh(string json)
        {
            var a = Parse<RefreshBody>(json);
            return a == null ? null : SignInAnswer.OrNull(a.id_token, a.refresh_token, a.user_id, a.expires_in);
        }

        private static bool TryNumber(NumberValue value, out int number)
        {
            number = 0;
            return value != null && int.TryParse(value.integerValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out number);
        }

        /// <summary>JsonUtility cannot read a list at the top level, so it is wrapped in an object first.</summary>
        private static T ParseArray<T>(string json) where T : class =>
            json != null && json.TrimStart().StartsWith("[") ? Parse<T>("{\"items\":" + json + "}") : null;

        private static T Parse<T>(string json) where T : class
        {
            if (string.IsNullOrEmpty(json)) return null;
            try { return JsonUtility.FromJson<T>(json); }
            catch (ArgumentException) { return null; } // not JSON, for example the login page of a Wi-Fi network
        }

        // ---- The shape of the JSON (field names must match exactly) ----
#pragma warning disable 0649 // filled by JsonUtility
        [Serializable] private class TextValue { public string stringValue; }
        [Serializable] private class NumberValue { public string integerValue; }
        [Serializable] private class Fields { public TextValue name; public NumberValue score; }
        [Serializable] private class RowBody { public Fields fields; }

        [Serializable] private class RowList { public RowAnswer[] items; }
        [Serializable] private class RowAnswer { public Document document; }
        [Serializable] private class Document { public string name; public Fields fields; }

        [Serializable] private class CountList { public CountAnswer[] items; }
        [Serializable] private class CountAnswer { public CountResult result; }
        [Serializable] private class CountResult { public CountFields aggregateFields; }
        [Serializable] private class CountFields { public NumberValue above; }

        [Serializable] private class SignUpBody { public string idToken, refreshToken, localId, expiresIn; }
        [Serializable] private class RefreshBody { public string id_token, refresh_token, user_id, expires_in; }
#pragma warning restore 0649
    }

    /// <summary>A signed-in account: who we are and the token that proves it.</summary>
    public class SignInAnswer
    {
        public string idToken;      // sent with every request, valid for "seconds"
        public string refreshToken; // kept on the phone to get the next idToken
        public string playerId;
        public int seconds;

        public static SignInAnswer OrNull(string idToken, string refreshToken, string playerId, string seconds)
        {
            if (string.IsNullOrEmpty(idToken) || string.IsNullOrEmpty(refreshToken) || string.IsNullOrEmpty(playerId)) return null;
            int.TryParse(seconds, NumberStyles.Integer, CultureInfo.InvariantCulture, out int valid);
            return new SignInAnswer { idToken = idToken, refreshToken = refreshToken, playerId = playerId, seconds = valid };
        }
    }
}
