using System;
using CatsDice.Core.Rules;
using UnityEngine;

namespace CatsDice.Data
{
    /// <summary>One step of a Quick Plan as serialized data. Maps to <see cref="PlanStep"/>.</summary>
    [Serializable]
    public sealed class PlanStepEntry
    {
        [SerializeField] private PlanStepKind _kind;
        [SerializeField] private string _target = string.Empty;
        [SerializeField] private int _value;

        /// <summary>Creates an empty entry for the serializer.</summary>
        public PlanStepEntry()
        {
        }

        /// <summary>Creates an entry from a definition. Used by the content bootstrap.</summary>
        /// <param name="step">The definition.</param>
        internal PlanStepEntry(PlanStep step)
        {
            if (step is null)
            {
                throw new ArgumentNullException(nameof(step));
            }

            _kind = step.Kind;
            _target = step.Target;
            _value = step.Value;
        }

        /// <summary>What the step does.</summary>
        public PlanStepKind Kind => _kind;

        /// <summary>The Deed or Art id the step targets.</summary>
        public string Target => _target;

        /// <summary>The step's number: a fixed pledge, a percentage, or unused for a purchase.</summary>
        public int Value => _value;

        /// <summary>The rules-side definition built from this entry.</summary>
        /// <returns>The definition. Throws when the values are out of range.</returns>
        public PlanStep ToDefinition() => new PlanStep(_kind, _target, _value);
    }
}
