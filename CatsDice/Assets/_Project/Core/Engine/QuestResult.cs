using System;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine
{
    /// <summary>How a quest ended, in the terms the Deed triggers care about.</summary>
    internal sealed record QuestResult
    {
        public QuestResult(QuestOutcome outcome, bool wonByMark, DiceRoll openingRoll)
        {
            Outcome = outcome;
            WonByMark = wonByMark;
            OpeningRoll = openingRoll ?? throw new ArgumentNullException(nameof(openingRoll));
        }

        public QuestOutcome Outcome { get; }

        public bool WonByMark { get; }

        public DiceRoll OpeningRoll { get; }
    }
}
