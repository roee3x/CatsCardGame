namespace CatsDice.Core.Events
{
    /// <summary>How the opening roll was read.</summary>
    public enum OpeningResult
    {
        /// <summary>A winning total: the quest is won at once.</summary>
        Won = 0,

        /// <summary>A losing total: the quest is lost at once.</summary>
        Lost = 1,

        /// <summary>Any other total: it becomes the Mark.</summary>
        MarkSet = 2,

        /// <summary>A losing total turned into the Mark by Land on Your Feet.</summary>
        LandedOnFeet = 3,
    }
}
