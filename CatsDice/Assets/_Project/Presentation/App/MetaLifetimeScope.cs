using CatsDice.Presentation.UI;
using VContainer;
using VContainer.Unity;

namespace CatsDice.Presentation.App
{
    /// <summary>The Meta scene's scope: Title now, the Daily, Court, Codex, Store and Settings screens in PR 6.</summary>
    public sealed class MetaLifetimeScope : LifetimeScope
    {
        /// <inheritdoc />
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<TitleScreen>();
            builder.RegisterEntryPoint<TitleBinder>();
        }
    }
}
