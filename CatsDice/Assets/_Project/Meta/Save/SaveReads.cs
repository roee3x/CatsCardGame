using System;

namespace CatsDice.Meta.Save
{
    /// <summary>Turns a malformed save value into a <see cref="SaveFormatException"/> that says what was being read.</summary>
    internal static class SaveReads
    {
        /// <summary>Runs a read and wraps the format or argument failure it may raise.</summary>
        /// <typeparam name="T">What the read produces.</typeparam>
        /// <param name="read">The read.</param>
        /// <param name="what">What was being read, for the message.</param>
        /// <returns>What the read produced.</returns>
        /// <exception cref="SaveFormatException">The read raised a <see cref="FormatException"/> or an <see cref="ArgumentException"/>.</exception>
        public static T Guarded<T>(Func<T> read, string what)
        {
            try
            {
                return read();
            }
            catch (Exception ex) when (ex is FormatException || ex is ArgumentException)
            {
                throw new SaveFormatException(what + ": " + ex.Message, ex);
            }
        }
    }
}
