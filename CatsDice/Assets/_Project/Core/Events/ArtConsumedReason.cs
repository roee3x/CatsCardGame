namespace CatsDice.Core.Events
{
    /// <summary>Why an owned Art left the paw.</summary>
    public enum ArtConsumedReason
    {
        /// <summary>Spent on a reroll.</summary>
        Reroll = 0,

        /// <summary>Spent turning a losing opening into the Mark.</summary>
        LandedOnFeet = 1,

        /// <summary>Spent doubling the best bounty.</summary>
        DoubledBounty = 2,

        /// <summary>Spent at tribute time, on a won or a lost quest.</summary>
        Curiosity = 3,

        /// <summary>Lost together with its pad.</summary>
        PadLost = 4,
    }
}
