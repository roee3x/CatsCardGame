using System;

namespace CatsDice.Meta.Save
{
    /// <summary>
    /// The engine options as saved. Mirrors <see cref="Core.State.RunOptions"/> field for field; a test checks that every
    /// option has a field here, so a new option cannot be dropped from saves by accident.
    /// </summary>
    [Serializable]
    public sealed class RunOptionsSave
    {
        /// <summary>Whether Borrow a Life may be offered.</summary>
        public bool AllowBorrowLife = true;

        /// <summary>Room ids conquered before the run, whose upgrades it plays with.</summary>
        public string[] ConqueredRooms = Array.Empty<string>();
    }
}
