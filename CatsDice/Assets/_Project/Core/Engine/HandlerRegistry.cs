using System;
using System.Collections.Generic;
using CatsDice.Core.Engine.Handlers;
using CatsDice.Core.Plans;

namespace CatsDice.Core.Engine
{
    /// <summary>Wires the engine's internal services and the one handler per action. The composition root of Core.</summary>
    internal static class HandlerRegistry
    {
        /// <summary>Builds the handlers for one engine.</summary>
        /// <param name="lifecycle">The quest lifecycle the engine already uses to start quests.</param>
        /// <returns>Handlers keyed by action type.</returns>
        public static IReadOnlyDictionary<Type, IActionHandler> Create(QuestLifecycle lifecycle)
        {
            var settler = new LifeLossSettler(lifecycle);
            var quest = new QuestResolver(new PayoutCalculator(), new TributeResolver(), settler);
            var roll = new RollResolver(quest);
            var compiler = new PlanCompiler();

            var handlers = new IActionHandler[]
            {
                new PledgeTreatHandler(),
                new UnpledgeTreatHandler(),
                new BuyArtHandler(),
                new RefundArtHandler(),
                new ApplyQuickPlanHandler(compiler),
                new RollDiceHandler(roll),
                new AcceptRollHandler(roll),
                new UseRerollHandler(roll),
                new NudgeDieHandler(roll),
                new ForfeitPadHandler(settler),
                new BorrowLifeHandler(settler),
                new EndRunHandler(settler),
                new ContinueToNextQuestHandler(lifecycle),
                new AbandonRunHandler(lifecycle),
            };

            var byType = new Dictionary<Type, IActionHandler>();
            foreach (IActionHandler handler in handlers)
            {
                byType.Add(handler.ActionType, handler);
            }

            return byType;
        }
    }
}
