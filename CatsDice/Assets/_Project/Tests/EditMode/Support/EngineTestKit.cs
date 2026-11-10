using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Support
{
    /// <summary>Builds engines on the standard rules with scripted dice and offers the assertions most engine tests share.</summary>
    internal static class EngineTestKit
    {
        public const ulong Seed = 42UL;

        /// <summary>An engine for Sir Pounce on the standard rules whose dice follow the script.</summary>
        public static RunEngine Scripted(params int[] faces) => Scripted(StandardCats.All[0], RunOptions.Default, faces);

        /// <summary>An engine for a chosen cat and options whose dice follow the script.</summary>
        public static RunEngine Scripted(CatDefinition cat, RunOptions options, params int[] faces)
        {
            var setup = new RunSetup(StandardRules.Default, cat, Seed) { Options = options, Plans = StandardPlans.All };
            return new RunEngine(setup, new ScriptedRandomSource(faces));
        }

        /// <summary>A setup for seeded, unscripted runs.</summary>
        public static RunSetup Setup(ulong seed, RunOptions? options = null)
        {
            return new RunSetup(StandardRules.Default, StandardCats.All[0], seed)
            {
                Options = options ?? RunOptions.Default,
                Plans = StandardPlans.All,
            };
        }

        /// <summary>Applies an action and fails the test if the engine refuses it.</summary>
        public static IReadOnlyList<IRunEvent> Accept(this RunEngine engine, IRunAction action)
        {
            IReadOnlyList<IRunEvent> events = engine.Apply(action);
            ActionRejected? rejected = events.OfType<ActionRejected>().FirstOrDefault();
            string refusal = rejected is null ? string.Empty : $"{action} was refused: {rejected.Reason} in phase {engine.State.Phase}.";
            Assert.That(rejected, Is.Null, refusal);
            return events;
        }

        /// <summary>Applies an action and asserts that the engine refuses it for the given reason.</summary>
        public static void Reject(this RunEngine engine, IRunAction action, RejectionReason reason)
        {
            IReadOnlyList<IRunEvent> events = engine.Apply(action);
            Assert.That(events.Count(), Is.EqualTo(1));
            Assert.That(events[0], Is.TypeOf<ActionRejected>());
            Assert.That(((ActionRejected)events[0]).Reason, Is.EqualTo(reason));
            Assert.That(engine.Validate(action).Reason, Is.EqualTo(reason));
        }

        /// <summary>The single event of a type in a batch.</summary>
        public static T Single<T>(this IReadOnlyList<IRunEvent> events)
            where T : IRunEvent
        {
            IReadOnlyList<T> matches = events.OfType<T>().ToArray();
            Assert.That(matches.Count(), Is.EqualTo(1), $"Expected one {typeof(T).Name} among: {Describe(events)}");
            return matches[0];
        }

        /// <summary>Asserts that no event of a type is in a batch.</summary>
        public static void None<T>(this IReadOnlyList<IRunEvent> events)
            where T : IRunEvent
        {
            Assert.That(events.OfType<T>(), Is.Empty, $"Did not expect {typeof(T).Name} among: {Describe(events)}");
        }

        /// <summary>Wins quest 1 with a single Treat on Cat's Eyes so quest 2 opens with 31 Treats at hand.</summary>
        public static void OpenRichQuestTwo(this RunEngine engine)
        {
            engine.Accept(new PledgeTreat(StandardDeeds.CatsEyes));
            engine.Accept(RollDice.Instance);
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.QuestEnd));
            engine.Accept(ContinueToNextQuest.Instance);
            Assert.That(engine.State.Quest, Is.EqualTo(2));
            Assert.That(engine.State.Treats, Is.EqualTo(31));
        }

        /// <summary>The dice script that opens quest 1 with double ones.</summary>
        public static int[] RichOpening(params int[] then) => new[] { 1, 1 }.Concat(then).ToArray();

        private static string Describe(IEnumerable<IRunEvent> events) => string.Join(", ", events.Select(e => e.GetType().Name));
    }
}
