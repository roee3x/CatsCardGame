using System;

namespace CatsDice.Services.Abstractions
{
    /// <summary>What a slot read found.</summary>
    /// <typeparam name="T">The save DTO.</typeparam>
    public sealed record SlotReadResult<T>
        where T : class
    {
        private SlotReadResult(SlotReadStatus status, T? value, string detail)
        {
            Status = status;
            Value = value;
            Detail = detail ?? throw new ArgumentNullException(nameof(detail));
        }

        /// <summary>Nothing has been saved.</summary>
        public static SlotReadResult<T> Missing { get; } = new SlotReadResult<T>(SlotReadStatus.Missing, null, string.Empty);

        /// <summary>How the read went.</summary>
        public SlotReadStatus Status { get; }

        /// <summary>The save, when one was read.</summary>
        public T? Value { get; }

        /// <summary>Why nothing was read, when <see cref="Status"/> is <see cref="SlotReadStatus.Corrupt"/>; empty otherwise.</summary>
        public string Detail { get; }

        /// <summary>True when <see cref="Value"/> holds a save.</summary>
        public bool HasValue => Value != null;

        /// <summary>The current copy was read.</summary>
        /// <param name="value">The save.</param>
        /// <returns>The result.</returns>
        public static SlotReadResult<T> Loaded(T value) =>
            new SlotReadResult<T>(SlotReadStatus.Loaded, value ?? throw new ArgumentNullException(nameof(value)), string.Empty);

        /// <summary>The last good copy was read instead of the current one.</summary>
        /// <param name="value">The save.</param>
        /// <returns>The result.</returns>
        public static SlotReadResult<T> Recovered(T value) =>
            new SlotReadResult<T>(SlotReadStatus.RecoveredFromBackup, value ?? throw new ArgumentNullException(nameof(value)), string.Empty);

        /// <summary>Neither copy could be read.</summary>
        /// <param name="detail">Why, for the log and for support.</param>
        /// <returns>The result.</returns>
        public static SlotReadResult<T> Corrupt(string detail) => new SlotReadResult<T>(SlotReadStatus.Corrupt, null, detail);
    }
}
