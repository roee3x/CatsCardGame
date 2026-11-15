using System.Collections.Generic;
using System.Linq;

namespace CatsDice.Tools.Art.Sprites
{
    /// <summary>Every sprite the game draws, in the order the generator writes them.</summary>
    public static class StandardSprites
    {
        #region Properties

        /// <summary>Dice, frames, tiles, icons, props and cats.</summary>
        public static IReadOnlyList<PixelSprite> All =>
            DiceSprites.All
                .Concat(FrameSprites.All)
                .Concat(TileSprites.All)
                .Concat(IconSprites.All)
                .Concat(PropSprites.All)
                .Concat(CatSprites.All)
                .ToArray();

        #endregion

        #region Public Methods

        /// <summary>The sprite with a name, or null.</summary>
        /// <param name="name">The sprite name.</param>
        /// <returns>The sprite, or null when no sprite has that name.</returns>
        public static PixelSprite? Find(string name) => All.FirstOrDefault(sprite => sprite.Name == name);

        #endregion
    }
}
