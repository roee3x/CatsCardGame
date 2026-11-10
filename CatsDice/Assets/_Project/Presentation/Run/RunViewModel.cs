using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Core.Traits;
using CatsDice.Meta.Runs;

namespace CatsDice.Presentation.Run
{
    /// <summary>
    /// A snapshot of the run for the view: everything the HUD, the Deed tray, the Arts bar and the buttons show, read
    /// once from the engine after a batch of events. The view never touches the engine.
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
            TributeDue = state.Loan * rules.TributeMultiplier + effective.ExtraTributePerQuest;
            Mark = state.Mark;
            LastRoll = state.LastRoll;
            Rank = state.Rank;
            LivesRemaining = state.LivesRemaining;
            Deeds = rules.Deeds.Select(deed => new DeedRow(deed.Id, deed.BountyMultiplier, state.PledgeOn(deed.Id), deed.Id == rules.DefaultDeed)).ToList();
            Arts = rules.Arts
                .Select(art => new ArtRow(art.Id, art.Cost, art.Pad, art.IsReroll, art.Effect, state.Owns(art.Id), state.ArtsBoughtThisQuest.Contains(art.Id), state.IsIntact(art.Pad)))
                .ToList();
            Pads = state.Pads.Values
                .OrderBy(pad => pad.Pad)
                .Select(pad => new PadRow(pad.Pad, pad.IsIntact, rules.FindArtOnPad(pad.Pad)?.Id, pad.LostTo))
                .ToList();
            Plans = plans;
            AllowsBorrow = allowsBorrow;
            CanPledge = state.Phase == QuestPhase.Pledging;
            CanRoll = state.Phase == QuestPhase.Pledging || state.Phase == QuestPhase.MarkHunt;
            CanAccept = state.Phase == QuestPhase.RollPending;
            RerollArts = state.Phase == QuestPhase.RollPending
                ? Arts.Where(art => art.IsReroll && art.Owned).Select(art => art.Id).ToList()
                : Array.Empty<ArtId>();
        }

        #endregion

        #region Properties

        /// <summary>Where the quest stands.</summary>
        public QuestPhase Phase { get; }

        /// <summary>The quest number.</summary>
        public int Quest { get; }

        /// <summary>The Baron's loan this quest.</summary>
        public int Loan { get; }

        /// <summary>Treats carried in from earlier quests.</summary>
        public int CarriedTreats { get; }

        /// <summary>Treats at hand: loan plus carried.</summary>
        public int Treats { get; }

        /// <summary>Treats spent on Arts this quest.</summary>
        public int SpentOnArts { get; }

        /// <summary>Treats the player can still pledge or spend: at hand minus what went on Arts. The HUD counter.</summary>
        public int TreatsAtHand => Treats - SpentOnArts;

        /// <summary>Treats pledged across all Deeds, the default included.</summary>
        public int PledgedTotal { get; }

        /// <summary>What the Baron will ask for at the end of the quest.</summary>
        public int TributeDue { get; }

        /// <summary>The Mark, once set.</summary>
        public int? Mark { get; }

        /// <summary>The last roll shown.</summary>
        public DiceRoll? LastRoll { get; }

        /// <summary>The rank reached so far.</summary>
        public RankId Rank { get; }

        /// <summary>Lives left: intact pads plus bonus lives.</summary>
        public int LivesRemaining { get; }

        /// <summary>One row per Deed, in rules order.</summary>
        public IReadOnlyList<DeedRow> Deeds { get; }

        /// <summary>One row per Art, in rules order.</summary>
        public IReadOnlyList<ArtRow> Arts { get; }

        /// <summary>One row per pad, in pad order.</summary>
        public IReadOnlyList<PadRow> Pads { get; }

        /// <summary>The Quick Plans on offer.</summary>
        public IReadOnlyList<PlanId> Plans { get; }

        /// <summary>Whether this run may borrow a life at all.</summary>
        public bool AllowsBorrow { get; }

        /// <summary>Taps on Deeds, Arts and plans do something.</summary>
        public bool CanPledge { get; }

        /// <summary>The dice button rolls.</summary>
        public bool CanRoll { get; }

        /// <summary>The dice button accepts the roll on the table.</summary>
        public bool CanAccept { get; }

        /// <summary>Reroll Arts that can be used right now.</summary>
        public IReadOnlyList<ArtId> RerollArts { get; }

        /// <summary>The pads still intact, for the pad chooser.</summary>
        public IReadOnlyList<Pad> IntactPads => Pads.Where(pad => pad.IsIntact).Select(pad => pad.Pad).ToList();

        #endregion

        #region Public Methods

        /// <summary>Reads the snapshot from a run.</summary>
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

        /// <summary>A Deed as shown in the tray.</summary>
        public sealed record DeedRow(DeedId Id, int BountyMultiplier, int Pledged, bool IsDefault);

        /// <summary>An Art as shown in the bar.</summary>
        public sealed record ArtRow(ArtId Id, int Cost, Pad Pad, bool IsReroll, ArtEffect Effect, bool Owned, bool BoughtThisQuest, bool PadIntact);

        /// <summary>A pad as shown among the lives.</summary>
        public sealed record PadRow(Pad Pad, bool IsIntact, ArtId? Art, HazardId? LostTo);

        #endregion
    }
}
