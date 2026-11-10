using System;
using CatsDice.Core.Actions;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>
    /// Spends a reroll Art on the pending roll. If another reroll Art remains the new roll waits again; otherwise it is read.
    /// </summary>
    internal sealed class UseRerollHandler : ActionHandler<UseReroll>
    {
        #region Fields

        private readonly RollResolver _resolver;

        #endregion

        #region Constructors

        public UseRerollHandler(RollResolver resolver)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        }

        #endregion

        #region Internal Methods

        /// <inheritdoc />
        protected override ActionResult Validate(UseReroll action, RunContext context)
        {
            ActionResult phase = RequirePhase(context, QuestPhase.RollPending);
            if (!phase.IsValid)
            {
                return phase;
            }

            ArtDefinition? art = context.Rules.FindArt(action.Art);
            if (art is null)
            {
                return ActionResult.Rejected(RejectionReason.UnknownArt);
            }

            if (!context.State.Owns(art.Id))
            {
                return ActionResult.Rejected(RejectionReason.ArtNotOwned);
            }

            if (!art.IsReroll)
            {
                return ActionResult.Rejected(RejectionReason.ArtNotReroll);
            }

            return ValidateDieIndex(art, action.DieIndex);
        }

        /// <inheritdoc />
        protected override void Apply(UseReroll action, RunContext context)
        {
            RunState state = context.State;
            DiceRoll before = state.LastRoll ?? throw new InvalidOperationException("There is no roll to reroll.");

            state.RemoveArt(action.Art);
            context.Emit(new ArtConsumed(action.Art, ArtConsumedReason.Reroll));

            DiceRoll after = action.DieIndex is int index ? before.WithDie(index, context.RollDie()) : context.RollDice();
            state.LastRoll = after;
            context.Emit(new RerollUsed(action.Art, action.DieIndex, before));

            RollStage stage = state.Mark is null ? RollStage.Opening : RollStage.Mark;
            bool awaiting = context.HasUsableReroll();
            context.Emit(new DiceRolled(after, stage, true, awaiting));
            if (!awaiting)
            {
                _resolver.Resolve(context);
            }
        }

        #endregion

        #region Private Methods

        private static ActionResult ValidateDieIndex(ArtDefinition art, int? dieIndex)
        {
            bool single = art.Effect == ArtEffect.RerollOneDie;
            if (single && dieIndex is null)
            {
                return ActionResult.Rejected(RejectionReason.DieIndexRequired);
            }

            if (!single && dieIndex != null)
            {
                return ActionResult.Rejected(RejectionReason.DieIndexNotAllowed);
            }

            if (dieIndex is int index && (index < 0 || index > 1))
            {
                return ActionResult.Rejected(RejectionReason.DieIndexOutOfRange);
            }

            return ActionResult.Ok;
        }

        #endregion
    }
}
