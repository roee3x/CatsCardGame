using UnityEngine;

namespace CatsDice.Services.Async
{
    /// <summary>
    /// Already-completed awaitables, for implementations that have their answer at once: the local fakes and cached
    /// reads. Awaiting one continues synchronously, so a test needs no running player loop.
    /// </summary>
    public static class Awaitables
    {
        /// <summary>An awaitable that has already produced a value.</summary>
        /// <typeparam name="T">The value type.</typeparam>
        /// <param name="value">The value.</param>
        /// <returns>The completed awaitable.</returns>
        public static Awaitable<T> FromResult<T>(T value)
        {
            var source = new AwaitableCompletionSource<T>();
            source.SetResult(value);
            return source.Awaitable;
        }

        /// <summary>An awaitable that has already completed.</summary>
        /// <returns>The completed awaitable.</returns>
        public static Awaitable Completed()
        {
            var source = new AwaitableCompletionSource();
            source.SetResult();
            return source.Awaitable;
        }
    }
}
