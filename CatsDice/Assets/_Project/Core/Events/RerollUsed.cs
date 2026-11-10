using System;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Events
{
    /// <summary>A reroll Art was spent on the pending roll. The new roll follows as a <see cref="DiceRolled"/>.</summary>
    public sealed record RerollUsed : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="art">The Art spent.</param>
        /// <param name="dieIndex">The die rerolled, or null when both were.</param>
        /// <param name="before">The roll that was replaced.</param>
        public RerollUsed(ArtId art, int? dieIndex, DiceRoll before)
        {
            Art = art ?? throw new ArgumentNullException(nameof(art));
            DieIndex = dieIndex;
            Before = before ?? throw new ArgumentNullException(nameof(before));
        }

        /// <summary>The Art spent.</summary>
        public ArtId Art { get; }

        /// <summary>The die rerolled, or null when both were.</summary>
        public int? DieIndex { get; }

        /// <summary>The roll that was replaced.</summary>
        public DiceRoll Before { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
