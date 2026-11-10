using System;
using System.Collections.Generic;

namespace CatsDice.Core.Rules
{
    /// <summary>
    /// A Quick Plan: an ordered template the <c>PlanCompiler</c> turns into a legal allocation for the Treats at hand.
    /// Whatever the steps do not pledge lands on the default Deed, so every plan spends every Treat.
    /// </summary>
    public sealed record QuickPlanDefinition
    {
        /// <summary>Creates a Quick Plan.</summary>
        /// <param name="id">The stable key.</param>
        /// <param name="steps">The steps, in order. May be empty: everything then goes to the default Deed.</param>
        public QuickPlanDefinition(PlanId id, IReadOnlyList<PlanStep> steps)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Steps = steps ?? throw new ArgumentNullException(nameof(steps));
        }

        /// <summary>The stable key.</summary>
        public PlanId Id { get; }

        /// <summary>The steps, in order.</summary>
        public IReadOnlyList<PlanStep> Steps { get; }
    }
}
