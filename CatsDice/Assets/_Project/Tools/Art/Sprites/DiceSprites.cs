using System;
using System.Collections.Generic;
using System.Linq;

namespace CatsDice.Tools.Art.Sprites
{
    /// <summary>The six dice faces and a blank die: a cream rounded square with cocoa pips and a one-pixel drop shadow.</summary>
    internal static class DiceSprites
    {
        #region Constants

        /// <summary>Pixels across and down; 32 logical pixels is the smallest comfortable tap target on a phone.</summary>
        public const int Size = 32;

        /// <summary>The first face.</summary>
        public const int FirstFace = 1;

        /// <summary>The last face.</summary>
        public const int LastFace = 6;

        private const int Body = Size - 1;
        private const int Low = 8;
        private const int Mid = 15;
        private const int High = 22;
        private const int PipRadius = 2;
        private const int Inset = 2;

        #endregion

        #region Fields

        private static readonly IReadOnlyDictionary<int, (int X, int Y)[]> s_pips = new Dictionary<int, (int X, int Y)[]>
        {
            [1] = new[] { (Mid, Mid) },
            [2] = new[] { (High, Low), (Low, High) },
            [3] = new[] { (High, Low), (Mid, Mid), (Low, High) },
            [4] = new[] { (Low, Low), (High, Low), (Low, High), (High, High) },
            [5] = new[] { (Low, Low), (High, Low), (Mid, Mid), (Low, High), (High, High) },
            [6] = new[] { (Low, Low), (Low, Mid), (Low, High), (High, Low), (High, Mid), (High, High) },
        };

        #endregion

        #region Properties

        /// <summary>The blank die and the six faces.</summary>
        public static IEnumerable<PixelSprite> All =>
            new[] { Blank() }.Concat(Enumerable.Range(FirstFace, LastFace - FirstFace + 1).Select(Face));

        #endregion

        #region Public Methods

        /// <summary>A die showing a face.</summary>
        /// <param name="face">1 to 6.</param>
        /// <returns>The sprite <c>die_&lt;face&gt;</c>.</returns>
        public static PixelSprite Face(int face)
        {
            PixelCanvas canvas = Body32();
            foreach ((int x, int y) in PipCenters(face))
            {
                canvas.Disc(x, y, PipRadius, Palette.Outline);
            }

            return new PixelSprite($"die_{face}", canvas.Rows());
        }

        /// <summary>A die with no face up, shown before the first roll.</summary>
        /// <returns>The sprite <c>die_blank</c>.</returns>
        public static PixelSprite Blank() => new PixelSprite("die_blank", Body32().Rows());

        #endregion

        #region Internal Methods

        /// <summary>Where the pips of a face sit, for the tests.</summary>
        /// <param name="face">1 to 6.</param>
        /// <returns>The pip centers.</returns>
        internal static IReadOnlyList<(int X, int Y)> PipCenters(int face) =>
            s_pips.TryGetValue(face, out (int X, int Y)[] pips)
                ? pips
                : throw new ArgumentOutOfRangeException(nameof(face), face, "A die has faces 1 to 6.");

        #endregion

        #region Private Methods

        private static PixelCanvas Body32()
        {
            var canvas = new PixelCanvas(Size, Size);
            canvas.Rect(Inset, Body, Body - Inset + 1, 1, Palette.Outline);
            canvas.Rect(Body, Inset, 1, Body - Inset + 1, Palette.Outline);
            canvas.Rect(0, 0, Body, Body, Palette.Cream);
            canvas.Rect(1, Body - 3, Body - 2, 2, Palette.CreamShade);
            canvas.Rect(Body - 3, 1, 2, Body - 2, Palette.CreamShade);
            canvas.Frame(0, 0, Body, Body, Palette.Outline);
            canvas.RoundCorners(0, 0, Body, Body, Palette.Outline);
            canvas[Body - 1, Body - 1] = Palette.Transparent;
            return canvas;
        }

        #endregion
    }
}
