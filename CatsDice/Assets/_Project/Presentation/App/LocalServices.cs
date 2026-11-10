using CatsDice.Meta;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Local;
using VContainer;

namespace CatsDice.Presentation.App
{
    /// <summary>Binds every service interface to its local implementation: the whole game offline, in the Editor and in tests.</summary>
    internal static class LocalServices
    {
        /// <summary>Registers the fakes.</summary>
        /// <param name="builder">The root container builder.</param>
        /// <param name="profile">Settings for the fakes.</param>
        public static void Register(IContainerBuilder builder, ServicesProfile profile)
        {
            builder.Register<ScriptedAdsService>(Lifetime.Singleton).As<IAdsService>().AsSelf();
            builder.Register<IPurchaseService>(
                resolver => new LocalPurchaseService(resolver.Resolve<MetaContent>().Store, LocalPurchaseService.PlaceholderPrices, resolver.Resolve<ISaveSlot<ReceiptsSave>>()),
                Lifetime.Singleton);
            builder.Register<ILeaderboardService>(_ => new LocalLeaderboardService(profile.LeaderboardBots), Lifetime.Singleton);
            builder.Register<LocalAuthService>(Lifetime.Singleton).As<IAuthService>().AsSelf();
            builder.Register<IRemoteConfigService>(_ => new LocalRemoteConfigService(RemoteValues.Empty), Lifetime.Singleton);
            builder.Register<RecordingAnalyticsService>(Lifetime.Singleton).As<IAnalyticsService>().AsSelf();
            builder.Register<RecordingShareService>(Lifetime.Singleton).As<IShareService>().AsSelf();
        }
    }
}
