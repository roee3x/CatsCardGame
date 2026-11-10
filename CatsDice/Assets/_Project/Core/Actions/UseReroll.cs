using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Actions
{
    /// <summary>Spends a reroll Art on the pending roll.</summary>
    public sealed record UseReroll : IRunAction
    {
        /// <summary>Creates the action.</summary>
        /// <param name="art">The reroll Art to spend.</param>
        /// <param name="dieIndex">Which die to reroll (0 or 1) for a one-die Art; null for a both-dice Art.</param>
        public UseReroll(ArtId art, int? dieIndex)
        {
            Art = art ?? throw new ArgumentNullException(nameof(art));
            DieIndex = dieIndex;
        }

        /// <summary>The reroll Art to spend.</summary>
        public ArtId Art { get; }

        /// <summary>Which die to reroll, or null to reroll both.</summary>
        public int? DieIndex { get; }
    }
}
