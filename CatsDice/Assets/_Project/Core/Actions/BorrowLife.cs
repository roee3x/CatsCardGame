namespace CatsDice.Core.Actions
{
    /// <summary>Keeps the last life by borrowing one. Allowed once per run, and only when the options permit it.</summary>
    public sealed record BorrowLife : IRunAction
    {
        /// <summary>The shared instance; the action carries no data.</summary>
        public static BorrowLife Instance { get; } = new BorrowLife();
    }
}
