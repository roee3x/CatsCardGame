namespace CatsDice.Core.Actions
{
    /// <summary>Keeps the pending roll instead of using a reroll Art.</summary>
    public sealed record AcceptRoll : IRunAction
    {
        /// <summary>The shared instance; the action carries no data.</summary>
        public static AcceptRoll Instance { get; } = new AcceptRoll();
    }
}
