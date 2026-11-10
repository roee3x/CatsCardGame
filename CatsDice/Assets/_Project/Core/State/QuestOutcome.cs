namespace CatsDice.Core.State
{
    /// <summary>How a quest ended.</summary>
    public enum QuestOutcome
    {
        /// <summary>Won by the opening roll or by hitting the Mark.</summary>
        Won = 0,

        /// <summary>Lost by the opening roll or by the seven-out.</summary>
        Lost = 1,
    }
}
