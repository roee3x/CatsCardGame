using System;
using UnityEngine;

namespace CatsDice.Tools.Art
{
    /// <summary>Turns a <see cref="PixelSprite"/> into a point-filtered texture, or into the bytes of a PNG.</summary>
    public static class PixelPainter
    {
        #region Public Methods

        /// <summary>A texture with one texel per sprite pixel; the caller owns it.</summary>
        /// <param name="sprite">The sprite.</param>
        /// <returns>An RGBA32 texture, point filtered, no mipmaps.</returns>
        public static Texture2D Paint(PixelSprite sprite)
        {
            if (sprite is null)
            {
                throw new ArgumentNullException(nameof(sprite));
            }

            int width = sprite.Width;
            int height = sprite.Height;
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                int row = (height - 1 - y) * width;
                for (int x = 0; x < width; x++)
                {
                    pixels[row + x] = Palette.Of(sprite.At(x, y));
                }
            }

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = sprite.Name,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        /// <summary>The sprite as a PNG file's bytes.</summary>
        /// <param name="sprite">The sprite.</param>
        /// <returns>The PNG bytes.</returns>
        public static byte[] Png(PixelSprite sprite)
        {
            Texture2D texture = Paint(sprite);
            try
            {
                return texture.EncodeToPNG();
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(texture);
            }
        }

        #endregion
    }
}
