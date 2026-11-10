namespace CatsDice.Core.State
{
    /// <summary>Where a run stands. Each phase accepts a fixed set of actions; see the handlers in the Engine folder.</summary>
    public enum QuestPhase
    {
        /// <summary>Before the opening roll: pledge, buy Arts, apply a plan, then roll.</summary>
        Pledging = 0,

        /// <summary>After the Mark is set: roll until the Mark or the seven-out.</summary>
        MarkHunt = 1,

        /// <summary>A roll is on the table and a reroll Art is owned: accept it or use the reroll.</summary>
        RollPending = 2,

        /// <summary>A life is lost and the player picks the pad to forfeit.</summary>
        LifeLoss = 3,

        /// <summary>The last life is about to go: borrow a life or end the run.</summary>
        LastLifeAtStake = 4,

        /// <summary>The quest is settled; continue to the next one.</summary>
        QuestEnd = 5,

        /// <summary>The run is over. No action is accepted.</summary>
        RunEnded = 6,
    }
}
