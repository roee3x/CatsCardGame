using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Actions
{
    /// <summary>Moves one Treat from a Deed back onto the default Deed.</summary>
    public sealed record UnpledgeTreat : IRunAction
    {
        /// <summary>Creates the action.</summary>
        /// <param name="deed">The Deed to take a Treat from. Not the default Deed.</param>
        public UnpledgeTreat(DeedId deed)
        {
            Deed = deed ?? throw new ArgumentNullException(nameof(deed));
        }

        /// <summary>The Deed to take a Treat from.</summary>
        public DeedId Deed { get; }
    }
}
