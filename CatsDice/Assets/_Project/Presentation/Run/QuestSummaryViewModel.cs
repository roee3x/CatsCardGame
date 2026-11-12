using System;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Presentation.Run
{
    /// <summary>What the quest summary shows once a quest is settled: how it ended, what was collected, what the Baron took, what it cost.</summary>
    public sealed record QuestSummaryViewModel
    {
        /// <summary>The quest number.</summary>
        public int Quest { get; init; }

        /// <summary>How the quest ended, or null while it is open.</summary>
        public QuestOutcome? Outcome { get; init; }

        /// <summary>The roll that decided it, or null when unknown.</summary>
        public QuestCause? Cause { get; init; }

        /// <summary>The total of the deciding roll, 0 when unknown.</summary>
        public int Total { get; init; }

        /// <summary>The Mark that was hunted, or null when the opening roll decided the quest.</summary>
        public int? Mark { get; init; }

        /// <summary>Whether the quest was won by hitting the Mark.</summary>
        public bool WonByMark { get; init; }

        /// <summary>Treats collected from the Deeds.</summary>
        public int Winnings { get; init; }

        /// <summary>Treats the Baron asked for.</summary>
        public int TributeOwed { get; init; }

        /// <summary>Treats the Baron got.</summary>
        public int TributePaid { get; init; }

        /// <summary>Treats the Baron did not get.</summary>
        public int Shortfall => TributeOwed > TributePaid ? TributeOwed - TributePaid : 0;

        /// <summary>Treats carried into the next quest.</summary>
        public int Carried { get; init; }

        /// <summary>Whether a life was lost settling the quest.</summary>
        public bool LifeLost { get; init; }

        /// <summary>The Art that went with the lost pad, if any.</summary>
        public ArtId? LostArt { get; init; }

        /// <summary>The hazard that took the life, if any.</summary>
        public HazardId? Hazard { get; init; }

        /// <summary>Rebuilds the summary from a run's state, for a run resumed at its quest end where no events were played.</summary>
        /// <param name="state">The run.</param>
        /// <returns>The summary, without the tribute and life-loss details the events would have carried.</returns>
        public static QuestSummaryViewModel FromState(RunState state)
        {
            if (state is null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            return new QuestSummaryViewModel
            {
                Quest = state.Quest,
                Outcome = state.LastOutcome,
                Cause = CauseOf(state),
                Total = state.LastRoll?.Total ?? 0,
                Mark = state.Mark,
                WonByMark = state.LastOutcome == QuestOutcome.Won && state.Mark.HasValue,
                Winnings = state.LastWinnings,
                Carried = state.CarriedTreats,
            };
        }

        private static QuestCause? CauseOf(RunState state)
        {
            if (state.LastOutcome is null)
            {
                return null;
            }

            bool won = state.LastOutcome == QuestOutcome.Won;
            if (state.Mark.HasValue)
            {
                return won ? QuestCause.MarkHit : QuestCause.SevenOut;
            }

            return won ? QuestCause.OpeningWon : QuestCause.OpeningLost;
        }
    }
}
