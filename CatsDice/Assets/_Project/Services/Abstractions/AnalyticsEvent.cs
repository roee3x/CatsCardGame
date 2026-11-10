using System;
using System.Collections.Generic;
using System.Globalization;

namespace CatsDice.Services.Abstractions
{
    /// <summary>One analytics event: a name and string parameters. Built immutably: <c>AnalyticsEvent.Named("run_ended").With("quest", 9)</c>.</summary>
    public sealed record AnalyticsEvent
    {
        private readonly Dictionary<string, string> _parameters;

        private AnalyticsEvent(string name, Dictionary<string, string> parameters)
        {
            Name = name;
            _parameters = parameters;
        }

        /// <summary>The event name, snake_case.</summary>
        public string Name { get; }

        /// <summary>The parameters.</summary>
        public IReadOnlyDictionary<string, string> Parameters => _parameters;

        /// <summary>Starts an event.</summary>
        /// <param name="name">The event name, non-empty.</param>
        /// <returns>The event without parameters.</returns>
        public static AnalyticsEvent Named(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("An analytics event needs a name.", nameof(name));
            }

            return new AnalyticsEvent(name, new Dictionary<string, string>());
        }

        /// <summary>Adds or replaces a text parameter.</summary>
        /// <param name="key">The parameter name.</param>
        /// <param name="value">The value.</param>
        /// <returns>A new event with the parameter.</returns>
        public AnalyticsEvent With(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException("A parameter needs a name.", nameof(key));
            }

            var parameters = new Dictionary<string, string>(_parameters) { [key] = value ?? throw new ArgumentNullException(nameof(value)) };
            return new AnalyticsEvent(Name, parameters);
        }

        /// <summary>Adds or replaces a whole-number parameter, written invariantly.</summary>
        /// <param name="key">The parameter name.</param>
        /// <param name="value">The value.</param>
        /// <returns>A new event with the parameter.</returns>
        public AnalyticsEvent With(string key, int value) => With(key, value.ToString(CultureInfo.InvariantCulture));

        /// <summary>Adds or replaces a switch parameter, written as "true" or "false".</summary>
        /// <param name="key">The parameter name.</param>
        /// <param name="value">The value.</param>
        /// <returns>A new event with the parameter.</returns>
        public AnalyticsEvent With(string key, bool value) => With(key, value ? "true" : "false");
    }
}
