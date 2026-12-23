using System;
using System.Text;

namespace MeoShip.Online
{
    /// <summary>
    /// The nickname shown in the list: 1 to 12 letters, digits, spaces and . _ -
    /// The same limits are checked again by the server (firebase/firestore.rules), because this code can be bypassed.
    /// </summary>
    public static class Nickname
    {
        public const int MaxLength = 12;

        /// <summary>Turns what was typed into a valid nickname. Returns "" when nothing usable is left.</summary>
        public static string Clean(string typed)
        {
            if (string.IsNullOrEmpty(typed)) return "";

            var clean = new StringBuilder(MaxLength);
            foreach (char c in JoinAccents(typed))
            {
                if (clean.Length == MaxLength) break;
                bool afterSpace = clean.Length == 0 || clean[clean.Length - 1] == ' ';
                if (IsAllowed(c)) clean.Append(c);
                else if (char.IsWhiteSpace(c) && !afterSpace) clean.Append(' ');
            }
            return clean.ToString().TrimEnd();
        }

        /// <summary>A ready-made nickname such as "Mèo 4821", so nobody has to type one.</summary>
        public static string MakeDefault(Random random) => "Mèo " + random.Next(1000, 10000);

        // Keep in step with the pattern in firebase/firestore.rules.
        private static bool IsAllowed(char c) =>
            (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') ||
            (c >= '\u00C0' && c <= '\u024F') || // Latin letters with one mark: é, đ, ơ, ư
            (c >= '\u1E00' && c <= '\u1EFF') || // Vietnamese letters with two marks: ế, ợ, ữ
            c == '.' || c == '_' || c == '-';

        /// <summary>
        /// Some keyboards send "e" and its accent as two characters. Joins them into one letter.
        /// Emoji are removed first: they are stored as two halves, and half an emoji would make Normalize throw.
        /// </summary>
        private static string JoinAccents(string text)
        {
            var kept = new StringBuilder(text.Length);
            foreach (char c in text)
                if (!char.IsSurrogate(c)) kept.Append(c);
            return kept.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
