using System;
using CatsDice.Core.Traits;

namespace CatsDice.Core.State
{
    /// <summary>
    /// The Baron's terms for one quest: what he lends and the factor his tribute carries. The loan grows by a fixed step
    /// each quest; the tribute is a multiple of the quest number. A boss quest and a room twist can scale both.
    /// </summary>
    public sealed record QuestTerms
    {
        /// <summary>The terms before any quest: nothing lent, nothing owed.</summary>
        public static QuestTerms None { get; } = new QuestTerms(0, 0, 1);

        /// <summary>Creates terms.</summary>
        /// <param name="quest">The quest number.</param>
        /// <param name="loan">Treats the Baron lends for the quest.</param>
        /// <param name="factor">What the loan and the tribute were scaled by, at least 1.</param>
        /// <exception cref="ArgumentOutOfRangeException">The loan is negative or the factor below 1.</exception>
        public QuestTerms(int quest, int loan, int factor)
        {
            if (loan < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(loan), loan, "A loan cannot be negative.");
            }

            if (factor < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(factor), factor, "The factor is at least 1.");
            }

            Quest = quest;
            Loan = loan;
            Factor = factor;
        }

        /// <summary>The quest number.</summary>
        public int Quest { get; }

        /// <summary>Treats the Baron lends for the quest.</summary>
        public int Loan { get; }

        /// <summary>What the loan and the tribute were scaled by: the boss quest, the room's twist, or both.</summary>
        public int Factor { get; }

        /// <summary>The terms of a quest under effective rules.</summary>
        /// <param name="quest">The quest number, at least 1.</param>
        /// <param name="rules">The rules of the room the quest is played in.</param>
        /// <param name="isBossQuest">Whether the quest is a room's boss quest.</param>
        /// <returns>The terms.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The quest is below 1.</exception>
        public static QuestTerms For(int quest, EffectiveRules rules, bool isBossQuest)
        {
            if (rules is null)
            {
                throw new ArgumentNullException(nameof(rules));
            }

            if (quest < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(quest), quest, "Quests start at 1.");
            }

            int factor = rules.LoanAndTributeFactor * (isBossQuest ? rules.Rules.BossLoanAndTributeFactor : 1);
            int loan = (rules.Rules.FirstLoan + rules.Rules.LoanStep * (quest - 1)) * factor + rules.ExtraLoanPerQuest;
            return new QuestTerms(quest, loan, factor);
        }

        /// <summary>The tribute owed at a multiplier: the quest number times it, scaled by the factor, plus the extra.</summary>
        /// <param name="multiplier">Times the quest number; the rules' tribute multiplier, or Curiosity's.</param>
        /// <param name="extra">Treats added by traits and twists, not scaled.</param>
        /// <returns>Treats owed.</returns>
        public int Tribute(int multiplier, int extra) => Quest * multiplier * Factor + extra;
    }
}
