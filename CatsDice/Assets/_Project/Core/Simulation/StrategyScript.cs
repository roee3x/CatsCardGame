using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Simulation
{
    /// <summary>
    /// What a <see cref="ScriptedStrategy"/> does each quest, in order: apply a Quick Plan, place side pledges, buy
    /// Arts from surplus, then roll. Nudges, rerolls and pad choices follow fixed policies.
    /// </summary>
    public sealed record StrategyScript
    {
        /// <summary>The Quick Plan applied once at the start of every quest, or null for none.</summary>
        public PlanId? Plan { get; init; }

        /// <summary>Treats moved from Charge! to other Deeds, in order, when the quest's Treats allow it.</summary>
        public IReadOnlyList<SidePledge> SidePledges { get; init; } = Array.Empty<SidePledge>();

        /// <summary>
        /// Arts to buy, in order, only while the default Deed alone would still cover the tribute after the purchase, as
        /// <see cref="Engine.QuestLedger"/> computes it. An Art bought from the loan itself costs a life on a won quest.
        /// </summary>
        public IReadOnlyList<ArtId> ArtsFromSurplus { get; init; } = Array.Empty<ArtId>();

        /// <summary>Whether a pending roll that would lose the quest is rerolled with an owned reroll Art.</summary>
        public bool UseRerolls { get; init; }

        /// <summary>
        /// Whether a full Whisker Sense meter is spent on a pending roll that one face would turn into a win, or, failing
        /// that, out of a loss. Never onto a seven during the hunt.
        /// </summary>
        public bool UseWhiskerSense { get; init; }
    }
}
