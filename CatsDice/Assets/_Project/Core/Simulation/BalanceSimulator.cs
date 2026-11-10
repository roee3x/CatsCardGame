using System;
using System.Collections.Generic;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.State;

namespace CatsDice.Core.Simulation
{
    /// <summary>Plays many runs with a strategy and collects the scores. Seeds are consecutive from the template's seed, so a result is reproducible.</summary>
    public sealed class BalanceSimulator
    {
        /// <summary>A run that takes more actions than this has a strategy stuck in a loop.</summary>
        private const int MaxActionsPerRun = 100_000;

        /// <summary>Simulates runs.</summary>
        /// <param name="template">The setup every run shares; its seed is the first seed.</param>
        /// <param name="strategy">The scripted player.</param>
        /// <param name="runs">How many runs, at least 1.</param>
        /// <returns>The scores and their statistics.</returns>
        public SimulationResult Simulate(RunSetup template, IRunStrategy strategy, int runs)
        {
            if (runs < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(runs), runs, "At least one run is needed.");
            }

            var scores = new List<int>(runs);
            for (int i = 0; i < runs; i++)
            {
                RunEngine engine = new RunEngine(template with { Seed = unchecked(template.Seed + (ulong)i) });
                scores.Add(PlayOut(engine, strategy));
            }

            return new SimulationResult(scores);
        }

        private static int PlayOut(RunEngine engine, IRunStrategy strategy)
        {
            int actions = 0;
            while (engine.State.Phase != QuestPhase.RunEnded)
            {
                if (++actions > MaxActionsPerRun)
                {
                    throw new InvalidOperationException("The strategy never ends the run.");
                }

                IRunAction action = strategy.Next(engine);
                foreach (IRunEvent runEvent in engine.Apply(action))
                {
                    if (runEvent is ActionRejected rejected)
                    {
                        throw new InvalidOperationException($"The strategy chose {action} in phase {engine.State.Phase}: {rejected.Reason}.");
                    }
                }
            }

            return engine.State.Summary!.QuestReached;
        }
    }
}
