using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Events
{
    /// <summary>The pledges moved. Carries a snapshot so the presentation need not diff the state.</summary>
    public sealed record PledgesChanged : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="pledges">Treats per Deed after the change. Deeds without a pledge are absent.</param>
        public PledgesChanged(IReadOnlyDictionary<DeedId, int> pledges)
        {
            Pledges = pledges ?? throw new ArgumentNullException(nameof(pledges));
        }

        /// <summary>Treats per Deed after the change.</summary>
        public IReadOnlyDictionary<DeedId, int> Pledges { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
