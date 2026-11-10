using CatsDice.Core.Rules;

namespace CatsDice.Core.Actions
{
    /// <summary>Chooses which pad to lose, and with it the Art bound to that pad.</summary>
    public sealed record ForfeitPad : IRunAction
    {
        /// <summary>Creates the action.</summary>
        /// <param name="pad">The pad to forfeit. Must be intact.</param>
        public ForfeitPad(Pad pad)
        {
            Pad = pad;
        }

        /// <summary>The pad to forfeit.</summary>
        public Pad Pad { get; }
    }
}
