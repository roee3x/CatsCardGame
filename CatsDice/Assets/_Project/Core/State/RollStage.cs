namespace CatsDice.Core.State
{
    /// <summary>Which roll of a quest the dice are for.</summary>
    public enum RollStage
    {
        /// <summary>The first roll of the quest, before a Mark is set.</summary>
        Opening = 0,

        /// <summary>Any roll after the Mark is set.</summary>
        Mark = 1,
    }
}
