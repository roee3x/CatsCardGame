using System;
using System.Globalization;
using System.Text;

namespace CatsDice.Core.Random
{
    /// <summary>
    /// Turns human-meaningful inputs into 64-bit seeds with FNV-1a, so the Quest of the Day is the same for every
    /// player on a given UTC date and a seed can be shared as text.
    /// </summary>
    public static class SeedFactory
    {
        #region Constants

        private const ulong FnvOffsetBasis = 14695981039346656037UL;
        private const ulong FnvPrime = 1099511628211UL;
        private const string DateFormat = "yyyy-MM-dd";

        #endregion

        #region Public Methods

        /// <summary>Hashes a string into a seed.</summary>
        /// <param name="text">The text. Case and whitespace matter.</param>
        /// <returns>The FNV-1a 64-bit hash of the UTF-8 bytes.</returns>
        public static ulong FromText(string text)
        {
            if (text is null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            ulong hash = FnvOffsetBasis;
            foreach (byte b in Encoding.UTF8.GetBytes(text))
            {
                hash ^= b;
                hash = unchecked(hash * FnvPrime);
            }

            return hash;
        }

        /// <summary>The seed of the daily quest for a UTC date.</summary>
        /// <param name="utcDate">Any moment of the day, in UTC. Only the date part is used.</param>
        /// <param name="salt">A per-game or per-season salt so dates are not guessable across titles.</param>
        /// <returns>The seed shared by every player that day.</returns>
        public static ulong Daily(DateTime utcDate, string salt)
        {
            string day = utcDate.ToString(DateFormat, CultureInfo.InvariantCulture);
            return FromText(day + "|" + salt);
        }

        #endregion
    }
}
