using System;
using System.Collections.Generic;

namespace CatsDice.Core.Rules
{
    /// <summary>
    /// The three Quick Plans of the one-tap loop. Each is a template; the <c>PlanCompiler</c> fits it to the Treats at
    /// hand and the remainder always lands on Charge!. See vault Context "Core Loop - One-Tap Design".
    /// </summary>
    public static class StandardPlans
    {
        /// <summary>Everything on Charge!.</summary>
        public static readonly PlanId Steady = new PlanId("steady");

        /// <summary>Whisker Twitch if affordable, half the rest on Mouse Hunt, the remainder on Charge!.</summary>
        public static readonly PlanId Hunter = new PlanId("hunter");

        /// <summary>Zoomies if affordable, then a spread over the long-shot Deeds, the remainder on Charge!.</summary>
        public static readonly PlanId Wild = new PlanId("wild");

        /// <summary>All Quick Plans, in display order.</summary>
        public static IReadOnlyList<QuickPlanDefinition> All { get; } = new[]
        {
            new QuickPlanDefinition(Steady, Array.Empty<PlanStep>()),
            new QuickPlanDefinition(Hunter, new[]
            {
                new PlanStep(PlanStepKind.BuyArtIfAffordable, StandardArts.WhiskerTwitch.Value, 0),
                new PlanStep(PlanStepKind.PledgePercent, StandardDeeds.MouseHunt.Value, 50),
            }),
            new QuickPlanDefinition(Wild, new[]
            {
                new PlanStep(PlanStepKind.BuyArtIfAffordable, StandardArts.Zoomies.Value, 0),
                new PlanStep(PlanStepKind.PledgePercent, StandardDeeds.CatsEyes.Value, 20),
                new PlanStep(PlanStepKind.PledgePercent, StandardDeeds.EleventhHour.Value, 25),
                new PlanStep(PlanStepKind.PledgePercent, StandardDeeds.LuckySeven.Value, 33),
            }),
        };
    }
}
