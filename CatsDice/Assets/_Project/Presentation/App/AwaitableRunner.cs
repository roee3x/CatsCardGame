using System;
using UnityEngine;

namespace CatsDice.Presentation.App
{
    /// <summary>Runs an awaitable from a synchronous handler, such as a button click. Nothing is lost: a failure is logged, a cancellation is the normal end of a scope.</summary>
    public static class AwaitableRunner
    {
        /// <summary>Starts the awaitable and returns at once.</summary>
        /// <param name="awaitable">The work.</param>
        public static async void Forget(Awaitable awaitable)
        {
            try
            {
                await awaitable;
            }
            catch (OperationCanceledException)
            {
                // The owning scope was disposed while the work was in flight; there is nobody left to tell.
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }
    }
}
