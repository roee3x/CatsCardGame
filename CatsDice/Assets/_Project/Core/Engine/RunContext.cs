using System;
using System.Collections.Generic;
using CatsDice.Core.Events;
using CatsDice.Core.Random;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Core.Traits;

namespace CatsDice.Core.Engine
{
    /// <summary>What every handler works on: the setup, the effective rules, the mutable state, the dice and the event buffer.</summary>
    internal sealed class RunContext
    {
        private readonly List<IRunEvent> _events = new List<IRunEvent>();

        public RunContext(RunSetup setup, EffectiveRules effective, RunState state, IRandomSource random)
        {
            Setup = setup ?? throw new ArgumentNullException(nameof(setup));
            Effective = effective ?? throw new ArgumentNullException(nameof(effective));
            State = state ?? throw new ArgumentNullException(nameof(state));
            Random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public RunSetup Setup { get; }

        public EffectiveRules Effective { get; }

        /// <summary>The rules with the cat's traits applied.</summary>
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
    }
}
