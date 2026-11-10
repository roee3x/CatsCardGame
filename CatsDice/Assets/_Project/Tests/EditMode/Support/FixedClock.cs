using System;
using CatsDice.Core.Time;

namespace CatsDice.Tests.EditMode.Support
{
    /// <summary>A clock the test sets.</summary>
    internal sealed class FixedClock : IClock
    {
        public DateTime UtcNow { get; set; } = MetaTestKit.Day1;
    }
}
