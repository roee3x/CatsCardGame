using System;
using System.Collections.Generic;
using UnityEngine;

namespace CatsDice.Tools.Art
{
    /// <summary>
    /// The one palette every sprite is drawn with: a letter per color, <see cref="Transparent"/> for no pixel. Few colors,
    /// warm and saturated, so the sprites read as one set and an artist can retune the whole game in one place.
    /// </summary>
    public static class Palette
    {
        #region Constants

        /// <summary>No pixel.</summary>
        public const char Transparent = '.';

        /// <summary>The dark cocoa outline every sprite shares.</summary>
        public const char Outline = 'K';

        /// <summary>Cream white: dice, bubbles, highlights.</summary>
        public const char Cream = 'W';

        /// <summary>Cream in shadow.</summary>
        public const char CreamShade = 'w';

        /// <summary>Sir Pounce's orange fur.</summary>
        public const char Fur = 'O';

        /// <summary>Fur in shadow and the tabby stripes.</summary>
        public const char FurShade = 'o';

        /// <summary>Sir Pounce's belly and muzzle.</summary>
        public const char Belly = 'Y';

        /// <summary>Pink: noses, paw pads, inner ears, blush.</summary>
        public const char Pink = 'P';

        /// <summary>Pink in shadow.</summary>
        public const char PinkShade = 'p';

        /// <summary>Mint green: Sir Pounce's eyes and the Whisker Sense meter.</summary>
        public const char Mint = 'G';

        /// <summary>Mint in shadow.</summary>
        public const char MintShade = 'g';

        /// <summary>The Baron's slate fur and the secondary buttons.</summary>
        public const char Slate = 'B';

        /// <summary>Slate in shadow.</summary>
        public const char SlateShade = 'b';

        /// <summary>Slate in light: the Baron's chest, card frames.</summary>
        public const char SlateLight = 'L';

        /// <summary>Amber: primary buttons, banners, the full meter.</summary>
        public const char Amber = 'A';

        /// <summary>Amber in shadow.</summary>
        public const char AmberShade = 'a';

        /// <summary>Yellow: Treats, the crown, button highlights, the Baron's eyes.</summary>
        public const char Yellow = 'Z';

        /// <summary>Yellow in shadow.</summary>
        public const char YellowShade = 'z';

        /// <summary>The carpet red, also Sir Pounce's bandana.</summary>
        public const char Carpet = 'R';

        /// <summary>Carpet in shadow and its pattern.</summary>
        public const char CarpetShade = 'r';

        /// <summary>The wall cream and the panel fill.</summary>
        public const char Wall = 'C';

        /// <summary>The wallpaper pattern.</summary>
        public const char WallPattern = 'c';

        /// <summary>Wood: frames, the window, the door, the baseboard.</summary>
        public const char Wood = 'T';

        /// <summary>Wood in shadow.</summary>
        public const char WoodShade = 't';

        /// <summary>Sky through the window and the bath water.</summary>
        public const char Sky = 'S';

        /// <summary>Sky in shadow.</summary>
        public const char SkyShade = 's';

        /// <summary>Cardboard: the castle and the vet carrier.</summary>
        public const char Cardboard = 'D';

        /// <summary>Cardboard in shadow.</summary>
        public const char CardboardShade = 'd';

        /// <summary>Grey: lost pads, the Dragon, the kitchen pot.</summary>
        public const char Grey = 'E';

        /// <summary>Grey in shadow.</summary>
        public const char GreyShade = 'e';

        /// <summary>Purple: the Baron's armchair and the sofa.</summary>
        public const char Purple = 'U';

        /// <summary>Purple in shadow.</summary>
        public const char PurpleShade = 'u';

        /// <summary>Purple in light: the armchair cushion.</summary>
        public const char PurpleLight = 'Q';

        /// <summary>Leaf green: the garden, the cucumber.</summary>
        public const char Leaf = 'V';

        /// <summary>Leaf in shadow.</summary>
        public const char LeafShade = 'v';

        /// <summary>Navy: the bedroom blanket, deep shadows.</summary>
        public const char Navy = 'N';

        #endregion

        #region Fields

        private static readonly IReadOnlyDictionary<char, Color32> s_colors = new Dictionary<char, Color32>
        {
            [Outline] = Rgb(58, 42, 42),
            [Cream] = Rgb(251, 246, 238),
            [CreamShade] = Rgb(217, 210, 198),
            [Fur] = Rgb(242, 164, 68),
            [FurShade] = Rgb(201, 122, 44),
            [Belly] = Rgb(255, 231, 191),
            [Pink] = Rgb(242, 140, 163),
            [PinkShade] = Rgb(200, 92, 124),
            [Mint] = Rgb(126, 208, 164),
            [MintShade] = Rgb(63, 142, 99),
            [Slate] = Rgb(116, 132, 163),
            [SlateShade] = Rgb(77, 88, 118),
            [SlateLight] = Rgb(174, 182, 203),
            [Amber] = Rgb(244, 183, 59),
            [AmberShade] = Rgb(185, 124, 22),
            [Yellow] = Rgb(255, 217, 90),
            [YellowShade] = Rgb(201, 162, 39),
            [Carpet] = Rgb(198, 86, 86),
            [CarpetShade] = Rgb(142, 58, 58),
            [Wall] = Rgb(247, 232, 203),
            [WallPattern] = Rgb(233, 212, 172),
            [Wood] = Rgb(168, 110, 62),
            [WoodShade] = Rgb(111, 69, 37),
            [Sky] = Rgb(144, 210, 242),
            [SkyShade] = Rgb(92, 169, 218),
            [Cardboard] = Rgb(218, 169, 98),
            [CardboardShade] = Rgb(169, 121, 58),
            [Grey] = Rgb(142, 142, 154),
            [GreyShade] = Rgb(91, 91, 103),
            [Purple] = Rgb(142, 93, 166),
            [PurpleShade] = Rgb(96, 64, 122),
            [PurpleLight] = Rgb(180, 140, 200),
            [Leaf] = Rgb(92, 170, 74),
            [LeafShade] = Rgb(55, 114, 51),
            [Navy] = Rgb(46, 74, 122),
        };

        #endregion

        #region Properties

        /// <summary>Every letter that paints a color, without <see cref="Transparent"/>.</summary>
        public static IEnumerable<char> Letters => s_colors.Keys;

        #endregion

        #region Public Methods

        /// <summary>Whether a letter is a palette color or <see cref="Transparent"/>.</summary>
        /// <param name="letter">The letter.</param>
        /// <returns>True when a sprite may use it.</returns>
        public static bool Knows(char letter) => letter == Transparent || s_colors.ContainsKey(letter);

        /// <summary>The color of a letter; <see cref="Transparent"/> is fully clear.</summary>
        /// <param name="letter">The letter.</param>
        /// <returns>The color.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The palette does not know the letter.</exception>
        public static Color32 Of(char letter)
        {
            if (letter == Transparent)
            {
                return new Color32(0, 0, 0, 0);
            }

            return s_colors.TryGetValue(letter, out Color32 color)
                ? color
                : throw new ArgumentOutOfRangeException(nameof(letter), letter, "The palette does not know this letter.");
        }

        #endregion

        #region Private Methods

        private static Color32 Rgb(byte red, byte green, byte blue) => new Color32(red, green, blue, 255);

        #endregion
    }
}
