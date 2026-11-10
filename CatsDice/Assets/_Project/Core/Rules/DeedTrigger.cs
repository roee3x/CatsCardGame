namespace CatsDice.Core.Rules
{
    /// <summary>The condition under which a Deed pays its bounty.</summary>
    public enum DeedTrigger
    {
        /// <summary>The quest is won, by the opening roll or by hitting the Mark.</summary>
        QuestWon = 0,

        /// <summary>The quest is won by hitting the Mark (not by the opening roll).</summary>
        QuestWonByMark = 1,

        /// <summary>The opening roll totals seven.</summary>
        OpeningSeven = 2,

        /// <summary>The opening roll totals eleven.</summary>
        OpeningEleven = 3,

        /// <summary>The opening roll is double ones. Pays even though the quest is lost.</summary>
        OpeningDoubleOnes = 4,
    }
}
