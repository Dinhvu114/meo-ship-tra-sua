using UnityEditor;
using UnityEngine;

namespace MeoShip.EditorTools
{
    /// <summary>
    /// Import settings for every picture in Resources/GameArt, applied by Unity each time it imports one.
    /// The default settings squash a picture to the nearest power of two (308 x 392 became 256 x 512),
    /// which made the whole game look blurry and out of shape.
    /// </summary>
    public class ArtImportSettings : AssetPostprocessor
    {
        private const string Folder = "Assets/_Game/Resources/GameArt/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Folder)) return;
            var importer = (TextureImporter)assetImporter;
            importer.npotScale = TextureImporterNPOTScale.None;                    // keep the real size
            importer.textureCompression = TextureImporterCompression.CompressedHQ; // 1 byte per pixel, clean outlines
            importer.maxTextureSize = 4096;
            importer.alphaIsTransparency = true;                                   // no dark edge around the drawing
            importer.mipmapEnabled = true;                                         // smooth on phones with fewer pixels
            importer.wrapMode = TextureWrapMode.Clamp;
        }
    }
}
