using System;

namespace CatsDice.Core.Rules
{
    /// <summary>A Deed: something the player pledges Treats to, paying a bounty when its trigger fires.</summary>
    public sealed record DeedDefinition
    {
        /// <summary>Creates a Deed definition.</summary>
        /// <param name="id">The stable key.</param>
        /// <param name="bountyMultiplier">Profit per pledged Treat when the Deed pays, at least 1.</param>
        /// <param name="trigger">When the Deed pays.</param>
        /// <exception cref="ArgumentOutOfRangeException">The multiplier is below 1.</exception>
        public DeedDefinition(DeedId id, int bountyMultiplier, DeedTrigger trigger)
        {
            if (bountyMultiplier < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(bountyMultiplier), bountyMultiplier, "A Deed pays at least x1.");
            }

            Id = id ?? throw new ArgumentNullException(nameof(id));
            BountyMultiplier = bountyMultiplier;
            Trigger = trigger;
        }

        /// <summary>The stable key.</summary>
        public DeedId Id { get; }

        /// <summary>Profit per pledged Treat when the Deed pays. The stake is returned on top.</summary>
        public int BountyMultiplier { get; init; }

        /// <summary>When the Deed pays.</summary>
        public DeedTrigger Trigger { get; }
    }
}
