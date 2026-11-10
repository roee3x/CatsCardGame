using CatsDice.Core.Rules;

namespace CatsDice.Core.State
{
    /// <summary>One pad of the paw print: intact, or lost to a hazard.</summary>
    public sealed record PadState
    {
        /// <summary>Creates an intact pad.</summary>
        /// <param name="pad">Which pad.</param>
        public PadState(Pad pad)
        {
            Pad = pad;
        }

        /// <summary>Which pad.</summary>
        public Pad Pad { get; }

        /// <summary>The hazard that took the pad, or null while it is intact.</summary>
        public HazardId? LostTo { get; init; }

        /// <summary>True while the pad is intact.</summary>
        public bool IsIntact => LostTo is null;
    }
}
