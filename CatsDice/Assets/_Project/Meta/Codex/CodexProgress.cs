using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Meta.Codex
{
    /// <summary>The Hazard Codex: every hazard the player has lost a life to, in the order first met. Meeting one unlocks its tale.</summary>
    public sealed class CodexProgress
    {
        #region Fields

        private readonly List<HazardId> _met = new List<HazardId>();

        #endregion

        #region Properties

        /// <summary>The hazards met, in order of first meeting.</summary>
        public IReadOnlyList<HazardId> Met => _met;

        /// <summary>How many hazards have been met.</summary>
        public int Count => _met.Count;

        #endregion

        #region Constructors

        /// <summary>Creates an empty codex.</summary>
        public CodexProgress()
        {
        }

        /// <summary>Restores a codex from saved state; repeats are dropped.</summary>
        /// <param name="met">The hazards met, in order.</param>
        internal CodexProgress(IEnumerable<HazardId> met)
        {
            foreach (HazardId hazard in met ?? throw new ArgumentNullException(nameof(met)))
            {
                Record(hazard);
            }
        }

        #endregion

        #region Public Methods

        /// <summary>Whether a hazard's tale is unlocked.</summary>
        /// <param name="hazard">The hazard.</param>
        /// <returns>True once a life was lost to it.</returns>
        public bool Has(HazardId hazard) => _met.Contains(hazard);

        #endregion

        #region Internal Methods

        /// <summary>Records a life lost to a hazard. Only the profile calls this, when it books a run.</summary>
        /// <param name="hazard">The hazard.</param>
        /// <returns>True the first time; false when the tale was already unlocked.</returns>
        internal bool Record(HazardId hazard)
        {
            if (Has(hazard ?? throw new ArgumentNullException(nameof(hazard))))
            {
                return false;
            }

            _met.Add(hazard);
            return true;
        }

        #endregion
    }
}
