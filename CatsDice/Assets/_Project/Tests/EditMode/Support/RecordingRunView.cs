using System;
using System.Collections.Generic;
using System.Threading;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Presentation.Run;
using CatsDice.Services.Async;
using UnityEngine;

namespace CatsDice.Tests.EditMode.Support
{
    /// <summary>A run view that remembers what it was told and plays every moment at once.</summary>
    internal sealed class RecordingRunView : IRunView
    {
        public List<string> Calls { get; } = new List<string>();

        /// <summary>Every bark key shown, by either speaker, in order.</summary>
        public List<string> Barks { get; } = new List<string>();

        /// <summary>The Baron's bark keys, in order.</summary>
        public List<string> BaronBarks { get; } = new List<string>();

        /// <summary>The mood of the last bark shown.</summary>
        public BarkMood? LastMood { get; private set; }

        public List<RejectionReason> Rejections { get; } = new List<RejectionReason>();

        public RunViewModel? LastModel { get; private set; }

        public IReadOnlyList<Pad>? LastIntact { get; private set; }

        public Pad? LastRecommended { get; private set; }

        public BorrowOffer? LastOffer { get; private set; }

        public QuestSummaryViewModel? LastSummary { get; private set; }

        public RunEndViewModel? LastEnd { get; private set; }

        /// <summary>The total handed to the last opening or Mark-roll verdict.</summary>
        public int? LastVerdictTotal { get; private set; }

        public int? LastNotches { get; private set; }

        public (int DieIndex, int Direction, DiceRoll After)? LastNudge { get; private set; }

        /// <summary>Runs in the middle of the dice moment, with the step's token; for re-entrancy tests.</summary>
        public Func<CancellationToken, Awaitable>? DuringDice { get; set; }

        public void Show(RunViewModel model)
        {
            Calls.Add("Show");
            LastModel = model;
        }

        public void ShowBark(BarkSpeaker speaker, BarkMood mood, string key)
        {
            Calls.Add("Bark");
            LastMood = mood;
            Barks.Add(key);
            if (speaker == BarkSpeaker.Baron)
            {
                BaronBarks.Add(key);
            }
        }

        public void ShowRejection(RejectionReason reason)
        {
            Calls.Add("Reject");
            Rejections.Add(reason);
        }

        public void ShowPadChooser(IReadOnlyList<Pad> intact, Pad recommended)
        {
            Calls.Add("PadChooser");
            LastIntact = intact;
            LastRecommended = recommended;
        }

        public void ShowBorrowOffer(BorrowOffer offer)
        {
            Calls.Add("Borrow");
            LastOffer = offer;
        }

        public void ShowQuestSummary(QuestSummaryViewModel summary)
        {
            Calls.Add("Summary");
            LastSummary = summary;
        }

        public void ShowRunEnd(RunEndViewModel end)
        {
            Calls.Add("RunEnd");
            LastEnd = end;
        }

        public Awaitable PlayQuestStartAsync(int quest, int loan, int carried, CancellationToken cancellationToken) => Played("Play:QuestStart");

        public Awaitable PlayDiceAsync(DiceRoll roll, RollStage stage, bool isReroll, CancellationToken cancellationToken)
        {
            Calls.Add("Play:Dice");
            return DuringDice?.Invoke(cancellationToken) ?? Awaitables.Completed();
        }

        public Awaitable PlayWhiskerNotchAsync(int notches, int needed, CancellationToken cancellationToken)
        {
            LastNotches = notches;
            return Played("Play:WhiskerNotch");
        }

        public Awaitable PlayNudgeAsync(int dieIndex, int direction, DiceRoll after, int notchesLeft, CancellationToken cancellationToken)
        {
            LastNudge = (dieIndex, direction, after);
            return Played("Play:Nudge");
        }

        public Awaitable PlayOpeningAsync(OpeningResult result, int total, int? mark, CancellationToken cancellationToken)
        {
            LastVerdictTotal = total;
            return Played("Play:Opening");
        }

        public Awaitable PlayMarkRollAsync(MarkRollResult result, int total, int mark, CancellationToken cancellationToken)
        {
            LastVerdictTotal = total;
            return Played("Play:MarkRoll");
        }

        public Awaitable PlayDeedAsync(DeedId deed, int stake, bool won, int bounty, bool doubled, CancellationToken cancellationToken) => Played("Play:Deed");

        public Awaitable PlayQuestResolvedAsync(QuestOutcome outcome, bool wonByMark, int winnings, CancellationToken cancellationToken) => Played("Play:QuestResolved");

        public Awaitable PlayTributeAsync(int owed, int paid, int carried, CancellationToken cancellationToken) => Played("Play:Tribute");

        public Awaitable PlayLifeLostAsync(Pad? pad, ArtId? lostArt, HazardId hazard, int livesRemaining, CancellationToken cancellationToken) => Played("Play:LifeLost");

        public Awaitable PlayLifeBorrowedAsync(int livesRemaining, CancellationToken cancellationToken) => Played("Play:LifeBorrowed");

        public Awaitable PlayRankAsync(RankId rank, CancellationToken cancellationToken) => Played("Play:Rank");

        public Awaitable PlayRoomEnteredAsync(RoomId room, CancellationToken cancellationToken) => Played("Play:RoomEntered");

        public Awaitable PlayBossQuestAsync(RoomId room, HazardId boss, int loan, int tribute, CancellationToken cancellationToken) => Played("Play:BossQuest");

        public Awaitable PlayRoomConqueredAsync(RoomId room, HazardId boss, CancellationToken cancellationToken) => Played("Play:RoomConquered");

        public Awaitable PlayArtAsync(ArtId art, ArtMoment moment, CancellationToken cancellationToken) => Played("Play:Art");

        private Awaitable Played(string call)
        {
            Calls.Add(call);
            return Awaitables.Completed();
        }
    }
}
