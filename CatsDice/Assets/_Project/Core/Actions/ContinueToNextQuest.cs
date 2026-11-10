namespace CatsDice.Core.Actions
{
    /// <summary>Leaves the quest summary and starts the next quest.</summary>
    public sealed record ContinueToNextQuest : IRunAction
    {
        /// <summary>The shared instance; the action carries no data.</summary>
        public static ContinueToNextQuest Instance { get; } = new ContinueToNextQuest();
    }
}
