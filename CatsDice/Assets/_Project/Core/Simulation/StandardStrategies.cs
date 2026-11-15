using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Simulation
{
    /// <summary>
    /// The scripted players the balance report compares. Each entry creates a fresh strategy, since a strategy keeps
    /// per-run state. Results and reading: vault Context "Balance - Simulator Results".
    /// </summary>
    public static class StandardStrategies
    {
        /// <summary>The Arts that make a quest safer, cheapest first. Declared before <see cref="All"/>, which reads it while the type initializes.</summary>
        private static readonly ArtId[] s_hedgingArts = { StandardArts.LandOnYourFeet, StandardArts.PawSwat, StandardArts.WhiskerTwitch };

        /// <summary>Every standard strategy, in report order.</summary>
        public static IReadOnlyList<NamedStrategy> All { get; } = new[]
        {
            new NamedStrategy("steady", "Everything on Charge!, no Arts, no rerolls.", () => new AllOnDefaultStrategy()),
            new NamedStrategy("steady_whiskers", "Everything on Charge!, no Arts; nudges a die to a win, or out of a loss, when Whisker Sense is full.",
                () => new ScriptedStrategy(new StrategyScript { UseWhiskerSense = true })),
            new NamedStrategy("surplus_arts", "Everything on Charge!; Arts bought only while Charge! keeps the loan; rerolls a losing roll; nudges.",
                () => new ScriptedStrategy(new StrategyScript { ArtsFromSurplus = s_hedgingArts, UseRerolls = true, UseWhiskerSense = true })),
            new NamedStrategy("one_on_mouse_hunt", "One Treat on Mouse Hunt from three Treats up; Arts from surplus; rerolls; nudges.",
                () => new ScriptedStrategy(new StrategyScript
                {
                    SidePledges = new[] { new SidePledge(StandardDeeds.MouseHunt, 1, 3) },
                    ArtsFromSurplus = s_hedgingArts,
                    UseRerolls = true,
                    UseWhiskerSense = true,
                })),
            new NamedStrategy("one_on_lucky_seven", "One Treat on Lucky Seven from three Treats up; Arts from surplus; rerolls; nudges.",
                () => new ScriptedStrategy(new StrategyScript
                {
                    SidePledges = new[] { new SidePledge(StandardDeeds.LuckySeven, 1, 3) },
                    ArtsFromSurplus = s_hedgingArts,
                    UseRerolls = true,
                    UseWhiskerSense = true,
                })),
            new NamedStrategy("hunter_plan", "The Hunter Quick Plan every quest; rerolls a losing roll; nudges.",
                () => new ScriptedStrategy(new StrategyScript { Plan = StandardPlans.Hunter, UseRerolls = true, UseWhiskerSense = true })),
            new NamedStrategy("wild_plan", "The Wild Quick Plan every quest; nudges.",
                () => new ScriptedStrategy(new StrategyScript { Plan = StandardPlans.Wild, UseWhiskerSense = true })),
        };
    }
}
