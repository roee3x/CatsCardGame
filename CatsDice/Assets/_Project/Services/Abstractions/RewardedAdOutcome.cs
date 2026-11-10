namespace CatsDice.Services.Abstractions
{
    /// <summary>What happened when a rewarded ad was shown.</summary>
    public enum RewardedAdOutcome
    {
        /// <summary>The player watched it through; grant the reward.</summary>
        Rewarded,

        /// <summary>The player left before the end; grant nothing.</summary>
        Dismissed,

        /// <summary>No ad was loaded for the placement.</summary>
        NotReady,

        /// <summary>The ad failed to show.</summary>
        Failed,
    }
}
