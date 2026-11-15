using System.Collections.Generic;
using System.Linq;
using CatsDice.Tools.Art;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Art
{
    /// <summary>The drawing primitives the sprites are built from.</summary>
    [TestFixture]
    public sealed class PixelCanvasTests
    {
        [Test]
        public void New_IsTransparent_AndWritesOutsideAreIgnored()
        {
            var canvas = new PixelCanvas(4, 3);

            canvas[-1, 0] = Palette.Outline;
            canvas[4, 3] = Palette.Outline;

            Assert.That(canvas.Rows(), Is.EqualTo(new[] { "....", "....", "...." }));
            Assert.That(canvas[-1, 0], Is.EqualTo(Palette.Transparent));
        }

        [Test]
        public void Frame_DrawsAOnePixelOutline()
        {
            var canvas = new PixelCanvas(5, 4);

            canvas.Frame(0, 0, 5, 4, Palette.Outline);

            Assert.That(canvas.Rows(), Is.EqualTo(new[] { "KKKKK", "K...K", "K...K", "KKKKK" }));
        }

        [Test]
        public void RoundCorners_CutsEachCornerByTwoPixels()
        {
            var canvas = new PixelCanvas(6, 6);
            canvas.Fill(Palette.Cream);
            canvas.Frame(0, 0, 6, 6, Palette.Outline);

            canvas.RoundCorners(0, 0, 6, 6, Palette.Outline);

            Assert.That(canvas.Rows()[0], Is.EqualTo("..KK.."));
            Assert.That(canvas.Rows()[1], Is.EqualTo(".KWWK."));
            Assert.That(canvas.Rows()[5], Is.EqualTo("..KK.."));
        }

        [Test]
        public void Ellipse_IsSymmetric_AndDiscOfRadiusZeroIsOnePixel()
        {
            var canvas = new PixelCanvas(9, 7);

            canvas.Ellipse(4, 3, 3, 2, Palette.Fur);

            IReadOnlyList<string> rows = canvas.Rows();
            for (int y = 0; y < rows.Count; y++)
            {
                string reversed = new string(rows[y].Reverse().ToArray());
                Assert.That(rows[y], Is.EqualTo(reversed), $"row {y} should mirror");
                Assert.That(rows[y], Is.EqualTo(rows[rows.Count - 1 - y]), $"row {y} should mirror vertically");
            }

            Assert.That(rows[3], Is.EqualTo(".OOOOOOO."));
            Assert.That(rows[1], Is.EqualTo("..OOOOO.."), "measured to pixel centers, the ends are flat, not pointed");

            var dot = new PixelCanvas(3, 3);
            dot.Disc(1, 1, 0, Palette.Pink);
            Assert.That(dot.Rows(), Is.EqualTo(new[] { "...", ".P.", "..." }));
        }

        [Test]
        public void Blob_OutlinesTheFill()
        {
            var canvas = new PixelCanvas(7, 7);

            canvas.Blob(3, 3, 1, 1, Palette.Outline, Palette.Fur);

            Assert.That(canvas.Rows()[3], Is.EqualTo(".KOOOK."));
            Assert.That(canvas.Rows()[1], Is.EqualTo("..KKK.."));
        }

        [Test]
        public void Triangle_IncludesItsCorners()
        {
            var canvas = new PixelCanvas(8, 8);

            canvas.Triangle((0, 7), (7, 7), (3, 0), Palette.Slate);

            Assert.That(canvas[0, 7], Is.EqualTo(Palette.Slate));
            Assert.That(canvas[7, 7], Is.EqualTo(Palette.Slate));
            Assert.That(canvas[3, 0], Is.EqualTo(Palette.Slate));
            Assert.That(canvas[3, 4], Is.EqualTo(Palette.Slate), "inside");
            Assert.That(canvas[0, 0], Is.EqualTo(Palette.Transparent), "outside");
            Assert.That(canvas[7, 0], Is.EqualTo(Palette.Transparent), "outside");
        }

        [Test]
        public void Stroke_ConnectsThePoints()
        {
            var canvas = new PixelCanvas(12, 4);

            canvas.Stroke(new[] { (1, 1), (10, 2) }, 0, Palette.Mint);

            for (int x = 1; x <= 10; x++)
            {
                Assert.That(canvas[x, 1] == Palette.Mint || canvas[x, 2] == Palette.Mint, Is.True, $"column {x} should be on the stroke");
            }
        }

        [Test]
        public void Paste_SkipsTransparentLetters()
        {
            var canvas = new PixelCanvas(3, 2);
            canvas.Fill(Palette.Carpet);

            canvas.Paste(new[] { ".K", "K." }, 1, 0);

            Assert.That(canvas.Rows(), Is.EqualTo(new[] { "RRK", "RKR" }));
        }

        [Test]
        public void FlipHorizontal_MirrorsEveryRow()
        {
            var canvas = new PixelCanvas(4, 1);
            canvas.Paste(new[] { "KO.." }, 0, 0);

            canvas.FlipHorizontal();

            Assert.That(canvas.Rows(), Is.EqualTo(new[] { "..OK" }));
        }
    }
}
