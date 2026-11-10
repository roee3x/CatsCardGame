using CatsDice.Meta.Runs;
using CatsDice.Presentation.Run;
using CatsDice.Presentation.UI;
using VContainer;
using VContainer.Unity;

namespace CatsDice.Presentation.App
{
    /// <summary>The Run scene's scope: one presenter, queue and bookkeeper for the run that <see cref="AppFlow"/> registered before loading the scene.</summary>
    public sealed class RunLifetimeScope : LifetimeScope
    {
        /// <inheritdoc />
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<PresentationQueue>(Lifetime.Scoped);
            builder.Register(resolver => new BarkSelector(resolver.Resolve<ActiveRun>().Engine.Setup.Seed), Lifetime.Scoped);
            builder.Register<RunEventPresenter>(Lifetime.Scoped);
            builder.Register<RunBookkeeper>(Lifetime.Scoped);
            builder.Register<RunPresenter>(Lifetime.Scoped);
            builder.RegisterComponentInHierarchy<RunScreen>().As<IRunView>().AsSelf();
            builder.RegisterEntryPoint<RunScreenBinder>();
        }
    }
}
