using System;

namespace CatsDice.Core.Rules
{
    /// <summary>A Knightly Art: a purchasable effect bound to one pad of the paw print.</summary>
    public sealed record ArtDefinition
    {
        /// <summary>Creates an Art definition.</summary>
        /// <param name="id">The stable key.</param>
        /// <param name="cost">Treats it costs to buy, at least 1.</param>
        /// <param name="effect">What it does.</param>
        /// <param name="pad">The pad it is bound to. Losing the pad loses the Art.</param>
        /// <exception cref="ArgumentOutOfRangeException">The cost is below 1.</exception>
        public ArtDefinition(ArtId id, int cost, ArtEffect effect, Pad pad)
        {
            if (cost < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(cost), cost, "An Art costs at least 1 Treat.");
            }

            Id = id ?? throw new ArgumentNullException(nameof(id));
            Cost = cost;
            Effect = effect;
            Pad = pad;
        }

        /// <summary>The stable key.</summary>
        public ArtId Id { get; }

        /// <summary>Treats it costs to buy.</summary>
        public int Cost { get; init; }

        /// <summary>What it does.</summary>
        public ArtEffect Effect { get; }

        /// <summary>The pad it is bound to.</summary>
        public Pad Pad { get; }

        /// <summary>True when the effect is a reroll, which the player triggers while a roll is pending.</summary>
        public bool IsReroll => Effect == ArtEffect.RerollBothDice || Effect == ArtEffect.RerollOneDie;
    }
}
