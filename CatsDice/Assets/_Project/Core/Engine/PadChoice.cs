using System;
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

            PadState? cheapest = state.Pads.Values
                .Where(pad => pad.IsIntact)
                .OrderBy(pad => CostOfLosing(pad.Pad, state, rules))
                .ThenBy(pad => pad.Pad)
                .FirstOrDefault();
            if (cheapest is null)
            {
                throw new InvalidOperationException("No pad is intact; there is nothing to give up.");
            }

            return cheapest.Pad;
        }

        private static int CostOfLosing(Pad pad, RunState state, RulesDefinition rules)
        {
            ArtDefinition? art = rules.FindArtOnPad(pad);
            return art != null && state.Owns(art.Id) ? art.Cost : 0;
        }
    }
}
