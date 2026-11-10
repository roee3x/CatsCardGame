using System;

namespace CatsDice.Meta.Yarn
{
    /// <summary>Why Yarn moved. Stored with every ledger entry for analytics and support.</summary>
    public sealed record YarnReason
    {
        /// <summary>Yarn earned by finishing a run.</summary>
        public static readonly YarnReason RunReward = new YarnReason("run_reward");

        /// <summary>Yarn spent on a cat in The Court.</summary>
        public static readonly YarnReason CatUnlock = new YarnReason("cat_unlock");

        /// <summary>Yarn granted by a store purchase.</summary>
        public static readonly YarnReason Purchase = new YarnReason("purchase");

        /// <summary>Creates a reason.</summary>
        /// <param name="value">The reason id, snake_case.</param>
        public YarnReason(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("A Yarn reason needs an id.", nameof(value));
            }

            Value = value;
        }

        /// <summary>The reason id.</summary>
        public string Value { get; }

        /// <inheritdoc />
        public override string ToString() => Value;
    }
}
