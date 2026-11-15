using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;

namespace CatsDice.Tools.Art.Sprites
{
    /// <summary>One icon per room for the House strip, <see cref="IconSprites.RoomSize"/> pixels square, named <c>room_</c> plus the room id.</summary>
    internal static class RoomIconSprites
    {
        #region Fields

        private static readonly IReadOnlyDictionary<RoomId, Action<PixelCanvas>> s_rooms = new Dictionary<RoomId, Action<PixelCanvas>>
        {
            [StandardRooms.LivingRoom] = Sofa,
            [StandardRooms.Kitchen] = Pot,
            [StandardRooms.Hallway] = Door,
            [StandardRooms.Bedroom] = Bed,
            [StandardRooms.Garden] = Flower,
        };

        #endregion

        #region Properties

        /// <summary>Every icon, in the order defined here.</summary>
        public static IEnumerable<PixelSprite> All =>
            s_rooms.Select(entry => PixelSprite.Draw(IconSprites.RoomPrefix + entry.Key.Value, IconSprites.RoomSize, IconSprites.RoomSize, entry.Value));

        #endregion

        #region Private Methods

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

        #endregion
    }
}
