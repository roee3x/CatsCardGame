using System;
using CatsDice.Core.Actions;

namespace CatsDice.Core.Events
{
    /// <summary>The engine refused an action and changed nothing.</summary>
    public sealed record ActionRejected : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="action">The refused action.</param>
        /// <param name="reason">Why.</param>
        public ActionRejected(IRunAction action, RejectionReason reason)
        {
            Action = action ?? throw new ArgumentNullException(nameof(action));
            Reason = reason;
        }

        /// <summary>The refused action.</summary>
        public IRunAction Action { get; }

        /// <summary>Why.</summary>
        public RejectionReason Reason { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
