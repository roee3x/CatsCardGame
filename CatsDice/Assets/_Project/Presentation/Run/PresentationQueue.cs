using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace CatsDice.Presentation.Run
{
    /// <summary>
    /// Plays presentation steps in order. A skip cancels the step that is playing and every step still waiting in the
    /// same batch, so the batch finishes at once and the final state is shown; the next batch plays normally.
    /// </summary>
    public sealed class PresentationQueue
    {
        #region Fields

        private CancellationTokenSource? _skip;

        #endregion

        #region Properties

        /// <summary>True while a batch plays.</summary>
        public bool IsPlaying => _skip != null;

        #endregion

        #region Public Methods

        /// <summary>Plays the steps one after another.</summary>
        /// <param name="steps">Each step receives a token that is cancelled by <see cref="Skip"/>.</param>
        /// <param name="cancellationToken">Cancels the whole batch, skipped or not.</param>
        /// <returns>Completes when every step has played or been skipped.</returns>
        public async Awaitable PlayAsync(IReadOnlyList<PresentationStep> steps, CancellationToken cancellationToken)
        {
            if (steps is null)
            {
                throw new ArgumentNullException(nameof(steps));
            }

            if (_skip != null)
            {
                throw new InvalidOperationException("A batch is already playing; wait for it before playing another.");
            }

            var skip = new CancellationTokenSource();
            _skip = skip;
            try
            {
                using var linked = CancellationTokenSource.CreateLinkedTokenSource(skip.Token, cancellationToken);
                foreach (PresentationStep step in steps)
                {
                    await PlayStepAsync(step, linked.Token, cancellationToken);
                }
            }
            finally
            {
                _skip = null;
                skip.Dispose();
            }
        }

        /// <summary>Finishes the batch that is playing at once. Does nothing when nothing plays.</summary>
        public void Skip() => _skip?.Cancel();

        #endregion

        #region Private Methods

        /// <summary>One step; a skip ends it early and is not an error, an outer cancellation is.</summary>
        private static async Awaitable PlayStepAsync(PresentationStep step, CancellationToken stepToken, CancellationToken outer)
        {
            try
            {
                await step(stepToken);
            }
            catch (OperationCanceledException)
            {
                outer.ThrowIfCancellationRequested();
            }
        }

        #endregion
    }
}
