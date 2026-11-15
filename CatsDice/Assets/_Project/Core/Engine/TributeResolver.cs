using System;
using CatsDice.Core.Events;
using CatsDice.Core.State;
using CatsDice.Core.Traits;

namespace CatsDice.Core.Engine
{
    /// <summary>Pure arithmetic of the tribute: what the Baron is owed, what gets paid, what is carried on.</summary>
    internal sealed class TributeResolver
    {
        /// <summary>Settles the tribute for a quest.</summary>
        /// <param name="terms">The Baron's terms for the quest.</param>
        /// <param name="treats">Treats collected from the Deeds.</param>
        /// <param name="rules">The effective rules of the room.</param>
        /// <param name="curiosityHeld">Whether Curiosity is owned at tribute time.</param>
        /// <param name="outcome">How the quest ended.</param>
        /// <returns>The settlement. A shortfall means the player gave everything and still owes; what is carried stops at the rules' carry cap.</returns>
        public TributePaid Settle(QuestTerms terms, int treats, EffectiveRules rules, bool curiosityHeld, QuestOutcome outcome)
        {
            if (terms is null)
            {
                throw new ArgumentNullException(nameof(terms));
            }

            if (treats < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(treats), treats, "Treats cannot be negative.");
            }

            // Curiosity only softens the tribute on a won quest; on a lost quest it costs a life instead. Rule as written.
            bool curiosityApplied = curiosityHeld && outcome == QuestOutcome.Won;
            int multiplier = curiosityApplied ? rules.Rules.CuriosityTributeMultiplier : rules.Rules.TributeMultiplier;
            int owed = terms.Tribute(multiplier, rules.ExtraTributePerQuest);
            int paid = Math.Min(owed, treats);
            int carried = Math.Min(treats - paid, rules.Rules.CarryCap);
            return new TributePaid(owed, paid, carried, curiosityApplied);
        }
    }
}
