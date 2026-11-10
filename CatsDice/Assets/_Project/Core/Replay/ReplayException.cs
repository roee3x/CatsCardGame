using System;
using CatsDice.Core.Actions;
using CatsDice.Core.Events;

namespace CatsDice.Core.Replay
{
    /// <summary>A recorded action was refused during replay, so the log and the setup do not match.</summary>
    public sealed class ReplayException : Exception
    {
        /// <summary>Creates the exception.</summary>
        /// <param name="index">Position of the refused action in the log.</param>
        /// <param name="action">The refused action.</param>
        /// <param name="reason">Why it was refused.</param>
        public ReplayException(int index, IRunAction action, RejectionReason reason)
            : base($"Replay refused action #{index} ({action}): {reason}.")
        {
            Index = index;
            Action = action;
            Reason = reason;
        }

        /// <summary>Position of the refused action in the log.</summary>
        public int Index { get; }

        /// <summary>The refused action.</summary>
        public IRunAction Action { get; }

        /// <summary>Why it was refused.</summary>
        public RejectionReason Reason { get; }
    }
}
