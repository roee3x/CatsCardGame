using CatsDice.Core.Actions;
using CatsDice.Core.Engine;

namespace CatsDice.Core.Simulation
{
    /// <summary>A scripted player for the balance simulator: looks at the engine and picks the next action.</summary>
    public interface IRunStrategy
    {
        /// <summary>Picks the next action. Must return an action the engine accepts in its current phase.</summary>
        /// <param name="engine">The run in progress.</param>
        /// <returns>The action to apply.</returns>
        IRunAction Next(RunEngine engine);
    }
}
