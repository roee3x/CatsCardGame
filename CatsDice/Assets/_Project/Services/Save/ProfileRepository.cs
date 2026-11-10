using System;
using CatsDice.Meta;
using CatsDice.Meta.Profile;
using CatsDice.Meta.Save;
using CatsDice.Services.Abstractions;

namespace CatsDice.Services.Save
{
    /// <summary>
    /// The profile over a save slot. Loading tries the current save, then the last good one, then starts fresh; a save
    /// from a newer build is never overwritten, and a save that will not restore is kept aside for support.
    /// </summary>
    public sealed class ProfileRepository : IProfileRepository
    {
        #region Fields

        private readonly ISaveSlot<ProfileSave> _slot;
        private bool _blocked;

        #endregion

        #region Constructors

        /// <summary>Creates the repository.</summary>
        /// <param name="slot">Where the profile is kept.</param>
        public ProfileRepository(ISaveSlot<ProfileSave> slot)
        {
            _slot = slot ?? throw new ArgumentNullException(nameof(slot));
        }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public ProfileLoadResult Load(MetaContent content)
        {
            if (content is null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            _blocked = false;
            SlotReadResult<ProfileSave> read = _slot.Read();
            if (read.Status == SlotReadStatus.Missing)
            {
                return Fresh(content, ProfileLoadSource.Fresh, string.Empty);
            }

            return read.HasValue ? RestoreOrFallBack(read, content) : Fresh(content, ProfileLoadSource.ResetAfterCorruption, read.Detail);
        }

        /// <inheritdoc />
        public void Save(ProfileModel profile, DateTime utcNow)
        {
            if (profile is null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            if (_blocked)
            {
                throw new InvalidOperationException("The profile on disk was written by a newer build; this session does not save over it.");
            }

            _slot.Write(ProfileSaves.Capture(profile, utcNow));
        }

        #endregion

        #region Private Methods

        /// <summary>Restores the save that was read; when it will not restore, keeps it aside and tries the backup.</summary>
        private ProfileLoadResult RestoreOrFallBack(SlotReadResult<ProfileSave> read, MetaContent content)
        {
            ProfileSave save = read.Value!;
            if (IsNewer(save))
            {
                return Blocked(content, save);
            }

            ProfileModel? profile = TryRestore(save, content, out string detail);
            if (profile != null)
            {
                ProfileLoadSource source = read.Status == SlotReadStatus.Loaded ? ProfileLoadSource.Loaded : ProfileLoadSource.RecoveredFromBackup;
                return new ProfileLoadResult(profile, source, string.Empty);
            }

            if (read.Status == SlotReadStatus.Loaded)
            {
                _slot.Quarantine(SlotCopy.Current);
                return RestoreBackup(content, detail);
            }

            _slot.Quarantine(SlotCopy.Backup);
            return Fresh(content, ProfileLoadSource.ResetAfterCorruption, detail);
        }

        /// <summary>The current save did not restore; the backup is the last chance before a reset.</summary>
        private ProfileLoadResult RestoreBackup(MetaContent content, string currentDetail)
        {
            SlotReadResult<ProfileSave> backup = _slot.ReadBackup();
            if (!backup.HasValue)
            {
                return Fresh(content, ProfileLoadSource.ResetAfterCorruption, $"current: {currentDetail}; backup: {backup.Status}");
            }

            if (IsNewer(backup.Value!))
            {
                return Blocked(content, backup.Value!);
            }

            ProfileModel? profile = TryRestore(backup.Value!, content, out string backupDetail);
            if (profile != null)
            {
                return new ProfileLoadResult(profile, ProfileLoadSource.RecoveredFromBackup, currentDetail);
            }

            _slot.Quarantine(SlotCopy.Backup);
            return Fresh(content, ProfileLoadSource.ResetAfterCorruption, $"current: {currentDetail}; backup: {backupDetail}");
        }

        private ProfileLoadResult Blocked(MetaContent content, ProfileSave save)
        {
            _blocked = true;
            return Fresh(content, ProfileLoadSource.BlockedByNewerSave, $"saved by profile version {save.Version}; this build reads up to {ProfileModel.CurrentVersion}");
        }

        private static bool IsNewer(ProfileSave save) => save.Version > ProfileModel.CurrentVersion;

        private static ProfileModel? TryRestore(ProfileSave save, MetaContent content, out string detail)
        {
            try
            {
                detail = string.Empty;
                return ProfileSaves.Restore(save, content);
            }
            catch (SaveFormatException ex)
            {
                detail = ex.Message;
                return null;
            }
        }

        private static ProfileLoadResult Fresh(MetaContent content, ProfileLoadSource source, string detail) =>
            new ProfileLoadResult(new ProfileModel(content), source, detail);

        #endregion
    }
}
