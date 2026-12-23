using MeoShip.Core;
using MeoShip.World;
using UnityEngine;

namespace MeoShip.UI
{
    /// <summary>The picture and the background color of each upgrade card (icons: Resources/GameArt/card_*.png).</summary>
    public static class CardArt
    {
        /// <summary>Icon of a card. The file is named after the UpgradeType, e.g. card_Jetpack.png.</summary>
        public static Sprite Icon(UpgradeType type) => GameArt.Get("card_" + type);

        /// <summary>Color behind the icon, one per card so the player can tell the cards apart quickly.</summary>
        public static Color Tint(UpgradeType type)
        {
            switch (type)
            {
                case UpgradeType.Jetpack: return new Color32(0xff, 0xc2, 0x7d, 0xff);
                case UpgradeType.LongShield: return new Color32(0x8f, 0xd0, 0xe6, 0xff);
                case UpgradeType.DoubleBoba: return new Color32(0xf7, 0xae, 0xb4, 0xff);
                case UpgradeType.SuperJump: return new Color32(0xb4, 0xdf, 0xa4, 0xff);
                case UpgradeType.ExtraHeart: return new Color32(0xd6, 0xc4, 0xf0, 0xff);
                default: return new Color32(0xf9, 0xdc, 0x8a, 0xff);
            }
        }
    }
}
