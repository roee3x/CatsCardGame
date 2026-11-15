using System.Collections.Generic;
using System.Threading;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using UnityEngine;

namespace CatsDice.Presentation.Run
{
    /// <summary>
    /// What the run screen can show. <c>Show</c> draws a whole snapshot; the <c>Play*</c> methods animate one event and
    /// complete when it has been seen, or at once when cancelled. The presenter calls these; the screen never decides.
    /// </summary>
    public interface IRunView
    {
        /// <summary>Draws the run as it stands.</summary>
        /// <param name="model">The snapshot.</param>
        void Show(RunViewModel model);

        /// <summary>Shows a line from a speaker; the mood lets the view pose the speaker to match.</summary>
        /// <param name="speaker">Who says it.</param>
        /// <param name="mood">What the line is about.</param>
        /// <param name="key">The <c>barks</c> table key.</param>
        void ShowBark(BarkSpeaker speaker, BarkMood mood, string key);

        /// <summary>Shows why a tap did nothing.</summary>
        /// <param name="reason">The engine's reason.</param>
        void ShowRejection(RejectionReason reason);

        /// <summary>Asks which pad to give up.</summary>
        /// <param name="intact">The pads still intact.</param>
        /// <param name="recommended">The pad whose loss costs least.</param>
        void ShowPadChooser(IReadOnlyList<Pad> intact, Pad recommended);

        /// <summary>Offers to borrow a life, or explains why not.</summary>
        /// <param name="offer">The offer.</param>
        void ShowBorrowOffer(BorrowOffer offer);

        /// <summary>Shows how the quest ended and waits for the next-quest tap.</summary>
        /// <param name="summary">The quest's summary.</param>
        void ShowQuestSummary(QuestSummaryViewModel summary);

        /// <summary>Shows the end of the run.</summary>
        /// <param name="end">The run's result.</param>
        void ShowRunEnd(RunEndViewModel end);

        /// <summary>A new quest opens: the Baron lends the Treats.</summary>
        Awaitable PlayQuestStartAsync(int quest, int loan, int carried, CancellationToken cancellationToken);

        /// <summary>The dice tumble and land.</summary>
        Awaitable PlayDiceAsync(DiceRoll roll, RollStage stage, bool isReroll, CancellationToken cancellationToken);

        /// <summary>Dice landed and filled one notch of Whisker Sense; a full meter lights up.</summary>
        /// <param name="notches">Notches filled now.</param>
        /// <param name="needed">Notches that fill the meter.</param>
        /// <param name="cancellationToken">Skips the beat.</param>
        Awaitable PlayWhiskerNotchAsync(int notches, int needed, CancellationToken cancellationToken);

        /// <summary>Whisker Sense turns one of the dice by one face; the meter empties.</summary>
        /// <param name="dieIndex">The die turned, 0 or 1.</param>
        /// <param name="direction">+1 for one face up, -1 for one face down.</param>
        /// <param name="after">The roll after the nudge.</param>
        /// <param name="notchesLeft">Notches of Whisker Sense still filled after the nudge.</param>
        /// <param name="cancellationToken">Skips the beat.</param>
        Awaitable PlayNudgeAsync(int dieIndex, int direction, DiceRoll after, int notchesLeft, CancellationToken cancellationToken);

        /// <summary>The opening roll is read: won, lost, or the Mark is set.</summary>
        /// <param name="result">What the roll did.</param>
        /// <param name="total">The roll's total.</param>
        /// <param name="mark">The Mark, when one was set.</param>
        /// <param name="cancellationToken">Skips the beat.</param>
        Awaitable PlayOpeningAsync(OpeningResult result, int total, int? mark, CancellationToken cancellationToken);

        /// <summary>A roll during the Mark hunt is read: hit, seven-out, or a miss.</summary>
        /// <param name="result">What the roll did.</param>
        /// <param name="total">The roll's total.</param>
        /// <param name="mark">The Mark being hunted.</param>
        /// <param name="cancellationToken">Skips the beat.</param>
        Awaitable PlayMarkRollAsync(MarkRollResult result, int total, int mark, CancellationToken cancellationToken);

        /// <summary>A Deed pays or does not.</summary>
        Awaitable PlayDeedAsync(DeedId deed, int stake, bool won, int bounty, bool doubled, CancellationToken cancellationToken);

        /// <summary>The quest is settled.</summary>
        Awaitable PlayQuestResolvedAsync(QuestOutcome outcome, bool wonByMark, int winnings, CancellationToken cancellationToken);

        /// <summary>The Baron collects.</summary>
        Awaitable PlayTributeAsync(int owed, int paid, int carried, CancellationToken cancellationToken);

        /// <summary>A life is lost to a hazard.</summary>
        Awaitable PlayLifeLostAsync(Pad? pad, ArtId? lostArt, HazardId hazard, int livesRemaining, CancellationToken cancellationToken);

        /// <summary>A life is borrowed.</summary>
        Awaitable PlayLifeBorrowedAsync(int livesRemaining, CancellationToken cancellationToken);

        /// <summary>A rank is reached.</summary>
        Awaitable PlayRankAsync(RankId rank, CancellationToken cancellationToken);

        /// <summary>The run moves into a room of the House; its twist is announced.</summary>
        Awaitable PlayRoomEnteredAsync(RoomId room, CancellationToken cancellationToken);

        /// <summary>A room's boss quest opens: the hazard is named, with the Baron's raised loan and tribute.</summary>
        Awaitable PlayBossQuestAsync(RoomId room, HazardId boss, int loan, int tribute, CancellationToken cancellationToken);

        /// <summary>A boss quest is won and the room conquered.</summary>
        Awaitable PlayRoomConqueredAsync(RoomId room, HazardId boss, CancellationToken cancellationToken);

        /// <summary>An Art is bought, refunded, used or lost.</summary>
        Awaitable PlayArtAsync(ArtId art, ArtMoment moment, CancellationToken cancellationToken);
    }
}
