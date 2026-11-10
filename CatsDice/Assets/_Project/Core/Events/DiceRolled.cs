using System;
using CatsDice.Core.State;

namespace CatsDice.Core.Events
{
    /// <summary>The dice landed. When a decision is awaited, the roll is pending and the player may reroll.</summary>
    public sealed record DiceRolled : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="roll">The dice.</param>
        /// <param name="stage">Opening roll or Mark hunt.</param>
        /// <param name="isReroll">Whether a reroll Art produced this roll.</param>
        /// <param name="awaitingDecision">Whether the engine now waits for accept-or-reroll.</param>
        public DiceRolled(DiceRoll roll, RollStage stage, bool isReroll, bool awaitingDecision)
        {
            Roll = roll ?? throw new ArgumentNullException(nameof(roll));
            Stage = stage;
            IsReroll = isReroll;
            AwaitingDecision = awaitingDecision;
        }

        /// <summary>The dice.</summary>
        public DiceRoll Roll { get; }

        /// <summary>Opening roll or Mark hunt.</summary>
        public RollStage Stage { get; }

        /// <summary>Whether a reroll Art produced this roll.</summary>
        public bool IsReroll { get; }

        /// <summary>Whether the engine now waits for accept-or-reroll.</summary>
        public bool AwaitingDecision { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
