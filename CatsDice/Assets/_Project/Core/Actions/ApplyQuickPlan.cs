using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Actions
{
    /// <summary>Replaces this quest's purchases and pledges with a Quick Plan fitted to the Treats at hand.</summary>
    public sealed record ApplyQuickPlan : IRunAction
    {
        /// <summary>Creates the action.</summary>
        /// <param name="plan">The plan to apply.</param>
        public ApplyQuickPlan(PlanId plan)
        {
            Plan = plan ?? throw new ArgumentNullException(nameof(plan));
        }

        /// <summary>The plan to apply.</summary>
        public PlanId Plan { get; }
    }
}
