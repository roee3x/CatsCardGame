using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.State;

namespace CatsDice.Core.Simulation
{
    /// <summary>
    /// The baseline player: every Treat on the default Deed, no Arts, never borrows. Its score distribution is the
    /// reference the vault's Monte Carlo numbers describe (mean about 9.9 quests, median 9).
    /// </summary>
    public sealed class AllOnDefaultStrategy : IRunStrategy
    {
        private readonly IReadOnlyDictionary<QuestPhase, Func<RunEngine, IRunAction>> _choices;

        /// <summary>Creates the strategy.</summary>
        public AllOnDefaultStrategy()
        {
            _choices = new Dictionary<QuestPhase, Func<RunEngine, IRunAction>>
            {
                [QuestPhase.Pledging] = engine => RollDice.Instance,
                [QuestPhase.MarkHunt] = engine => RollDice.Instance,
                [QuestPhase.RollPending] = engine => AcceptRoll.Instance,
                [QuestPhase.LifeLoss] = engine => new ForfeitPad(engine.State.Pads.Values.First(pad => pad.IsIntact).Pad),
                [QuestPhase.LastLifeAtStake] = engine => EndRun.Instance,
                [QuestPhase.QuestEnd] = engine => ContinueToNextQuest.Instance,
            };
        }

        /// <inheritdoc />
        public IRunAction Next(RunEngine engine)
        {
            if (!_choices.TryGetValue(engine.State.Phase, out var choose))
            {
                throw new InvalidOperationException($"The strategy has no move in phase {engine.State.Phase}.");
            }

            return choose(engine);
        }
    }
}
