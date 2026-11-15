namespace CatsDice.Presentation.Run
{
    /// <summary>The moment a bark comments on; each mood has a pool of lines in the <c>barks</c> table.</summary>
    public enum BarkMood
    {
        /// <summary>A quest begins.</summary>
        QuestStart,

        /// <summary>The opening roll set the Mark.</summary>
        MarkSet,

        /// <summary>A roll went well.</summary>
        RollGood,

        /// <summary>A roll missed the Mark, nothing lost yet.</summary>
        MarkMiss,

        /// <summary>A roll went badly.</summary>
        RollBad,

        /// <summary>A reroll Art was used.</summary>
        Reroll,

        /// <summary>Tribute was paid in full.</summary>
        TributePaid,

        /// <summary>Tribute came up short.</summary>
        TributeShort,

        /// <summary>A life was lost.</summary>
        LifeLost,

        /// <summary>A rank was reached.</summary>
        RankUp,

        /// <summary>A big bounty landed.</summary>
        BigWin,

        /// <summary>The run is over.</summary>
        RunEnd,

        /// <summary>The Baron offers a life.</summary>
        BorrowOffer,

        /// <summary>A room's boss quest opens.</summary>
        BossQuest,

        /// <summary>A boss quest is won and the room conquered.</summary>
        RoomConquered,

        /// <summary>Whisker Sense filled up: the next roll may be nudged.</summary>
        WhiskerSenseReady,

        /// <summary>Whisker Sense turned one of the dice by one face.</summary>
        Nudge,
    }
}
