using System;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Presentation.Run
{
    /// <summary>What a quest came to, for the panel between quests: gathered from the quest's events.</summary>
    public sealed record QuestSummaryViewModel
    {
        /// <summary>The quest number.</summary>
        public int Quest { get; init; }

        /// <summary>Won or lost; null when the quest is still open.</summary>
        public QuestOutcome? Outcome { get; init; }

        /// <summary>The quest was won by hitting the Mark.</summary>
        public bool WonByMark { get; init; }

        /// <summary>Bounty collected this quest.</summary>
        public int Winnings { get; init; }

        /// <summary>What the Baron asked for.</summary>
        public int TributeOwed { get; init; }

        /// <summary>What he got.</summary>
        public int TributePaid { get; init; }

        /// <summary>What was missing, when the tribute came up short.</summary>
        public int Shortfall => TributeOwed > TributePaid ? TributeOwed - TributePaid : 0;

        /// <summary>Treats carried into the next quest.</summary>
        public int Carried { get; init; }

        /// <summary>A life was lost this quest.</summary>
        public bool LifeLost { get; init; }

        /// <summary>The Art that went with the pad, if any.</summary>
        public ArtId? LostArt { get; init; }

        /// <summary>The misadventure that took the life, if any.</summary>
        public HazardId? Hazard { get; init; }

        /// <summary>
        /// The summary a resumed run rebuilds from its state: quest, outcome, winnings and carried Treats. The tribute and
        /// life lines live only in the events and stay empty.
        /// </summary>
        /// <param name="state">The run's state at its quest end.</param>
        /// <returns>The summary.</returns>
        public static QuestSummaryViewModel FromState(RunState state)
        {
            if (state is null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            return new QuestSummaryViewModel { Quest = state.Quest, Outcome = state.LastOutcome, Winnings = state.LastWinnings, Carried = state.CarriedTreats };
        }
    }
}
