using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Events
{
    /// <summary>An owned Art left the paw.</summary>
    public sealed record ArtConsumed : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="art">The Art.</param>
        /// <param name="reason">Why it left.</param>
        public ArtConsumed(ArtId art, ArtConsumedReason reason)
        {
            Art = art ?? throw new ArgumentNullException(nameof(art));
            Reason = reason;
        }

        /// <summary>The Art.</summary>
        public ArtId Art { get; }

        /// <summary>Why it left.</summary>
        public ArtConsumedReason Reason { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
