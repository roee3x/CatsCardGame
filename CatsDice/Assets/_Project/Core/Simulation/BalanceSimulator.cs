using System;
using System.Collections.Generic;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.State;

namespace CatsDice.Core.Simulation
{
    /// <summary>Plays many runs with a strategy and records each one. Seeds are consecutive from the template's seed, so a result is reproducible.</summary>
    public sealed class BalanceSimulator
    {
        /// <summary>A run that takes more actions than this has a strategy stuck in a loop.</summary>
        private const int MaxActionsPerRun = 100_000;

        /// <summary>Simulates runs.</summary>
        /// <param name="template">The setup every run shares; its seed is the first seed.</param>
        /// <param name="strategy">The scripted player.</param>
        /// <param name="runs">How many runs, at least 1.</param>
        /// <returns>The records and their statistics.</returns>
        public SimulationResult Simulate(RunSetup template, IRunStrategy strategy, int runs)
        {
            if (template is null)
            {
                throw new ArgumentNullException(nameof(template));
            }

            if (strategy is null)
            {
                throw new ArgumentNullException(nameof(strategy));
            }

            if (runs < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(runs), runs, "At least one run is needed.");
            }

            var records = new List<RunRecord>(runs);
            for (int i = 0; i < runs; i++)
            {
                RunEngine engine = new RunEngine(template with { Seed = unchecked(template.Seed + (ulong)i) });
                records.Add(PlayOut(engine, strategy));
            }

            return new SimulationResult(records);
        }

        private static RunRecord PlayOut(RunEngine engine, IRunStrategy strategy)
        {
            var tally = new RunTally();
            tally.Count(engine.StartEvents);
            int actions = 0;
            while (engine.State.Phase != QuestPhase.RunEnded)
            {
                if (++actions > MaxActionsPerRun)
                {
                    throw new InvalidOperationException("The strategy never ends the run.");
                }

                IRunAction action = strategy.Next(engine);
                ApplyResult result = engine.Apply(action);
                if (result.Rejection is RejectionReason reason)
                {
                    throw new InvalidOperationException($"The strategy chose {action} in phase {engine.State.Phase}: {reason}.");
                }

                tally.Count(result.Events);
            }

            return tally.ToRecord(engine.State.Summary!.QuestReached);
        }
    }
}
