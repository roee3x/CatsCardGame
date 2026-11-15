namespace CatsDice.Core.Rules
{
    /// <summary>The kinds of passive trait a cat, a room's twist or a House upgrade can carry. Each kind has one modifier implementation.</summary>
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

        /// <summary>Adds Treats to the loan the Baron lends every quest. Value: the extra Treats.</summary>
        ExtraLoanPerQuest = 4,

        /// <summary>Adds one total to the opening totals that lose the quest. Value: the total.</summary>
        ExtraLosingOpening = 5,

        /// <summary>Any doubles hit the Mark during the hunt. No target; the value is ignored.</summary>
        MarkHitOnDoubles = 6,

        /// <summary>Scales the loan and the tribute of every quest. Value: the factor, at least 1.</summary>
        LoanAndTributeFactor = 7,

        /// <summary>Changes how many landings fill Whisker Sense; the meter keeps at least one notch. Value: the change, negative to fill sooner.</summary>
        WhiskerNotches = 8,

        /// <summary>Opens every quest with notches of Whisker Sense already filled, fewer than the meter needs. Value: the notches.</summary>
        WhiskerStartingNotches = 9,

        /// <summary>Leaves notches of Whisker Sense filled after a nudge instead of emptying the meter, fewer than the meter needs. Value: the notches.</summary>
        WhiskerNotchesAfterNudge = 10,

        /// <summary>Adds notches to what a rerolled landing fills, on top of the one every landing fills. Value: the extra notches.</summary>
        WhiskerRerollNotches = 11,
    }
}
