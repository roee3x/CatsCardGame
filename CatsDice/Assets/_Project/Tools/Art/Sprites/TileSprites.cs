using System.Collections.Generic;

namespace CatsDice.Tools.Art.Sprites
{
    /// <summary>The living room's repeating tiles: wallpaper, carpet and the baseboard between them.</summary>
    internal static class TileSprites
    {
        #region Constants

        /// <summary>Pixels across and down of the square tiles.</summary>
        public const int Size = 16;

        /// <summary>Pixels down of the baseboard strip.</summary>
        public const int BaseboardHeight = 8;

        #endregion

        #region Properties

        /// <summary>Every tile.</summary>
        public static IEnumerable<PixelSprite> All => new[] { Wallpaper(), Floor(), Baseboard() };

        #endregion

        #region Private Methods

        /// <summary>Cream wallpaper with a small diamond every eight pixels, offset on alternate rows.</summary>
        private static PixelSprite Wallpaper()
        {
            var canvas = new PixelCanvas(Size, Size);
            canvas.Fill(Palette.Wall);
            Diamond(canvas, 4, 4, Palette.WallPattern);
            Diamond(canvas, 12, 12, Palette.WallPattern);
            return new PixelSprite("wallpaper", canvas.Rows());
        }

        /// <summary>The red carpet, the play mat, with a darker diamond weave.</summary>
        private static PixelSprite Floor()
        {
            var canvas = new PixelCanvas(Size, Size);
            canvas.Fill(Palette.Carpet);
            Diamond(canvas, 4, 4, Palette.CarpetShade);
            Diamond(canvas, 12, 12, Palette.CarpetShade);
            canvas[12, 4] = Palette.CarpetShade;
            canvas[4, 12] = Palette.CarpetShade;
            return new PixelSprite("floor", canvas.Rows());
        }

        /// <summary>A wooden strip with a dark line on top and a shadow below.</summary>
        private static PixelSprite Baseboard()
        {
            var canvas = new PixelCanvas(Size, BaseboardHeight);
            canvas.Fill(Palette.Wood);
            canvas.Rect(0, 0, Size, 1, Palette.Outline);
            canvas.Rect(0, 1, Size, 1, Palette.Cardboard);
            canvas.Rect(0, BaseboardHeight - 2, Size, 2, Palette.WoodShade);
            return new PixelSprite("baseboard", canvas.Rows());
        }

        private static void Diamond(PixelCanvas canvas, int cx, int cy, char letter)
        {
            canvas[cx, cy - 1] = letter;
            canvas[cx - 1, cy] = letter;
            canvas[cx, cy] = letter;
            canvas[cx + 1, cy] = letter;
            canvas[cx, cy + 1] = letter;
        }

        #endregion
    }
}
