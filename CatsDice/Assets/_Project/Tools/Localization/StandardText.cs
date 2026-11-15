using System.Collections.Generic;
using CatsDice.Data.Localization;

namespace CatsDice.Tools.Localization
{
    /// <summary>
    /// The English source text, one list per string table in <see cref="TextTables"/>. Placeholder writing in Sir
    /// Pounce's voice (a house cat who decided he is a knight) and the Baron's (the senior cat, dry). Family friendly:
    /// Treats, lives and quests, never money or death. Braces are Smart String placeholders filled by the presenter.
    /// </summary>
    public static class StandardText
    {
        #region Properties

        /// <summary>The entries of every table, keyed by table name.</summary>
        public static IReadOnlyDictionary<string, IReadOnlyList<TextEntry>> Tables { get; } = new Dictionary<string, IReadOnlyList<TextEntry>>
        {
            [TextTables.Ui] = BuildUi(),
            [TextTables.Game] = BuildGame(),
            [TextTables.Barks] = BuildBarks(),
            [TextTables.Store] = BuildStore(),
            [TextTables.Codex] = BuildCodex(),
        };

        #endregion

        #region Private Methods

        private static IReadOnlyList<TextEntry> BuildUi() => new[]
        {
            new TextEntry("ui.common.ok", "OK", "Generic confirm button."),
            new TextEntry("ui.common.back", "Back", "Generic back button."),
            new TextEntry("ui.common.close", "Close", "Generic close button."),
            new TextEntry("ui.common.cancel", "Cancel", "Generic cancel button."),
            new TextEntry("ui.common.continue", "Continue", "Generic continue button."),
            new TextEntry("ui.common.loading", "Fetching the dice...", "Loading indicator. Light tone."),

            new TextEntry("ui.title.play", "New Run", "Title screen: start a free run."),
            new TextEntry("ui.title.daily", "Quest of the Day", "Title screen: the daily ranked run."),
            new TextEntry("ui.title.court", "The Court", "Title screen: the cat roster."),
            new TextEntry("ui.title.codex", "Hazard Codex", "Title screen: the collection of misadventures."),
            new TextEntry("ui.title.store", "Store", "Title screen: the store."),
            new TextEntry("ui.title.settings", "Settings", "Title screen: settings."),
            new TextEntry("ui.title.tagline", "A dice quest for a very confident cat.", "Title screen subtitle."),
            new TextEntry("ui.title.house", "The House", "Title screen: heading of the strip that lists the rooms and the upgrade each one unlocks."),
            new TextEntry("ui.title.house_hint", "Win a room's boss quest and its upgrade is yours in every run.", "Title screen: hint under the House strip."),

            new TextEntry("ui.hud.quest", "Quest {quest}", "HUD. quest = current quest number."),
            new TextEntry("ui.hud.treats", "{count:plural:{} Treat|{} Treats}", "HUD. count = Treats at hand. Plural forms."),
            new TextEntry("ui.hud.loan", "Loan {loan}", "HUD. loan = Treats the Baron lent this quest."),
            new TextEntry("ui.hud.tribute_due", "Tribute {amount}", "HUD. amount = Treats the Baron wants back when the quest is won."),
            new TextEntry("ui.hud.mark", "The Mark {mark}", "HUD. mark = the number to roll again."),
            new TextEntry("ui.hud.no_mark", "Opening roll", "HUD, before the Mark is set."),
            new TextEntry("ui.hud.carried", "Carried {amount}", "HUD. amount = Treats kept from the last quest."),
            new TextEntry("ui.hud.rank", "{rank}", "HUD. rank = the rank name from the game table."),
            new TextEntry("ui.hud.lives", "Lives", "HUD label over the paw print."),
            new TextEntry("ui.hud.room", "{room}", "HUD. room = the room name from the game table."),
            new TextEntry("ui.hud.quest_boss", "Quest {quest}: {boss}", "HUD on a boss quest. quest = current quest number, boss = the room's hazard name."),

            new TextEntry("ui.run.roll", "Roll", "The big dice button, opening roll."),
            new TextEntry("ui.run.roll_for_mark", "Roll for the Mark", "The big dice button while hunting the Mark."),
            new TextEntry("ui.run.accept", "Keep", "Keep the roll when a reroll Art is owned."),
            new TextEntry("ui.run.reroll_both", "Reroll both", "Use Paw Swat."),
            new TextEntry("ui.run.reroll_one", "Reroll one", "Use Whisker Twitch; the player then taps a die."),
            new TextEntry("ui.run.pick_die", "Tap the one you want to reroll", "Prompt after choosing Whisker Twitch: pick which of the two dice."),
            new TextEntry("ui.run.whisker_sense", "Whisker Sense", "Title of the three-notch meter under the dice; one notch fills per roll, the meter empties each quest."),
            new TextEntry("ui.run.nudge_hint", "Whisker Sense is full. Tap one of the dice to turn it up a face, hold to turn it down.", "Hint under the dice while a full meter lets a pending roll be nudged."),
            new TextEntry("ui.run.nudge_seven", "A {seven} stands. Whisker Sense cannot move it.", "Hint under the dice while a full meter meets a hunt seven. seven = the total that loses."),
            new TextEntry("ui.run.next_quest", "Next Quest", "Button after a quest is settled."),
            new TextEntry("ui.run.quick_plans", "Quick Plans", "Label over the three plan buttons."),
            new TextEntry("ui.run.pledge_hint", "Tap a Deed to pledge a Treat. Hold to clear it.", "Hint under the Deed tray."),
            new TextEntry("ui.run.buy_hint", "Tap an Art to buy it. Tap again before rolling to refund.", "Hint under the Arts."),
            new TextEntry("ui.run.choose_pad", "Choose a pad to give up", "Life loss: pick which pad (and its Art) is lost."),
            new TextEntry("ui.run.pad_recommended", "Recommended", "Tag on the suggested pad."),
            new TextEntry("ui.run.abandon", "Abandon Run", "Menu button during a run."),
            new TextEntry("ui.run.abandon_confirm", "Leave the quest? The Baron will remember.", "Confirm dialog body."),
            new TextEntry("ui.run.cost", "{cost}", "Price tag on an Art. cost = Treats."),
            new TextEntry("ui.run.bounty", "x{bounty}", "Bounty tag on a Deed. bounty = multiplier."),

            new TextEntry("ui.summary.quest_won", "Quest won!", "Quest summary headline."),
            new TextEntry("ui.summary.quest_lost", "Quest lost", "Quest summary headline."),
            new TextEntry("ui.summary.winnings", "Bounty {amount}", "Quest summary. amount = Treats collected."),
            new TextEntry("ui.summary.tribute_paid", "Tribute paid {amount}", "Quest summary. amount = Treats handed to the Baron."),
            new TextEntry("ui.summary.shortfall", "Short by {amount}", "Quest summary when the tribute could not be paid."),
            new TextEntry("ui.summary.life_lost", "A life lost to {hazard}", "Quest summary. hazard = hazard name."),
            new TextEntry("ui.summary.art_lost", "{art} is gone with it", "Quest summary. art = Art name bound to the lost pad."),
            new TextEntry("ui.summary.carried_forward", "{amount} carried to the next quest", "Quest summary."),
            new TextEntry("ui.summary.room_conquered", "The {room} is yours now.", "Quest summary when a boss quest is won. room = room name."),

            new TextEntry("ui.run_end.title", "Run over", "Run summary headline."),
            new TextEntry("ui.run_end.quest_reached", "Quest {quest} reached", "Run summary. quest = score."),
            new TextEntry("ui.run_end.rank", "The Baron names you {rank}", "Run summary. rank = rank name."),
            new TextEntry("ui.run_end.best", "Best {quest}", "Run summary. quest = personal best."),
            new TextEntry("ui.run_end.play_again", "Again!", "Button."),
            new TextEntry("ui.run_end.share", "Share", "Button."),
            new TextEntry("ui.run_end.home", "Home", "Button back to the title."),
            new TextEntry("ui.run_end.unlock", "{room} conquered: {upgrade} is yours in every run.", "Run summary, one line per room conquered for the first time. room = room name, upgrade = upgrade name."),

            new TextEntry("ui.borrow.title", "Borrow a Life?", "Last-life dialog headline."),
            new TextEntry("ui.borrow.body", "The Baron will lend one life. Once. Watch a short message from his sponsors first.", "Last-life dialog body; the rewarded ad."),
            new TextEntry("ui.borrow.accept", "Borrow a Life", "Button."),
            new TextEntry("ui.borrow.decline", "Accept my fate", "Button."),
            new TextEntry("ui.borrow.unavailable", "The Baron is asleep. No loans today.", "Shown when no ad is available."),

            new TextEntry("ui.daily.title", "Quest of the Day", "Daily screen headline."),
            new TextEntry("ui.daily.ranked", "Ranked attempt", "Button: the one ranked run."),
            new TextEntry("ui.daily.practice", "Practice run", "Button: unranked run on the same seed."),
            new TextEntry("ui.daily.done", "Ranked attempt done. Practice is open.", "Status after the ranked run."),
            new TextEntry("ui.daily.leaderboard", "Today's Court", "Leaderboard headline."),
            new TextEntry("ui.daily.streak", "Streak {days}", "days = consecutive days played."),
            new TextEntry("ui.daily.percentile", "Top {percent}% of cats today", "percent = percentile."),
            new TextEntry("ui.daily.countdown", "New quest in {time}", "time = formatted countdown."),
            new TextEntry("ui.daily.cat_of_the_day", "Today's cat {cat}", "cat = cat name."),

            new TextEntry("ui.court.title", "The Court", "Roster screen headline."),
            new TextEntry("ui.court.choose", "Choose", "Button: pick this cat."),
            new TextEntry("ui.court.chosen", "Chosen", "Tag on the selected cat."),
            new TextEntry("ui.court.locked", "Locked", "Tag on a locked cat."),
            new TextEntry("ui.court.unlock", "Unlock for {price} Yarn", "Button. price = Yarn cost."),
            new TextEntry("ui.court.yarn", "Yarn {amount}", "Meta currency counter."),

            new TextEntry("ui.codex.title", "Hazard Codex", "Codex screen headline."),
            new TextEntry("ui.codex.locked", "Not yet survived", "Locked codex entry."),
            new TextEntry("ui.codex.progress", "{found} of {total} tales", "found/total = codex counters."),
            new TextEntry("ui.codex.hint", "Lose a life to a hazard to unlock its tale.", "Codex screen hint."),

            new TextEntry("ui.settings.title", "Settings", "Settings headline."),
            new TextEntry("ui.settings.sound", "Sound", "Toggle."),
            new TextEntry("ui.settings.haptics", "Haptics", "Toggle."),
            new TextEntry("ui.settings.language", "Language", "Dropdown label."),
            new TextEntry("ui.settings.pseudo_locale", "Pseudo-locale (development)", "Toggle, development builds only."),
            new TextEntry("ui.settings.credits", "Credits", "Button."),
            new TextEntry("ui.settings.restore", "Restore purchases", "Button."),
            new TextEntry("ui.settings.version", "Version {version}", "version = app version."),

            new TextEntry("ui.title.name", "Cats Dice", "The game name on the title screen. Working title."),
            new TextEntry("ui.borrow.body_free", "The Baron will lend one life. Once. No strings attached, for a cat of your standing.", "Last-life dialog body when ads are removed."),
            new TextEntry("ui.pad.toe1", "First toe", "Pad name; Paw Swat binds here."),
            new TextEntry("ui.pad.toe2", "Second toe", "Pad name; Whisker Twitch binds here."),
            new TextEntry("ui.pad.toe3", "Third toe", "Pad name; Land on Your Feet binds here."),
            new TextEntry("ui.pad.toe4", "Fourth toe", "Pad name; Zoomies binds here."),
            new TextEntry("ui.pad.big_pad", "Big pad", "Pad name; Curiosity binds here."),
            new TextEntry("ui.reject.wrong_phase", "Not the moment for that.", "Toast when an action does not fit the phase."),
            new TextEntry("ui.reject.run_ended", "The run is over.", "Toast."),
            new TextEntry("ui.reject.unknown_deed", "No such Deed.", "Toast; should not happen."),
            new TextEntry("ui.reject.unknown_art", "No such Art.", "Toast; should not happen."),
            new TextEntry("ui.reject.unknown_plan", "No such plan.", "Toast; should not happen."),
            new TextEntry("ui.reject.target_is_default_deed", "Charge! already holds the rest.", "Toast when pledging onto Charge!."),
            new TextEntry("ui.reject.nothing_to_move", "No Treats left to pledge.", "Toast."),
            new TextEntry("ui.reject.not_enough_treats", "Not enough Treats.", "Toast when buying an Art."),
            new TextEntry("ui.reject.art_already_owned", "You already own that Art.", "Toast."),
            new TextEntry("ui.reject.art_not_owned", "You do not own that Art.", "Toast."),
            new TextEntry("ui.reject.art_not_bought_this_quest", "Only Arts bought this quest can be refunded.", "Toast."),
            new TextEntry("ui.reject.pad_lost", "That pad is gone, and its Art with it.", "Toast when buying onto a lost pad."),
            new TextEntry("ui.reject.art_not_reroll", "That Art does not reroll.", "Toast."),
            new TextEntry("ui.reject.die_index_required", "Pick the one you want to reroll.", "Toast."),
            new TextEntry("ui.reject.die_index_not_allowed", "That Art rerolls both dice.", "Toast."),
            new TextEntry("ui.reject.die_index_out_of_range", "There are only two dice.", "Toast."),
            new TextEntry("ui.reject.pad_not_intact", "That pad is already lost.", "Toast when giving up a lost pad."),
            new TextEntry("ui.reject.cannot_borrow", "The Baron lends once, and not on this run.", "Toast."),
            new TextEntry("ui.reject.whisker_sense_not_ready", "Whisker Sense is not full yet.", "Toast when nudging before the meter fills."),
            new TextEntry("ui.reject.nudge_direction_invalid", "A nudge turns the dice one face up or down, no more.", "Toast; should not happen from the screen."),
            new TextEntry("ui.reject.nudge_off_the_die", "That one cannot turn any further.", "Toast when nudging a 6 up or a 1 down."),
            new TextEntry("ui.reject.cannot_nudge_off_seven", "A seven stands. Whisker Sense cannot move it.", "Toast when nudging a hunt roll that shows the losing total."),

            new TextEntry("ui.tutorial.roll", "Tap the dice to roll.", "Tutorial quest 1."),
            new TextEntry("ui.tutorial.pledge", "Try pledging to Mouse Hunt.", "Tutorial quest 2."),
            new TextEntry("ui.tutorial.buy", "Buy Paw Swat for a reroll.", "Tutorial quest 3."),
            new TextEntry("ui.tutorial.plans", "Quick Plans place every Treat in one tap.", "Tutorial quest 4."),

            new TextEntry("ui.prompt.pledging", "Place your Treats, then roll. {wins} wins. {loses} loses. Anything else sets the Mark.", "Prompt above the dice before the opening roll. wins/loses = the opening totals, e.g. 7 / 11."),
            new TextEntry("ui.prompt.pledging_landing", "Place your Treats, then roll. {wins} wins. {loses} would lose, but {art} turns it into the Mark. Anything else sets the Mark.", "Prompt before the opening roll while Land on Your Feet is held. art = the Art's name."),
            new TextEntry("ui.prompt.mark_hunt", "Roll {mark} again to win. {seven} loses.", "Prompt above the dice while hunting the Mark. mark = the Mark, seven = the total that loses."),
            new TextEntry("ui.prompt.mark_hunt_doubles", "Roll {mark} again, or any doubles, to win. {seven} loses.", "Prompt above the dice while hunting the Mark in a room where doubles count. mark = the Mark, seven = the total that loses."),
            new TextEntry("ui.prompt.roll_pending", "Keep this roll, or spend an Art to reroll.", "Prompt above the dice while a roll waits for a decision."),
            new TextEntry("ui.prompt.roll_pending_nudge", "Keep this roll, or nudge one of the dice.", "Prompt above the dice while a roll waits and Whisker Sense is full."),
            new TextEntry("ui.prompt.roll_pending_both", "Keep this roll, spend an Art to reroll, or nudge one of the dice.", "Prompt above the dice while a roll waits with both a reroll Art and a full Whisker Sense."),

            new TextEntry("ui.banner.room_entered", "You enter the {room}. {twist}", "Banner above the dice when a room is entered. room = room name, twist = the room's one-line description."),
            new TextEntry("ui.banner.boss", "Boss quest! {boss} guards the {room}. The Baron lends {loan} and wants {tribute} back.", "Banner above the dice when a boss quest opens. boss = hazard name, room = room name, loan/tribute = Treats."),
            new TextEntry("ui.banner.room_conquered", "{room} conquered! {boss} is beaten.", "Banner above the dice when a boss quest is won."),

            new TextEntry("ui.ledger.tribute", "The Baron wants {amount} back at the end of the quest.", "Ledger line 1. amount = tribute."),
            new TextEntry("ui.ledger.tribute_curiosity", "The Baron wants {amount} back if you win, {lost} if you lose.", "Ledger line 1 with Curiosity held. amount = tribute on a win, lost = tribute on a loss."),
            new TextEntry("ui.ledger.win_keeps", "Win: collect {amount}, pay the Baron, keep {kept}.", "Ledger line 2 when a win leaves Treats over. amount = collect, kept = carried forward."),
            new TextEntry("ui.ledger.win_even", "Win: collect {amount}. All of it goes to the Baron.", "Ledger line 2 when a win pays exactly the tribute. amount = collect."),
            new TextEntry("ui.ledger.win_short", "Win: collect {amount}, still {short} short. A life is at stake even if you win.", "Ledger line 2 when a win cannot pay the tribute. amount = collect, short = shortfall."),
            new TextEntry("ui.ledger.lose", "Lose: Charge! pays nothing. Unpaid tribute costs a life.", "Ledger line 3."),

            new TextEntry("ui.verdict.opening_won", "{total}! Won on the opening roll.", "Verdict under the dice. total = the roll."),
            new TextEntry("ui.verdict.opening_lost", "{total}. Lost on the opening roll.", "Verdict under the dice. total = the roll."),
            new TextEntry("ui.verdict.mark_set", "{total}. The Mark is set: roll {mark} again before a {seven}.", "Verdict under the dice. total = the roll, mark = the Mark, seven = the losing total."),
            new TextEntry("ui.verdict.landed", "{total} would have lost, but you land on your feet. The Mark is {mark}.", "Verdict under the dice when Land on Your Feet saves the opening roll."),
            new TextEntry("ui.verdict.mark_hit", "{total}! The Mark again. Quest won.", "Verdict under the dice. total = the roll."),
            new TextEntry("ui.verdict.seven_out", "{total} before the Mark. Quest lost.", "Verdict under the dice. total = the losing total."),
            new TextEntry("ui.verdict.mark_miss", "{total}. Not the Mark, not a {seven}. Roll again.", "Verdict under the dice. total = the roll, seven = the losing total."),
            new TextEntry("ui.verdict.doubles_hit", "{total}, doubles! They count as the Mark here. Quest won.", "Verdict under the dice when doubles win in a room that allows it. total = the roll."),
            new TextEntry("ui.verdict.tribute_paid", "The Baron takes {amount}. You keep {carried}.", "Verdict when the tribute is paid. amount = tribute, carried = Treats kept."),
            new TextEntry("ui.verdict.tribute_short", "The Baron wanted {amount} and got {paid}. Short by {short}.", "Verdict when the tribute is not paid in full."),

            new TextEntry("ui.summary.cause_opening_won", "Won on the opening roll, a {total}.", "Quest summary cause line. total = the roll."),
            new TextEntry("ui.summary.cause_opening_lost", "Lost on the opening roll, a {total}.", "Quest summary cause line. total = the roll."),
            new TextEntry("ui.summary.cause_mark_hit", "The Mark was {mark}. You rolled it again.", "Quest summary cause line. mark = the Mark."),
            new TextEntry("ui.summary.cause_seven_out", "The Mark was {mark}. A {total} came first.", "Quest summary cause line. mark = the Mark, total = the losing total."),
            new TextEntry("ui.summary.cause_doubles_hit", "The Mark was {mark}. You rolled doubles, a {total}, and they count here.", "Quest summary cause line when doubles won. mark = the Mark, total = the roll."),
        };

        private static IReadOnlyList<TextEntry> BuildGame()
        {
            var entries = new List<TextEntry>();

            Named(entries, ContentKeys.Deed, "charge", "Charge!", "Pays x{bounty} when the quest is won. Unpledged Treats wait here.", "The default Deed.");
            Named(entries, ContentKeys.Deed, "mouse_hunt", "Mouse Hunt", "Pays x{bounty} when the quest is won by hitting the Mark.", "Deed.");
            Named(entries, ContentKeys.Deed, "lucky_seven", "Lucky Seven", "Pays x{bounty} when the opening roll is 7.", "Deed.");
            Named(entries, ContentKeys.Deed, "eleventh_hour", "Eleventh Hour", "Pays x{bounty} when the opening roll is 11.", "Deed.");
            Named(entries, ContentKeys.Deed, "cats_eyes", "Cat's Eyes", "Pays x{bounty} when the opening roll is double ones.", "Deed.");

            Named(entries, ContentKeys.Art, "paw_swat", "Paw Swat", "Reroll both dice, once.", "Art on toe 1.");
            Named(entries, ContentKeys.Art, "whisker_twitch", "Whisker Twitch", "Reroll one of the two dice, once.", "Art on toe 2.");
            Named(entries, ContentKeys.Art, "land_on_your_feet", "Land on Your Feet", "A losing opening roll becomes the Mark instead.", "Art on toe 3.");
            Named(entries, ContentKeys.Art, "zoomies", "Zoomies", "Doubles the bounty of your best winning Deed.", "Art on toe 4.");
            Named(entries, ContentKeys.Art, "curiosity", "Curiosity", "Won quest: pay x{curiosity_tribute} tribute instead of x{tribute}. Lost quest: lose a life as well.", "Art on the big pad. Risky.");

            Named(entries, ContentKeys.Rank, "hairball", "Hairball", "The Baron's word for a cat who has not yet earned a word.", "Rank, quests 1 to 5.");
            Named(entries, ContentKeys.Rank, "squire", "Squire", "Fetches well. Sits when told. Mostly.", "Rank, quests 6 to 8.");
            Named(entries, ContentKeys.Rank, "knight", "Knight", "Has slain at least one sock.", "Rank, quests 9 to 11.");
            Named(entries, ContentKeys.Rank, "champion", "Champion", "The armchair is yours for an afternoon.", "Rank, quests 12 to 14.");
            Named(entries, ContentKeys.Rank, "nine_lives", "Nine Lives", "Even the Baron looks up when you walk in.", "Rank, quest 15 and beyond.");

            Named(entries, ContentKeys.Hazard, "bath", "The Bath", "A sudden flood. Entirely the Squire's doing.", "Hazard of the first life lost.");
            Named(entries, ContentKeys.Hazard, "vet_carrier", "The Carrier", "A box with holes. The holes are for looking out, not for getting out.", "Hazard of the second life lost.");
            Named(entries, ContentKeys.Hazard, "the_dragon", "The Dragon", "It roars, it eats dust, it does not respect knights.", "Hazard of the third life lost. The vacuum cleaner.");
            Named(entries, ContentKeys.Hazard, "cucumber", "The Serpent", "Appears silently behind a cat at dinner. Green.", "Hazard of the fourth life lost. A cucumber.");
            Named(entries, ContentKeys.Hazard, "cone_of_shame", "The Cone", "A wide white collar awarded after the business with the houseplant.", "Hazard of the fifth life lost.");

            Named(entries, ContentKeys.Room, "living_room", "Living Room", "Any doubles count as the Mark here.", "Room, quests 1 to 5. Boss: the Bath.");
            Named(entries, ContentKeys.Room, "kitchen", "Kitchen", "The Baron lends one more Treat and asks one more back.", "Room, quests 6 to 8. Boss: the Carrier.");
            Named(entries, ContentKeys.Room, "hallway", "Hallway", "The Dragon patrols: an opening 4 loses too.", "Room, quests 9 to 11. Boss: the Dragon.");
            Named(entries, ContentKeys.Room, "bedroom", "Bedroom", "Mouse Hunt pays x3 here.", "Room, quests 12 to 14. Boss: the Serpent.");
            Named(entries, ContentKeys.Room, "garden", "Garden", "Loans and tribute are doubled out here.", "Room, quest 15 and beyond in rounds of three. Boss: the Cone.");

            Named(entries, ContentKeys.Upgrade, "living_room", "Quick Study", "A rerolled landing fills two notches of Whisker Sense.", "House upgrade, unlocked by conquering the Living Room.");
            Named(entries, ContentKeys.Upgrade, "kitchen", "Keen Whiskers", "Whisker Sense fills in two landings instead of three.", "House upgrade, unlocked by conquering the Kitchen.");
            Named(entries, ContentKeys.Upgrade, "hallway", "Afterglow", "A nudge leaves one notch of Whisker Sense filled.", "House upgrade, unlocked by conquering the Hallway.");
            Named(entries, ContentKeys.Upgrade, "bedroom", "Head Start", "Every quest opens with one notch of Whisker Sense filled.", "House upgrade, unlocked by conquering the Bedroom.");
            Named(entries, ContentKeys.Upgrade, "garden", "Twitch Discount", "Whisker Twitch costs 2 Treats instead of 3.", "House upgrade, unlocked by conquering the Garden.");

            Cat(entries, "sir_pounce", "Sir Pounce", "Knight of the Living Room", "Everything in this house exists for me. The Baron simply has not admitted it yet.", "No trait. The straight path.", "The hero. Default cat.");
            Cat(entries, "dame_biscuit", "Dame Biscuit", "Lady of the Sunny Spot", "A warm patch of carpet is a throne if you sit on it correctly.", "Whisker Twitch costs {value} Treats.", "Siamese. Cheaper single reroll.");
            Cat(entries, "sir_chonk", "Sir Chonk", "Keeper of the Lower Cupboard", "I am not large. The doorways are small.", "One extra life, lost first. Pays {value:plural:{} extra Treat|{} extra Treats} of tribute each quest.", "Maine Coon. Six lives, pricier tribute.");
            Cat(entries, "midnight", "Midnight", "Shadow of the Hallway", "Nobody sees me coming. Especially not the Squire's feet.", "Cat's Eyes pays x{value}.", "Black cat. Bigger long shot.");

            Named(entries, ContentKeys.Plan, "steady", "Steady", "Everything on Charge!", "Quick Plan.");
            Named(entries, ContentKeys.Plan, "hunter", "Hunter", "Buys Whisker Twitch when affordable, then half the rest on Mouse Hunt.", "Quick Plan.");
            Named(entries, ContentKeys.Plan, "wild", "Wild", "Buys Zoomies when affordable, then spreads long shots on Cat's Eyes, Eleventh Hour and Lucky Seven.", "Quick Plan.");

            return entries;
        }

        private static IReadOnlyList<TextEntry> BuildBarks() => new[]
        {
            Pounce("quest_start_01", "A new quest! The realm trembles. Mostly the goldfish.", "quest start"),
            Pounce("quest_start_02", "The Baron lends me Treats because he believes in me. Also because I asked.", "quest start"),
            Pounce("quest_start_03", "Squire, fetch my dice. I shall carry them myself, but fetch them.", "quest start"),
            Pounce("mark_set_01", "The Mark is set. Destiny has a number now.", "the opening roll set the Mark"),
            Pounce("mark_set_02", "A knightly number. All numbers I roll are knightly.", "the opening roll set the Mark"),
            Pounce("roll_good_01", "Did you see that? Of course you did. Everyone did.", "a winning roll"),
            Pounce("roll_good_02", "The dice obey me. The dog should take notes.", "a winning roll"),
            Pounce("roll_good_03", "Victory! Exactly as I foretold, just now, in my head.", "a winning roll"),
            Pounce("mark_miss_01", "A warm-up roll. Knights warm up.", "a roll that neither hit the Mark nor rolled a 7"),
            Pounce("mark_miss_02", "The dice are testing my patience. I have none. Roll again.", "a roll that missed the Mark"),
            Pounce("roll_bad_01", "The floor moved. Nobody saw it, but it moved.", "a losing roll"),
            Pounce("roll_bad_02", "I meant to do that. It is part of a larger plan.", "a losing roll"),
            Pounce("roll_bad_03", "A setback. Legends have setbacks. It is how you know they are legends.", "a losing roll"),
            Pounce("reroll_01", "Paw Swat! Those dice were clearly defective.", "using Paw Swat"),
            Pounce("reroll_02", "A twitch of the whisker and the world rearranges itself.", "using Whisker Twitch"),
            Pounce("tribute_paid_01", "Tribute, Baron. Count it. I will wait. Not patiently.", "tribute paid in full"),
            Pounce("tribute_paid_02", "Paid in full, with Treats left over. The hoard grows.", "tribute paid with Treats carried over"),
            Pounce("tribute_short_01", "A temporary shortage of Treats. The economy is complicated.", "could not pay the tribute"),
            Pounce("tribute_short_02", "I would pay, but my Treats have been... redistributed.", "could not pay the tribute"),
            Pounce("life_lost_01", "I fell in glorious battle. I am fine. Do not look at me.", "a life lost"),
            Pounce("life_lost_02", "A life well spent. I have several more. Probably.", "a life lost"),
            Pounce("life_lost_03", "Note for the chronicle: I was ambushed. By a household object.", "a life lost"),
            Pounce("rank_up_01", "A new title! Add it to the others. The scroll is getting long.", "rank reached"),
            Pounce("rank_up_02", "The Baron acknowledges me. He blinked. That counts.", "rank reached"),
            Pounce("big_win_01", "Zoomies! Nothing in this house can stop me now. Not even the door.", "Zoomies doubled a bounty"),
            Pounce("big_win_02", "Cat's Eyes! The dice have recognized their rightful master.", "double ones on the opening roll"),
            Pounce("run_end_01", "My quest ends here, for today. The living room remains mine.", "run over"),
            Pounce("run_end_02", "Write that quest number down, Squire. Write it big.", "run over"),
            Pounce("borrow_offer_01", "Baron, old friend, about that one small favor...", "the Borrow a Life dialog"),
            Pounce("boss_quest_01", "A guardian! At last, a foe worthy of my whiskers.", "a boss quest opens"),
            Pounce("boss_quest_02", "The room itself rises against me. Good. Quiet victories were getting dull.", "a boss quest opens"),
            Pounce("room_conquered_01", "This room is mine now. I shall nap in it to make it official.", "a boss quest won, the room conquered"),
            Pounce("room_conquered_02", "Conquered! Add the room to my titles. And the furniture.", "a boss quest won, the room conquered"),
            Pounce("whisker_ready_01", "My whiskers tingle. The dice are about to be corrected.", "Whisker Sense fills up"),
            Pounce("whisker_ready_02", "Hold still, dice. I feel a nudge coming on.", "Whisker Sense fills up"),
            Pounce("nudge_01", "A tap of the paw. The dice see sense.", "a die is nudged"),
            Pounce("nudge_02", "Whisker Sense! The universe bends, but only by one.", "a die is nudged"),

            Baron("quest_start_01", "Here are your Treats. You know what I want back.", "quest start"),
            Baron("quest_start_02", "Another quest. Try not to fall off anything.", "quest start"),
            Baron("tribute_paid_01", "Acceptable.", "tribute paid"),
            Baron("tribute_paid_02", "You paid. I am mildly surprised.", "tribute paid"),
            Baron("tribute_short_01", "Short again. The bath awaits, little knight.", "tribute not paid"),
            Baron("tribute_short_02", "You still owe me. The house will collect.", "tribute not paid"),
            Baron("life_lost_01", "That is one fewer life. Count the rest while you still can.", "a life lost"),
            Baron("rank_up_01", "Fine. A title. Do not let it go to your head. Too late.", "rank reached"),
            Baron("run_end_01", "Adequate. The food bowl stays mine.", "run over"),
            Baron("borrow_offer_01", "One life, on loan. I do not do this twice.", "the Borrow a Life dialog"),
            Baron("boss_quest_01", "The house itself stands against you now. I raised the stakes to match.", "a boss quest opens"),
            Baron("boss_quest_02", "More lent, more owed. Try to be worth it.", "a boss quest opens"),
            Baron("room_conquered_01", "The room is yours. The next one is not.", "a boss quest won, the room conquered"),
            Baron("nudge_01", "Paws off the dice, cat. ...Fine. Once.", "a die is nudged"),
        };

        private static IReadOnlyList<TextEntry> BuildStore() => new[]
        {
            new TextEntry("store.title", "Store", "Store screen headline."),
            new TextEntry("store.buy", "Buy", "Button."),
            new TextEntry("store.owned", "Owned", "Tag on a purchased item."),
            new TextEntry("store.restore", "Restore purchases", "Button."),
            new TextEntry("store.thanks", "Thank you! Sir Pounce bows. Slightly.", "After a purchase."),
            new TextEntry("store.unavailable", "The store is napping. Try again later.", "Store could not load."),
            new TextEntry("store.remove_ads.name", "Remove Ads", "Item name."),
            new TextEntry("store.remove_ads.description", "No more sponsor messages, and a free Lucky Charm every day.", "Item description."),
            new TextEntry("store.starter_pack.name", "Starter Pack", "Item name."),
            new TextEntry("store.starter_pack.description", "One cat, one set of dice and a ball of Yarn.", "Item description."),
            new TextEntry("store.yarn_pack.name", "Ball of Yarn", "Item name."),
            new TextEntry("store.yarn_pack.description", "Yarn for The Court. Never spent inside a run.", "Item description."),
            new TextEntry("store.lucky_charm.name", "Lucky Charm", "Rewarded offer at run start."),
            new TextEntry("store.lucky_charm.description", "Watch a short message for a free Paw Swat at the start of the run.", "Rewarded offer body."),
            new TextEntry("store.lucky_charm.accept", "Take the charm", "Button."),
            new TextEntry("store.lucky_charm.decline", "No thanks", "Button."),
            new TextEntry("store.lucky_charm.granted", "Paw Swat is yours for this run.", "After the reward."),
        };

        private static IReadOnlyList<TextEntry> BuildCodex()
        {
            var entries = new List<TextEntry>();
            Tale(entries, "bath", "How I Survived the Great Flood",
                "The Squire filled the white basin with water and lowered me in, as if I were a duck. I am not a duck. I fought bravely, lost a life, and have never been so clean.");
            Tale(entries, "vet_carrier", "How I Escaped the Box With Holes",
                "The box has holes so you can see out. The box has a door so you cannot get out. I was carried to a place that smelled of dog and returned with a sticker. I did not want the sticker.");
            Tale(entries, "the_dragon", "How I Defeated the Dragon",
                "The Dragon roars and eats dust from the carpet. I charged it from the bookshelf. It did not notice. The Squire did. I regret nothing.");
            Tale(entries, "cucumber", "How I Faced the Serpent",
                "A green serpent appeared behind me while I ate. I rose four feet straight up, as knights do. It was a cucumber. It is still a serpent.");
            Tale(entries, "cone_of_shame", "How I Wore the Collar of Honor",
                "After the business with the houseplant, I was given a wide white collar. The Squire calls it a cone. I call it a crown that points the wrong way.");
            return entries;
        }

        private static void Named(List<TextEntry> entries, string kind, string id, string name, string description, string context)
        {
            entries.Add(new TextEntry(ContentKeys.Name(kind, id), name, $"{context} Name."));
            entries.Add(new TextEntry(ContentKeys.Description(kind, id), description, $"{context} One-line description."));
        }

        private static void Cat(List<TextEntry> entries, string id, string name, string title, string delusion, string trait, string context)
        {
            Named(entries, ContentKeys.Cat, id, name, delusion, context);
            entries.Add(new TextEntry(ContentKeys.CatTitle(id), title, $"{context} Self-awarded title under the name."));
            entries.Add(new TextEntry(ContentKeys.CatTrait(id), trait, $"{context} Plain explanation of the trait. value = the trait's number."));
        }

        private static void Tale(List<TextEntry> entries, string id, string title, string tale)
        {
            entries.Add(new TextEntry(ContentKeys.CodexTitle(id), title, "Codex entry title, Sir Pounce's version of events."));
            entries.Add(new TextEntry(ContentKeys.CodexTale(id), tale, "Codex tale, two to four sentences, Sir Pounce narrating."));
        }

        private static TextEntry Pounce(string id, string line, string moment) =>
            new TextEntry($"{TextTables.Barks}.pounce.{id}", line, $"Sir Pounce, {moment}. Boastful, short, never mean.");

        private static TextEntry Baron(string id, string line, string moment) =>
            new TextEntry($"{TextTables.Barks}.baron.{id}", line, $"The Baron, {moment}. Dry, calm, few words.");

        #endregion
    }
}
