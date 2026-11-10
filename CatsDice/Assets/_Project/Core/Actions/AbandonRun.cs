namespace CatsDice.Core.Actions
{
    /// <summary>Ends the run early from any phase. The quest reached still counts as the score.</summary>
    public sealed record AbandonRun : IRunAction
    {
        /// <summary>The shared instance; the action carries no data.</summary>
        public static AbandonRun Instance { get; } = new AbandonRun();
    }
}
