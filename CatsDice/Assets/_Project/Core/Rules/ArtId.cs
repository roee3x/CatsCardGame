using System;

namespace CatsDice.Core.Rules
{
    /// <summary>
    /// Identifies a Knightly Art (the former powerup) by its stable content key, for example <c>paw_swat</c>.
    /// </summary>
    public sealed record ArtId
    {
        /// <summary>Creates an identifier from a non-empty key.</summary>
        /// <param name="value">The stable, lower-case key.</param>
        /// <exception cref="ArgumentException">The key is null, empty or whitespace.</exception>
        public ArtId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("An ArtId needs a non-empty key.", nameof(value));
            }

            Value = value;
        }

        /// <summary>The stable key.</summary>
        public string Value { get; }

        /// <inheritdoc />
        public override string ToString() => Value;
    }
}
