using System;
using System.Collections.Generic;

namespace CatsDice.Meta.Profile
{
    /// <summary>Which one-time explanations the player has seen. Steps are ids owned by the presentation; this only remembers them.</summary>
    public sealed class TutorialProgress
    {
        #region Fields

        private readonly List<string> _seen = new List<string>();

        #endregion

        #region Properties

        /// <summary>The step ids seen, in order.</summary>
        public IReadOnlyList<string> Seen => _seen;

        #endregion

        #region Constructors

        /// <summary>Creates a record with nothing seen.</summary>
        public TutorialProgress()
        {
        }

        /// <summary>Restores from saved state; repeats are dropped.</summary>
        /// <param name="seen">The step ids seen, in order.</param>
        internal TutorialProgress(IEnumerable<string> seen)
        {
            foreach (string step in seen ?? throw new ArgumentNullException(nameof(seen)))
            {
                MarkSeen(step);
            }
        }

        #endregion

        #region Public Methods

        /// <summary>Whether a step was shown already.</summary>
        /// <param name="step">The step id.</param>
        /// <returns>True when seen.</returns>
        public bool HasSeen(string step) => _seen.Contains(step);

        #endregion

        #region Internal Methods

        /// <summary>Remembers that a step was shown. Only the profile calls this.</summary>
        /// <param name="step">The step id, non-empty.</param>
        /// <returns>True the first time.</returns>
        internal bool MarkSeen(string step)
        {
            if (string.IsNullOrWhiteSpace(step))
            {
                throw new ArgumentException("A tutorial step needs an id.", nameof(step));
            }

            if (HasSeen(step))
            {
                return false;
            }

            _seen.Add(step);
            return true;
        }

        #endregion
    }
}
