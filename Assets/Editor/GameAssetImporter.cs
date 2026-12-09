using UnityEditor;
using UnityEngine;

namespace BestJam.EditorTools
{
    /// <summary>
    /// Keeps imported game art and audio in a consistent, mobile-friendly format.
    /// </summary>
    public sealed class GameAssetImporter : AssetPostprocessor
    {
        private const string ArtRoot = "Assets/Game/Art/";
        private const string AudioRoot = "Assets/Game/Audio/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtRoot) || assetPath.Contains("/Source/"))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaIsTransparency = assetPath.Contains("/Characters/");
            importer.maxTextureSize = assetPath.Contains("/Backgrounds/") ? 2048 : 1024;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.isReadable = false;
            importer.sRGBTexture = true;
        }

        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(AudioRoot))
            {
                return;
            }

            var importer = (AudioImporter)assetImporter;
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;

            if (assetPath.Contains("/Music/") || assetPath.Contains("/Ambience/"))
            {
                settings.loadType = AudioClipLoadType.CompressedInMemory;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = 0.7f;
                importer.loadInBackground = true;
            }
            else
            {
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = 0.85f;
                importer.loadInBackground = false;
            }

            importer.defaultSampleSettings = settings;
            importer.forceToMono = false;
        }
    }
}
