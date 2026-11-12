using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Core.Traits;

namespace CatsDice.Core.Engine
{
    /// <summary>
    /// What the quest in progress is worth before the dice decide it: the tribute the Baron will want, what the pledges
    /// collect on a won quest and what is kept, or still missing, once the tribute is paid. It is computed by the same
    /// payout and tribute rules the engine settles with, so the screen shows the engine's numbers and never its own.
    /// </summary>
    public sealed record QuestLedger
    {
        #region Constructors

        private QuestLedger(int loan, int tributeIfWon, int tributeIfLost, int collectIfWonByMark, int collectIfWonOnOpening, bool curiosityHeld)
        {
            Loan = loan;
            TributeIfWon = tributeIfWon;
            TributeIfLost = tributeIfLost;
            CollectIfWonByMark = collectIfWonByMark;
            CollectIfWonOnOpening = collectIfWonOnOpening;
            CuriosityHeld = curiosityHeld;
        }

        #endregion

        #region Properties

        /// <summary>Treats the Baron lent this quest.</summary>
        public int Loan { get; }

        /// <summary>Treats owed after a won quest, with Curiosity applied when it is held.</summary>
        public int TributeIfWon { get; }

        /// <summary>Treats owed after a lost quest. A lost quest collects nothing, so this is also its shortfall.</summary>
        public int TributeIfLost { get; }

        /// <summary>Stakes and bounties collected when the quest is won by hitting the Mark.</summary>
        public int CollectIfWonByMark { get; }

        /// <summary>Stakes and bounties collected when the quest is won on the opening roll, by the leanest winning total.</summary>
        public int CollectIfWonOnOpening { get; }

        /// <summary>The least a won quest collects, whichever way it is won.</summary>
        public int CollectIfWon => Math.Min(CollectIfWonByMark, CollectIfWonOnOpening);

        /// <summary>Treats left after the tribute on the leanest won quest; 0 when the win does not cover it.</summary>
        public int KeptIfWon => Math.Max(0, CollectIfWon - TributeIfWon);

        /// <summary>Treats missing after the leanest won quest; 0 when every win covers the tribute.</summary>
        public int ShortIfWon => Math.Max(0, TributeIfWon - CollectIfWon);

        /// <summary>True when every way of winning pays the tribute in full, so only a lost quest costs a life.</summary>
        public bool WinCoversTribute => ShortIfWon == 0;

        /// <summary>Whether Curiosity is held: tribute once on a won quest, a life on a lost one.</summary>
        public bool CuriosityHeld { get; }

        #endregion

        #region Public Methods

        /// <summary>Computes the ledger of the quest in progress from the pledges and Arts as they stand.</summary>
        /// <param name="state">The run.</param>
        /// <param name="effective">The rules after the cat's traits.</param>
        /// <returns>The ledger.</returns>
        public static QuestLedger For(RunState state, EffectiveRules effective)
        {
            if (state is null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (effective is null)
            {
                throw new ArgumentNullException(nameof(effective));
            }

            RulesDefinition rules = effective.Rules;
            ArtDefinition? curiosity = rules.FindArtWithEffect(ArtEffect.CuriosityTribute);
            bool curiosityHeld = curiosity != null && state.Owns(curiosity.Id);
            ArtDefinition? zoomies = rules.FindArtWithEffect(ArtEffect.DoubleBestBounty);
            bool doubleBest = zoomies != null && state.Owns(zoomies.Id);

            var tribute = new TributeResolver();
            int tributeIfWon = tribute.Settle(state.Loan, 0, effective, curiosityHeld, QuestOutcome.Won).Owed;
            int tributeIfLost = tribute.Settle(state.Loan, 0, effective, curiosityHeld, QuestOutcome.Lost).Owed;

            var payouts = new PayoutCalculator();
            int byMark = Collect(payouts, state, rules, new QuestResult(QuestOutcome.Won, true, MarkOpening(rules)), doubleBest);
            int onOpening = rules.WinningOpenings
                .Select(total => Collect(payouts, state, rules, new QuestResult(QuestOutcome.Won, false, RollTotalling(total)), doubleBest))
                .DefaultIfEmpty(byMark)
                .Min();

            return new QuestLedger(state.Loan, tributeIfWon, tributeIfLost, byMark, onOpening, curiosityHeld);
        }

        #endregion

        #region Private Methods

        private static int Collect(PayoutCalculator payouts, RunState state, RulesDefinition rules, QuestResult result, bool doubleBest)
        {
            IReadOnlyList<DeedResolved> resolved = payouts.Calculate(state.Pledges, rules, result);
            if (doubleBest)
            {
                resolved = payouts.DoubleBestBounty(resolved);
            }

            return resolved.Sum(payout => payout.Collected);
        }

        /// <summary>An opening roll that neither wins nor loses, so only the Deeds that pay on the Mark fire.</summary>
        private static DiceRoll MarkOpening(RulesDefinition rules)
        {
            for (int total = RulesDefinition.MinTotal; total <= RulesDefinition.MaxTotal; total++)
            {
                DiceRoll roll = RollTotalling(total);
                if (!rules.WinningOpenings.Contains(total) && !rules.LosingOpenings.Contains(total) && !roll.IsDoubleOnes)
                {
                    return roll;
                }
            }

            throw new InvalidOperationException("Every opening total wins or loses outright; no Mark can be set under these rules.");
        }

        private static DiceRoll RollTotalling(int total)
        {
            int die1 = Math.Max(1, total - DiceRoll.Faces);
            return new DiceRoll(die1, total - die1);
        }

        #endregion
    }
}
