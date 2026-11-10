namespace CatsDice.Core.State
{
    /// <summary>Why a run ended.</summary>
    public enum RunEndReason
    {
        /// <summary>The last life was lost.</summary>
        OutOfLives = 0,

        /// <summary>The player abandoned the run.</summary>
        Abandoned = 1,
    }
}
