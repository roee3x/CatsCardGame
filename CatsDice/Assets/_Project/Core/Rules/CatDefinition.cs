using System;
using System.Collections.Generic;

namespace CatsDice.Core.Rules
{
    /// <summary>A playable cat: an identity plus the passive traits that bend the rules for it.</summary>
    public sealed record CatDefinition
    {
        /// <summary>Creates a cat definition.</summary>
        /// <param name="id">The stable key.</param>
        /// <param name="traits">The traits, possibly empty.</param>
        public CatDefinition(CatId id, IReadOnlyList<TraitDefinition> traits)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Traits = traits ?? throw new ArgumentNullException(nameof(traits));
        }

        /// <summary>The stable key.</summary>
        public CatId Id { get; }

        /// <summary>The passive traits, applied in order at the start of a run.</summary>
        public IReadOnlyList<TraitDefinition> Traits { get; }

        /// <summary>A cat with no traits.</summary>
        /// <param name="id">The stable key.</param>
        /// <returns>The cat.</returns>
        public static CatDefinition Plain(CatId id) => new CatDefinition(id, Array.Empty<TraitDefinition>());
    }
}
