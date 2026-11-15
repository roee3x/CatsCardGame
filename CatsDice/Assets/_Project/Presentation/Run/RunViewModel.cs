using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Core.Traits;
using CatsDice.Meta.Runs;

namespace CatsDice.Presentation.Run
{
    /// <summary>
    /// The snapshot the run screen draws: the quest's numbers, the ledger of what it is worth, the rows of Deeds, Arts
    /// and pads, and which taps the phase allows. Built from the engine's state; it holds no logic of its own.
    /// </summary>
    public sealed class RunViewModel
    {
        #region Constructors

        private RunViewModel(RunState state, EffectiveRules effective, IReadOnlyList<PlanId> plans, bool allowsBorrow)
        {
            RulesDefinition rules = effective.Rules;
            Phase = state.Phase;
            Quest = state.Quest;
            Loan = state.Loan;
            CarriedTreats = state.CarriedTreats;
            Treats = state.Treats;
            SpentOnArts = state.SpentOnArts;
            PledgedTotal = state.PledgedTotal;
            Ledger = QuestLedger.For(state, effective);
            Mark = state.Mark;
            LastRoll = state.LastRoll;
            Rank = state.Rank;
            Room = state.Room;
            Boss = rules.GetRoom(state.Room).Boss;
            IsBossQuest = state.IsBossQuest;
            RoomsConquered = state.RoomsConquered;
            LivesRemaining = state.LivesRemaining;
            WinningOpenings = rules.WinningOpenings.OrderBy(total => total).ToList();
            LosingOpenings = rules.LosingOpenings.OrderBy(total => total).ToList();
            SevenOutTotal = rules.SevenOutTotal;
            MarkHitOnDoubles = rules.MarkHitOnDoubles;
            TributeMultiplier = rules.TributeMultiplier;
            CuriosityTributeMultiplier = rules.CuriosityTributeMultiplier;
            Deeds = rules.Deeds.Select(deed => new DeedRow(deed.Id, deed.BountyMultiplier, state.PledgeOn(deed.Id), deed.Id == rules.DefaultDeed)).ToList();
            Arts = rules.Arts
                .Select(art => new ArtRow(art.Id, art.Cost, art.Pad, art.IsReroll, art.Effect, state.Owns(art.Id), state.ArtsBoughtThisQuest.Contains(art.Id), state.IsIntact(art.Pad)))
                .ToList();
            Pads = state.Pads.Values
                .OrderBy(pad => pad.Pad)
                .Select(pad => new PadRow(pad.Pad, pad.IsIntact, rules.FindArtOnPad(pad.Pad)?.Id, pad.LostTo))
                .ToList();
            IntactPads = state.RemainingPads.ToList();
            LandingArt = Arts.FirstOrDefault(art => art.Effect == ArtEffect.LosingOpeningSetsMark && art.Owned && art.PadIntact)?.Id;
            Plans = plans;
            AllowsBorrow = allowsBorrow;
            CanPledge = state.Phase == QuestPhase.Pledging;
            CanRoll = state.Phase == QuestPhase.Pledging || state.Phase == QuestPhase.MarkHunt;
            CanAccept = state.Phase == QuestPhase.RollPending;
            WhiskerNotches = state.WhiskerNotches;
            WhiskerNotchesNeeded = rules.WhiskerSenseNotches;
            bool whiskersFull = WhiskerNotchesNeeded > 0 && WhiskerNotches >= WhiskerNotchesNeeded;
            bool standsOnSeven = state.Mark.HasValue && state.LastRoll?.Total == rules.SevenOutTotal;
            CanNudge = CanAccept && whiskersFull && !standsOnSeven;
            NudgeBlockedBySeven = CanAccept && whiskersFull && standsOnSeven;
        }

        #endregion

        #region Properties

        /// <summary>Where the run stands.</summary>
        public QuestPhase Phase { get; }

        /// <summary>The quest number.</summary>
        public int Quest { get; }

        /// <summary>Treats the Baron lent this quest.</summary>
        public int Loan { get; }

        /// <summary>Treats carried in from the last quest.</summary>
        public int CarriedTreats { get; }

        /// <summary>Treats at hand this quest: carried plus loan.</summary>
        public int Treats { get; }

        /// <summary>Treats spent on Arts this quest.</summary>
        public int SpentOnArts { get; }

        /// <summary>Treats still on the Deeds.</summary>
        public int TreatsAtHand => Treats - SpentOnArts;

        /// <summary>The sum of the pledges.</summary>
        public int PledgedTotal { get; }

        /// <summary>What the quest is worth as pledged: tribute, collect and what is kept or short.</summary>
        public QuestLedger Ledger { get; }

        /// <summary>The Mark, or null before it is set.</summary>
        public int? Mark { get; }

        /// <summary>The last roll, or null before the first roll of the quest.</summary>
        public DiceRoll? LastRoll { get; }

        /// <summary>The rank earned so far.</summary>
        public RankId Rank { get; }

        /// <summary>The room of the House this quest is played in.</summary>
        public RoomId Room { get; }

        /// <summary>The hazard that guards the room: the opponent of its boss quest.</summary>
        public HazardId Boss { get; }

        /// <summary>Whether this quest is the room's boss quest.</summary>
        public bool IsBossQuest { get; }

        /// <summary>The rooms conquered so far, one entry per boss quest won.</summary>
        public IReadOnlyList<RoomId> RoomsConquered { get; }

        /// <summary>Lives left.</summary>
        public int LivesRemaining { get; }

        /// <summary>Opening totals that win the quest, lowest first.</summary>
        public IReadOnlyList<int> WinningOpenings { get; }

        /// <summary>Opening totals that lose the quest, lowest first.</summary>
        public IReadOnlyList<int> LosingOpenings { get; }

        /// <summary>The total that loses the quest during the Mark hunt.</summary>
        public int SevenOutTotal { get; }

        /// <summary>Whether any doubles hit the Mark in this room.</summary>
        public bool MarkHitOnDoubles { get; }

        /// <summary>How many times the quest number the Baron wants back.</summary>
        public int TributeMultiplier { get; }

        /// <summary>How many times the quest number the Baron wants back when Curiosity is held and the quest is won.</summary>
        public int CuriosityTributeMultiplier { get; }

        /// <summary>The Deeds, in display order.</summary>
        public IReadOnlyList<DeedRow> Deeds { get; }

        /// <summary>The Arts, in pad order.</summary>
        public IReadOnlyList<ArtRow> Arts { get; }

        /// <summary>The pads, in order.</summary>
        public IReadOnlyList<PadRow> Pads { get; }

        /// <summary>The Quick Plans offered.</summary>
        public IReadOnlyList<PlanId> Plans { get; }

        /// <summary>Whether this run may borrow a life.</summary>
        public bool AllowsBorrow { get; }

        /// <summary>Whether Deeds and Arts can be changed.</summary>
        public bool CanPledge { get; }

        /// <summary>Whether the dice can be rolled.</summary>
        public bool CanRoll { get; }

        /// <summary>Whether a pending roll can be kept.</summary>
        public bool CanAccept { get; }

        /// <summary>Notches of Whisker Sense filled this quest.</summary>
        public int WhiskerNotches { get; }

        /// <summary>Notches that fill Whisker Sense; 0 when the sense is off.</summary>
        public int WhiskerNotchesNeeded { get; }

        /// <summary>Whether a tap or hold on one of the pending dice turns it by one face.</summary>
        public bool CanNudge { get; }

        /// <summary>Whether Whisker Sense is full but the pending hunt roll is a seven, which stands.</summary>
        public bool NudgeBlockedBySeven { get; }

        /// <summary>The pads still intact, in order.</summary>
        public IReadOnlyList<Pad> IntactPads { get; }

        /// <summary>The owned Art that turns a losing opening roll into the Mark, or null; the prompt words the opening rule by it.</summary>
        public ArtId? LandingArt { get; }

        #endregion

        #region Public Methods

        /// <summary>Snapshots a run.</summary>
        /// <param name="run">The run.</param>
        /// <returns>The snapshot.</returns>
        public static RunViewModel From(ActiveRun run)
        {
            if (run is null)
            {
                throw new ArgumentNullException(nameof(run));
            }

            return new RunViewModel(
                run.Engine.State,
                run.Engine.Rules,
                run.Engine.Setup.Plans.Select(plan => plan.Id).ToList(),
                run.Engine.Setup.Options.AllowBorrowLife);
        }

        #endregion

        #region Nested Types

        /// <summary>One Deed on the tray.</summary>
        public sealed record DeedRow(DeedId Id, int BountyMultiplier, int Pledged, bool IsDefault);

        /// <summary>One Art on the bar.</summary>
        public sealed record ArtRow(ArtId Id, int Cost, Pad Pad, bool IsReroll, ArtEffect Effect, bool Owned, bool BoughtThisQuest, bool PadIntact);

        /// <summary>One pad of the paw print.</summary>
        public sealed record PadRow(Pad Pad, bool IsIntact, ArtId? Art, HazardId? LostTo);

        #endregion
    }
}
