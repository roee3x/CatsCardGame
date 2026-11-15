using System;
using System.Collections;
using System.IO;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta.Runs;
using CatsDice.Presentation.Run;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace CatsDice.Tests.PlayMode.Support
{
    /// <summary>Asset paths, waiting, synthetic taps and fresh runs for the Play Mode tests. Assets load through the Editor database: these tests run in the Editor.</summary>
    internal static class PlayModeTestKit
    {
        public const string PanelSettingsPath = "Assets/_Project/Presentation/UI/PanelSettings.asset";

        public const string RunScreenUxmlPath = "Assets/_Project/Presentation/UI/RunScreen.uxml";

        public const string TitleScreenUxmlPath = "Assets/_Project/Presentation/UI/TitleScreen.uxml";

        public const string CatalogPath = "Assets/_Project/Content/ContentCatalog.asset";

        public static T LoadAsset<T>(string path)
            where T : Object
        {
#if UNITY_EDITOR
            T? asset = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
            return asset != null ? asset : throw new FileNotFoundException($"No {typeof(T).Name} at {path}. Run the scene builder first.", path);
#else
            throw new NotSupportedException("Play Mode tests load their assets through the Editor.");
#endif
        }

        public static string ScratchDirectory()
        {
            string directory = Path.Combine(Application.temporaryCachePath, "CatsDicePlayModeTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            return directory;
        }

        public static void DeleteDirectory(string directory)
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }

        /// <summary>Yields frames until the condition holds; fails the test after the timeout.</summary>
        public static IEnumerator Until(Func<bool> condition, float timeoutSeconds, string what)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSeconds;
            while (!condition())
            {
                if (Time.realtimeSinceStartup > deadline)
                {
                    Assert.Fail($"Timed out after {timeoutSeconds:0.#}s waiting for {what}.");
                }

                yield return null;
            }
        }

        /// <summary>Yields frames until the awaitable completes; fails the test on timeout or when it faulted.</summary>
        public static IEnumerator Complete(Awaitable awaitable, float timeoutSeconds, string what)
        {
            Exception? failure = null;
            bool done = false;
            Observe();
            yield return Until(() => done, timeoutSeconds, what);
            if (failure != null)
            {
                Assert.Fail($"{what} failed: {failure}");
            }

            async void Observe()
            {
                try
                {
                    await awaitable;
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
                finally
                {
                    done = true;
                }
            }
        }

        /// <summary>Presses a button the way a keyboard or gamepad submit would.</summary>
        public static void Submit(Button button)
        {
            using (NavigationSubmitEvent evt = NavigationSubmitEvent.GetPooled())
            {
                evt.target = button;
                button.SendEvent(evt);
            }
        }

        public static bool IsHidden(VisualElement element) => element.ClassListContains("hidden");

        public static bool IsInvisible(VisualElement element) => element.ClassListContains("invisible");

        public static ActiveRun FreshRun(ulong seed)
        {
            var setup = new RunSetup(StandardRules.Default, StandardCats.All[0], seed) { Plans = StandardPlans.All };
            return new ActiveRun(new RunEngine(setup), RunTicket.Practice);
        }

        public static RunViewModel FreshModel(ulong seed) => RunViewModel.From(FreshRun(seed));

        /// <summary>
        /// The first seeded run whose first quest reaches a third roll that a full Whisker Sense meter holds: the Mark set,
        /// a miss, then a roll that neither wins nor shows the seven.
        /// </summary>
        public static ActiveRun RunHeldByAFullMeter()
        {
            for (ulong seed = 1; seed <= 500; seed++)
            {
                ActiveRun run = FreshRun(seed);
                RunEngine engine = run.Engine;
                while (engine.State.Quest == 1 && (engine.State.Phase == QuestPhase.Pledging || engine.State.Phase == QuestPhase.MarkHunt))
                {
                    engine.Apply(RollDice.Instance);
                }

                if (engine.State.Phase == QuestPhase.RollPending)
                {
                    return run;
                }
            }

            throw new InvalidOperationException("No seed up to 500 holds a roll for Whisker Sense in quest one.");
        }
    }
}
