using System;
using CatsDice.Core.Rules;
using UnityEngine;

namespace CatsDice.Data
{
    /// <summary>One trait of a cat as serialized data. Maps to <see cref="TraitDefinition"/>.</summary>
    [Serializable]
    public sealed class TraitEntry
    {
        [SerializeField] private TraitKind _kind;
        [SerializeField] private string _target = string.Empty;
        [SerializeField] private int _value;

        /// <summary>Creates an empty entry for the serializer.</summary>
        public TraitEntry()
        {
        }

        /// <summary>Creates an entry from a definition. Used by the content bootstrap.</summary>
        /// <param name="trait">The definition.</param>
        internal TraitEntry(TraitDefinition trait)
        {
            if (trait is null)
            {
                throw new ArgumentNullException(nameof(trait));
            }

            _kind = trait.Kind;
            _target = trait.Target ?? string.Empty;
            _value = trait.Value;
        }

        /// <summary>What the trait changes.</summary>
        public TraitKind Kind => _kind;

        /// <summary>The Deed or Art id the trait targets; empty when the kind has no target.</summary>
        public string Target => _target;

        /// <summary>The trait's number: a multiplier, a cost, a count of lives or Treats.</summary>
        public int Value => _value;

        /// <summary>The rules-side definition built from this entry.</summary>
        /// <returns>The definition.</returns>
        public TraitDefinition ToDefinition() =>
            new TraitDefinition(_kind, string.IsNullOrWhiteSpace(_target) ? null : _target, _value);
    }
}
