namespace CatsDice.Services.Abstractions
{
    /// <summary>Where a rewarded ad shows. Each is a separate placement in the mediation dashboard.</summary>
    public enum AdPlacement
    {
        /// <summary>When the last life would be lost: watch to continue the run, once per run, never in a ranked run.</summary>
        BorrowLife,

        /// <summary>At run start: watch for a free Paw Swat.</summary>
        LuckyCharm,

        /// <summary>When a streak would break: watch to keep it.</summary>
        StreakSaver,
    }
}
