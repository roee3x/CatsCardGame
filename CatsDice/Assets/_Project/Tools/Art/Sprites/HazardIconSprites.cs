using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;

namespace CatsDice.Tools.Art.Sprites
{
    /// <summary>One icon per hazard for the boss banner, <see cref="IconSprites.HazardSize"/> pixels square, named <c>hazard_</c> plus the hazard id.</summary>
    internal static class HazardIconSprites
    {
        #region Fields

        private static readonly IReadOnlyDictionary<HazardId, Action<PixelCanvas>> s_hazards = new Dictionary<HazardId, Action<PixelCanvas>>
        {
            [StandardHazards.Bath] = Bath,
            [StandardHazards.VetCarrier] = Carrier,
            [StandardHazards.TheDragon] = Vacuum,
            [StandardHazards.Cucumber] = Cucumber,
            [StandardHazards.ConeOfShame] = Cone,
        };

        #endregion

        #region Properties

        /// <summary>Every icon, in the order defined here.</summary>
        public static IEnumerable<PixelSprite> All =>
            s_hazards.Select(entry => PixelSprite.Draw(IconSprites.HazardPrefix + entry.Key.Value, IconSprites.HazardSize, IconSprites.HazardSize, entry.Value));

        #endregion

        #region Private Methods

        /// <summary>The bath: a tub of water on four feet, a tap above.</summary>
        private static void Bath(PixelCanvas c)
        {
            c.Rect(19, 3, 2, 7, Palette.Grey);
            c.Rect(15, 3, 6, 2, Palette.Grey);
            c[15, 5] = Palette.Grey;
            c.Disc(8, 6, 1, Palette.Cream);
            c.Disc(12, 4, 1, Palette.Cream);
            c.Rect(1, 9, 22, 10, Palette.Cream);
            c.Rect(3, 10, 18, 4, Palette.Sky);
            c.Rect(3, 13, 18, 1, Palette.SkyShade);
            c.Rect(3, 16, 18, 2, Palette.CreamShade);
            c.Frame(1, 9, 22, 10, Palette.Outline);
            c.RoundCorners(1, 9, 22, 10, Palette.Outline);
            c.Rect(4, 19, 3, 3, Palette.Outline);
            c.Rect(17, 19, 3, 3, Palette.Outline);
        }

        /// <summary>The vet carrier: a cardboard box with a barred door and two eyes inside.</summary>
        private static void Carrier(PixelCanvas c)
        {
            c.Frame(8, 2, 8, 6, Palette.Outline);
            c.Rect(1, 7, 22, 15, Palette.Cardboard);
            c.Rect(1, 19, 22, 3, Palette.CardboardShade);
            c.Frame(1, 7, 22, 15, Palette.Outline);
            c.RoundCorners(1, 7, 22, 15, Palette.Outline);
            c.Rect(4, 10, 16, 9, Palette.Navy);
            for (int x = 6; x <= 18; x += 3)
            {
                c.Rect(x, 10, 1, 9, Palette.Outline);
            }

            c[10, 14] = Palette.Yellow;
            c[14, 14] = Palette.Yellow;
        }

        /// <summary>The Dragon: a vacuum cleaner with a red eye and a raised hose.</summary>
        private static void Vacuum(PixelCanvas c)
        {
            var hose = new (int X, int Y)[] { (20, 11), (21, 7), (18, 4), (13, 3) };
            c.Stroke(hose, 1, Palette.Outline);
            c.Stroke(hose, 0, Palette.Grey);
            c.Rect(9, 1, 5, 4, Palette.Outline);
            c.Rect(10, 2, 3, 2, Palette.GreyShade);
            c.Rect(2, 11, 20, 9, Palette.Grey);
            c.Rect(2, 17, 20, 3, Palette.GreyShade);
            c.Frame(2, 11, 20, 9, Palette.Outline);
            c.RoundCorners(2, 11, 20, 9, Palette.Outline);
            c.Disc(6, 20, 2, Palette.Outline);
            c.Disc(18, 20, 2, Palette.Outline);
            c[6, 20] = Palette.GreyShade;
            c[18, 20] = Palette.GreyShade;
            c.Rect(5, 13, 4, 2, Palette.Carpet);
            c[5, 13] = Palette.Yellow;
            c.Rect(11, 13, 6, 1, Palette.GreyShade);
            c.Rect(11, 15, 6, 1, Palette.GreyShade);
        }

        /// <summary>The cucumber: a green diagonal with bumps.</summary>
        private static void Cucumber(PixelCanvas c)
        {
            var body = new (int X, int Y)[] { (5, 18), (12, 12), (19, 6) };
            c.Stroke(body, 4, Palette.Outline);
            c.Stroke(body, 3, Palette.Leaf);
            c[8, 16] = Palette.LeafShade;
            c[11, 13] = Palette.LeafShade;
            c[14, 10] = Palette.LeafShade;
            c[17, 7] = Palette.LeafShade;
            c.Disc(20, 5, 1, Palette.LeafShade);
        }

        /// <summary>The Cone of Shame: a cream cone, narrow at the neck.</summary>
        private static void Cone(PixelCanvas c)
        {
            for (int y = 3; y <= 18; y++)
            {
                int half = 2 + (y - 3) * 8 / 15;
                c.Rect(12 - half, y, 2 * half + 1, 1, Palette.Cream);
                c[12 + half - 1, y] = Palette.CreamShade;
                c[12 - half, y] = Palette.Outline;
                c[12 + half, y] = Palette.Outline;
            }

            c.Rect(10, 2, 5, 1, Palette.Outline);
            c.Ellipse(12, 19, 10, 2, Palette.Outline);
            c.Ellipse(12, 19, 9, 1, Palette.CreamShade);
        }

        #endregion
    }
}
