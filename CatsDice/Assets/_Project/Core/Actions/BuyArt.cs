using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Actions
{
    /// <summary>Buys an Art with Treats taken from the default Deed.</summary>
    public sealed record BuyArt : IRunAction
    {
        /// <summary>Creates the action.</summary>
        /// <param name="art">The Art to buy.</param>
        public BuyArt(ArtId art)
        {
            Art = art ?? throw new ArgumentNullException(nameof(art));
        }

        /// <summary>The Art to buy.</summary>
        public ArtId Art { get; }
    }
}
