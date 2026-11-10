using System;
using CatsDice.Core.Time;
using CatsDice.Meta;
using CatsDice.Meta.Profile;
using CatsDice.Services.Abstractions;

namespace CatsDice.Presentation.App
{
    /// <summary>The one profile of this session: loaded once at boot, saved whenever something was booked, never saved over a newer build's file.</summary>
    public sealed class ProfileSession
    {
        #region Fields

        private readonly IProfileRepository _profiles;
        private readonly MetaContent _content;
        private readonly IClock _clock;
        private ProfileLoadResult? _loaded;

        #endregion

        #region Properties

        /// <summary>How the profile was obtained; null before <see cref="Load"/>.</summary>
        public ProfileLoadResult? LoadResult => _loaded;

        /// <summary>The profile. Throws before <see cref="Load"/>.</summary>
        public ProfileModel Profile => (_loaded ?? throw new InvalidOperationException("The profile is not loaded yet.")).Profile;

        /// <summary>True once <see cref="Load"/> ran.</summary>
        public bool IsLoaded => _loaded != null;

        #endregion

        #region Constructors

        /// <summary>Creates the session.</summary>
        /// <param name="profiles">Where profiles are kept.</param>
        /// <param name="content">The content the profile is restored against.</param>
        /// <param name="clock">The moment saves are stamped with.</param>
        public ProfileSession(IProfileRepository profiles, MetaContent content, IClock clock)
        {
            _profiles = profiles ?? throw new ArgumentNullException(nameof(profiles));
            _content = content ?? throw new ArgumentNullException(nameof(content));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        #endregion

        #region Public Methods

        /// <summary>Loads the profile from the repository; fresh when none is saved.</summary>
        /// <returns>The profile and where it came from.</returns>
        public ProfileLoadResult Load()
        {
            _loaded = _profiles.Load(_content);
            return _loaded;
        }

        /// <summary>Saves the profile now, unless the load was blocked by a newer build's save.</summary>
        /// <returns>True when a save was written.</returns>
        public bool Save()
        {
            ProfileLoadResult loaded = _loaded ?? throw new InvalidOperationException("The profile is not loaded yet.");
            if (!loaded.CanSave)
            {
                return false;
            }

            _profiles.Save(loaded.Profile, _clock.UtcNow);
            return true;
        }

        #endregion
    }
}
