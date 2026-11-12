using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Simulation
{
    /// <summary>
    /// What a <see cref="ScriptedStrategy"/> does each quest, in order: apply a Quick Plan, place side pledges, buy
    /// Arts from surplus, then roll. Rerolls and pad choices follow fixed policies.
    /// </summary>
    public sealed record StrategyScript
    {
        /// <summary>The Quick Plan applied once at the start of every quest, or null for none.</summary>
        public PlanId? Plan { get; init; }

        /// <summary>Treats moved from Charge! to other Deeds, in order, when the quest's Treats allow it.</summary>
        public IReadOnlyList<SidePledge> SidePledges { get; init; } = Array.Empty<SidePledge>();

        /// <summary>
        /// Arts to buy, in order, only while Charge! keeps at least the loan after the purchase, so a won quest still
        /// covers the tribute. Arts bought from the loan itself cost a life on a won quest.
        /// </summary>
        public IReadOnlyList<ArtId> ArtsFromSurplus { get; init; } = Array.Empty<ArtId>();

        /// <summary>Whether a pending roll that would lose the quest is rerolled with an owned reroll Art.</summary>
        public bool UseRerolls { get; init; }
    }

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
