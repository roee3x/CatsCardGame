using System;
using System.Linq;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine
{
    /// <summary>
    /// Reads an accepted roll: the opening sets the Mark or decides the quest, a Mark roll hits (by total, or by doubles
    /// where the room allows), sevens out or misses.
    /// Hands decided quests to the <see cref="QuestResolver"/>.
    /// </summary>
    internal sealed class RollResolver
    {
        #region Fields

        private readonly QuestResolver _quest;

        #endregion

        #region Constructors

        public RollResolver(QuestResolver quest)
        {
            _quest = quest ?? throw new ArgumentNullException(nameof(quest));
        }

        #endregion

        #region Public Methods

        /// <summary>Reads the roll in <see cref="RunState.LastRoll"/>.</summary>
        public void Resolve(RunContext context)
        {
            RunState state = context.State;
            DiceRoll roll = state.LastRoll ?? throw new InvalidOperationException("There is no roll to resolve.");
            if (state.Mark is int mark)
            {
                ResolveMarkRoll(context, roll, mark);
            }
            else
            {
                ResolveOpening(context, roll);
            }
        }

        #endregion

        #region Private Methods

        private void ResolveOpening(RunContext context, DiceRoll roll)
        {
            RunState state = context.State;
            RulesDefinition rules = context.Rules;
            state.OpeningRoll = roll;

            if (rules.WinningOpenings.Contains(roll.Total))
            {
                context.Emit(new OpeningResolved(OpeningResult.Won, null));
                _quest.Resolve(context, QuestOutcome.Won, false);
                return;
            }

            if (rules.LosingOpenings.Contains(roll.Total))
            {
                ArtDefinition? landing = rules.FindArtWithEffect(ArtEffect.LosingOpeningSetsMark);
                if (landing != null && state.Owns(landing.Id))
                {
                    state.RemoveArt(landing.Id);
                    context.Emit(new ArtConsumed(landing.Id, ArtConsumedReason.LandedOnFeet));
                    SetMark(context, roll.Total, OpeningResult.LandedOnFeet);
                    return;
                }

                context.Emit(new OpeningResolved(OpeningResult.Lost, null));
                _quest.Resolve(context, QuestOutcome.Lost, false);
                return;
            }

            SetMark(context, roll.Total, OpeningResult.MarkSet);
        }

        private void ResolveMarkRoll(RunContext context, DiceRoll roll, int mark)
        {
            if (roll.Total == mark)
            {
                WinByMark(context, MarkRollResult.Hit, mark);
                return;
            }

            if (context.Rules.MarkHitOnDoubles && roll.IsDoubles)
            {
                WinByMark(context, MarkRollResult.DoublesHit, mark);
                return;
            }

            if (roll.Total == context.Rules.SevenOutTotal)
            {
                context.Emit(new MarkRollResolved(MarkRollResult.SevenOut, mark));
                _quest.Resolve(context, QuestOutcome.Lost, false);
                return;
            }

            context.Emit(new MarkRollResolved(MarkRollResult.Miss, mark));
            context.State.Phase = QuestPhase.MarkHunt;
        }

        private void WinByMark(RunContext context, MarkRollResult result, int mark)
        {
            context.Emit(new MarkRollResolved(result, mark));
            _quest.Resolve(context, QuestOutcome.Won, true);
        }

        private static void SetMark(RunContext context, int total, OpeningResult result)
        {
            context.State.Mark = total;
            context.State.Phase = QuestPhase.MarkHunt;
            context.Emit(new OpeningResolved(result, total));
        }

        #endregion
    }
}
