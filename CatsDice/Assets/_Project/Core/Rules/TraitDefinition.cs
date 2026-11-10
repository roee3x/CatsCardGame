using System;

namespace CatsDice.Core.Rules
{
    /// <summary>A passive trait carried by a cat. Data only; the <see cref="TraitKind"/> selects the modifier that applies it.</summary>
    public sealed record TraitDefinition
    {
        /// <summary>Creates a trait definition.</summary>
        /// <param name="kind">Which modifier applies it.</param>
        /// <param name="target">The Deed or Art key the trait targets, or null when the kind has no target.</param>
        /// <param name="value">The kind-specific number: a cost, a multiplier, a count.</param>
        public TraitDefinition(TraitKind kind, string? target, int value)
        {
            Kind = kind;
            Target = target;
            Value = value;
        }

        /// <summary>Which modifier applies it.</summary>
        public TraitKind Kind { get; }

        /// <summary>The Deed or Art key the trait targets, or null.</summary>
        public string? Target { get; }

        /// <summary>The kind-specific number.</summary>
        public int Value { get; }

        /// <summary>The target as a Deed key.</summary>
        /// <exception cref="InvalidOperationException">The trait has no target.</exception>
        public DeedId TargetDeed => new DeedId(Target ?? throw new InvalidOperationException($"Trait {Kind} has no target."));

        /// <summary>The target as an Art key.</summary>
        /// <exception cref="InvalidOperationException">The trait has no target.</exception>
        public ArtId TargetArt => new ArtId(Target ?? throw new InvalidOperationException($"Trait {Kind} has no target."));
    }
}
