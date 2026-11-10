using System;

namespace CatsDice.Core.Rules
{
    /// <summary>Thrown when a <see cref="RulesDefinition"/> is internally inconsistent, for example two Arts on one pad.</summary>
    public sealed class RulesValidationException : Exception
    {
        /// <summary>Creates the exception.</summary>
        /// <param name="message">What is wrong with the rules.</param>
        public RulesValidationException(string message)
            : base(message)
        {
        }
    }
}
