using System;

namespace CatsDice.Core.Rules
{
    /// <summary>
    /// Identifies a household hazard (the way a life is lost, for example <c>bath</c> or <c>the_dragon</c>).
    /// Hazards feed the Hazard Codex in the meta layer.
    /// </summary>
    public sealed record HazardId
    {
        /// <summary>Creates an identifier from a non-empty key.</summary>
        /// <param name="value">The stable, lower-case key.</param>
        /// <exception cref="ArgumentException">The key is null, empty or whitespace.</exception>
        public HazardId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("A HazardId needs a non-empty key.", nameof(value));
            }

            Value = value;
        }

        /// <summary>The stable key.</summary>
        public string Value { get; }

        /// <inheritdoc />
        public override string ToString() => Value;
    }
}
