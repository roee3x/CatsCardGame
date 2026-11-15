using System.Collections.Generic;

namespace CatsDice.Tools.Art.Sprites
{
    /// <summary>The living room's furniture: the window, the Baron's armchair and Sir Pounce's cardboard castle.</summary>
    internal static class PropSprites
    {
        #region Constants

        /// <summary>The window, pixels across.</summary>
        public const int WindowWidth = 48;

        /// <summary>The window, pixels down.</summary>
        public const int WindowHeight = 56;

        /// <summary>The armchair, pixels across.</summary>
        public const int ArmchairWidth = 64;

        /// <summary>The armchair, pixels down.</summary>
        public const int ArmchairHeight = 56;

        /// <summary>The castle, pixels across.</summary>
        public const int CastleWidth = 40;

        /// <summary>The castle, pixels down.</summary>
        public const int CastleHeight = 32;

        #endregion

        #region Properties

        /// <summary>Every prop.</summary>
        public static IEnumerable<PixelSprite> All => new[] { Window(), Armchair(), Castle() };

        #endregion

        #region Private Methods

        /// <summary>A wooden window on a sunny sky, with a sill.</summary>
        private static PixelSprite Window()
        {
            var c = new PixelCanvas(WindowWidth, WindowHeight);
            c.Rect(0, 0, 48, 50, Palette.Wood);
            c.Rect(4, 4, 40, 42, Palette.Sky);
            c.Rect(4, 36, 40, 10, Palette.SkyShade);
            c.Disc(34, 12, 3, Palette.Yellow);
            c.Ellipse(14, 16, 5, 2, Palette.Cream);
            c.Ellipse(19, 14, 4, 2, Palette.Cream);
            c.Ellipse(23, 16, 4, 2, Palette.Cream);
            c.Rect(23, 4, 2, 42, Palette.Wood);
            c.Rect(4, 24, 40, 2, Palette.Wood);
            c.Frame(3, 3, 42, 44, Palette.Outline);
            c.Rect(1, 47, 46, 2, Palette.WoodShade);
            c.Frame(0, 0, 48, 50, Palette.Outline);
            c.Rect(0, 50, 48, 6, Palette.Wood);
            c.Rect(1, 54, 46, 1, Palette.WoodShade);
            c.Frame(0, 50, 48, 6, Palette.Outline);
            return new PixelSprite("window", c.Rows());
        }

        /// <summary>The Baron's purple armchair, cushion lit, seen from the front.</summary>
        private static PixelSprite Armchair()
        {
            var c = new PixelCanvas(ArmchairWidth, ArmchairHeight);
            c.Rect(8, 0, 48, 36, Palette.Purple);
            c.Rect(10, 2, 44, 2, Palette.PurpleLight);
            c.Rect(10, 30, 44, 4, Palette.PurpleShade);
            c.Frame(8, 0, 48, 36, Palette.Outline);
            c.RoundCorners(8, 0, 48, 36, Palette.Outline);
            c.Rect(12, 46, 40, 5, Palette.PurpleShade);
            c.Frame(12, 46, 40, 5, Palette.Outline);
            c.Rect(12, 28, 40, 14, Palette.PurpleLight);
            c.Rect(14, 38, 36, 2, Palette.Purple);
            c.Frame(12, 28, 40, 14, Palette.Outline);
            c.RoundCorners(12, 28, 40, 14, Palette.Outline);
            Arm(c, 0);
            Arm(c, 50);
            c.Rect(4, 50, 6, 6, Palette.WoodShade);
            c.Frame(4, 50, 6, 6, Palette.Outline);
            c.Rect(54, 50, 6, 6, Palette.WoodShade);
            c.Frame(54, 50, 6, 6, Palette.Outline);
            return new PixelSprite("armchair", c.Rows());
        }

        /// <summary>Sir Pounce's castle: a cardboard box with crenellations, a dark doorway and a paper flag.</summary>
        private static PixelSprite Castle()
        {
            var c = new PixelCanvas(CastleWidth, CastleHeight);
            c.Rect(5, 0, 1, 9, Palette.Outline);
            c.Triangle((6, 0), (13, 2), (6, 4), Palette.Yellow);
            c.Rect(2, 9, 36, 23, Palette.Cardboard);
            c.Rect(34, 10, 3, 21, Palette.CardboardShade);
            c.Rect(3, 28, 34, 3, Palette.CardboardShade);
            c.Rect(2, 14, 36, 1, Palette.CardboardShade);
            c.Frame(2, 9, 36, 23, Palette.Outline);
            for (int x = 2; x <= 32; x += 6)
            {
                c.Rect(x, 6, 4, 4, Palette.Cardboard);
                c.Frame(x, 6, 4, 4, Palette.Outline);
            }

            c.Ellipse(20, 20, 4, 4, Palette.Outline);
            c.Rect(16, 20, 9, 12, Palette.Outline);
            c.Ellipse(20, 20, 3, 3, Palette.Navy);
            c.Rect(17, 20, 7, 11, Palette.Navy);
            return new PixelSprite("castle", c.Rows());
        }

        private static void Arm(PixelCanvas c, int x)
        {
            c.Rect(x, 20, 14, 30, Palette.Purple);
            c.Rect(x + 2, 22, 10, 2, Palette.PurpleLight);
            c.Rect(x + 2, 44, 10, 4, Palette.PurpleShade);
            c.Frame(x, 20, 14, 30, Palette.Outline);
            c.RoundCorners(x, 20, 14, 30, Palette.Outline);
        }

        #endregion
    }
}
