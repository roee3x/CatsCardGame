using System;

namespace CatsDice.Meta.Save
{
    /// <summary>The switches as saved. Pure data for the serializer.</summary>
    [Serializable]
    public sealed class SettingsSave
    {
        /// <summary>Sound effects and music.</summary>
        public bool Sound = true;

        /// <summary>Vibration.</summary>
        public bool Haptics = true;

        /// <summary>Pseudo-locale instead of English.</summary>
        public bool PseudoLocale;
    }
}
