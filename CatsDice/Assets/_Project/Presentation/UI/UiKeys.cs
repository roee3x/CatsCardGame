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

        /// <summary>The House strip on the title: its heading and the hint under it.</summary>
        public const string TitleHouse = "ui.title.house";

        /// <inheritdoc cref="TitleHouse" />
        public const string TitleHouseHint = "ui.title.house_hint";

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

        /// <inheritdoc cref="HudQuest" />
        public const string HudRoom = "ui.hud.room";

        /// <inheritdoc cref="HudQuest" />
        public const string HudQuestBoss = "ui.hud.quest_boss";

        /// <summary>The banner above the dice: a room entered, a boss quest, a room conquered.</summary>
        public const string BannerRoomEntered = "ui.banner.room_entered";

        /// <inheritdoc cref="BannerRoomEntered" />
        public const string BannerBoss = "ui.banner.boss";

        /// <inheritdoc cref="BannerRoomEntered" />
        public const string BannerRoomConquered = "ui.banner.room_conquered";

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

        /// <summary>The title of the Whisker Sense meter under the dice.</summary>
        public const string RunWhiskerSense = "ui.run.whisker_sense";

        /// <summary>Hint under the dice while a full meter lets them be nudged.</summary>
        public const string RunNudgeHint = "ui.run.nudge_hint";

        /// <summary>Hint under the dice while a full meter meets a hunt seven, which stands.</summary>
        public const string RunNudgeSeven = "ui.run.nudge_seven";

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

        /// <inheritdoc cref="SummaryQuestWon" />
        public const string SummaryRoomConquered = "ui.summary.room_conquered";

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

        /// <inheritdoc cref="RunEndTitle" />
        public const string RunEndUnlock = "ui.run_end.unlock";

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

        /// <summary>The prompt above the dice: what to do in this phase.</summary>
        public const string PromptPledging = "ui.prompt.pledging";

        /// <inheritdoc cref="PromptPledging" />
        public const string PromptPledgingLanding = "ui.prompt.pledging_landing";

        /// <inheritdoc cref="PromptPledging" />
        public const string PromptMarkHunt = "ui.prompt.mark_hunt";

        /// <inheritdoc cref="PromptPledging" />
        public const string PromptMarkHuntDoubles = "ui.prompt.mark_hunt_doubles";

        /// <inheritdoc cref="PromptPledging" />
        public const string PromptRollPending = "ui.prompt.roll_pending";

        /// <inheritdoc cref="PromptPledging" />
        public const string PromptRollPendingNudge = "ui.prompt.roll_pending_nudge";

        /// <inheritdoc cref="PromptPledging" />
        public const string PromptRollPendingBoth = "ui.prompt.roll_pending_both";

        /// <summary>The ledger under the HUD: what the quest is worth as pledged.</summary>
        public const string LedgerTribute = "ui.ledger.tribute";

        /// <inheritdoc cref="LedgerTribute" />
        public const string LedgerTributeCuriosity = "ui.ledger.tribute_curiosity";

        /// <inheritdoc cref="LedgerTribute" />
        public const string LedgerWinKeeps = "ui.ledger.win_keeps";

        /// <inheritdoc cref="LedgerTribute" />
        public const string LedgerWinEven = "ui.ledger.win_even";

        /// <inheritdoc cref="LedgerTribute" />
        public const string LedgerWinShort = "ui.ledger.win_short";

        /// <inheritdoc cref="LedgerTribute" />
        public const string LedgerLose = "ui.ledger.lose";

        /// <summary>The verdict under the dice: what the roll just did.</summary>
        public const string VerdictOpeningWon = "ui.verdict.opening_won";

        /// <inheritdoc cref="VerdictOpeningWon" />
        public const string VerdictOpeningLost = "ui.verdict.opening_lost";

        /// <inheritdoc cref="VerdictOpeningWon" />
        public const string VerdictMarkSet = "ui.verdict.mark_set";

        /// <inheritdoc cref="VerdictOpeningWon" />
        public const string VerdictLanded = "ui.verdict.landed";

        /// <inheritdoc cref="VerdictOpeningWon" />
        public const string VerdictMarkHit = "ui.verdict.mark_hit";

        /// <inheritdoc cref="VerdictOpeningWon" />
        public const string VerdictSevenOut = "ui.verdict.seven_out";

        /// <inheritdoc cref="VerdictOpeningWon" />
        public const string VerdictMarkMiss = "ui.verdict.mark_miss";

        /// <inheritdoc cref="VerdictOpeningWon" />
        public const string VerdictDoublesHit = "ui.verdict.doubles_hit";

        /// <inheritdoc cref="VerdictOpeningWon" />
        public const string VerdictTributePaid = "ui.verdict.tribute_paid";

        /// <inheritdoc cref="VerdictOpeningWon" />
        public const string VerdictTributeShort = "ui.verdict.tribute_short";

        /// <summary>The quest summary's cause line: the roll that decided it.</summary>
        public const string SummaryCauseOpeningWon = "ui.summary.cause_opening_won";

        /// <inheritdoc cref="SummaryCauseOpeningWon" />
        public const string SummaryCauseOpeningLost = "ui.summary.cause_opening_lost";

        /// <inheritdoc cref="SummaryCauseOpeningWon" />
        public const string SummaryCauseMarkHit = "ui.summary.cause_mark_hit";

        /// <inheritdoc cref="SummaryCauseOpeningWon" />
        public const string SummaryCauseSevenOut = "ui.summary.cause_seven_out";

        /// <inheritdoc cref="SummaryCauseOpeningWon" />
        public const string SummaryCauseDoublesHit = "ui.summary.cause_doubles_hit";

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

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgTotal = "total";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgWins = "wins";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgLoses = "loses";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgSeven = "seven";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgKept = "kept";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgShort = "short";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgPaid = "paid";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgLost = "lost";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgCarried = "carried";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgTribute = "tribute";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgCuriosityTribute = "curiosity_tribute";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgRoom = "room";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgBoss = "boss";

        /// <inheritdoc cref="ArgQuest" />
        public const string ArgTwist = "twist";

        /// <summary>A House upgrade's name.</summary>
        public const string ArgUpgrade = "upgrade";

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
