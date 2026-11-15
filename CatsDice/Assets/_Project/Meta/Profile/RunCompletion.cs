using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Meta.Profile
{
    /// <summary>What a finished run did to the profile, for the end-of-run screen.</summary>
    public sealed record RunCompletion
    {
        /// <summary>Creates a completion.</summary>
        /// <param name="yarnEarned">Yarn granted for the run.</param>
        /// <param name="newCodexEntries">Hazards met for the first time, in order.</param>
        /// <param name="isNewBestQuest">True when the run beat the lifetime best quest.</param>
        /// <param name="isNewDailyBest">True when a ranked run beat the daily best.</param>
        /// <param name="newRoomsConquered">Rooms conquered for the first time, in order; their upgrades apply from the next run.</param>
        public RunCompletion(int yarnEarned, IReadOnlyList<HazardId> newCodexEntries, bool isNewBestQuest, bool isNewDailyBest, IReadOnlyList<RoomId> newRoomsConquered)
        {
            YarnEarned = yarnEarned;
            NewCodexEntries = newCodexEntries ?? throw new ArgumentNullException(nameof(newCodexEntries));
            IsNewBestQuest = isNewBestQuest;
            IsNewDailyBest = isNewDailyBest;
            NewRoomsConquered = newRoomsConquered ?? throw new ArgumentNullException(nameof(newRoomsConquered));
        }

        /// <summary>Yarn granted for the run.</summary>
        public int YarnEarned { get; }

        /// <summary>Hazards met for the first time, in order.</summary>
        public IReadOnlyList<HazardId> NewCodexEntries { get; }

        /// <summary>True when the run beat the lifetime best quest.</summary>
        public bool IsNewBestQuest { get; }

        /// <summary>True when a ranked run beat the daily best.</summary>
        public bool IsNewDailyBest { get; }

        /// <summary>Rooms conquered for the first time, in order; their upgrades apply from the next run.</summary>
        public IReadOnlyList<RoomId> NewRoomsConquered { get; }
    }
}
