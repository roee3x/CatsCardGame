using System;
using System.Collections.Generic;
using CatsDice.Core.Events;

namespace CatsDice.Core.Engine
{
    /// <summary>
    /// What applying an action produced: the events, and the rejection reason when the engine refused it. A refused
    /// action changes nothing and its only event is an <see cref="ActionRejected"/>, kept so presenters can react to it.
    /// </summary>
    public sealed record ApplyResult
    {
        /// <summary>Creates a result.</summary>
        /// <param name="events">The events, in order.</param>
        /// <param name="rejection">Why the action was refused, or null when it was applied.</param>
        internal ApplyResult(IReadOnlyList<IRunEvent> events, RejectionReason? rejection)
        {
            Events = events ?? throw new ArgumentNullException(nameof(events));
            Rejection = rejection;
        }

        /// <summary>The events, in order.</summary>
        public IReadOnlyList<IRunEvent> Events { get; }

        /// <summary>Why the action was refused, or null when it was applied.</summary>
        public RejectionReason? Rejection { get; }

        /// <summary>True when the action was applied and logged.</summary>
        public bool Accepted => Rejection is null;
    }
}
