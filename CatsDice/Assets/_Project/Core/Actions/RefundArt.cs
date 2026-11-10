using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Actions
{
    /// <summary>Returns an Art bought this quest and puts its cost back on the default Deed.</summary>
    public sealed record RefundArt : IRunAction
    {
        /// <summary>Creates the action.</summary>
        /// <param name="art">The Art to refund.</param>
        public RefundArt(ArtId art)
        {
            Art = art ?? throw new ArgumentNullException(nameof(art));
        }

        /// <summary>The Art to refund.</summary>
        public ArtId Art { get; }
    }
}
