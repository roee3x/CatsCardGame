using System.Collections.Generic;

namespace CatsDice.Tools.Art.Sprites
{
    /// <summary>
    /// The 9-slice frames the UI stretches: an outlined rounded square with a two-pixel edge, a lit top-left and a shaded
    /// bottom-right. The border keeps the corners and edges crisp while the middle stretches.
    /// </summary>
    internal static class FrameSprites
    {
        #region Constants

        /// <summary>Pixels across and down.</summary>
        public const int Size = 24;

        /// <summary>Pixels on each side that never stretch.</summary>
        public const int Border = 8;

        private const int EdgeWidth = 3;

        #endregion

        #region Properties

        /// <summary>Every frame.</summary>
        public static IEnumerable<PixelSprite> All => new[]
        {
            Frame("panel", Palette.Wood, Palette.WoodShade, Palette.Wall, Palette.Cream),
            Frame("card", Palette.SlateLight, Palette.Slate, Palette.Cream, Palette.Cream),
            Frame("button_primary", Palette.Amber, Palette.AmberShade, Palette.Amber, Palette.Yellow),
            Frame("button_secondary", Palette.Slate, Palette.SlateShade, Palette.Slate, Palette.SlateLight),
            Frame("bubble", Palette.Cream, Palette.CreamShade, Palette.Cream, Palette.Cream),
        };

        #endregion

        #region Private Methods

        private static PixelSprite Frame(string name, char edge, char edgeShade, char fill, char highlight)
        {
            var canvas = new PixelCanvas(Size, Size);
            canvas.Fill(edge);
            canvas.Rect(0, Size - EdgeWidth, Size, EdgeWidth, edgeShade);
            canvas.Rect(Size - EdgeWidth, 0, EdgeWidth, Size, edgeShade);
            canvas.Rect(EdgeWidth, EdgeWidth, Size - 2 * EdgeWidth, Size - 2 * EdgeWidth, fill);
            canvas.Rect(EdgeWidth, EdgeWidth, Size - 2 * EdgeWidth, 1, highlight);
            canvas.Rect(EdgeWidth, EdgeWidth, 1, Size - 2 * EdgeWidth, highlight);
            canvas.Frame(0, 0, Size, Size, Palette.Outline);
            canvas.RoundCorners(0, 0, Size, Size, Palette.Outline);
            return new PixelSprite(name, canvas.Rows(), Border);
        }

        #endregion
    }
}
