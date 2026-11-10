using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Events
{
    /// <summary>A new rank was earned by reaching a quest.</summary>
    public sealed record RankReached : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="rank">The rank earned.</param>
        /// <param name="quest">The quest that earned it.</param>
        public RankReached(RankId rank, int quest)
        {
            Rank = rank ?? throw new ArgumentNullException(nameof(rank));
            Quest = quest;
        }

        /// <summary>The rank earned.</summary>
        public RankId Rank { get; }

        /// <summary>The quest that earned it.</summary>
        public int Quest { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
