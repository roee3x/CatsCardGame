namespace CatsDice.Services.Abstractions
{
    /// <summary>How a resume went.</summary>
    public enum RunResumeStatus
    {
        /// <summary>The saved run was replayed and is ready to continue.</summary>
        Resumed,

        /// <summary>No run was saved.</summary>
        NothingSaved,

        /// <summary>A run was saved but could not be replayed under this content; it was discarded. The detail says why.</summary>
        Discarded,
    }
}
