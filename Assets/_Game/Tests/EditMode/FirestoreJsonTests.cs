using MeoShip.Online;
using NUnit.Framework;
using UnityEngine;

namespace MeoShip.Tests
{
    /// <summary>The text sent to and received from Firebase. The answers below have the shape of real ones.</summary>
    public class FirestoreJsonTests
    {
        private const string TwoRows = @"[
          {""document"":{""name"":""projects/demo-catship/databases/(default)/documents/scores/uid1"",
            ""fields"":{""score"":{""integerValue"":""900""},""name"":{""stringValue"":""Trà Đá""}},
            ""createTime"":""2026-12-23T04:00:00.0Z"",""updateTime"":""2026-12-23T04:00:00.0Z""},""readTime"":""2026-12-23T04:00:01.0Z""},
          {""document"":{""name"":""projects/demo-catship/databases/(default)/documents/scores/uid2"",
            ""fields"":{""name"":{""stringValue"":""Bơ""},""score"":{""integerValue"":""300""}}},""readTime"":""2026-12-23T04:00:01.0Z""}]";

        [Test]
        public void Row_is_written_the_way_Firestore_expects()
        {
            Assert.AreEqual("{\"fields\":{\"name\":{\"stringValue\":\"Bé Ba\"},\"score\":{\"integerValue\":\"1234\"}}}",
                FirestoreJson.Row("Bé Ba", 1234));
        }

        [Test]
        public void Quotes_in_a_name_cannot_break_the_text()
        {
            StringAssert.Contains("a\\\"b\\\\c", FirestoreJson.Row("a\"b\\c", 1));
        }

        [Test]
        public void Reads_the_rows()
        {
            var rows = FirestoreJson.ParseRows(TwoRows);
            Assert.AreEqual(2, rows.Count);
            Assert.AreEqual("uid1", rows[0].id);
            Assert.AreEqual("Trà Đá", rows[0].name);
            Assert.AreEqual(900, rows[0].score);
            Assert.AreEqual(300, rows[1].score);
        }

        [Test]
        public void An_empty_collection_gives_an_empty_list()
        {
            Assert.IsEmpty(FirestoreJson.ParseRows(@"[{""readTime"":""2026-12-23T04:00:01.0Z""}]"));
        }

        [Test]
        public void A_row_without_a_usable_score_is_skipped()
        {
            var rows = FirestoreJson.ParseRows(@"[{""document"":{""name"":""x/scores/uid3"",""fields"":{""name"":{""stringValue"":""Bún""}}}},
              {""document"":{""name"":""x/scores/uid4"",""fields"":{""name"":{""stringValue"":""Phở""},""score"":{""integerValue"":""10""}}}}]");
            Assert.AreEqual(1, rows.Count);
            Assert.AreEqual("uid4", rows[0].id);
        }

        [Test]
        public void Reads_the_number_of_players_above()
        {
            Assert.AreEqual(24, FirestoreJson.ParseCount(
                @"[{""result"":{""aggregateFields"":{""above"":{""integerValue"":""24""}}},""readTime"":""2026-12-23T04:00:01.0Z""}]"));
        }

        // A school Wi-Fi login page answers every address with a web page and "200 OK".
        [TestCase("<html><body>Please log in</body></html>")]
        [TestCase("")]
        [TestCase(null)]
        [TestCase("[{\"document\":")]
        [TestCase("{}")]
        public void Anything_that_is_not_an_answer_counts_as_failed(string body)
        {
            Assert.IsNull(FirestoreJson.ParseRows(body));
            Assert.AreEqual(-1, FirestoreJson.ParseCount(body));
            Assert.IsNull(FirestoreJson.ParseSignUp(body));
            Assert.IsNull(FirestoreJson.ParseRefresh(body));
        }

        [Test]
        public void Reads_both_kinds_of_sign_in_answers()
        {
            var first = FirestoreJson.ParseSignUp(@"{""kind"":""x"",""idToken"":""T1"",""refreshToken"":""R1"",""expiresIn"":""3600"",""localId"":""uid1""}");
            Assert.AreEqual("T1 R1 uid1 3600", $"{first.idToken} {first.refreshToken} {first.playerId} {first.seconds}");
            var later = FirestoreJson.ParseRefresh(@"{""access_token"":""T2"",""expires_in"":""3600"",""token_type"":""Bearer"",""refresh_token"":""R2"",""id_token"":""T2"",""user_id"":""uid1"",""project_id"":""1""}");
            Assert.AreEqual("T2 R2 uid1 3600", $"{later.idToken} {later.refreshToken} {later.playerId} {later.seconds}");
        }

        [Test]
        public void The_saved_state_survives_a_round_trip()
        {
            var save = new LeaderboardSave { nickname = "Bé Ba", sentName = "Bé Ba", sentScore = 500, playerId = "uid1", refreshToken = "R1" };
            save.list = new LeaderboardSnapshot { playersAbove = 3, loadedAt = 638000000000000000L };
            save.list.rows.Add(new LeaderboardRow("uid2", "Bơ", 900));
            var back = JsonUtility.FromJson<LeaderboardSave>(JsonUtility.ToJson(save));
            Assert.AreEqual("Bé Ba", back.nickname);
            Assert.AreEqual(500, back.sentScore);
            Assert.AreEqual(3, back.list.playersAbove);
            Assert.AreEqual(638000000000000000L, back.list.loadedAt);
            Assert.AreEqual("Bơ", back.list.rows[0].name);
        }

        [Test]
        public void The_first_launch_has_no_list_and_an_unknown_rank()
        {
            var fresh = JsonUtility.FromJson<LeaderboardSave>("{}");
            Assert.IsFalse(fresh.list.WasLoaded);
            Assert.AreEqual(-1, fresh.list.playersAbove);
        }
    }
}
