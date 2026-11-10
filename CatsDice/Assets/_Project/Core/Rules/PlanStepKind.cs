namespace CatsDice.Core.Rules
{
    /// <summary>The kinds of step a Quick Plan is made of. Steps run in order; the remainder always lands on the default Deed.</summary>
    public enum PlanStepKind
    {
        /// <summary>Buy the Art if it is available, not owned, and affordable. Target: the Art key.</summary>
        BuyArtIfAffordable = 0,

        /// <summary>Pledge a fixed number of Treats to a Deed, as many as remain. Target: the Deed key. Value: the count.</summary>
        PledgeFixed = 1,

        /// <summary>Pledge a percentage of the Treats remaining at this step, rounded down. Target: the Deed key. Value: 0 to 100.</summary>
        PledgePercent = 2,
    }
}
