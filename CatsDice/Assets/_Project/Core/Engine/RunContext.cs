using System;
using System.Collections.Generic;
using CatsDice.Core.Events;
using CatsDice.Core.Random;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Core.Traits;

namespace CatsDice.Core.Engine
{
    /// <summary>What every handler works on: the setup, the effective rules of the current room, the mutable state, the dice and the event buffer.</summary>
    internal sealed class RunContext
    {
        private readonly List<IRunEvent> _events = new List<IRunEvent>();
        private EffectiveRules _effective;

        public RunContext(RunSetup setup, EffectiveRules effective, RunState state, IRandomSource random)
        {
            Setup = setup ?? throw new ArgumentNullException(nameof(setup));
            _effective = effective ?? throw new ArgumentNullException(nameof(effective));
            State = state ?? throw new ArgumentNullException(nameof(state));
            Random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public RunSetup Setup { get; }

        /// <summary>The rules of the room the current quest is played in; the lifecycle swaps them when a quest opens.</summary>
        public EffectiveRules Effective
        {
            get => _effective;
            set => _effective = value ?? throw new ArgumentNullException(nameof(value));
        }

        /// <summary>The rules with the cat's traits and the room's twist applied.</summary>
        public RulesDefinition Rules => Effective.Rules;

        public RunState State { get; }

        public IRandomSource Random { get; }

        public void Emit(IRunEvent runEvent) => _events.Add(runEvent);

        /// <summary>Emits a snapshot of the pledges so the presentation never diffs the state.</summary>
        public void EmitPledges() => Emit(new PledgesChanged(new Dictionary<DeedId, int>(State.Pledges)));

        /// <summary>Returns the events emitted since the last drain and clears the buffer.</summary>
        public IReadOnlyList<IRunEvent> DrainEvents()
        {
            IRunEvent[] drained = _events.ToArray();
            _events.Clear();
            return drained;
        }

        public int RollDie() => Random.NextInt(1, DiceRoll.Faces + 1);

        public DiceRoll RollDice() => new DiceRoll(RollDie(), RollDie());

        /// <summary>True when an owned Art can still reroll the pending dice.</summary>
        public bool HasUsableReroll()
        {
            foreach (ArtId art in State.OwnedArts)
            {
                if (Rules.GetArt(art).IsReroll)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>True when Whisker Sense is in the rules and its meter is full. See <see cref="WhiskerSenseRules"/>.</summary>
        public bool WhiskerSenseFull() => WhiskerSenseRules.IsFull(Rules, State);

        /// <summary>True when the roll on the table is a seven during the Mark hunt: it stands, and no nudge moves it.</summary>
        public bool StandsOnSeven() => WhiskerSenseRules.StandsOnSeven(Rules, State);

        /// <summary>True when the engine accepts a nudge: the meter is full and the roll is not a hunt seven.</summary>
        public bool CanNudge() => WhiskerSenseRules.CanNudge(Rules, State);

        /// <summary>
        /// True when a full meter holds the roll on the table: a nudge is accepted and the roll does not already win. A
        /// hunt seven or a win would make the player tap for nothing, so those are read at once; both end the quest, which
        /// empties the meter. A miss that is kept leaves the meter full for the next roll.
        /// </summary>
        public bool HoldsForNudge() => WhiskerSenseRules.WorthANudge(Rules, State);

        /// <summary>
        /// Puts dice that landed on the table: records the roll, fills Whisker Sense (one notch, plus the House's extra notches
        /// for a rerolled landing), announces the roll with whether it waits for the player (a reroll Art is owned or a full
        /// meter can improve it), then the notches. A waiting roll moves the run to <see cref="QuestPhase.RollPending"/>.
        /// </summary>
        /// <param name="roll">The dice.</param>
        /// <param name="isReroll">Whether a reroll Art produced them.</param>
        /// <returns>True when the roll waits; false when it is to be read at once.</returns>
        public bool LandDice(DiceRoll roll, bool isReroll)
        {
            State.LastRoll = roll ?? throw new ArgumentNullException(nameof(roll));
            RollStage stage = State.Mark is null ? RollStage.Opening : RollStage.Mark;
            bool filled = FillWhiskerNotches(isReroll ? 1 + Effective.WhiskerRerollNotches : 1);
            bool awaiting = HasUsableReroll() || HoldsForNudge();
            Emit(new DiceRolled(roll, stage, isReroll, awaiting));
            if (filled)
            {
                Emit(new WhiskerNotchFilled(State.WhiskerNotches, Rules.WhiskerSenseNotches));
            }

            if (awaiting)
            {
                State.Phase = QuestPhase.RollPending;
            }

            return awaiting;
        }

        /// <summary>Fills notches up to a full meter, unless the meter is off or already full.</summary>
        private bool FillWhiskerNotches(int notches)
        {
            int needed = Rules.WhiskerSenseNotches;
            if (needed <= 0 || State.WhiskerNotches >= needed)
            {
                return false;
            }

            State.WhiskerNotches = Math.Min(needed, State.WhiskerNotches + notches);
            return true;
        }
    }
}
