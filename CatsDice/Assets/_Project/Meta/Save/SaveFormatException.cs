using System;

namespace CatsDice.Meta.Save
{
    /// <summary>A save cannot be restored: wrong version, unknown content, or data that does not hold together.</summary>
    public sealed class SaveFormatException : Exception
    {
        /// <summary>Creates the exception.</summary>
        /// <param name="message">What is wrong with the save.</param>
        public SaveFormatException(string message)
            : base(message)
        {
        }

        /// <summary>Creates the exception around the error that revealed the problem.</summary>
        /// <param name="message">What is wrong with the save.</param>
        /// <param name="inner">The error that revealed it.</param>
        public SaveFormatException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
