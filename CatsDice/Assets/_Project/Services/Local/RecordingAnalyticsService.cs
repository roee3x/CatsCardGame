using System;
using System.Collections.Generic;
using CatsDice.Services.Abstractions;

namespace CatsDice.Services.Local
{
    /// <summary>Analytics without a backend: keeps the last events in memory for tests and the debug overlay, and counts them all.</summary>
    public sealed class RecordingAnalyticsService : IAnalyticsService
    {
        #region Constants

        /// <summary>How many recent events are kept.</summary>
        public const int Capacity = 200;

        #endregion

        #region Fields

        private readonly List<AnalyticsEvent> _events = new List<AnalyticsEvent>();

        #endregion

        #region Properties

        /// <summary>The most recent events, oldest first, at most <see cref="Capacity"/>.</summary>
        public IReadOnlyList<AnalyticsEvent> Events => _events;

        /// <summary>Every event tracked since creation, kept or not.</summary>
        public int Count { get; private set; }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public void Track(AnalyticsEvent analyticsEvent)
        {
            _events.Add(analyticsEvent ?? throw new ArgumentNullException(nameof(analyticsEvent)));
            if (_events.Count > Capacity)
            {
                _events.RemoveAt(0);
            }

            Count++;
        }

        #endregion
    }
}
