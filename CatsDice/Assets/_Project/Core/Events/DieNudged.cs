using System;
using CatsDice.Core.State;

namespace CatsDice.Core.Events
{
    /// <summary>Whisker Sense turned one pending die by one face. The meter is empty again; the new roll is read next or waits for a reroll Art.</summary>
    public sealed record DieNudged : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="dieIndex">The die turned, 0 or 1.</param>
        /// <param name="direction">+1 for one face up, -1 for one face down.</param>
        /// <param name="before">The roll before the nudge.</param>
        /// <param name="after">The roll after it.</param>
        /// <param name="notchesLeft">Notches of Whisker Sense still filled after the nudge; 0 unless a House upgrade keeps some.</param>
        public DieNudged(int dieIndex, int direction, DiceRoll before, DiceRoll after, int notchesLeft)
        {
            DieIndex = dieIndex;
            Direction = direction;
            Before = before ?? throw new ArgumentNullException(nameof(before));
            After = after ?? throw new ArgumentNullException(nameof(after));
            NotchesLeft = notchesLeft;
        }

        /// <summary>The die turned, 0 or 1.</summary>
        public int DieIndex { get; }

        /// <summary>+1 for one face up, -1 for one face down.</summary>
        public int Direction { get; }

        /// <summary>The roll before the nudge.</summary>
        public DiceRoll Before { get; }

        /// <summary>The roll after it.</summary>
        public DiceRoll After { get; }

        /// <summary>Notches of Whisker Sense still filled after the nudge; 0 unless a House upgrade keeps some.</summary>
        public int NotchesLeft { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
