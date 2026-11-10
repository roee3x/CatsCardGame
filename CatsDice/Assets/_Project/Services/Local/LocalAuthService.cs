using System;
using System.Threading;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Async;
using UnityEngine;

namespace CatsDice.Services.Local
{
    /// <summary>
    /// An anonymous identity without an account service: a random id made on the first sign-in and kept in a save slot,
    /// so the local board and a later Cloud Save see the same player across launches.
    /// </summary>
    public sealed class LocalAuthService : IAuthService
    {
        #region Fields

        private readonly ISaveSlot<IdentitySave> _slot;

        #endregion

        #region Properties

        /// <inheritdoc />
        public PlayerIdentity? Current { get; private set; }

        /// <summary>Empty, unless the saved identity was unusable and a new one had to be made; then it says why.</summary>
        public string ResetDetail { get; private set; } = string.Empty;

        #endregion

        #region Constructors

        /// <summary>Creates the service.</summary>
        /// <param name="slot">Where the identity is kept.</param>
        public LocalAuthService(ISaveSlot<IdentitySave> slot)
        {
            _slot = slot ?? throw new ArgumentNullException(nameof(slot));
        }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public Awaitable<PlayerIdentity> SignInAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (Current is null)
            {
                Current = new PlayerIdentity(LoadOrCreateId(), true);
            }

            return Awaitables.FromResult(Current);
        }

        #endregion

        #region Private Methods

        private string LoadOrCreateId()
        {
            SlotReadResult<IdentitySave> read = _slot.Read();
            if (read.HasValue && !string.IsNullOrWhiteSpace(read.Value!.Id))
            {
                return read.Value.Id;
            }

            if (read.Status != SlotReadStatus.Missing)
            {
                ResetDetail = read.HasValue ? "the saved identity is blank" : read.Detail;
                Debug.LogWarning("CatsDice identity: the saved identity could not be used and a new one was made (" + ResetDetail + ").");
            }

            string id = Guid.NewGuid().ToString("N");
            _slot.Write(new IdentitySave { Id = id });
            return id;
        }

        #endregion
    }
}
