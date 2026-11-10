using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Events
{
    /// <summary>A Quick Plan was fitted and applied. The purchases and pledges it made were emitted just before.</summary>
    public sealed record QuickPlanApplied : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="plan">The plan.</param>
        public QuickPlanApplied(PlanId plan)
        {
            Plan = plan ?? throw new ArgumentNullException(nameof(plan));
        }

        /// <summary>The plan.</summary>
        public PlanId Plan { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
