using System.Collections.Generic;
using System.Linq;

namespace CatsDice.Tools.Art.Sprites
{
    /// <summary>
    /// The small icons: paw pads for the lives, Whisker Sense notches and the Treat fish drawn here as rows, plus the room
    /// icons (<see cref="RoomIconSprites"/>) and the hazard icons (<see cref="HazardIconSprites"/>) with their sizes and
    /// name prefixes.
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

        #endregion

        #region Properties

        /// <summary>The HUD icons, then the room icons, then the hazard icons.</summary>
        public static IEnumerable<PixelSprite> All => Hud.Concat(RoomIconSprites.All).Concat(HazardIconSprites.All);

        /// <summary>The pads, the notches and the Treat: hand-drawn rows, two of them recolored.</summary>
        private static IEnumerable<PixelSprite> Hud
        {
            get
            {
                yield return new PixelSprite("pad", s_pad);
                yield return new PixelSprite("pad_lost", Recolor(s_pad, (Palette.Pink, Palette.Grey), (Palette.PinkShade, Palette.GreyShade)));
                yield return new PixelSprite("notch_empty", s_notchEmpty);
                yield return new PixelSprite("notch_filled", s_notchFilled);
                yield return new PixelSprite("notch_full", Recolor(s_notchFilled, (Palette.Mint, Palette.Amber), (Palette.MintShade, Palette.AmberShade)));
                yield return new PixelSprite("treat", s_treat);
            }
        }

        #endregion

        #region Private Methods

        private static string[] Recolor(IReadOnlyList<string> rows, params (char From, char To)[] swaps) =>
            rows.Select(row => swaps.Aggregate(row, (text, swap) => text.Replace(swap.From, swap.To))).ToArray();

        #endregion
    }
}
