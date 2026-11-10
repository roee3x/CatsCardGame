using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Events
{
    /// <summary>An Art bought this quest was returned.</summary>
    public sealed record ArtRefunded : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="art">The Art.</param>
        /// <param name="cost">Treats returned to the default Deed.</param>
        public ArtRefunded(ArtId art, int cost)
        {
            Art = art ?? throw new ArgumentNullException(nameof(art));
            Cost = cost;
        }

        /// <summary>The Art.</summary>
        public ArtId Art { get; }

        /// <summary>Treats returned.</summary>
        public int Cost { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
