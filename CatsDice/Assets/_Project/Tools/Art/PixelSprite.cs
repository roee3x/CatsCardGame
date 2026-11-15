using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CatsDice.Tools.Art
{
    /// <summary>
    /// A sprite as rows of <see cref="Palette"/> letters, top row first, validated once. <see cref="PixelPainter"/> turns it
    /// into pixels; <see cref="ArtBootstrap"/> writes it as a PNG an artist can replace later.
    /// </summary>
    public sealed class PixelSprite
    {
        #region Fields

        private static readonly Regex s_name = new Regex("^[a-z][a-z0-9_]*$", RegexOptions.Compiled);

        #endregion

        #region Constructors

        /// <summary>A sprite drawn as a whole.</summary>
        /// <param name="name">The snake_case name, also the PNG file name.</param>
        /// <param name="rows">The rows of palette letters, all the same width.</param>
        public PixelSprite(string name, IReadOnlyList<string> rows)
            : this(name, rows, 0)
        {
        }

        /// <summary>A sprite, with a 9-slice border when it stretches as a frame.</summary>
        /// <param name="name">The snake_case name, also the PNG file name.</param>
        /// <param name="rows">The rows of palette letters, all the same width.</param>
        /// <param name="border">Pixels on each side that never stretch; 0 for a sprite drawn as a whole.</param>
        /// <exception cref="ArgumentException">The name is not snake_case, a row differs in width or uses a letter the palette does not know.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The border leaves no pixel to stretch.</exception>
        public PixelSprite(string name, IReadOnlyList<string> rows, int border)
        {
            if (name is null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            if (rows is null)
            {
                throw new ArgumentNullException(nameof(rows));
            }

            if (!s_name.IsMatch(name))
            {
                throw new ArgumentException($"'{name}' is not a snake_case sprite name.", nameof(name));
            }

            if (rows.Count == 0 || rows[0].Length == 0)
            {
                throw new ArgumentException($"Sprite '{name}' has no pixels.", nameof(rows));
            }

            int width = rows[0].Length;
            for (int y = 0; y < rows.Count; y++)
            {
                if (rows[y].Length != width)
                {
                    throw new ArgumentException($"Sprite '{name}' row {y} is {rows[y].Length} wide, not {width}.", nameof(rows));
                }

                foreach (char letter in rows[y])
                {
                    if (!Palette.Knows(letter))
                    {
                        throw new ArgumentException($"Sprite '{name}' uses '{letter}', which the palette does not know.", nameof(rows));
                    }
                }
            }

            if (border < 0 || border * 2 >= Math.Min(width, rows.Count))
            {
                throw new ArgumentOutOfRangeException(nameof(border), border, $"Sprite '{name}' cannot slice {border} pixels off each side.");
            }

            Name = name;
            Rows = rows.ToArray();
            Border = border;
        }

        #endregion

        #region Properties

        /// <summary>The snake_case name, also the PNG file name.</summary>
        public string Name { get; }

        /// <summary>The rows of palette letters, top row first.</summary>
        public IReadOnlyList<string> Rows { get; }

        /// <summary>Pixels across.</summary>
        public int Width => Rows[0].Length;

        /// <summary>Pixels down.</summary>
        public int Height => Rows.Count;

        /// <summary>Pixels on each side that never stretch; 0 for a sprite drawn as a whole.</summary>
        public int Border { get; }

        #endregion

        #region Public Methods

        /// <summary>The letter at a pixel, counted from the top-left corner.</summary>
        /// <param name="x">Pixels from the left.</param>
        /// <param name="y">Pixels from the top.</param>
        /// <returns>The palette letter.</returns>
        public char At(int x, int y) => Rows[y][x];

        #endregion

        #region Internal Methods

        /// <summary>Draws a sprite on a fresh transparent canvas.</summary>
        /// <param name="name">The sprite name.</param>
        /// <param name="width">Pixels across.</param>
        /// <param name="height">Pixels down.</param>
        /// <param name="draw">Paints the canvas.</param>
        /// <returns>The sprite, with no 9-slice border.</returns>
        internal static PixelSprite Draw(string name, int width, int height, Action<PixelCanvas> draw)
        {
            var canvas = new PixelCanvas(width, height);
            draw(canvas);
            return new PixelSprite(name, canvas.Rows());
        }

        #endregion
    }
}
