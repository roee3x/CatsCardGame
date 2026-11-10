using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;

namespace CatsDice.Meta
{
    /// <summary>
    /// The content a run is built from: the rules with their version, the cat roster and the Quick Plans. The composition
    /// root fills it from the content catalog; <see cref="Standard"/> mirrors the code-defined content for tests.
    /// </summary>
    public sealed class RunContent
    {
        /// <summary>Creates run content.</summary>
        /// <param name="rules">The validated rules.</param>
        /// <param name="rulesVersion">The version stamped into saves; a saved run only restores under the same version.</param>
        /// <param name="roster">The playable cats, in unlock order; at least one.</param>
        /// <param name="plans">The Quick Plans, in bar order.</param>
        public RunContent(RulesDefinition rules, int rulesVersion, IReadOnlyList<CatDefinition> roster, IReadOnlyList<QuickPlanDefinition> plans)
        {
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
            Roster = roster ?? throw new ArgumentNullException(nameof(roster));
            Plans = plans ?? throw new ArgumentNullException(nameof(plans));
            if (roster.Count == 0)
            {
                throw new ArgumentException("The roster needs at least one cat.", nameof(roster));
            }

            RulesVersion = rulesVersion;
        }

        /// <summary>The code-defined standard content.</summary>
        public static RunContent Standard { get; } = new RunContent(StandardRules.Default, StandardRules.Version, StandardCats.All, StandardPlans.All);

        /// <summary>The validated rules.</summary>
        public RulesDefinition Rules { get; }

        /// <summary>The version stamped into saves.</summary>
        public int RulesVersion { get; }

        /// <summary>The playable cats, in unlock order.</summary>
        public IReadOnlyList<CatDefinition> Roster { get; }

        /// <summary>The Quick Plans, in bar order.</summary>
        public IReadOnlyList<QuickPlanDefinition> Plans { get; }

        /// <summary>Finds a roster cat.</summary>
        /// <param name="id">The cat id.</param>
        /// <returns>The cat, or null when it is not on the roster.</returns>
        public CatDefinition? FindCat(CatId id) => Roster.FirstOrDefault(cat => cat.Id == id);
    }
}
