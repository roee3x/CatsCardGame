using System;
using CatsDice.Core.Actions;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>Lets the last pad go instead of borrowing a life.</summary>
    internal sealed class EndRunHandler : ActionHandler<EndRun>
    {
        private readonly LifeLossSettler _settler;

        public EndRunHandler(LifeLossSettler settler)
        {
            _settler = settler ?? throw new ArgumentNullException(nameof(settler));
        }

        /// <inheritdoc />
        protected override ActionResult Validate(EndRun action, RunContext context) =>
            RequirePhase(context, QuestPhase.LastLifeAtStake);

        /// <inheritdoc />
        protected override void Apply(EndRun action, RunContext context) => _settler.GiveUp(context);
    }
}
