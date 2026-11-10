namespace CatsDice.Meta.Profile
{
    /// <summary>The player's switches. Immutable; change one with a <c>with</c> expression and hand it to <see cref="ProfileModel.UpdateSettings"/>.</summary>
    public sealed record ProfileSettings
    {
        /// <summary>Everything on, pseudo-localization off.</summary>
        public static ProfileSettings Default { get; } = new ProfileSettings();

        /// <summary>Sound effects and music.</summary>
        public bool Sound { get; init; } = true;

        /// <summary>Vibration on rolls and losses.</summary>
        public bool Haptics { get; init; } = true;

        /// <summary>Show the pseudo-locale instead of English, to catch hardcoded text in development builds.</summary>
        public bool PseudoLocale { get; init; }
    }
}
