using System;
using System.Collections.Generic;
using System.Linq;

namespace CatsDice.Tools.Art.Sprites
{
    /// <summary>Every sprite the game draws, in the order the generator writes them; drawn once and cached.</summary>
    public static class StandardSprites
    {
        #region Fields

        private static readonly Lazy<IReadOnlyList<PixelSprite>> s_all = new Lazy<IReadOnlyList<PixelSprite>>(() =>
            DiceSprites.All
                .Concat(FrameSprites.All)
                .Concat(TileSprites.All)
                .Concat(IconSprites.All)
                .Concat(PropSprites.All)
                .Concat(CatSprites.All)
                .ToArray());

        private static readonly Lazy<IReadOnlyDictionary<string, PixelSprite>> s_byName =
            new Lazy<IReadOnlyDictionary<string, PixelSprite>>(() => s_all.Value.ToDictionary(sprite => sprite.Name, StringComparer.Ordinal));

        #endregion

        #region Properties

        /// <summary>Dice, frames, tiles, icons, props and cats.</summary>
        public static IReadOnlyList<PixelSprite> All => s_all.Value;

        #endregion

        #region Public Methods

        /// <summary>The sprite with a name, or null.</summary>
        /// <param name="name">The sprite name.</param>
        /// <returns>The sprite, or null when no sprite has that name.</returns>
        public static PixelSprite? Find(string name) => s_byName.Value.TryGetValue(name, out PixelSprite sprite) ? sprite : null;

        #endregion
    }
}
