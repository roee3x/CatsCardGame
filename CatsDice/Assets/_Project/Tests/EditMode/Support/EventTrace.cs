using System.Collections.Generic;
using System.Linq;
using System.Text;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.Random;
using CatsDice.Core.Simulation;
using CatsDice.Core.State;

namespace CatsDice.Tests.EditMode.Support
{
    /// <summary>
    /// Plays a run to the end and writes every event, one per line, using the records' own <c>ToString</c>. The golden
    /// tests freeze the line count and the FNV-1a hash of the whole trace; the trace itself is printed when they fail.
    /// </summary>
    internal sealed class EventTrace
    {
        private EventTrace(IReadOnlyList<string> lines)
        {
            Lines = lines;
            Text = string.Join("\n", lines);
            Hash = SeedFactory.FromText(Text);
        }

        public IReadOnlyList<string> Lines { get; }

        public string Text { get; }

        public ulong Hash { get; }

        /// <summary>Plays a fresh engine with a strategy until the run ends and records every event, start events included.</summary>
        public static EventTrace Record(RunSetup setup, IRunStrategy strategy)
        {
            var engine = new RunEngine(setup);
            var lines = engine.StartEvents.Select(Describe).ToList();
            int guard = 0;
            while (engine.State.Phase != QuestPhase.RunEnded && guard++ < 10_000)
            {
                ApplyResult result = engine.Apply(strategy.Next(engine));
                lines.AddRange(result.Events.Select(Describe));
            }

            return new EventTrace(lines);
        }

        /// <summary>The first lines of the trace, for assertion messages.</summary>
        public string Head(int count)
        {
            var builder = new StringBuilder();
            foreach (string line in Lines.Take(count))
            {
                builder.AppendLine(line);
            }

            return builder.ToString();
        }

        private static string Describe(IRunEvent runEvent) => runEvent.ToString() ?? runEvent.GetType().Name;
    }
}
