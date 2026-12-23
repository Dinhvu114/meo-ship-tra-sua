using System;
using MeoShip.Online;
using NUnit.Framework;

namespace MeoShip.Tests
{
    public class NicknameTests
    {
        [TestCase("Bé Ba", "Bé Ba")]
        [TestCase("Trà Sữa Đá", "Trà Sữa Đá")]
        [TestCase("shipper_99", "shipper_99")]
        [TestCase("ƯỚT ỄNH ỪƠ", "ƯỚT ỄNH ỪƠ")]
        public void Keeps_letters_digits_and_Vietnamese(string typed, string expected)
        {
            Assert.AreEqual(expected, Nickname.Clean(typed));
        }

        [TestCase("   Bé    Ba   ", "Bé Ba")]
        [TestCase("Bé\nBa\t1", "Bé Ba 1")]
        public void Trims_and_joins_spaces(string typed, string expected)
        {
            Assert.AreEqual(expected, Nickname.Clean(typed));
        }

        [TestCase("<b>Ba</b>", "bBab")]
        [TestCase("Ba😺Bốn", "BaBốn")]
        [TestCase("Ba\u202EBốn", "BaBốn")]   // right-to-left override, would flip the text
        [TestCase("Ba\u200BBốn", "BaBốn")]   // zero-width space
        [TestCase("{\"a\":1}", "a1")]
        [TestCase("5µ猫", "5")]              // letters the rules do not accept
        public void Drops_everything_else(string typed, string expected)
        {
            Assert.AreEqual(expected, Nickname.Clean(typed));
        }

        [Test]
        public void Cuts_at_the_limit_without_a_trailing_space()
        {
            Assert.AreEqual("Mèo Béo Phố", Nickname.Clean("Mèo Béo Phố Cổ Hà Nội"));
            Assert.AreEqual(Nickname.MaxLength, Nickname.Clean(new string('a', 50)).Length);
        }

        [Test]
        public void Joins_letters_typed_as_letter_plus_accent()
        {
            string typed = "Bé Bốn".Normalize(System.Text.NormalizationForm.FormD);
            Assert.AreNotEqual("Bé Bốn", typed);
            Assert.AreEqual("Bé Bốn", Nickname.Clean(typed));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("😺😺")]
        public void Nothing_usable_gives_an_empty_name(string typed)
        {
            Assert.AreEqual("", Nickname.Clean(typed));
        }

        [Test]
        public void Half_an_emoji_does_not_crash()
        {
            Assert.AreEqual("Ba", Nickname.Clean("Ba\uD83D"));
        }

        [Test]
        public void Ready_made_name_is_valid()
        {
            var random = new Random(1);
            for (int i = 0; i < 200; i++)
            {
                string name = Nickname.MakeDefault(random);
                Assert.IsNotEmpty(name);
                Assert.AreEqual(name, Nickname.Clean(name));
            }
        }
    }
}
