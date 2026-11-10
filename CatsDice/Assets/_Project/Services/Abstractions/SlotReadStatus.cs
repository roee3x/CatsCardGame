namespace CatsDice.Services.Abstractions
{
    /// <summary>How a slot read went.</summary>
    public enum SlotReadStatus
    {
        /// <summary>The current copy was read.</summary>
        Loaded,

        /// <summary>Nothing has been saved in this slot.</summary>
        Missing,

        /// <summary>The current copy was missing or unreadable and the last good copy was read instead.</summary>
        RecoveredFromBackup,

        /// <summary>Neither copy could be read; the detail says why.</summary>
        Corrupt,
    }
}
