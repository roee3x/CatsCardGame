namespace CatsDice.Core.Events
{
    /// <summary>The Baron was paid, in full or as far as the Treats went.</summary>
    public sealed record TributePaid : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="owed">Treats owed.</param>
        /// <param name="paid">Treats handed over.</param>
        /// <param name="carried">Treats kept for the next quest.</param>
        /// <param name="curiosityApplied">Whether Curiosity reduced the tribute.</param>
        public TributePaid(int owed, int paid, int carried, bool curiosityApplied)
        {
            Owed = owed;
            Paid = paid;
            Carried = carried;
            CuriosityApplied = curiosityApplied;
        }

        /// <summary>Treats owed.</summary>
        public int Owed { get; }

        /// <summary>Treats handed over.</summary>
        public int Paid { get; }

        /// <summary>Treats the player could not pay. A shortfall costs a life.</summary>
        public int Shortfall => Owed - Paid;

        /// <summary>Treats kept for the next quest.</summary>
        public int Carried { get; }

        /// <summary>Whether Curiosity reduced the tribute.</summary>
        public bool CuriosityApplied { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
