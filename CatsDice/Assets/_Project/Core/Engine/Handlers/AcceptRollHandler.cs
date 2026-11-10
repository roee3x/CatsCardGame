using System;
using CatsDice.Core.Actions;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>Keeps the pending roll and reads it.</summary>
    internal sealed class AcceptRollHandler : ActionHandler<AcceptRoll>
    {
        private readonly RollResolver _resolver;

        public AcceptRollHandler(RollResolver resolver)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        }

        /// <inheritdoc />
        protected override ActionResult Validate(AcceptRoll action, RunContext context) =>
            RequirePhase(context, QuestPhase.RollPending);

        /// <inheritdoc />
        protected override void Apply(AcceptRoll action, RunContext context) => _resolver.Resolve(context);
    }
}
