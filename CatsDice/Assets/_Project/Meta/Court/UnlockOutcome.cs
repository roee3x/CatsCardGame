namespace CatsDice.Meta.Court
{
    /// <summary>What happened when a cat was asked to join the Court.</summary>
    public enum UnlockOutcome
    {
        /// <summary>The Yarn was spent and the cat is now owned.</summary>
        Unlocked = 0,

        /// <summary>The cat was already owned; nothing changed.</summary>
        AlreadyUnlocked = 1,

        /// <summary>The cat has no price; nothing changed.</summary>
        NotForSale = 2,

        /// <summary>The balance does not cover the price; nothing changed.</summary>
        NotEnoughYarn = 3,
    }
}
