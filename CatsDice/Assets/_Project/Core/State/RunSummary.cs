using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.State
{
    /// <summary>What a finished run amounts to: the score, the rank, and how it ended. Feeds leaderboards and the Codex.</summary>
    public sealed record RunSummary
    {
        /// <summary>Creates a summary.</summary>
        /// <param name="cat">The cat that ran.</param>
        /// <param name="seed">The seed the run was played on.</param>
        /// <param name="questReached">The highest quest number started. This is the score.</param>
        /// <param name="rank">The rank earned for that quest.</param>
        /// <param name="reason">Why the run ended.</param>
        public RunSummary(CatId cat, ulong seed, int questReached, RankId rank, RunEndReason reason)
        {
            Cat = cat ?? throw new ArgumentNullException(nameof(cat));
            Seed = seed;
            QuestReached = questReached;
            Rank = rank ?? throw new ArgumentNullException(nameof(rank));
            Reason = reason;
        }

        /// <summary>The cat that ran.</summary>
        public CatId Cat { get; }

        /// <summary>The seed the run was played on.</summary>
        public ulong Seed { get; }

        /// <summary>The highest quest number started. This is the score.</summary>
        public int QuestReached { get; }

        /// <summary>The rank earned.</summary>
        public RankId Rank { get; }

        /// <summary>Why the run ended.</summary>
        public RunEndReason Reason { get; }

        /// <summary>Lives lost over the run, including the last.</summary>
        public int LivesLost { get; init; }

        /// <summary>Treats left when the run ended.</summary>
        public int TreatsCarried { get; init; }

        /// <summary>Whether a life was borrowed during the run.</summary>
        public bool BorrowedLife { get; init; }
    }
}
