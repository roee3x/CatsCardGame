namespace CatsDice.Core.Actions
{
    /// <summary>Lets the last life go and ends the run.</summary>
    public sealed record EndRun : IRunAction
    {
        /// <summary>The shared instance; the action carries no data.</summary>
        public static EndRun Instance { get; } = new EndRun();
    }
}
