using System;
using CatsDice.Core.Actions;

namespace CatsDice.Core.Engine
{
    /// <summary>Validates and applies one action type. The engine dispatches by <see cref="ActionType"/>, so adding an action adds a handler, not a branch.</summary>
    internal interface IActionHandler
    {
        /// <summary>The action type handled.</summary>
        Type ActionType { get; }

        /// <summary>Checks the action against the current state without changing anything.</summary>
        /// <param name="action">An action of <see cref="ActionType"/>.</param>
        /// <param name="context">The run.</param>
        /// <returns>Ok, or the reason it is refused.</returns>
        ActionResult Validate(IRunAction action, RunContext context);

        /// <summary>Applies a validated action, mutating the state and emitting events.</summary>
        /// <param name="action">An action of <see cref="ActionType"/> that passed <see cref="Validate"/>.</param>
        /// <param name="context">The run.</param>
        void Apply(IRunAction action, RunContext context);
    }
}
