using System.Text;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Presentation.UI
{
    /// <summary>The keys of the <c>ui</c> string table that the screens bind, and the names of their Smart String placeholders. The text lives in the tables.</summary>
    public static class UiKeys
    {
        #region Constants

        /// <summary>Prefix of the one-line rejection texts; the rest is the <see cref="RejectionReason"/> in snake case.</summary>
        public const string RejectPrefix = "ui.reject.";

        /// <summary>Prefix of the pad names; the rest is the <see cref="Pad"/> in snake case.</summary>
        public const string PadPrefix = "ui.pad.";

        /// <summary>Generic cancel button.</summary>
        public const string CommonCancel = "ui.common.cancel";

        /// <summary>Loading indicator.</summary>
        public const string CommonLoading = "ui.common.loading";

        /// <summary>Title screen name, buttons and tagline.</summary>
        public const string TitleName = "ui.title.name";

        /// <inheritdoc cref="TitleName" />
        public const string TitlePlay = "ui.title.play";

        /// <inheritdoc cref="TitlePlay" />
        public const string TitleDaily = "ui.title.daily";

        /// <inheritdoc cref="TitlePlay" />
        public const string TitleCourt = "ui.title.court";

        /// <inheritdoc cref="TitlePlay" />
        public const string TitleCodex = "ui.title.codex";

        /// <inheritdoc cref="TitlePlay" />
        public const string TitleStore = "ui.title.store";

        /// <inheritdoc cref="TitlePlay" />
        public const string TitleSettings = "ui.title.settings";

        /// <inheritdoc cref="TitlePlay" />
        public const string TitleTagline = "ui.title.tagline";

        /// <summary>HUD texts.</summary>
        public const string HudQuest = "ui.hud.quest";

        /// <inheritdoc cref="HudQuest" />
        public const string HudTreats = "ui.hud.treats";

        /// <inheritdoc cref="HudQuest" />
        public const string HudLoan = "ui.hud.loan";

        /// <inheritdoc cref="HudQuest" />
        public const string HudTributeDue = "ui.hud.tribute_due";

        /// <inheritdoc cref="HudQuest" />
        public const string HudMark = "ui.hud.mark";

        /// <inheritdoc cref="HudQuest" />
        public const string HudNoMark = "ui.hud.no_mark";

        /// <inheritdoc cref="HudQuest" />
        public const string HudCarried = "ui.hud.carried";

        /// <inheritdoc cref="HudQuest" />
        public const string HudRank = "ui.hud.rank";

        /// <inheritdoc cref="HudQuest" />
        public const string HudLives = "ui.hud.lives";

        /// <summary>Run screen buttons, tags and hints.</summary>
        public const string RunRoll = "ui.run.roll";

        /// <inheritdoc cref="RunRoll" />
        public const string RunRollForMark = "ui.run.roll_for_mark";

        /// <inheritdoc cref="RunRoll" />
        public const string RunAccept = "ui.run.accept";

        /// <inheritdoc cref="RunRoll" />
        public const string RunRerollBoth = "ui.run.reroll_both";

        /// <inheritdoc cref="RunRoll" />
        public const string RunRerollOne = "ui.run.reroll_one";

        /// <inheritdoc cref="RunRoll" />
        public const string RunPickDie = "ui.run.pick_die";

        /// <inheritdoc cref="RunRoll" />
        public const string RunNextQuest = "ui.run.next_quest";

        /// <inheritdoc cref="RunRoll" />
        public const string RunQuickPlans = "ui.run.quick_plans";

        /// <inheritdoc cref="RunRoll" />
        public const string RunPledgeHint = "ui.run.pledge_hint";

        /// <inheritdoc cref="RunRoll" />
        public const string RunBuyHint = "ui.run.buy_hint";

        /// <inheritdoc cref="RunRoll" />
        public const string RunChoosePad = "ui.run.choose_pad";

        /// <inheritdoc cref="RunRoll" />
        public const string RunPadRecommended = "ui.run.pad_recommended";

        /// <inheritdoc cref="RunRoll" />
        public const string RunAbandon = "ui.run.abandon";

        /// <inheritdoc cref="RunRoll" />
        public const string RunAbandonConfirm = "ui.run.abandon_confirm";

        /// <inheritdoc cref="RunRoll" />
        public const string RunCost = "ui.run.cost";

        /// <inheritdoc cref="RunRoll" />
        public const string RunBounty = "ui.run.bounty";

        /// <summary>Quest summary lines.</summary>
        public const string SummaryQuestWon = "ui.summary.quest_won";

        /// <inheritdoc cref="SummaryQuestWon" />
        public const string SummaryQuestLost = "ui.summary.quest_lost";

        /// <inheritdoc cref="SummaryQuestWon" />
        public const string SummaryWinnings = "ui.summary.winnings";

        /// <inheritdoc cref="SummaryQuestWon" />
        public const string SummaryTributePaid = "ui.summary.tribute_paid";

        /// <inheritdoc cref="SummaryQuestWon" />
        public const string SummaryShortfall = "ui.summary.shortfall";

        /// <inheritdoc cref="SummaryQuestWon" />
        public const string SummaryLifeLost = "ui.summary.life_lost";

        /// <inheritdoc cref="SummaryQuestWon" />
        public const string SummaryArtLost = "ui.summary.art_lost";

        /// <inheritdoc cref="SummaryQuestWon" />
        public const string SummaryCarriedForward = "ui.summary.carried_forward";

        /// <summary>Run end lines and buttons.</summary>
        public const string RunEndTitle = "ui.run_end.title";

        /// <inheritdoc cref="RunEndTitle" />
        public const string RunEndQuestReached = "ui.run_end.quest_reached";

        /// <inheritdoc cref="RunEndTitle" />
        public const string RunEndRank = "ui.run_end.rank";

        /// <inheritdoc cref="RunEndTitle" />
        public const string RunEndBest = "ui.run_end.best";

        /// <inheritdoc cref="RunEndTitle" />
        public const string RunEndPlayAgain = "ui.run_end.play_again";

        /// <inheritdoc cref="RunEndTitle" />
        public const string RunEndShare = "ui.run_end.share";

        /// <inheritdoc cref="RunEndTitle" />
        public const string RunEndHome = "ui.run_end.home";

        /// <summary>The Baron's offer.</summary>
        public const string BorrowTitle = "ui.borrow.title";

        /// <inheritdoc cref="BorrowTitle" />
        public const string BorrowBody = "ui.borrow.body";

        /// <inheritdoc cref="BorrowTitle" />
        public const string BorrowBodyFree = "ui.borrow.body_free";

        /// <inheritdoc cref="BorrowTitle" />
        public const string BorrowAccept = "ui.borrow.accept";

        /// <inheritdoc cref="BorrowTitle" />
        public const string BorrowDecline = "ui.borrow.decline";

        /// <inheritdoc cref="BorrowTitle" />
        public const string BorrowUnavailable = "ui.borrow.unavailable";

        /// <summary>Smart String placeholder names, as written in the table text.</summary>
        public const string ArgQuest = "quest";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgCount = "count";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgLoan = "loan";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgAmount = "amount";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgMark = "mark";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgRank = "rank";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgBounty = "bounty";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgCost = "cost";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgHazard = "hazard";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgArt = "art";

        #endregion

        #region Public Methods

        /// <summary>The key of a pad's name.</summary>
        /// <param name="pad">The pad.</param>
        /// <returns>For example <c>ui.pad.big_pad</c>.</returns>
        public static string Pad(Pad pad) => PadPrefix + SnakeCase(pad.ToString());

        /// <summary>The key of a rejection's one-liner.</summary>
        /// <param name="reason">Why the engine said no.</param>
        /// <returns>For example <c>ui.reject.not_enough_treats</c>.</returns>
        public static string Rejection(RejectionReason reason) => RejectPrefix + SnakeCase(reason.ToString());

        /// <summary>Turns a Pascal-case name into snake case: <c>DieIndexOutOfRange</c> becomes <c>die_index_out_of_range</c>.</summary>
        /// <param name="pascal">The name.</param>
        /// <returns>The snake-case name.</returns>
        public static string SnakeCase(string pascal)
        {
            var builder = new StringBuilder(pascal.Length + 4);
            for (int i = 0; i < pascal.Length; i++)
            {
                char c = pascal[i];
                if (char.IsUpper(c) && i > 0)
                {
                    builder.Append('_');
                }

                builder.Append(char.ToLowerInvariant(c));
            }

            return builder.ToString();
        }

        #endregion
    }
}
