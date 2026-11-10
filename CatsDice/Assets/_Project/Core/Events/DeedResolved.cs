using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Events
{
    /// <summary>A pledged Deed paid out or lost its stake.</summary>
    public sealed record DeedResolved : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="deed">The Deed.</param>
        /// <param name="stake">Treats pledged.</param>
        /// <param name="won">Whether the Deed paid.</param>
        /// <param name="bounty">Profit on top of the returned stake; 0 when lost.</param>
        /// <param name="doubled">Whether Zoomies doubled the bounty.</param>
        public DeedResolved(DeedId deed, int stake, bool won, int bounty, bool doubled)
        {
            Deed = deed ?? throw new ArgumentNullException(nameof(deed));
            Stake = stake;
            Won = won;
            Bounty = bounty;
            Doubled = doubled;
        }

        /// <summary>The Deed.</summary>
        public DeedId Deed { get; }

        /// <summary>Treats pledged.</summary>
        public int Stake { get; }

        /// <summary>Whether the Deed paid.</summary>
        public bool Won { get; }

        /// <summary>Profit on top of the returned stake; 0 when lost.</summary>
        public int Bounty { get; }

        /// <summary>Whether Zoomies doubled the bounty.</summary>
        public bool Doubled { get; }

        /// <summary>Treats collected: stake plus bounty when won, 0 when lost.</summary>
        public int Collected => Won ? Stake + Bounty : 0;

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
