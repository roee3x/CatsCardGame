using System;
using System.IO;
using CatsDice.Core.Time;
using CatsDice.Data;
using CatsDice.Meta;
using CatsDice.Meta.Save;
using CatsDice.Presentation.Run;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Local;
using CatsDice.Services.Save;
using CatsDice.Services.Time;
using VContainer;
using VContainer.Unity;

namespace CatsDice.Presentation.App
{
    /// <summary>
    /// The whole object graph behind the screens: content from the catalog, the clock, the save slots and repositories,
    /// the services behind their interfaces, and the app flow as the entry point. The Boot scene installs it under the
    /// device's save folder; a test installs the same graph under a scratch folder.
    /// </summary>
    public sealed class AppInstaller : IInstaller
    {
        #region Constants

        private const string ProfileSlot = "profile";
        private const string RunSlot = "run";
        private const string IdentitySlot = "identity";
        private const string ReceiptsSlot = "receipts";

        #endregion

        #region Fields

        private readonly ServicesProfile _services;
        private readonly IContentCatalog _content;
        private readonly string _saveRoot;

        #endregion

        #region Constructors

        /// <summary>Creates the installer.</summary>
        /// <param name="services">Which services to bind and how to set them up.</param>
        /// <param name="content">The content catalog.</param>
        /// <param name="saveRoot">The folder under which the save folder lives.</param>
        public AppInstaller(ServicesProfile services, IContentCatalog content, string saveRoot)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            _content = content ?? throw new ArgumentNullException(nameof(content));
            _saveRoot = saveRoot ?? throw new ArgumentNullException(nameof(saveRoot));
        }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public void Install(IContainerBuilder builder)
        {
            RunContent run = ContentBuilder.BuildRun(_content);
            MetaContent meta = ContentBuilder.BuildMeta(run);
            string saves = Path.Combine(_saveRoot, _services.SaveFolder);

            builder.RegisterInstance(_services);
            builder.RegisterInstance(_content);
            builder.RegisterInstance(run);
            builder.RegisterInstance(meta);
            builder.Register<IClock, SystemClock>(Lifetime.Singleton);

            builder.RegisterInstance<ISaveSlot<ProfileSave>>(new JsonSlotStore<ProfileSave>(saves, ProfileSlot));
            builder.RegisterInstance<ISaveSlot<RunSave>>(new JsonSlotStore<RunSave>(saves, RunSlot));
            builder.RegisterInstance<ISaveSlot<IdentitySave>>(new JsonSlotStore<IdentitySave>(saves, IdentitySlot));
            builder.RegisterInstance<ISaveSlot<ReceiptsSave>>(new JsonSlotStore<ReceiptsSave>(saves, ReceiptsSlot));
            builder.Register<IProfileRepository, ProfileRepository>(Lifetime.Singleton);
            builder.Register<IRunRepository, RunRepository>(Lifetime.Singleton);
            LocalServices.Register(builder, _services);

            builder.Register<ProfileSession>(Lifetime.Singleton);
            builder.Register<RunStarter>(Lifetime.Singleton);
            builder.Register<SceneLoader>(Lifetime.Singleton);
            builder.Register<BorrowLifePolicy>(Lifetime.Singleton);
            builder.Register<IDelay, PlayerLoopDelay>(Lifetime.Singleton);
            builder.RegisterEntryPoint<AppFlow>().AsSelf();
        }

        #endregion
    }
}
