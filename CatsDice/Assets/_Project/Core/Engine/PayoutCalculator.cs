using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine
{
    /// <summary>
    /// Pure arithmetic of the Deeds: which pledges pay, how much, and which one Zoomies doubles. No state, no events.
    /// </summary>
    internal sealed class PayoutCalculator
    {
        #region Fields

        private readonly IReadOnlyDictionary<DeedTrigger, Func<QuestResult, bool>> _triggers;

        #endregion

        #region Constructors

        public PayoutCalculator()
        {
            _triggers = new Dictionary<DeedTrigger, Func<QuestResult, bool>>
            {
                [DeedTrigger.QuestWon] = result => result.Outcome == QuestOutcome.Won,
                [DeedTrigger.QuestWonByMark] = result => result.Outcome == QuestOutcome.Won && result.WonByMark,
                [DeedTrigger.OpeningSeven] = result => result.OpeningRoll.Total == 7,
                [DeedTrigger.OpeningEleven] = result => result.OpeningRoll.Total == 11,
                [DeedTrigger.OpeningDoubleOnes] = result => result.OpeningRoll.IsDoubleOnes,
            };
        }

        #endregion

        #region Public Methods

        /// <summary>Resolves every pledge against the quest result.</summary>
        /// <param name="pledges">Treats per Deed.</param>
        /// <param name="rules">The effective rules.</param>
        /// <param name="result">How the quest ended.</param>
        /// <returns>One entry per pledged Deed, in rule order.</returns>
        public IReadOnlyList<DeedResolved> Calculate(IReadOnlyDictionary<DeedId, int> pledges, RulesDefinition rules, QuestResult result)
        {
            var resolved = new List<DeedResolved>();
            foreach (DeedDefinition deed in rules.Deeds)
            {
                if (!pledges.TryGetValue(deed.Id, out int stake) || stake <= 0)
                {
                    continue;
                }

                if (!_triggers.TryGetValue(deed.Trigger, out var fires))
                {
                    throw new InvalidOperationException($"No trigger rule handles {deed.Trigger}.");
                }

                bool won = fires(result);
                resolved.Add(new DeedResolved(deed.Id, stake, won, won ? stake * deed.BountyMultiplier : 0, false));
            }

            return resolved;
        }

        /// <summary>Doubles the bounty of the winning Deed that pays the most. Ties go to the first in rule order.</summary>
        /// <param name="payouts">The resolved Deeds.</param>
        /// <returns>The same list with one entry doubled, or the list unchanged when nothing won.</returns>
        public IReadOnlyList<DeedResolved> DoubleBestBounty(IReadOnlyList<DeedResolved> payouts)
        {
            int bestIndex = -1;
            for (int i = 0; i < payouts.Count; i++)
            {
                if (payouts[i].Won && (bestIndex < 0 || payouts[i].Bounty > payouts[bestIndex].Bounty))
                {
                    bestIndex = i;
                }
            }

            if (bestIndex < 0)
            {
                return payouts;
            }

            DeedResolved best = payouts[bestIndex];
            var doubled = payouts.ToList();
            doubled[bestIndex] = new DeedResolved(best.Deed, best.Stake, true, best.Bounty * 2, true);
            return doubled;
        }

        #endregion
    }
}
