namespace CatsDice.Presentation.Run
{
    /// <summary>What just happened to a Knightly Art, for the view to show.</summary>
    public enum ArtMoment
    {
        /// <summary>Bought this quest.</summary>
        Bought,

        /// <summary>Refunded this quest.</summary>
        Refunded,

        /// <summary>Used up by its effect.</summary>
        Consumed,

        /// <summary>Used to reroll.</summary>
        Reroll,
    }
}
