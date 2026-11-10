using System;
using System.Collections.Generic;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;

namespace CatsDice.Core.Replay
{
    /// <summary>Rebuilds a run from its setup and action log. Used to resume a saved run and to verify determinism.</summary>
    public static class RunReplayer
    {
        /// <summary>Replays actions onto a fresh engine.</summary>
        /// <param name="setup">The setup the run was started from.</param>
        /// <param name="actions">The accepted actions, oldest first.</param>
        /// <returns>An engine in the state the run reached.</returns>
        /// <exception cref="ReplayException">An action was refused; the log does not belong to this setup.</exception>
        public static RunEngine Replay(RunSetup setup, IEnumerable<IRunAction> actions)
        {
            if (actions is null)
            {
                throw new ArgumentNullException(nameof(actions));
            }

            var engine = new RunEngine(setup);
            int index = 0;
            foreach (IRunAction action in actions)
            {
                foreach (IRunEvent runEvent in engine.Apply(action))
                {
                    if (runEvent is ActionRejected rejected)
                    {
                        throw new ReplayException(index, action, rejected.Reason);
                    }
                }

                index++;
            }

            return engine;
        }
    }
}
