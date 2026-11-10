namespace CatsDice.Core.Rules
{
    /// <summary>The kinds of passive trait a cat can carry. Each kind has one modifier implementation.</summary>
    public enum TraitKind
    {
        /// <summary>Overrides the cost of one Art. Target: the Art key. Value: the new cost.</summary>
        ArtCostOverride = 0,

        /// <summary>Overrides the bounty multiplier of one Deed. Target: the Deed key. Value: the new multiplier.</summary>
        DeedBountyOverride = 1,

        /// <summary>Adds lives at the start of the run. Value: the number of extra lives.</summary>
        ExtraLives = 2,

        /// <summary>Adds Treats to the tribute owed every quest. Value: the extra Treats.</summary>
        ExtraTributePerQuest = 3,
    }
}
