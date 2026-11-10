using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Plans
{
    /// <summary>A legal way to spend every Treat of a quest: Arts to buy and Treats per Deed.</summary>
    public sealed record Allocation
    {
        /// <summary>Creates an allocation.</summary>
        /// <param name="artsToBuy">The Arts to buy, in order.</param>
        /// <param name="pledges">Treats per Deed. Deeds without a pledge are absent.</param>
        public Allocation(IReadOnlyList<ArtId> artsToBuy, IReadOnlyDictionary<DeedId, int> pledges)
        {
            ArtsToBuy = artsToBuy ?? throw new ArgumentNullException(nameof(artsToBuy));
            Pledges = pledges ?? throw new ArgumentNullException(nameof(pledges));
        }

        /// <summary>The Arts to buy, in order.</summary>
        public IReadOnlyList<ArtId> ArtsToBuy { get; }

        /// <summary>Treats per Deed.</summary>
        public IReadOnlyDictionary<DeedId, int> Pledges { get; }

        /// <summary>The sum of all pledges.</summary>
        public int PledgedTotal => Pledges.Values.Sum();
    }
}
