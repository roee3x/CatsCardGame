using System;
using System.Collections.Generic;
using CatsDice.Meta.Profile;

namespace CatsDice.Meta.Save
{
    /// <summary>
    /// Brings an older <see cref="ProfileSave"/> up to <see cref="ProfileModel.CurrentVersion"/>, one step per version.
    /// A new version adds one entry to the step table; a save from a newer build is refused rather than guessed at.
    /// </summary>
    public static class ProfileMigrations
    {
        #region Fields

        /// <summary>The step that upgrades a save from the key version to the next one.</summary>
        private static readonly IReadOnlyDictionary<int, Action<ProfileSave>> s_steps = new Dictionary<int, Action<ProfileSave>>
        {
            [0] = UpgradeFromUnversioned,
            [1] = AddTheHouse,
        };

        #endregion

        #region Public Methods

        /// <summary>Upgrades a save in place to the current version.</summary>
        /// <param name="save">The save as read.</param>
        /// <returns>The same save, now at the current version.</returns>
        /// <exception cref="SaveFormatException">The save is from a newer build, or no step leads from its version.</exception>
        public static ProfileSave Upgrade(ProfileSave save)
        {
            if (save is null)
            {
                throw new ArgumentNullException(nameof(save));
            }

            if (save.Version > ProfileModel.CurrentVersion)
            {
                throw new SaveFormatException($"The profile was saved by a newer build (version {save.Version}; this build reads up to {ProfileModel.CurrentVersion}).");
            }

            while (save.Version < ProfileModel.CurrentVersion)
            {
                if (!s_steps.TryGetValue(save.Version, out Action<ProfileSave> step))
                {
                    throw new SaveFormatException($"No migration leads from profile version {save.Version}.");
                }

                step(save);
            }

            return save;
        }

        #endregion

        #region Private Methods

        /// <summary>Version 0 is a save written before the version field existed; its shape is version 1's.</summary>
        private static void UpgradeFromUnversioned(ProfileSave save) => save.Version = 1;

        /// <summary>Version 2 adds the House; a version 1 profile has conquered nothing.</summary>
        private static void AddTheHouse(ProfileSave save)
        {
            save.House ??= Array.Empty<string>();
            save.Version = 2;
        }

        #endregion
    }
}
