namespace CatsDice.Core.Actions
{
    /// <summary>Rolls both dice: the opening roll, or the next roll of the Mark hunt.</summary>
    public sealed record RollDice : IRunAction
    {
        /// <summary>The shared instance; the action carries no data.</summary>
        public static RollDice Instance { get; } = new RollDice();
    }
}
