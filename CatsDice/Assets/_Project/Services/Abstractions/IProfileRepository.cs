using System;
using CatsDice.Meta;
using CatsDice.Meta.Profile;

namespace CatsDice.Services.Abstractions
{
    /// <summary>Loads the one profile and saves it. The composition root loads once at boot; presenters save after every booking.</summary>
    public interface IProfileRepository
    {
        /// <summary>Loads the profile, or starts a fresh one when there is nothing usable to load.</summary>
        /// <param name="content">The content the profile lives on.</param>
        /// <returns>The profile and how it was obtained.</returns>
        ProfileLoadResult Load(MetaContent content);

        /// <summary>Saves the profile.</summary>
        /// <param name="profile">The profile.</param>
        /// <param name="utcNow">When.</param>
        /// <exception cref="InvalidOperationException">The last load was blocked by a newer save; see <see cref="ProfileLoadResult.CanSave"/>.</exception>
        void Save(ProfileModel profile, DateTime utcNow);
    }
}
