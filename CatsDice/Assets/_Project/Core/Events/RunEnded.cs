using System;
using CatsDice.Core.State;

namespace CatsDice.Core.Events
{
    /// <summary>The run is over.</summary>
    public sealed record RunEnded : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="summary">What the run amounted to.</param>
        public RunEnded(RunSummary summary)
        {
            Summary = summary ?? throw new ArgumentNullException(nameof(summary));
        }

        /// <summary>What the run amounted to.</summary>
        public RunSummary Summary { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
