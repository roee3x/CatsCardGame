using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;

namespace CatsDice.Core.State
{
    /// <summary>
    /// Per-run switches that come from outside the rules: the mode the run was started in and the House the player
    /// brings to it. Saved with the run, so a replay plays with the same upgrades even after the profile has grown.
    /// </summary>
    public sealed record RunOptions
    {
        #region Fields

        private readonly IReadOnlyList<RoomId> _conqueredRooms = Array.Empty<RoomId>();

        #endregion

        #region Properties

        /// <summary>The options of a free run: borrowing a life is allowed once, no room conquered.</summary>
        public static RunOptions Default { get; } = new RunOptions();

        /// <summary>The options of a ranked daily run: no borrowed life, so every player faces the same dice; the House still applies.</summary>
        public static RunOptions Ranked { get; } = new RunOptions { AllowBorrowLife = false };

        /// <summary>Whether the player may borrow a life once when the last one is at stake.</summary>
        public bool AllowBorrowLife { get; init; } = true;

        /// <summary>
        /// The rooms of the House conquered before this run, whose upgrades apply in every room of it. Kept distinct and in
        /// key order, so two option sets naming the same rooms are equal however they were listed. The ranked daily carries
        /// them too: only the seed and the cat are fixed.
        /// </summary>
        /// <exception cref="ArgumentNullException">The list is null.</exception>
        public IReadOnlyList<RoomId> ConqueredRooms
        {
            get => _conqueredRooms;
            init => _conqueredRooms = (value ?? throw new ArgumentNullException(nameof(ConqueredRooms)))
                .Distinct()
                .OrderBy(room => room.Value, StringComparer.Ordinal)
                .ToArray();
        }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public bool Equals(RunOptions? other) =>
            other is not null
            && AllowBorrowLife == other.AllowBorrowLife
            && ConqueredRooms.SequenceEqual(other.ConqueredRooms);

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = AllowBorrowLife.GetHashCode();
                foreach (RoomId room in ConqueredRooms)
                {
                    hash = (hash * 397) ^ room.GetHashCode();
                }

                return hash;
            }
        }

        #endregion
    }
}
