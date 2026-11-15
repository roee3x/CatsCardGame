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
    /// Writes every <see cref="StandardSprites"/> sprite as a PNG under <see cref="ArtPaths.Sprites"/> and sets its import
    /// settings for pixel art: a sprite, point filtered, uncompressed, no mipmaps, the 9-slice border where one applies.
    /// Idempotent: a sprite whose bytes did not change is not rewritten, so a rerun touches nothing in version control. By
    /// default an existing PNG is kept as it is, so final art dropped in under a sprite's name survives the menu; pass
    /// <c>overwrite</c> to regenerate every sprite from its definition.
    /// </summary>
    public static class ArtBootstrap
    {
        #region Constants

        private const int MaxTextureSize = 256;

        #endregion

        #region Public Methods

        /// <summary>Writes the missing sprites and every sprite's import settings; existing PNGs are kept.</summary>
        /// <returns>A one-line summary for the console.</returns>
        public static string Run() => Run(false);

        /// <summary>Writes the sprites and their import settings.</summary>
        /// <param name="overwrite">Whether to regenerate a PNG that already exists, replacing hand-made art under the same name.</param>
        /// <returns>A one-line summary for the console.</returns>
        public static string Run(bool overwrite)
        {
            AssetFolders.Ensure(ArtPaths.Sprites);
            IReadOnlyList<PixelSprite> sprites = StandardSprites.All;
            int written = 0;
            int reconfigured = 0;
            foreach (PixelSprite sprite in sprites)
            {
                string path = ArtPaths.SpritePath(sprite.Name);
                byte[] png = PixelPainter.Png(sprite);
                string fullPath = FullPath(path);
                bool exists = File.Exists(fullPath);
                if (!exists || (overwrite && !File.ReadAllBytes(fullPath).SequenceEqual(png)))
                {
                    File.WriteAllBytes(fullPath, png);
                    written++;
                }

                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                if (Configure(path, sprite))
                {
                    reconfigured++;
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return $"Pixel art: {sprites.Count} sprites, {written} written, {reconfigured} import settings changed, under {ArtPaths.Sprites}.";
        }

        #endregion

        #region Private Methods

        private static string FullPath(string assetPath) => Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));

        /// <summary>Sets the pixel-art import settings; returns whether anything had to change.</summary>
        private static bool Configure(string path, PixelSprite sprite)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
            {
                throw new InvalidOperationException($"'{path}' did not import as a texture.");
            }

            var border = new Vector4(sprite.Border, sprite.Border, sprite.Border, sprite.Border);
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
                && importer.spriteBorder == border;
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
            importer.spriteBorder = border;
            importer.SaveAndReimport();
            return true;
        }

        #endregion
    }
}
