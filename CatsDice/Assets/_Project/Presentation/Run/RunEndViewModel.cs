using System;
using CatsDice.Core.State;
using CatsDice.Meta.Profile;

namespace CatsDice.Presentation.Run
{
    /// <summary>What the Run End screen shows: how the run ended and what the profile made of it.</summary>
    public sealed class RunEndViewModel
    {
        /// <summary>Creates the model.</summary>
        /// <param name="summary">The engine's summary of the run.</param>
        /// <param name="completion">What the profile booked.</param>
        /// <param name="bestQuest">The profile's best quest after booking.</param>
        /// <param name="isRankedDaily">The run was the day's ranked attempt.</param>
        public RunEndViewModel(RunSummary summary, RunCompletion completion, int bestQuest, bool isRankedDaily)
        {
            Summary = summary ?? throw new ArgumentNullException(nameof(summary));
            Completion = completion ?? throw new ArgumentNullException(nameof(completion));
            BestQuest = bestQuest;
            IsRankedDaily = isRankedDaily;
        }

        /// <summary>The engine's summary of the run.</summary>
        public RunSummary Summary { get; }

        /// <summary>What the profile booked: Yarn, codex entries, bests.</summary>
        public RunCompletion Completion { get; }

        /// <summary>The profile's best quest after booking.</summary>
        public int BestQuest { get; }

        /// <summary>The run was the day's ranked attempt.</summary>
        public bool IsRankedDaily { get; }
    }
}
