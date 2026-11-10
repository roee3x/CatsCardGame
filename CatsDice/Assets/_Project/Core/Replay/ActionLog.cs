using System.Collections.Generic;
using CatsDice.Core.Actions;

namespace CatsDice.Core.Replay
{
    /// <summary>The accepted actions of a run, in order. Together with the setup it is the whole run.</summary>
    public sealed class ActionLog
    {
        private readonly List<IRunAction> _actions = new List<IRunAction>();

        /// <summary>The actions, oldest first.</summary>
        public IReadOnlyList<IRunAction> Actions => _actions;

        /// <summary>How many actions were accepted.</summary>
        public int Count => _actions.Count;

        /// <summary>Appends an accepted action.</summary>
        /// <param name="action">The action.</param>
        internal void Add(IRunAction action) => _actions.Add(action);
    }
}
