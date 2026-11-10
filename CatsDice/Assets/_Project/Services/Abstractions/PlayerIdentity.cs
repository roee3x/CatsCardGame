using System;

namespace CatsDice.Services.Abstractions
{
    /// <summary>The player as the services know them.</summary>
    public sealed record PlayerIdentity
    {
        /// <summary>Creates an identity.</summary>
        /// <param name="id">The stable id, non-empty.</param>
        /// <param name="isAnonymous">True when no account is linked.</param>
        public PlayerIdentity(string id, bool isAnonymous)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("An identity needs an id.", nameof(id));
            }

            Id = id;
            IsAnonymous = isAnonymous;
        }

        /// <summary>The stable id.</summary>
        public string Id { get; }

        /// <summary>True when no account is linked.</summary>
        public bool IsAnonymous { get; }
    }
}
