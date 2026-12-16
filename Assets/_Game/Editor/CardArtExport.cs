using System;
using System.IO;
using MeoShip.Core;
using MeoShip.UI;
using UnityEditor;
using UnityEngine;

namespace MeoShip.EditorTools
{
    /// <summary>
    /// Saves the painted upgrade-card icons as PNGs, for design review or as a starting point for the artist.
    /// Batch mode: -executeMethod MeoShip.EditorTools.CardArtExport.Run -cardArtOut &lt;dir&gt;
    /// </summary>
    public static class CardArtExport
    {
        [MenuItem("MeoShip/Export Card Icons")]
        public static void RunFromMenu() => Export(Path.Combine(Application.dataPath, "../Builds/CardIcons"));

        public static void Run()
        {
            string[] args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-cardArtOut");
            Export(i >= 0 && i < args.Length - 1 ? args[i + 1] : Path.Combine(Application.dataPath, "../Builds/CardIcons"));
        }

        private static void Export(string dir)
        {
            Directory.CreateDirectory(dir);
            foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
            {
                Texture2D tex = CardArt.Icon(type).texture;
                File.WriteAllBytes(Path.Combine(dir, type + ".png"), tex.EncodeToPNG());
            }
            Debug.Log("[CardArtExport] icons saved to " + dir);
        }
    }
}
