namespace CatsDice.Presentation.Run
{
    /// <summary>What the last roll did to the quest, in the words the screen explains it with.</summary>
    public enum QuestCause
    {
        /// <summary>The opening roll won the quest outright.</summary>
        OpeningWon,

        /// <summary>The opening roll lost the quest outright.</summary>
        OpeningLost,

        /// <summary>The opening roll set the Mark.</summary>
        MarkSet,

        /// <summary>A losing opening roll set the Mark instead, thanks to Land on Your Feet.</summary>
        LandedOnFeet,

        /// <summary>The Mark was rolled again: the quest is won.</summary>
        MarkHit,

        /// <summary>A seven came before the Mark: the quest is lost.</summary>
        SevenOut,

        /// <summary>Neither the Mark nor a seven: roll again.</summary>
        MarkMiss,
    }
}
