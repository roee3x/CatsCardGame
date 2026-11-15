using System.Collections;
using System.IO;
using System.Threading;
using CatsDice.Data;
using CatsDice.Presentation.App;
using CatsDice.Presentation.Run;
using CatsDice.Presentation.UI;
using CatsDice.Tests.PlayMode.Support;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace CatsDice.Tests.PlayMode
{
    /// <summary>The whole loop with the real scenes and the local services, saving under a scratch folder.</summary>
    [TestFixture]
    public sealed class AppFlowTests
    {
        private string _directory = null!;
        private LifetimeScope? _root;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _directory = PlayModeTestKit.ScratchDirectory();
            yield return LocalizationSettings.InitializationOperation;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_root != null)
            {
                Object.Destroy(_root.gameObject);
                _root = null;
                yield return null;
            }

            foreach (string scene in new[] { SceneNames.Run, SceneNames.Meta })
            {
                if (SceneManager.GetSceneByName(scene).isLoaded)
                {
                    yield return SceneManager.UnloadSceneAsync(scene);
                }
            }

            PlayModeTestKit.DeleteDirectory(_directory);
        }

        [UnityTest]
        public IEnumerator Boot_NewRun_Roll_Home_RunsTheLoopEndToEnd()
        {
            var services = ScriptableObject.CreateInstance<ServicesProfile>();
            var catalog = PlayModeTestKit.LoadAsset<ContentCatalog>(PlayModeTestKit.CatalogPath);
            _root = LifetimeScope.Create(new AppInstaller(services, catalog, _directory), "TestRoot");
            AppFlow flow = _root.Container.Resolve<AppFlow>();

            yield return PlayModeTestKit.Until(() => flow.IsBooted, 20f, "boot");
            TitleScreen title = Object.FindAnyObjectByType<TitleScreen>();
            Assert.That(title, Is.Not.Null, "The Meta scene did not bring a title screen.");
            yield return PlayModeTestKit.Until(() => title.IsReady, 5f, "the title to open");
            Assert.That(flow.CurrentRun, Is.Null);

            Assert.That(title.Root!.panel, Is.Not.Null, "The title document is not on a panel; the scene lost its panel settings.");
            Assert.That(title.Root.Query(className: "house-room").ToList().Count, Is.EqualTo(5), "The House strip should list the five rooms.");
            Assert.That(title.Root.Query(className: "house-room-conquered").ToList(), Is.Empty, "A fresh profile has conquered nothing.");
            PlayModeTestKit.Submit(title.Root.Q<Button>("play"));
            Assert.That(title.IsReady, Is.False, "New Run did not reach the title binder.");
            yield return PlayModeTestKit.Until(() => flow.CurrentRun != null, 10f, "the run to start");
            RunScreen? screen = null;
            yield return PlayModeTestKit.Until(() => (screen = Object.FindAnyObjectByType<RunScreen>()) != null && screen.Model != null, 10f, "the run on screen");
            Assert.That(PlayModeTestKit.IsHidden(title.Root!), Is.True, "The title should hide behind the run.");
            Assert.That(screen!.Model!.Quest, Is.EqualTo(1));

            RunLifetimeScope runScope = Object.FindAnyObjectByType<RunLifetimeScope>();
            RunPresenter presenter = runScope.Container.Resolve<RunPresenter>();
            yield return PlayModeTestKit.Until(() => !presenter.IsBusy, 10f, "the quest to open");
            yield return PlayModeTestKit.Complete(presenter.TapDice(), 10f, "the opening roll");
            Assert.That(screen.Model!.LastRoll, Is.Not.Null);
            Assert.That(screen.Root!.Q<VisualElement>("die-0").ClassListContains("die-blank"), Is.False, "the landed die shows a face sprite");
            Assert.That(File.Exists(Path.Combine(_directory, services.SaveFolder, "run.json")), Is.True, "The run was not saved under the scratch folder.");

            Label quest = screen.Root!.Q<Label>("hud-quest");
            yield return PlayModeTestKit.Until(() => quest.text.Length > 0, 10f, "the quest label to localize");
            Assert.That(quest.text, Does.Contain("1"));

            yield return PlayModeTestKit.Complete(flow.ReturnToTitleAsync(CancellationToken.None), 10f, "the way home");
            Assert.That(SceneManager.GetSceneByName(SceneNames.Run).isLoaded, Is.False);
            Assert.That(flow.CurrentRun, Is.Null);
            Assert.That(PlayModeTestKit.IsHidden(title.Root!), Is.False);
            Assert.That(title.IsReady, Is.True);
        }

        [UnityTest]
        public IEnumerator Boot_WithASavedRun_ResumesItOnTheRunScreen()
        {
            var services = ScriptableObject.CreateInstance<ServicesProfile>();
            var catalog = PlayModeTestKit.LoadAsset<ContentCatalog>(PlayModeTestKit.CatalogPath);
            _root = LifetimeScope.Create(new AppInstaller(services, catalog, _directory), "TestRoot");
            AppFlow flow = _root.Container.Resolve<AppFlow>();
            yield return PlayModeTestKit.Until(() => flow.IsBooted, 20f, "first boot");
            yield return PlayModeTestKit.Complete(flow.StartPracticeAsync(CancellationToken.None), 10f, "the first run");
            RunPresenter presenter = Object.FindAnyObjectByType<RunLifetimeScope>().Container.Resolve<RunPresenter>();
            yield return PlayModeTestKit.Until(() => !presenter.IsBusy, 10f, "the first quest to open");
            yield return PlayModeTestKit.Complete(presenter.TapDice(), 10f, "the first roll");
            Assert.That(File.Exists(Path.Combine(_directory, services.SaveFolder, "run.json")), Is.True, "The first roll was not saved.");
            int quest = flow.CurrentRun!.Engine.State.Quest;
            ulong seed = flow.CurrentRun.Engine.Setup.Seed;

            Object.Destroy(_root.gameObject);
            yield return SceneManager.UnloadSceneAsync(SceneNames.Run);
            yield return SceneManager.UnloadSceneAsync(SceneNames.Meta);
            _root = LifetimeScope.Create(new AppInstaller(services, catalog, _directory), "TestRoot2");
            flow = _root.Container.Resolve<AppFlow>();

            yield return PlayModeTestKit.Until(() => flow.IsBooted, 20f, "the second boot");
            Assert.That(flow.Resume!.Status, Is.EqualTo(CatsDice.Services.Abstractions.RunResumeStatus.Resumed), flow.Resume.Detail);
            yield return PlayModeTestKit.Until(() => flow.CurrentRun != null, 20f, "the saved run to resume");
            yield return PlayModeTestKit.Until(() => Object.FindAnyObjectByType<RunScreen>()?.Model != null, 10f, "the resumed run on screen");
            Assert.That(flow.CurrentRun!.Engine.Setup.Seed, Is.EqualTo(seed));
            Assert.That(flow.CurrentRun.Engine.State.Quest, Is.EqualTo(quest));
            Assert.That(flow.CurrentRun.Engine.State.LastRoll, Is.Not.Null);
        }
    }
}
