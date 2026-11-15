using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CatsDice.Tools.Art.Sprites;
using CatsDice.Tools.Content;
using UnityEditor;
using UnityEngine;

namespace CatsDice.Tools.Art
{
    /// <summary>
    /// Writes every <see cref="StandardSprites"/> sprite as a PNG under <see cref="ArtPaths.Sprites"/>, always from its
    /// definition so the files never drift from the code (an EditMode test holds them equal), then sets pixel-art import
    /// settings on every PNG in that folder: a sprite, point filtered, uncompressed, no mipmaps, no Android or iPhone
    /// override, the 9-slice border where a definition gives one. A PNG without a definition is final art: its pixels and
    /// its border stay. Idempotent: unchanged bytes and settings are not rewritten.
    /// </summary>
    public static class ArtBootstrap
    {
        #region Constants

        private const int MaxTextureSize = 256;
        private static readonly string[] s_platforms = { "Android", "iPhone" };

        #endregion

        #region Public Methods

        /// <summary>Writes the sprites and the import settings.</summary>
        /// <returns>A one-line summary for the console.</returns>
        public static string Run()
        {
            AssetFolders.Ensure(ArtPaths.Sprites);
            IReadOnlyList<PixelSprite> sprites = StandardSprites.All;
            int written = 0;
            foreach (PixelSprite sprite in sprites)
            {
                byte[] png = PixelPainter.Png(sprite);
                string fullPath = FullPath(ArtPaths.SpritePath(sprite.Name));
                if (!File.Exists(fullPath) || !File.ReadAllBytes(fullPath).SequenceEqual(png))
                {
                    File.WriteAllBytes(fullPath, png);
                    written++;
                }
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            int reconfigured = 0;
            int finalArt = 0;
            foreach (string path in SpritePaths())
            {
                PixelSprite? sprite = StandardSprites.Find(Path.GetFileNameWithoutExtension(path));
                if (sprite == null)
                {
                    finalArt++;
                }

                if (Configure(path, sprite?.Border))
                {
                    reconfigured++;
                }
            }

            AssetDatabase.SaveAssets();
            return $"Pixel art: {sprites.Count} sprites, {written} written, {finalArt} final art kept, {reconfigured} import settings changed, under {ArtPaths.Sprites}.";
        }

        #endregion

        #region Private Methods

        private static string FullPath(string assetPath) => Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));

        /// <summary>Every PNG in the sprite folder as an asset path, in name order.</summary>
        private static IEnumerable<string> SpritePaths() =>
            Directory.GetFiles(FullPath(ArtPaths.Sprites), "*.png")
                .Select(fullPath => $"{ArtPaths.Sprites}/{Path.GetFileName(fullPath)}")
                .OrderBy(path => path, StringComparer.Ordinal);

        /// <summary>Sets the pixel-art import settings; returns whether anything had to change.</summary>
        /// <param name="path">The PNG's asset path.</param>
        /// <param name="border">The 9-slice border of a defined sprite, or null to keep the border final art came with.</param>
        private static bool Configure(string path, int? border)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
            {
                throw new InvalidOperationException($"'{path}' did not import as a texture.");
            }

            Vector4 wanted = border.HasValue ? new Vector4(border.Value, border.Value, border.Value, border.Value) : importer.spriteBorder;
            bool right = importer.textureType == TextureImporterType.Sprite
                && importer.spriteImportMode == SpriteImportMode.Single
                && importer.filterMode == FilterMode.Point
                && importer.textureCompression == TextureImporterCompression.Uncompressed
                && !importer.mipmapEnabled
                && importer.alphaIsTransparency
                && importer.sRGBTexture
                && importer.npotScale == TextureImporterNPOTScale.None
                && importer.wrapMode == TextureWrapMode.Clamp
                && importer.maxTextureSize == MaxTextureSize
                && importer.spriteBorder == wanted
                && s_platforms.All(platform => !importer.GetPlatformTextureSettings(platform).overridden);
            if (right)
            {
                return false;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.sRGBTexture = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = MaxTextureSize;
            importer.spriteBorder = wanted;
            foreach (string platform in s_platforms)
            {
                importer.ClearPlatformTextureSettings(platform);
            }

            importer.SaveAndReimport();
            return true;
        }

        #endregion
    }
}
