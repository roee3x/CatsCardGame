namespace CatsDice.Core.Rules
{
    /// <summary>
    /// One of the five pads of the paw print that draws the player's lives. Each pad binds one Art;
    /// losing the pad loses the Art for the rest of the run. Mirrors the five fingers of the source game.
    /// </summary>
    public enum Pad
    {
        /// <summary>First toe pad.</summary>
        Toe1 = 0,

        /// <summary>Second toe pad.</summary>
        Toe2 = 1,

        /// <summary>Third toe pad.</summary>
        Toe3 = 2,

        /// <summary>Fourth toe pad.</summary>
        Toe4 = 3,

        /// <summary>The large central pad.</summary>
        BigPad = 4,
    }
}
