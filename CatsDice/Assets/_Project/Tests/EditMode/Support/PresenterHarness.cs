using System;
using CatsDice.Core.Engine;
using CatsDice.Core.State;
using CatsDice.Meta;
using CatsDice.Meta.Runs;
using CatsDice.Meta.Save;
using CatsDice.Presentation.App;
using CatsDice.Presentation.Run;
using CatsDice.Services.Local;
using CatsDice.Services.Save;
using UnityEngine;

namespace CatsDice.Tests.EditMode.Support
{
    /// <summary>A run presenter over a real engine, real repositories in a scratch folder, a recording view and scripted ads.</summary>
    internal sealed class PresenterHarness : IDisposable
    {
        public PresenterHarness(RunEngine engine)
        {
            Directory = ServicesTestKit.ScratchDirectory();
            Clock = new FixedClock();
            var profiles = new ProfileRepository(new JsonSlotStore<ProfileSave>(Directory, "profile"));
            Runs = new RunRepository(new JsonSlotStore<RunSave>(Directory, "run"));
            Session = new ProfileSession(profiles, MetaContent.Standard, Clock);
            Session.Load();
            Engine = engine;
            Run = new ActiveRun(engine, RunTicket.Practice);
            View = new RecordingRunView();
            Ads = new ScriptedAdsService();
            Presenter = new RunPresenter(
                Run,
                View,
                new RunEventPresenter(View, new BarkSelector(EngineTestKit.Seed)),
                new PresentationQueue(),
                new RunBookkeeper(Runs, Session, RunContent.Standard, Clock),
                new BorrowLifePolicy(),
                Ads,
                Session);
        }

        public string Directory { get; }

        public FixedClock Clock { get; }

        public RunEngine Engine { get; }

        public ActiveRun Run { get; }

        public RecordingRunView View { get; }

        public ScriptedAdsService Ads { get; }

        public ProfileSession Session { get; }

        public RunRepository Runs { get; }

        public RunPresenter Presenter { get; }

        public QuestPhase Phase => Engine.State.Phase;

        public static PresenterHarness Seeded(ulong seed) => new PresenterHarness(new RunEngine(EngineTestKit.Setup(seed)));

        public void Start() => ServicesTestKit.Sync(Presenter.StartAsync());

        public void Do(Awaitable step) => ServicesTestKit.Sync(step);

        /// <summary>Taps through the run the way a player would, until the condition holds or the run ends.</summary>
        public void PlayUntil(Func<bool> stop, int maxSteps = 2000)
        {
            for (int i = 0; i < maxSteps && !stop() && Phase != QuestPhase.RunEnded; i++)
            {
                Do(NextTap());
            }
        }

        public void Dispose()
        {
            Presenter.Dispose();
            ServicesTestKit.DeleteDirectory(Directory);
        }

        private Awaitable NextTap()
        {
            switch (Phase)
            {
                case QuestPhase.LifeLoss:
                    return Presenter.ChoosePad(View.LastRecommended ?? throw new InvalidOperationException("The view was not asked for a pad."));
                case QuestPhase.LastLifeAtStake:
                    return Presenter.DeclineBorrow();
                case QuestPhase.QuestEnd:
                    return Presenter.TapNextQuest();
                default:
                    return Presenter.TapDice();
            }
        }
    }
}
