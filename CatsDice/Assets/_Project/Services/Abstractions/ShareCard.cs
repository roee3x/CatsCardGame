using System;

namespace CatsDice.Services.Abstractions
{
    /// <summary>What a share carries: the text (already localized) and a deep link that opens the same Quest of the Day. An image comes later.</summary>
    public sealed record ShareCard
    {
        /// <summary>Creates a card.</summary>
        /// <param name="text">The text, non-empty.</param>
        /// <param name="deepLink">A link that opens the same quest, or empty.</param>
        public ShareCard(string text, string deepLink)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("A share card needs text.", nameof(text));
            }

            Text = text;
            DeepLink = deepLink ?? throw new ArgumentNullException(nameof(deepLink));
        }

        /// <summary>The text.</summary>
        public string Text { get; }

        /// <summary>A link that opens the same quest, or empty.</summary>
        public string DeepLink { get; }
    }
}
