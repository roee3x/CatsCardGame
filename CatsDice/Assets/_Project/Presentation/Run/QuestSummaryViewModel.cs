using System;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Presentation.Run
{
    /// <summary>What the quest summary shows once a quest is settled: the roll that decided it, what was collected, what the Baron took, what it cost.</summary>
    public sealed record QuestSummaryViewModel
    {
        /// <summary>The quest number, 0 before any quest.</summary>
        public int Quest { get; init; }

        /// <summary>How the quest ended, or null while it is open.</summary>
        public QuestOutcome? Outcome { get; init; }

        /// <summary>What the opening roll did, or null before it was read.</summary>
        public OpeningResult? Opening { get; init; }

        /// <summary>What the last roll of the Mark hunt did, or null when the opening roll decided the quest.</summary>
        public MarkRollResult? MarkRoll { get; init; }

        /// <summary>The total of the last roll read, 0 when none was.</summary>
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

        /// <summary>The room conquered by this quest, when it was a boss quest and was won.</summary>
        public RoomId? RoomConquered { get; init; }

        /// <summary>
        /// Rebuilds the summary from a run's state, for a run resumed mid-quest where this session played no events.
        /// The tribute and life-loss details only the events carry stay at their defaults.
        /// </summary>
        /// <param name="state">The run.</param>
        /// <returns>The summary as far as the state remembers it.</returns>
        public static QuestSummaryViewModel FromState(RunState state)
        {
            if (state is null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            bool won = state.LastOutcome == QuestOutcome.Won;
            bool settled = state.LastOutcome.HasValue;
            return new QuestSummaryViewModel
            {
                Quest = state.Quest,
                Outcome = state.LastOutcome,
                Opening = OpeningOf(state, settled, won),
                MarkRoll = settled && state.Mark.HasValue ? MarkRollOf(state, won) : (MarkRollResult?)null,
                Total = state.LastRoll?.Total ?? 0,
                Mark = state.Mark,
                WonByMark = won && state.Mark.HasValue,
                Winnings = state.LastWinnings,
                Carried = state.CarriedTreats,
                RoomConquered = won && state.IsBossQuest ? state.Room : null,
            };
        }

        private static MarkRollResult MarkRollOf(RunState state, bool won)
        {
            if (!won)
            {
                return MarkRollResult.SevenOut;
            }

            return state.LastRoll is null || state.LastRoll.Total == state.Mark ? MarkRollResult.Hit : MarkRollResult.DoublesHit;
        }

        private static OpeningResult? OpeningOf(RunState state, bool settled, bool won)
        {
            if (state.Mark.HasValue)
            {
                return OpeningResult.MarkSet;
            }

            if (!settled)
            {
                return null;
            }

            return won ? OpeningResult.Won : OpeningResult.Lost;
        }
    }
}
