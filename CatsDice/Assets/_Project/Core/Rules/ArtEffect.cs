namespace CatsDice.Core.Rules
{
    /// <summary>What a Knightly Art does when owned.</summary>
    public enum ArtEffect
    {
        /// <summary>Reroll both dice once, in either roll stage.</summary>
        RerollBothDice = 0,

        /// <summary>Reroll one chosen die once, in either roll stage.</summary>
        RerollOneDie = 1,

        /// <summary>A losing opening roll becomes the Mark instead of losing the quest.</summary>
        LosingOpeningSetsMark = 2,

        /// <summary>The winning Deed with the highest bounty pays double.</summary>
        DoubleBestBounty = 3,

        /// <summary>
        /// On a won quest tribute is paid once instead of twice. On a lost quest a life is forfeited
        /// (see <see cref="RulesDefinition.CuriosityLossCostsExtraLife"/>).
        /// </summary>
        CuriosityTribute = 4,
    }
}
