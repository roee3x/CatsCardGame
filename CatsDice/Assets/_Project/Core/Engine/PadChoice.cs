using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine
{
    /// <summary>
    /// Picks the pad to give up when a life is lost: the one whose loss costs least. A pad with no owned Art costs
    /// nothing; otherwise the cheapest owned Art goes first; ties fall to pad order. Used by the screen's recommendation
    /// and by scripted players, so both agree.
    /// </summary>
    public static class PadChoice
    {
        /// <summary>The intact pad whose loss costs least.</summary>
        /// <param name="state">The run.</param>
        /// <param name="rules">The rules, for the Art bound to each pad.</param>
        /// <returns>The pad to forfeit.</returns>
        /// <exception cref="InvalidOperationException">No pad is intact.</exception>
        public static Pad Cheapest(RunState state, RulesDefinition rules)
        {
            if (state is null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (rules is null)
            {
                throw new ArgumentNullException(nameof(rules));
            }

            List<Pad> intact = state.RemainingPads.ToList();
            if (intact.Count == 0)
            {
                throw new InvalidOperationException("No pad is intact; there is nothing to give up.");
            }

            return intact.OrderBy(pad => CostOfLosing(pad, state, rules)).ThenBy(pad => pad).First();
        }

        private static int CostOfLosing(Pad pad, RunState state, RulesDefinition rules)
        {
            ArtDefinition? art = rules.FindArtOnPad(pad);
            return art != null && state.Owns(art.Id) ? art.Cost : 0;
        }
    }
}
