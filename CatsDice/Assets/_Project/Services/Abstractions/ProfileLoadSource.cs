namespace CatsDice.Services.Abstractions
{
    /// <summary>Where a loaded profile came from.</summary>
    public enum ProfileLoadSource
    {
        /// <summary>Nothing was saved; a brand-new profile.</summary>
        Fresh,

        /// <summary>The current save.</summary>
        Loaded,

        /// <summary>The last good save, because the current one was missing or unusable.</summary>
        RecoveredFromBackup,

        /// <summary>Neither save was usable; a brand-new profile. The unusable file was kept aside for support.</summary>
        ResetAfterCorruption,

        /// <summary>The save was written by a newer build. A brand-new profile for this session only; nothing is saved over the newer file.</summary>
        BlockedByNewerSave,
    }
}
