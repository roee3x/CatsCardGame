namespace CatsDice.Core.Events
{
    /// <summary>How a roll of the Mark hunt was read.</summary>
    public enum MarkRollResult
    {
        /// <summary>The Mark was hit: the quest is won.</summary>
        Hit = 0,

        /// <summary>The seven-out: the quest is lost.</summary>
        SevenOut = 1,

        /// <summary>Neither: roll again.</summary>
        Miss = 2,

        /// <summary>Doubles, in a room that counts them as the Mark: the quest is won.</summary>
        DoublesHit = 3,
    }
}
