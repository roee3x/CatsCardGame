using System;
using CatsDice.Core.Time;

namespace CatsDice.Services.Time
{
    /// <summary>The device clock. The one place in the codebase that reads the system time; everything else takes an <see cref="IClock"/>.</summary>
    public sealed class SystemClock : IClock
    {
        /// <inheritdoc />
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
