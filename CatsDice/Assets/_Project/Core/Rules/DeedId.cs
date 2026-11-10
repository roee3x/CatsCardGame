using System;

namespace CatsDice.Core.Rules
{
    /// <summary>
    /// Identifies a Deed (something the player pledges Treats to) by its stable content key,
    /// for example <c>charge</c> or <c>mouse_hunt</c>. The key matches the asset name in the Data layer.
    /// </summary>
    public sealed record DeedId
    {
        /// <summary>Creates an identifier from a non-empty key.</summary>
        /// <param name="value">The stable, lower-case key.</param>
        /// <exception cref="ArgumentException">The key is null, empty or whitespace.</exception>
        public DeedId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("A DeedId needs a non-empty key.", nameof(value));
            }

            Value = value;
        }

        /// <summary>The stable key.</summary>
        public string Value { get; }

        /// <inheritdoc />
        public override string ToString() => Value;
    }
}
