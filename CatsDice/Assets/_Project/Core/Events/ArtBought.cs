using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Events
{
    /// <summary>An Art was bought.</summary>
    public sealed record ArtBought : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="art">The Art.</param>
        /// <param name="cost">Treats paid.</param>
        public ArtBought(ArtId art, int cost)
        {
            Art = art ?? throw new ArgumentNullException(nameof(art));
            Cost = cost;
        }

        /// <summary>The Art.</summary>
        public ArtId Art { get; }

        /// <summary>Treats paid.</summary>
        public int Cost { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
