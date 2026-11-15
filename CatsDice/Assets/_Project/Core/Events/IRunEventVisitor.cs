namespace CatsDice.Core.Events
{
    /// <summary>
    /// Double dispatch over <see cref="IRunEvent"/>: a consumer implements one method per event type and the event picks it,
    /// so presenters and loggers never test an event's type.
    /// </summary>
    /// <typeparam name="TResult">What a visit produces.</typeparam>
    public interface IRunEventVisitor<out TResult>
    {
        /// <summary>Visits a <see cref="ActionRejected"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(ActionRejected runEvent);

        /// <summary>Visits a <see cref="ArtBought"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(ArtBought runEvent);

        /// <summary>Visits a <see cref="ArtConsumed"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(ArtConsumed runEvent);

        /// <summary>Visits a <see cref="ArtRefunded"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(ArtRefunded runEvent);

        /// <summary>Visits a <see cref="BossQuestStarted"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(BossQuestStarted runEvent);

        /// <summary>Visits a <see cref="DeedResolved"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(DeedResolved runEvent);

        /// <summary>Visits a <see cref="DiceRolled"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(DiceRolled runEvent);

        /// <summary>Visits a <see cref="DieNudged"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(DieNudged runEvent);

        /// <summary>Visits a <see cref="LastLifeAtStake"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(LastLifeAtStake runEvent);

        /// <summary>Visits a <see cref="LifeBorrowed"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(LifeBorrowed runEvent);

        /// <summary>Visits a <see cref="LifeLossPending"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(LifeLossPending runEvent);

        /// <summary>Visits a <see cref="LifeLost"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(LifeLost runEvent);

        /// <summary>Visits a <see cref="MarkRollResolved"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(MarkRollResolved runEvent);

        /// <summary>Visits a <see cref="OpeningResolved"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(OpeningResolved runEvent);

        /// <summary>Visits a <see cref="PledgesChanged"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(PledgesChanged runEvent);

        /// <summary>Visits a <see cref="QuestEnded"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(QuestEnded runEvent);

        /// <summary>Visits a <see cref="QuestResolved"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(QuestResolved runEvent);

        /// <summary>Visits a <see cref="QuestStarted"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(QuestStarted runEvent);

        /// <summary>Visits a <see cref="QuickPlanApplied"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(QuickPlanApplied runEvent);

        /// <summary>Visits a <see cref="RankReached"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(RankReached runEvent);

        /// <summary>Visits a <see cref="RerollUsed"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(RerollUsed runEvent);

        /// <summary>Visits a <see cref="RoomConquered"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(RoomConquered runEvent);

        /// <summary>Visits a <see cref="RoomEntered"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(RoomEntered runEvent);

        /// <summary>Visits a <see cref="RunEnded"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(RunEnded runEvent);

        /// <summary>Visits a <see cref="TributePaid"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(TributePaid runEvent);

        /// <summary>Visits a <see cref="WhiskerNotchFilled"/>.</summary>
        /// <param name="runEvent">The event.</param>
        /// <returns>The visit's result.</returns>
        TResult Visit(WhiskerNotchFilled runEvent);
    }
}
