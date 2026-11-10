namespace CatsDice.Presentation.Run
{
    /// <summary>What the player is offered when the last life is at stake.</summary>
    public enum BorrowOffer
    {
        /// <summary>No borrowing in this run (ranked daily, or already borrowed); only ending the run remains.</summary>
        NotAllowed,

        /// <summary>A life for free: Remove Ads is owned.</summary>
        Free,

        /// <summary>A life for a rewarded ad, which is loaded.</summary>
        WatchAd,

        /// <summary>A life for a rewarded ad, but none is loaded right now.</summary>
        AdNotReady,
    }
}
