namespace CatsDice.Core.State
{
    /// <summary>Why a life is lost.</summary>
    public enum LifeLossReason
    {
        /// <summary>The tribute could not be paid in full.</summary>
        Shortfall = 0,

        /// <summary>Curiosity was held when the quest was lost.</summary>
        Curiosity = 1,
    }
}
