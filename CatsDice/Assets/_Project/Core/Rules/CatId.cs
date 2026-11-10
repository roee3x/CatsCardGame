using System;

namespace CatsDice.Core.Rules
{
    /// <summary>Identifies a playable cat by its stable content key, for example <c>sir_pounce</c>.</summary>
    public sealed record CatId
    {
        /// <summary>Creates an identifier from a non-empty key.</summary>
        /// <param name="value">The stable, lower-case key.</param>
        /// <exception cref="ArgumentException">The key is null, empty or whitespace.</exception>
        public CatId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("A CatId needs a non-empty key.", nameof(value));
            }

            Value = value;
        }

        /// <summary>The stable key.</summary>
        public string Value { get; }

        /// <inheritdoc />
        public override string ToString() => Value;
    }
}
