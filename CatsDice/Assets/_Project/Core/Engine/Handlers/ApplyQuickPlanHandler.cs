using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Events;
using CatsDice.Core.Plans;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>
    /// Replaces this quest's purchases and pledges with a fitted Quick Plan. Refunds first so the plan always starts
    /// from the full Treats at hand; Arts owned from earlier quests stay and are never bought twice.
    /// </summary>
    internal sealed class ApplyQuickPlanHandler : ActionHandler<ApplyQuickPlan>
    {
        #region Fields

        private readonly PlanCompiler _compiler;

        #endregion

        #region Constructors

        public ApplyQuickPlanHandler(PlanCompiler compiler)
        {
            _compiler = compiler ?? throw new ArgumentNullException(nameof(compiler));
        }

        #endregion

        #region Internal Methods

        /// <inheritdoc />
        protected override ActionResult Validate(ApplyQuickPlan action, RunContext context)
        {
            ActionResult phase = RequirePhase(context, QuestPhase.Pledging);
            if (!phase.IsValid)
            {
                return phase;
            }

            return context.Setup.FindPlan(action.Plan) is null
                ? ActionResult.Rejected(RejectionReason.UnknownPlan)
                : ActionResult.Ok;
        }

        /// <inheritdoc />
        protected override void Apply(ApplyQuickPlan action, RunContext context)
        {
            RunState state = context.State;
            RulesDefinition rules = context.Rules;
            QuickPlanDefinition plan = context.Setup.FindPlan(action.Plan)!;

            RefundThisQuest(context);
            IReadOnlyCollection<ArtId> purchasable = rules.Arts
                .Where(art => state.IsIntact(art.Pad) && !state.Owns(art.Id))
                .Select(art => art.Id)
                .ToArray();
            Allocation allocation = _compiler.Compile(plan, rules, state.Treats, purchasable);

            state.ResetPledges(rules.DefaultDeed, 0);
            foreach (ArtId artId in allocation.ArtsToBuy)
            {
                ArtDefinition art = rules.GetArt(artId);
                state.AddArt(art.Id, art.Cost);
                context.Emit(new ArtBought(art.Id, art.Cost));
            }

            foreach (KeyValuePair<DeedId, int> pledge in allocation.Pledges)
            {
                state.SetPledge(pledge.Key, pledge.Value);
            }

            context.EmitPledges();
            context.Emit(new QuickPlanApplied(plan.Id));
        }

        #endregion

        #region Private Methods

        private static void RefundThisQuest(RunContext context)
        {
            RunState state = context.State;
            foreach (ArtId artId in state.ArtsBoughtThisQuest.ToArray())
            {
                ArtDefinition art = context.Rules.GetArt(artId);
                state.RefundArt(art.Id, art.Cost);
                context.Emit(new ArtRefunded(art.Id, art.Cost));
            }
        }

        #endregion
    }
}
