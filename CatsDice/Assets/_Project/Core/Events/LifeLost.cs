using System;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Events
{
    /// <summary>A life was lost to a hazard.</summary>
    public sealed record LifeLost : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="pad">The pad forfeited, or null when a bonus life absorbed the loss.</param>
        /// <param name="lostArt">The Art that went with the pad, or null.</param>
        /// <param name="hazard">The hazard that took the life.</param>
        /// <param name="livesRemaining">Lives after the loss.</param>
        /// <param name="reason">Why the life was lost.</param>
        public LifeLost(Pad? pad, ArtId? lostArt, HazardId hazard, int livesRemaining, LifeLossReason reason)
        {
            Pad = pad;
            LostArt = lostArt;
            Hazard = hazard ?? throw new ArgumentNullException(nameof(hazard));
            LivesRemaining = livesRemaining;
            Reason = reason;
        }

        /// <summary>The pad forfeited, or null when a bonus life absorbed the loss.</summary>
        public Pad? Pad { get; }

        /// <summary>The Art that went with the pad, or null.</summary>
        public ArtId? LostArt { get; }

        /// <summary>The hazard that took the life.</summary>
        public HazardId Hazard { get; }

        /// <summary>Lives after the loss.</summary>
        public int LivesRemaining { get; }

        /// <summary>Why the life was lost.</summary>
        public LifeLossReason Reason { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
