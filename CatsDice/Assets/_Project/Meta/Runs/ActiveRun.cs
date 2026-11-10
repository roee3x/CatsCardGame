using System;
using CatsDice.Core.Engine;

namespace CatsDice.Meta.Runs
{
    /// <summary>A run in play: the engine and what the run counts for. The pair the run screen holds and the run save captures.</summary>
    public sealed record ActiveRun
    {
        /// <summary>Creates the pair.</summary>
        /// <param name="engine">The engine, at any point of the run.</param>
        /// <param name="ticket">What the run counts for.</param>
        public ActiveRun(RunEngine engine, RunTicket ticket)
        {
            Engine = engine ?? throw new ArgumentNullException(nameof(engine));
            Ticket = ticket ?? throw new ArgumentNullException(nameof(ticket));
        }

        /// <summary>The engine.</summary>
        public RunEngine Engine { get; }

        /// <summary>What the run counts for.</summary>
        public RunTicket Ticket { get; }
    }
}
