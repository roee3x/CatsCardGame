using System;
using System.Collections.Generic;
using System.Text;

namespace CatsDice.Tools.Art
{
    /// <summary>
    /// A grid of palette letters to draw a sprite on: rectangles, ellipses, triangles, strokes and pasted rows. Pixels
    /// outside the canvas are ignored, so shapes may hang over the edge. Procedural shapes keep the sprites symmetric and
    /// let a pose or a variant be a parameter instead of a second drawing.
    /// </summary>
    internal sealed class PixelCanvas
    {
        #region Fields

        private readonly char[,] _cells;

        #endregion

        #region Constructors

        /// <summary>A transparent canvas.</summary>
        /// <param name="width">Pixels across.</param>
        /// <param name="height">Pixels down.</param>
        public PixelCanvas(int width, int height)
        {
            if (width <= 0 || height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width), $"A canvas needs at least one pixel; {width}x{height} given.");
            }

            Width = width;
            Height = height;
            _cells = new char[height, width];
            Fill(Palette.Transparent);
        }

        #endregion

        #region Properties

        /// <summary>Pixels across.</summary>
        public int Width { get; }

        /// <summary>Pixels down.</summary>
        public int Height { get; }

        /// <summary>One pixel; reads outside the canvas are transparent and writes outside it are ignored.</summary>
        /// <param name="x">Pixels from the left.</param>
        /// <param name="y">Pixels from the top.</param>
        public char this[int x, int y]
        {
            get => Inside(x, y) ? _cells[y, x] : Palette.Transparent;
            set
            {
                if (Inside(x, y))
                {
                    _cells[y, x] = value;
                }
            }
        }

        #endregion

        #region Public Methods

        /// <summary>Paints every pixel.</summary>
        /// <param name="letter">The palette letter.</param>
        public void Fill(char letter) => Rect(0, 0, Width, Height, letter);

        /// <summary>A filled rectangle.</summary>
        /// <param name="x">Left edge.</param>
        /// <param name="y">Top edge.</param>
        /// <param name="width">Pixels across.</param>
        /// <param name="height">Pixels down.</param>
        /// <param name="letter">The palette letter.</param>
        public void Rect(int x, int y, int width, int height, char letter)
        {
            for (int yy = y; yy < y + height; yy++)
            {
                for (int xx = x; xx < x + width; xx++)
                {
                    this[xx, yy] = letter;
                }
            }
        }

        /// <summary>A one-pixel rectangle outline.</summary>
        /// <param name="x">Left edge.</param>
        /// <param name="y">Top edge.</param>
        /// <param name="width">Pixels across.</param>
        /// <param name="height">Pixels down.</param>
        /// <param name="letter">The palette letter.</param>
        public void Frame(int x, int y, int width, int height, char letter)
        {
            Rect(x, y, width, 1, letter);
            Rect(x, y + height - 1, width, 1, letter);
            Rect(x, y, 1, height, letter);
            Rect(x + width - 1, y, 1, height, letter);
        }

        /// <summary>
        /// Rounds the four corners of a framed rectangle by two pixels: the corner pixel and its two neighbours go
        /// transparent and the diagonal pixel takes the outline.
        /// </summary>
        /// <param name="x">Left edge.</param>
        /// <param name="y">Top edge.</param>
        /// <param name="width">Pixels across.</param>
        /// <param name="height">Pixels down.</param>
        /// <param name="outline">The outline letter.</param>
        public void RoundCorners(int x, int y, int width, int height, char outline)
        {
            RoundCorner(x, y, 1, 1, outline);
            RoundCorner(x + width - 1, y, -1, 1, outline);
            RoundCorner(x, y + height - 1, 1, -1, outline);
            RoundCorner(x + width - 1, y + height - 1, -1, -1, outline);
        }

        /// <summary>
        /// A filled ellipse, measured to pixel centers so it matches the classic midpoint circle (a radius of 10 has a
        /// seven-pixel flat top, not a point); a radius of 0 collapses that axis to one pixel.
        /// </summary>
        /// <param name="cx">Center, pixels from the left.</param>
        /// <param name="cy">Center, pixels from the top.</param>
        /// <param name="rx">Half width.</param>
        /// <param name="ry">Half height.</param>
        /// <param name="letter">The palette letter.</param>
        public void Ellipse(int cx, int cy, int rx, int ry, char letter)
        {
            long wide = 2L * rx + 1;
            long tall = 2L * ry + 1;
            long limit = wide * wide * tall * tall;
            for (int dy = -ry; dy <= ry; dy++)
            {
                for (int dx = -rx; dx <= rx; dx++)
                {
                    if (4L * dx * dx * tall * tall + 4L * dy * dy * wide * wide <= limit)
                    {
                        this[cx + dx, cy + dy] = letter;
                    }
                }
            }
        }

        /// <summary>A filled circle.</summary>
        /// <param name="cx">Center, pixels from the left.</param>
        /// <param name="cy">Center, pixels from the top.</param>
        /// <param name="radius">Half width.</param>
        /// <param name="letter">The palette letter.</param>
        public void Disc(int cx, int cy, int radius, char letter) => Ellipse(cx, cy, radius, radius, letter);

        /// <summary>A filled ellipse with a one-pixel outline around it.</summary>
        /// <param name="cx">Center, pixels from the left.</param>
        /// <param name="cy">Center, pixels from the top.</param>
        /// <param name="rx">Half width of the fill.</param>
        /// <param name="ry">Half height of the fill.</param>
        /// <param name="outline">The outline letter.</param>
        /// <param name="fill">The fill letter.</param>
        public void Blob(int cx, int cy, int rx, int ry, char outline, char fill)
        {
            Ellipse(cx, cy, rx + 1, ry + 1, outline);
            Ellipse(cx, cy, rx, ry, fill);
        }

        /// <summary>A one-pixel line.</summary>
        /// <param name="x0">Start, pixels from the left.</param>
        /// <param name="y0">Start, pixels from the top.</param>
        /// <param name="x1">End, pixels from the left.</param>
        /// <param name="y1">End, pixels from the top.</param>
        /// <param name="letter">The palette letter.</param>
        public void Line(int x0, int y0, int x1, int y1, char letter)
        {
            foreach ((int x, int y) in Walk(x0, y0, x1, y1))
            {
                this[x, y] = letter;
            }
        }

        /// <summary>A filled triangle.</summary>
        /// <param name="a">First corner.</param>
        /// <param name="b">Second corner.</param>
        /// <param name="c">Third corner.</param>
        /// <param name="letter">The palette letter.</param>
        public void Triangle((int X, int Y) a, (int X, int Y) b, (int X, int Y) c, char letter)
        {
            int minX = Math.Min(a.X, Math.Min(b.X, c.X));
            int maxX = Math.Max(a.X, Math.Max(b.X, c.X));
            int minY = Math.Min(a.Y, Math.Min(b.Y, c.Y));
            int maxY = Math.Max(a.Y, Math.Max(b.Y, c.Y));
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    long ab = Edge(a, b, x, y);
                    long bc = Edge(b, c, x, y);
                    long ca = Edge(c, a, x, y);
                    bool allNonNegative = ab >= 0 && bc >= 0 && ca >= 0;
                    bool allNonPositive = ab <= 0 && bc <= 0 && ca <= 0;
                    if (allNonNegative || allNonPositive)
                    {
                        this[x, y] = letter;
                    }
                }
            }
        }

        /// <summary>A thick line through points, drawn as discs along each segment: tails, hoses, cucumbers.</summary>
        /// <param name="points">The points in order.</param>
        /// <param name="radius">Half the thickness.</param>
        /// <param name="letter">The palette letter.</param>
        public void Stroke(IReadOnlyList<(int X, int Y)> points, int radius, char letter)
        {
            for (int i = 0; i < points.Count; i++)
            {
                Disc(points[i].X, points[i].Y, radius, letter);
                if (i + 1 < points.Count)
                {
                    foreach ((int x, int y) in Walk(points[i].X, points[i].Y, points[i + 1].X, points[i + 1].Y))
                    {
                        Disc(x, y, radius, letter);
                    }
                }
            }
        }

        /// <summary>Copies rows onto the canvas; transparent letters leave the canvas as it was.</summary>
        /// <param name="rows">The rows to paste.</param>
        /// <param name="x">Left edge on the canvas.</param>
        /// <param name="y">Top edge on the canvas.</param>
        public void Paste(IReadOnlyList<string> rows, int x, int y)
        {
            for (int yy = 0; yy < rows.Count; yy++)
            {
                for (int xx = 0; xx < rows[yy].Length; xx++)
                {
                    char letter = rows[yy][xx];
                    if (letter != Palette.Transparent)
                    {
                        this[x + xx, y + yy] = letter;
                    }
                }
            }
        }

        /// <summary>Mirrors the canvas left to right.</summary>
        public void FlipHorizontal()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width / 2; x++)
                {
                    char left = _cells[y, x];
                    _cells[y, x] = _cells[y, Width - 1 - x];
                    _cells[y, Width - 1 - x] = left;
                }
            }
        }

        /// <summary>The canvas as rows of letters, top row first.</summary>
        /// <returns>The rows.</returns>
        public IReadOnlyList<string> Rows()
        {
            var rows = new string[Height];
            var line = new StringBuilder(Width);
            for (int y = 0; y < Height; y++)
            {
                line.Clear();
                for (int x = 0; x < Width; x++)
                {
                    line.Append(_cells[y, x]);
                }

                rows[y] = line.ToString();
            }

            return rows;
        }

        #endregion

        #region Private Methods

        private static long Edge((int X, int Y) from, (int X, int Y) to, int x, int y) =>
            (long)(to.X - from.X) * (y - from.Y) - (long)(to.Y - from.Y) * (x - from.X);

        /// <summary>Bresenham's walk from one pixel to another, both included.</summary>
        private static IEnumerable<(int X, int Y)> Walk(int x0, int y0, int x1, int y1)
        {
            int dx = Math.Abs(x1 - x0);
            int dy = -Math.Abs(y1 - y0);
            int stepX = x0 < x1 ? 1 : -1;
            int stepY = y0 < y1 ? 1 : -1;
            int error = dx + dy;
            int x = x0;
            int y = y0;
            while (true)
            {
                yield return (x, y);
                if (x == x1 && y == y1)
                {
                    yield break;
                }

                int twice = 2 * error;
                if (twice >= dy)
                {
                    error += dy;
                    x += stepX;
                }

                if (twice <= dx)
                {
                    error += dx;
                    y += stepY;
                }
            }
        }

        private void RoundCorner(int x, int y, int towardsX, int towardsY, char outline)
        {
            this[x, y] = Palette.Transparent;
            this[x + towardsX, y] = Palette.Transparent;
            this[x, y + towardsY] = Palette.Transparent;
            this[x + towardsX, y + towardsY] = outline;
        }

        private bool Inside(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        #endregion
    }
}
