namespace CatsDice.Core.Random
{
    /// <summary>
    /// A deterministic source of random numbers. The engine draws every die through this interface so a run can be
    /// replayed from its seed, and tests can script the dice.
    /// </summary>
    public interface IRandomSource
    {
        /// <summary>Draws the next 32 random bits.</summary>
        /// <returns>A uniformly distributed unsigned integer.</returns>
        uint NextUInt32();

        /// <summary>Draws a uniformly distributed integer in a half-open range.</summary>
        /// <param name="minInclusive">The lowest value that can be returned.</param>
        /// <param name="maxExclusive">One above the highest value that can be returned.</param>
        /// <returns>A value in <c>[minInclusive, maxExclusive)</c>.</returns>
        int NextInt(int minInclusive, int maxExclusive);
    }
}
