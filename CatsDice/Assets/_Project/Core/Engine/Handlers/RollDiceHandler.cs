using System;
using CatsDice.Core.Actions;
using CatsDice.Core.Events;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>
    /// Rolls both dice. The first roll of a quest locks the purchases. When a reroll Art is owned or Whisker Sense is
    /// full the roll waits for the player's decision; otherwise it is read at once.
    /// </summary>
    internal sealed class RollDiceHandler : ActionHandler<RollDice>
    {
        #region Fields

        private readonly RollResolver _resolver;

        #endregion

        #region Constructors

        public RollDiceHandler(RollResolver resolver)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        }

        #endregion

        #region Internal Methods

        /// <inheritdoc />
        protected override ActionResult Validate(RollDice action, RunContext context) =>
            RequirePhase(context, QuestPhase.Pledging, QuestPhase.MarkHunt);

        /// <inheritdoc />
        protected override void Apply(RollDice action, RunContext context)
        {
            RunState state = context.State;
            if (state.Phase == QuestPhase.Pledging)
            {
                state.LockPurchases();
            }

            DiceRoll roll = context.RollDice();
            if (!context.LandDice(roll, false))
            {
                _resolver.Resolve(context);
            }
        }

        #endregion
    }
}
