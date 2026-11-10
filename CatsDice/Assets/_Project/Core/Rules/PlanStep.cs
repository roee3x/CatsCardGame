using System;

namespace CatsDice.Core.Rules
{
    /// <summary>One step of a Quick Plan.</summary>
    public sealed record PlanStep
    {
        /// <summary>Creates a plan step.</summary>
        /// <param name="kind">What the step does.</param>
        /// <param name="target">The Deed or Art key it acts on.</param>
        /// <param name="value">The count or percentage, ignored for <see cref="PlanStepKind.BuyArtIfAffordable"/>.</param>
        /// <exception cref="ArgumentException">The target is empty.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A percentage is outside 0 to 100 or a count is negative.</exception>
        public PlanStep(PlanStepKind kind, string target, int value)
        {
            if (string.IsNullOrWhiteSpace(target))
            {
                throw new ArgumentException("A plan step needs a target.", nameof(target));
            }

            if (kind == PlanStepKind.PledgePercent && (value < 0 || value > 100))
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "A percentage runs from 0 to 100.");
            }

            if (kind == PlanStepKind.PledgeFixed && value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "A fixed pledge cannot be negative.");
            }

            Kind = kind;
            Target = target;
            Value = value;
        }

        /// <summary>What the step does.</summary>
        public PlanStepKind Kind { get; }

        /// <summary>The Deed or Art key it acts on.</summary>
        public string Target { get; }

        /// <summary>The count or percentage.</summary>
        public int Value { get; }
    }
}
