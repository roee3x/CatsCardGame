using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Meta.House
{
    /// <summary>
    /// The House across runs: every room the player has conquered, in the order first conquered. A conquered room's
    /// upgrade applies to every later run; see <see cref="Core.State.RunOptions.ConqueredRooms"/>.
    /// </summary>
    public sealed class HouseProgress
    {
        #region Fields

        private readonly List<RoomId> _conquered = new List<RoomId>();

        #endregion

        #region Properties

        /// <summary>The rooms conquered, in order of first conquest.</summary>
        public IReadOnlyList<RoomId> Conquered => _conquered;

        /// <summary>How many rooms have been conquered.</summary>
        public int Count => _conquered.Count;

        #endregion

        #region Constructors

        /// <summary>Creates a House with no room conquered.</summary>
        public HouseProgress()
        {
        }

        /// <summary>Restores the House from saved state; repeats are dropped.</summary>
        /// <param name="conquered">The rooms conquered, in order.</param>
        internal HouseProgress(IEnumerable<RoomId> conquered)
        {
            foreach (RoomId room in conquered ?? throw new ArgumentNullException(nameof(conquered)))
            {
                Record(room);
            }
        }

        #endregion

        #region Public Methods

        /// <summary>Whether a room is conquered, so its upgrade applies.</summary>
        /// <param name="room">The room.</param>
        /// <returns>True once a run won the room's boss quest.</returns>
        public bool Has(RoomId room) => _conquered.Contains(room);

        #endregion

        #region Internal Methods

        /// <summary>Records a room conquered. Only the profile calls this, when it books a run.</summary>
        /// <param name="room">The room.</param>
        /// <returns>True the first time; false when the room was already conquered.</returns>
        internal bool Record(RoomId room)
        {
            if (Has(room ?? throw new ArgumentNullException(nameof(room))))
            {
                return false;
            }

            _conquered.Add(room);
            return true;
        }

        #endregion
    }
}
