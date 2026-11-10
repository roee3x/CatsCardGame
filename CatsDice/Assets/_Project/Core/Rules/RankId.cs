using System;

namespace CatsDice.Core.Rules
{
    /// <summary>Identifies a rank (the title the Baron awards for a run) by its stable content key.</summary>
    public sealed record RankId
    {
        /// <summary>Creates an identifier from a non-empty key.</summary>
        /// <param name="value">The stable, lower-case key.</param>
        /// <exception cref="ArgumentException">The key is null, empty or whitespace.</exception>
        public RankId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("A RankId needs a non-empty key.", nameof(value));
            }

            Value = value;
        }

        /// <summary>The stable key.</summary>
        public string Value { get; }

        /// <inheritdoc />
        public override string ToString() => Value;
    }
}
