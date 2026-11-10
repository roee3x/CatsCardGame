using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Actions
{
    /// <summary>Moves one Treat from the default Deed onto another Deed.</summary>
    public sealed record PledgeTreat : IRunAction
    {
        /// <summary>Creates the action.</summary>
        /// <param name="deed">The Deed to pledge to. Not the default Deed.</param>
        public PledgeTreat(DeedId deed)
        {
            Deed = deed ?? throw new ArgumentNullException(nameof(deed));
        }

        /// <summary>The Deed to pledge to.</summary>
        public DeedId Deed { get; }
    }
}
