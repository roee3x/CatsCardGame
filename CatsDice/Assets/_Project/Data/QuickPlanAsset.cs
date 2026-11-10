using System;
using System.Linq;
using CatsDice.Core.Rules;
using UnityEngine;

namespace CatsDice.Data
{
    /// <summary>A Quick Plan as data: the ordered steps that place the Treats in one tap. Maps to <see cref="QuickPlanDefinition"/>.</summary>
    [CreateAssetMenu(menuName = "CatsDice/Quick Plan", fileName = "NewPlan.plan")]
    public sealed class QuickPlanAsset : ContentAsset
    {
        [SerializeField] private PlanStepEntry[] _steps = Array.Empty<PlanStepEntry>();

        /// <summary>The steps, in order.</summary>
        public PlanStepEntry[] Steps => _steps;

        /// <summary>The rules-side definition built from this asset.</summary>
        /// <returns>The definition. Throws when a step is out of range.</returns>
        public QuickPlanDefinition ToDefinition() => new QuickPlanDefinition(new PlanId(Id), _steps.Select(step => step.ToDefinition()).ToArray());

        /// <summary>Sets the steps. Used by the content bootstrap.</summary>
        /// <param name="steps">The steps, in order.</param>
        internal void Define(PlanStepEntry[] steps) => _steps = steps ?? throw new ArgumentNullException(nameof(steps));
    }
}
