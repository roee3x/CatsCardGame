using System;
using CatsDice.Meta.Profile;

namespace CatsDice.Services.Abstractions
{
    /// <summary>A loaded profile and how it was obtained, so the boot screen can say what happened when it was not the plain case.</summary>
    public sealed record ProfileLoadResult
    {
        /// <summary>Creates the result.</summary>
        /// <param name="profile">The profile to play with.</param>
        /// <param name="source">Where it came from.</param>
        /// <param name="detail">What went wrong, for the log; empty when nothing did.</param>
        public ProfileLoadResult(ProfileModel profile, ProfileLoadSource source, string detail)
        {
            Profile = profile ?? throw new ArgumentNullException(nameof(profile));
            Source = source;
            Detail = detail ?? throw new ArgumentNullException(nameof(detail));
        }

        /// <summary>The profile to play with.</summary>
        public ProfileModel Profile { get; }

        /// <summary>Where it came from.</summary>
        public ProfileLoadSource Source { get; }

        /// <summary>What went wrong, for the log; empty when nothing did.</summary>
        public string Detail { get; }

        /// <summary>False when saving would overwrite a save from a newer build; the session then plays without saving.</summary>
        public bool CanSave => Source != ProfileLoadSource.BlockedByNewerSave;
    }
}
