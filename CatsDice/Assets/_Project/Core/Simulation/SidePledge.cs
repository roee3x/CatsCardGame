using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Simulation
{
    /// <summary>A standing side pledge: so many Treats on a Deed whenever the quest hands out at least so many Treats.</summary>
    public sealed record SidePledge
    {
        /// <summary>Creates a side pledge.</summary>
        /// <param name="deed">The Deed, never the default one.</param>
        /// <param name="treats">Treats to hold on it, at least 1.</param>
        /// <param name="minTreats">The least Treats a quest must hand out before the pledge is placed.</param>
        public SidePledge(DeedId deed, int treats, int minTreats)
        {
            if (treats < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(treats), treats, "A side pledge holds at least one Treat.");
            }

            if (minTreats < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(minTreats), minTreats, "A quest hands out at least one Treat.");
            }

            Deed = deed ?? throw new ArgumentNullException(nameof(deed));
            Treats = treats;
            MinTreats = minTreats;
        }

        /// <summary>The Deed.</summary>
        public DeedId Deed { get; }

        /// <summary>Treats to hold on it.</summary>
        public int Treats { get; }

        /// <summary>The least Treats a quest must hand out before the pledge is placed.</summary>
        public int MinTreats { get; }
    }
}
