using System;

namespace CatsDice.Meta
{
    /// <summary>Argument checks shared by the models, so every refusal names the argument at fault.</summary>
    internal static class Guard
    {
        /// <summary>Refuses a negative counter.</summary>
        /// <param name="value">The value.</param>
        /// <param name="name">The parameter name to report.</param>
        /// <returns>The value, when it is zero or positive.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The value is negative.</exception>
        public static int NonNegative(int value, string name) =>
            value < 0 ? throw new ArgumentOutOfRangeException(name, value, "Counters cannot be negative.") : value;
    }
}
