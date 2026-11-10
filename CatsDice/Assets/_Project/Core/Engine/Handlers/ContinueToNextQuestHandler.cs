using System;
using CatsDice.Core.Actions;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>Leaves the quest summary and opens the next quest.</summary>
    internal sealed class ContinueToNextQuestHandler : ActionHandler<ContinueToNextQuest>
    {
        private readonly QuestLifecycle _lifecycle;

        public ContinueToNextQuestHandler(QuestLifecycle lifecycle)
        {
            _lifecycle = lifecycle ?? throw new ArgumentNullException(nameof(lifecycle));
        }

        /// <inheritdoc />
        protected override ActionResult Validate(ContinueToNextQuest action, RunContext context) =>
            RequirePhase(context, QuestPhase.QuestEnd);

        /// <inheritdoc />
        protected override void Apply(ContinueToNextQuest action, RunContext context) => _lifecycle.StartQuest(context);
    }
}
