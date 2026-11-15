using System;
using System.Collections.Generic;

namespace CatsDice.Tools.Art
{
    /// <summary>The scan-line arithmetic behind <see cref="PixelCanvas"/>: Bresenham's walk and the triangle edge function.</summary>
    internal static class Raster
    {
        #region Public Methods

        /// <summary>Bresenham's walk from one pixel to another, both included.</summary>
        /// <param name="x0">Start, pixels from the left.</param>
        /// <param name="y0">Start, pixels from the top.</param>
        /// <param name="x1">End, pixels from the left.</param>
        /// <param name="y1">End, pixels from the top.</param>
        /// <returns>Every pixel on the line, start first.</returns>
        public static IEnumerable<(int X, int Y)> Walk(int x0, int y0, int x1, int y1)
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

        /// <summary>The edge function of a triangle side against a pixel: zero on the side, one sign for each half-plane.</summary>
        /// <param name="from">The side's first corner.</param>
        /// <param name="to">The side's second corner.</param>
        /// <param name="x">Pixels from the left.</param>
        /// <param name="y">Pixels from the top.</param>
        /// <returns>Twice the signed area of the triangle the side makes with the pixel.</returns>
        public static long Edge((int X, int Y) from, (int X, int Y) to, int x, int y) =>
            (long)(to.X - from.X) * (y - from.Y) - (long)(to.Y - from.Y) * (x - from.X);

        #endregion
    }
}
