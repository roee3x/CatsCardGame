using System.Collections.Generic;
using System.Threading;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using UnityEngine;

namespace CatsDice.Presentation.Run
{
    /// <summary>
    /// The seam between the run presenter and whatever draws the run: the UI Toolkit screen in the game, a recording fake
    /// in tests. <c>Show</c> methods set state at once; <c>Play</c> methods animate one event and finish early when the
    /// token is cancelled by a skip.
    /// </summary>
    public interface IRunView
    {
        /// <summary>Shows the whole run as it stands.</summary>
        /// <param name="model">The snapshot.</param>
        void Show(RunViewModel model);

        /// <summary>Shows one line from Sir Pounce.</summary>
        /// <param name="key">The bark's localization key.</param>
        void ShowBark(string key);

        /// <summary>Tells the player why a tap did nothing.</summary>
        /// <param name="reason">The engine's reason.</param>
        void ShowRejection(RejectionReason reason);

        /// <summary>Asks which pad to give up.</summary>
        /// <param name="intact">The pads still intact.</param>
        /// <param name="recommended">The one to pre-highlight.</param>
        void ShowPadChooser(IReadOnlyList<Pad> intact, Pad recommended);

        /// <summary>Shows the Baron's offer on the last life.</summary>
        /// <param name="offer">What is on offer.</param>
        void ShowBorrowOffer(BorrowOffer offer);

        /// <summary>Shows how the quest came to an end, with the button for the next one.</summary>
        /// <param name="summary">The quest's summary.</param>
        void ShowQuestSummary(QuestSummaryViewModel summary);

        /// <summary>Shows the end of the run.</summary>
        /// <param name="end">The run's end.</param>
        void ShowRunEnd(RunEndViewModel end);

        /// <summary>A quest begins: the Baron's loan slides in.</summary>
        /// <param name="quest">The quest number.</param>
        /// <param name="loan">The loan.</param>
        /// <param name="carried">Treats carried in.</param>
        /// <param name="cancellationToken">Cancelled on skip.</param>
        /// <returns>Completes when played.</returns>
        Awaitable PlayQuestStartAsync(int quest, int loan, int carried, CancellationToken cancellationToken);

        /// <summary>The dice tumble and land.</summary>
        /// <param name="roll">The roll.</param>
        /// <param name="stage">Opening or Mark hunt.</param>
        /// <param name="isReroll">The roll came from a reroll Art.</param>
        /// <param name="cancellationToken">Cancelled on skip.</param>
        /// <returns>Completes when played.</returns>
        Awaitable PlayDiceAsync(DiceRoll roll, RollStage stage, bool isReroll, CancellationToken cancellationToken);

        /// <summary>The opening roll is resolved.</summary>
        /// <param name="result">What it did.</param>
        /// <param name="mark">The Mark, when set.</param>
        /// <param name="cancellationToken">Cancelled on skip.</param>
        /// <returns>Completes when played.</returns>
        Awaitable PlayOpeningAsync(OpeningResult result, int? mark, CancellationToken cancellationToken);

        /// <summary>A Mark hunt roll is resolved.</summary>
        /// <param name="result">Hit, miss or seven-out.</param>
        /// <param name="mark">The Mark.</param>
        /// <param name="cancellationToken">Cancelled on skip.</param>
        /// <returns>Completes when played.</returns>
        Awaitable PlayMarkRollAsync(MarkRollResult result, int mark, CancellationToken cancellationToken);

        /// <summary>A Deed pays out or loses its stake.</summary>
        /// <param name="deed">The Deed.</param>
        /// <param name="stake">What was pledged.</param>
        /// <param name="won">Whether it paid.</param>
        /// <param name="bounty">What it paid.</param>
        /// <param name="doubled">The bounty was doubled by an Art.</param>
        /// <param name="cancellationToken">Cancelled on skip.</param>
        /// <returns>Completes when played.</returns>
        Awaitable PlayDeedAsync(DeedId deed, int stake, bool won, int bounty, bool doubled, CancellationToken cancellationToken);

        /// <summary>The quest is won or lost.</summary>
        /// <param name="outcome">Won or lost.</param>
        /// <param name="wonByMark">Won by hitting the Mark.</param>
        /// <param name="winnings">Bounty collected.</param>
        /// <param name="cancellationToken">Cancelled on skip.</param>
        /// <returns>Completes when played.</returns>
        Awaitable PlayQuestResolvedAsync(QuestOutcome outcome, bool wonByMark, int winnings, CancellationToken cancellationToken);

        /// <summary>Tribute flies to the Baron.</summary>
        /// <param name="owed">What he asked for.</param>
        /// <param name="paid">What he got.</param>
        /// <param name="carried">Treats left to carry.</param>
        /// <param name="cancellationToken">Cancelled on skip.</param>
        /// <returns>Completes when played.</returns>
        Awaitable PlayTributeAsync(int owed, int paid, int carried, CancellationToken cancellationToken);

        /// <summary>A life is lost.</summary>
        /// <param name="pad">The pad given up, or null for a bonus life.</param>
        /// <param name="lostArt">The Art that went with it.</param>
        /// <param name="hazard">The misadventure.</param>
        /// <param name="livesRemaining">Lives left after it.</param>
        /// <param name="cancellationToken">Cancelled on skip.</param>
        /// <returns>Completes when played.</returns>
        Awaitable PlayLifeLostAsync(Pad? pad, ArtId? lostArt, HazardId hazard, int livesRemaining, CancellationToken cancellationToken);

        /// <summary>The Baron lends a life.</summary>
        /// <param name="livesRemaining">Lives after the loan.</param>
        /// <param name="cancellationToken">Cancelled on skip.</param>
        /// <returns>Completes when played.</returns>
        Awaitable PlayLifeBorrowedAsync(int livesRemaining, CancellationToken cancellationToken);

        /// <summary>A rank is reached.</summary>
        /// <param name="rank">The rank.</param>
        /// <param name="cancellationToken">Cancelled on skip.</param>
        /// <returns>Completes when played.</returns>
        Awaitable PlayRankAsync(RankId rank, CancellationToken cancellationToken);

        /// <summary>Something happened to an Art.</summary>
        /// <param name="art">The Art.</param>
        /// <param name="moment">What happened.</param>
        /// <param name="cancellationToken">Cancelled on skip.</param>
        /// <returns>Completes when played.</returns>
        Awaitable PlayArtAsync(ArtId art, ArtMoment moment, CancellationToken cancellationToken);
    }
}
