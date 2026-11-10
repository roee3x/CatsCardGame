using CatsDice.Data;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace CatsDice.Presentation.App
{
    /// <summary>The composition root, in the Boot scene. Scene scopes are its children; <see cref="AppInstaller"/> holds the graph.</summary>
    public sealed class RootLifetimeScope : LifetimeScope
    {
        #region Serialized Fields

        [SerializeField]
        private ServicesProfile _services = null!;

        [SerializeField]
        private ContentCatalog _content = null!;

        #endregion

        #region Internal Methods

        /// <inheritdoc />
        protected override void Configure(IContainerBuilder builder) =>
            new AppInstaller(_services, _content, Application.persistentDataPath).Install(builder);

        #endregion
    }
}
