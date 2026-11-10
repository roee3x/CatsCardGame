using CatsDice.Core.Events;

namespace CatsDice.Core.Engine
{
    /// <summary>Whether an action may be applied right now, and why not when it may not.</summary>
    public sealed record ActionResult
    {
        private ActionResult(RejectionReason? reason)
        {
            Reason = reason;
        }

        /// <summary>The action may be applied.</summary>
        public static ActionResult Ok { get; } = new ActionResult((RejectionReason?)null);

        /// <summary>Why the action may not be applied, or null when it may.</summary>
        public RejectionReason? Reason { get; }

        /// <summary>True when the action may be applied.</summary>
        public bool IsValid => Reason is null;

        /// <summary>The action may not be applied.</summary>
        /// <param name="reason">Why.</param>
        /// <returns>The result.</returns>
        public static ActionResult Rejected(RejectionReason reason) => new ActionResult(reason);
    }
}
