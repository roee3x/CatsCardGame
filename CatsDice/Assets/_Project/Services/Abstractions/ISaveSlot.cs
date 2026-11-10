namespace CatsDice.Services.Abstractions
{
    /// <summary>
    /// One named place a save lives in, with a current copy and the last good copy before it. Reads and writes are
    /// synchronous: a save is a few kilobytes on local storage, and the caller decides where that work happens.
    /// </summary>
    /// <typeparam name="T">The save DTO.</typeparam>
    public interface ISaveSlot<T>
        where T : class
    {
        /// <summary>Reads the current copy, falling back to the last good copy when the current one is missing or unreadable.</summary>
        /// <returns>What was found.</returns>
        SlotReadResult<T> Read();

        /// <summary>Reads the last good copy only, for a caller that found the current copy readable but not usable.</summary>
        /// <returns>What was found; <see cref="SlotReadStatus.Loaded"/> when the backup is readable.</returns>
        SlotReadResult<T> ReadBackup();

        /// <summary>Writes a new current copy; the previous current copy becomes the last good one.</summary>
        /// <param name="value">The save.</param>
        void Write(T value);

        /// <summary>Removes both copies.</summary>
        void Clear();

        /// <summary>Keeps a copy of the current file aside for support, as the slot's corrupt copy, replacing an earlier one.</summary>
        void Quarantine();
    }
}
