using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;

namespace CatsDice.Tools.Art.Sprites
{
    /// <summary>
    /// The small icons: paw pads for the lives, Whisker Sense notches, the Treat fish, one icon per room for the House strip
    /// and one per hazard for the boss banner.
    /// </summary>
    internal static class IconSprites
    {
        #region Constants

        /// <summary>Pixels across and down of the HUD icons (pads, notches, the Treat).</summary>
        public const int SmallSize = 12;

        /// <summary>Pixels across and down of a room icon.</summary>
        public const int RoomSize = 16;

        /// <summary>Pixels across and down of a hazard icon.</summary>
        public const int HazardSize = 24;

        /// <summary>The sprite name prefix of a room icon; the room id follows.</summary>
        public const string RoomPrefix = "room_";

        /// <summary>The sprite name prefix of a hazard icon; the hazard id follows.</summary>
        public const string HazardPrefix = "hazard_";

        #endregion

        #region Fields

        private static readonly string[] s_pad =
        {
            "............",
            "..PP....PP..",
            ".PPPP..PPPP.",
            ".PPPP..PPPP.",
            "..PP.PP.PP..",
            "....PPPP....",
            "...PPPPPP...",
            "..PPPPPPPP..",
            ".PPPPPPPPPP.",
            ".PPPPPPPPpp.",
            "..PPPPPPpp..",
            "...pppppp...",
        };

        private static readonly string[] s_notchFilled =
        {
            "............",
            ".....GG.....",
            "....GGGG....",
            "...GGGGGG...",
            "..GGGGGGGG..",
            ".GGGGGGGGGG.",
            ".GGGGGGGGgg.",
            "..GGGGGGgg..",
            "...GGGGgg...",
            "....GGgg....",
            ".....gg.....",
            "............",
        };

        private static readonly string[] s_notchEmpty =
        {
            "............",
            ".....gg.....",
            "....g..g....",
            "...g....g...",
            "..g......g..",
            ".g........g.",
            ".g........g.",
            "..g......g..",
            "...g....g...",
            "....g..g....",
            ".....gg.....",
            "............",
        };

        private static readonly string[] s_treat =
        {
            "............",
            "............",
            "...ZZZZ.....",
            "..ZZZZZZ..Z.",
            ".ZKZZZZZZZZ.",
            ".ZZZZZZZZZZ.",
            "..ZzzzZZ.zZ.",
            "...zzzz...z.",
            "............",
            "............",
            "............",
            "............",
        };

        private static readonly IReadOnlyDictionary<RoomId, Action<PixelCanvas>> s_rooms = new Dictionary<RoomId, Action<PixelCanvas>>
        {
            [StandardRooms.LivingRoom] = Sofa,
            [StandardRooms.Kitchen] = Pot,
            [StandardRooms.Hallway] = Door,
            [StandardRooms.Bedroom] = Bed,
            [StandardRooms.Garden] = Flower,
        };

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

        /// <summary>Every icon.</summary>
        public static IEnumerable<PixelSprite> All
        {
            get
            {
                yield return new PixelSprite("pad", s_pad);
                yield return new PixelSprite("pad_lost", Recolor(s_pad, (Palette.Pink, Palette.Grey), (Palette.PinkShade, Palette.GreyShade)));
                yield return new PixelSprite("notch_empty", s_notchEmpty);
                yield return new PixelSprite("notch_filled", s_notchFilled);
                yield return new PixelSprite("notch_full", Recolor(s_notchFilled, (Palette.Mint, Palette.Amber), (Palette.MintShade, Palette.AmberShade)));
                yield return new PixelSprite("treat", s_treat);
                foreach (KeyValuePair<RoomId, Action<PixelCanvas>> room in s_rooms)
                {
                    yield return Draw(RoomPrefix + room.Key.Value, RoomSize, room.Value);
                }

                foreach (KeyValuePair<HazardId, Action<PixelCanvas>> hazard in s_hazards)
                {
                    yield return Draw(HazardPrefix + hazard.Key.Value, HazardSize, hazard.Value);
                }
            }
        }

        #endregion

        #region Private Methods

        private static PixelSprite Draw(string name, int size, Action<PixelCanvas> draw)
        {
            var canvas = new PixelCanvas(size, size);
            draw(canvas);
            return new PixelSprite(name, canvas.Rows());
        }

        private static string[] Recolor(IReadOnlyList<string> rows, params (char From, char To)[] swaps) =>
            rows.Select(row => swaps.Aggregate(row, (text, swap) => text.Replace(swap.From, swap.To))).ToArray();

        /// <summary>The living room: a purple sofa.</summary>
        private static void Sofa(PixelCanvas c)
        {
            c.Rect(3, 2, 10, 4, Palette.Purple);
            c.Frame(3, 2, 10, 4, Palette.Outline);
            c.Rect(1, 5, 14, 8, Palette.Purple);
            c.Frame(1, 5, 14, 8, Palette.Outline);
            c.RoundCorners(1, 5, 14, 8, Palette.Outline);
            c.Rect(4, 8, 8, 2, Palette.PurpleLight);
            c.Rect(2, 13, 2, 2, Palette.WoodShade);
            c.Rect(12, 13, 2, 2, Palette.WoodShade);
        }

        /// <summary>The kitchen: a steaming pot.</summary>
        private static void Pot(PixelCanvas c)
        {
            c.Rect(3, 7, 10, 6, Palette.Grey);
            c.Rect(3, 11, 10, 2, Palette.GreyShade);
            c.Frame(3, 7, 10, 6, Palette.Outline);
            c.Rect(2, 5, 12, 2, Palette.Grey);
            c.Frame(2, 5, 12, 2, Palette.Outline);
            c.Rect(7, 3, 2, 2, Palette.Outline);
            c.Rect(0, 8, 3, 2, Palette.Outline);
            c.Rect(13, 8, 3, 2, Palette.Outline);
            c[5, 1] = Palette.Cream;
            c[6, 2] = Palette.Cream;
            c[9, 1] = Palette.Cream;
            c[10, 2] = Palette.Cream;
        }

        /// <summary>The hallway: a wooden door.</summary>
        private static void Door(PixelCanvas c)
        {
            c.Rect(3, 1, 10, 14, Palette.Wood);
            c.Frame(3, 1, 10, 14, Palette.Outline);
            c.Frame(5, 3, 6, 5, Palette.WoodShade);
            c.Rect(10, 9, 2, 2, Palette.Yellow);
            c.Rect(1, 15, 14, 1, Palette.Outline);
        }

        /// <summary>The bedroom: a bed with a navy blanket.</summary>
        private static void Bed(PixelCanvas c)
        {
            c.Rect(1, 2, 14, 5, Palette.Wood);
            c.Frame(1, 2, 14, 5, Palette.Outline);
            c.Rect(1, 6, 14, 6, Palette.Cream);
            c.Frame(1, 6, 14, 6, Palette.Outline);
            c.Rect(7, 7, 7, 4, Palette.Navy);
            c.Rect(7, 7, 7, 1, Palette.Sky);
            c.Rect(2, 7, 4, 3, Palette.Cream);
            c.Frame(2, 7, 4, 3, Palette.CreamShade);
            c.Rect(2, 12, 2, 3, Palette.WoodShade);
            c.Rect(12, 12, 2, 3, Palette.WoodShade);
        }

        /// <summary>The garden: a pink flower.</summary>
        private static void Flower(PixelCanvas c)
        {
            c.Rect(7, 8, 2, 7, Palette.Leaf);
            c.Ellipse(4, 11, 2, 1, Palette.Leaf);
            c.Ellipse(11, 12, 2, 1, Palette.LeafShade);
            c.Disc(8, 5, 4, Palette.Outline);
            c.Disc(8, 5, 3, Palette.Pink);
            c.Disc(8, 5, 1, Palette.Yellow);
        }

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
