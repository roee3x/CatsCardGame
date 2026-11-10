namespace CatsDice.Services.Abstractions
{
    /// <summary>Records what players do, for the metrics the features note lists. Fire and forget; never blocks play.</summary>
    public interface IAnalyticsService
    {
        /// <summary>Records an event.</summary>
        /// <param name="analyticsEvent">The event.</param>
        void Track(AnalyticsEvent analyticsEvent);
    }
}
