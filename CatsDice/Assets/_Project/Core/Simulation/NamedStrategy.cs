using System;

namespace CatsDice.Core.Simulation
{
    /// <summary>A strategy with a name for the report and a factory for a fresh instance.</summary>
    /// <param name="Name">The stable key.</param>
    /// <param name="Description">One line for the report.</param>
    /// <param name="Create">Makes a fresh strategy.</param>
    public sealed record NamedStrategy(string Name, string Description, Func<IRunStrategy> Create);
}
