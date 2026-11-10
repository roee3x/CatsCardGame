using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CatsDice.Presentation.App
{
    /// <summary>Loads and unloads the additive scenes, awaited on the player loop.</summary>
    public sealed class SceneLoader
    {
        /// <summary>Loads a scene next to the ones already open.</summary>
        /// <param name="sceneName">The scene's name in the build settings.</param>
        /// <param name="cancellationToken">Stops waiting; the load itself cannot be cancelled.</param>
        /// <returns>Completes when the scene is loaded.</returns>
        public async Awaitable LoadAdditiveAsync(string sceneName, CancellationToken cancellationToken)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive)
                ?? throw new InvalidOperationException($"Scene '{sceneName}' is not in the build settings.");
            await Awaitable.FromAsyncOperation(operation, cancellationToken);
        }

        /// <summary>Unloads a scene that was loaded additively.</summary>
        /// <param name="sceneName">The scene's name.</param>
        /// <param name="cancellationToken">Stops waiting; the unload itself cannot be cancelled.</param>
        /// <returns>Completes when the scene is gone.</returns>
        public async Awaitable UnloadAsync(string sceneName, CancellationToken cancellationToken)
        {
            AsyncOperation operation = SceneManager.UnloadSceneAsync(sceneName)
                ?? throw new InvalidOperationException($"Scene '{sceneName}' is not loaded.");
            await Awaitable.FromAsyncOperation(operation, cancellationToken);
        }

        /// <summary>Whether a scene is currently loaded.</summary>
        /// <param name="sceneName">The scene's name.</param>
        /// <returns>True when loaded.</returns>
        public bool IsLoaded(string sceneName) => SceneManager.GetSceneByName(sceneName).isLoaded;
    }
}
