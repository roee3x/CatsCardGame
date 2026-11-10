namespace CatsDice.Core.Events
{
    /// <summary>A quest began: the loan is taken and every Treat sits on the default Deed.</summary>
    public sealed record QuestStarted : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="quest">The quest number.</param>
        /// <param name="loan">Treats borrowed from the Baron.</param>
        /// <param name="carriedTreats">Treats carried over from the last quest.</param>
        public QuestStarted(int quest, int loan, int carriedTreats)
        {
            Quest = quest;
            Loan = loan;
            CarriedTreats = carriedTreats;
        }

        /// <summary>The quest number.</summary>
        public int Quest { get; }

        /// <summary>Treats borrowed from the Baron.</summary>
        public int Loan { get; }

        /// <summary>Treats carried over from the last quest.</summary>
        public int CarriedTreats { get; }

        /// <summary>Treats at hand.</summary>
        public int Treats => Loan + CarriedTreats;

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
