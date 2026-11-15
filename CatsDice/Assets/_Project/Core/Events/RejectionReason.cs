namespace CatsDice.Core.Events
{
    /// <summary>Why the engine refused an action. Expected failures; never exceptions.</summary>
    public enum RejectionReason
    {
        /// <summary>The action does not belong to the current phase.</summary>
        WrongPhase = 0,

        /// <summary>The run has ended.</summary>
        RunEnded = 1,

        /// <summary>The Deed key is not in the rules.</summary>
        UnknownDeed = 2,

        /// <summary>The Art key is not in the rules.</summary>
        UnknownArt = 3,

        /// <summary>The plan key is not in the run setup.</summary>
        UnknownPlan = 4,

        /// <summary>The default Deed cannot be pledged to or from directly.</summary>
        TargetIsDefaultDeed = 5,

        /// <summary>No Treat is available on the source Deed.</summary>
        NothingToMove = 6,

        /// <summary>The default Deed does not hold enough Treats for the purchase.</summary>
        NotEnoughTreats = 7,

        /// <summary>The Art is already owned.</summary>
        ArtAlreadyOwned = 8,

        /// <summary>The Art is not owned.</summary>
        ArtNotOwned = 9,

        /// <summary>The Art was not bought this quest, so it cannot be refunded.</summary>
        ArtNotBoughtThisQuest = 10,

        /// <summary>The pad the Art binds to is lost.</summary>
        PadLost = 11,

        /// <summary>The Art is not a reroll.</summary>
        ArtNotReroll = 12,

        /// <summary>A one-die reroll needs a die index.</summary>
        DieIndexRequired = 13,

        /// <summary>A both-dice reroll takes no die index.</summary>
        DieIndexNotAllowed = 14,

        /// <summary>The die index is not 0 or 1.</summary>
        DieIndexOutOfRange = 15,

        /// <summary>The pad is already lost.</summary>
        PadNotIntact = 16,

        /// <summary>Borrowing is not allowed, or the one borrowed life is used.</summary>
        CannotBorrow = 17,

        /// <summary>Whisker Sense is off or its meter is not full yet.</summary>
        WhiskerSenseNotReady = 18,

        /// <summary>A nudge turns a die one face up (+1) or down (-1), nothing else.</summary>
        NudgeDirectionInvalid = 19,

        /// <summary>The die cannot turn below 1 or above 6.</summary>
        NudgeOffTheDie = 20,

        /// <summary>During the Mark hunt a seven stands; Whisker Sense cannot pull the dice off it.</summary>
        CannotNudgeOffSeven = 21,
    }
}
