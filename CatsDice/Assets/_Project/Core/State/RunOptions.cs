namespace CatsDice.Core.State
{
    /// <summary>Per-run switches that come from outside the rules, such as the mode the run was started in.</summary>
    public sealed record RunOptions
    {
        /// <summary>The options of a free run: borrowing a life is allowed once.</summary>
        public static RunOptions Default { get; } = new RunOptions();

        /// <summary>The options of a ranked daily run: no borrowed life, so every player faces the same odds.</summary>
        public static RunOptions Ranked { get; } = new RunOptions { AllowBorrowLife = false };

        /// <summary>Whether the player may borrow a life once when the last one is at stake.</summary>
        public bool AllowBorrowLife { get; init; } = true;
    }
}
