using CatsDice.Tools.Content;

namespace CatsDice.Tools.Art
{
    /// <summary>Where the generated pixel art and the fonts live under <c>Assets</c>.</summary>
    public static class ArtPaths
    {
        #region Constants

        /// <summary>The art folder.</summary>
        public const string Root = ContentPaths.Root + "/Art";

        /// <summary>The generated sprites, one PNG per <see cref="PixelSprite"/>.</summary>
        public const string Sprites = Root + "/Sprites";

        /// <summary>The fonts and their licenses.</summary>
        public const string Fonts = Root + "/Fonts";

        /// <summary>The pixel font the whole UI uses: Silkscreen, SIL Open Font License 1.1 (the license file sits next to it).</summary>
        public const string PixelFont = Fonts + "/Silkscreen-Regular.ttf";

        #endregion

        #region Public Methods

        /// <summary>The PNG path of a sprite.</summary>
        /// <param name="name">The sprite name.</param>
        /// <returns>The asset path.</returns>
        public static string SpritePath(string name) => $"{Sprites}/{name}.png";

        #endregion
    }
}
