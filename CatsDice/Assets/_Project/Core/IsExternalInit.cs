// The compiler needs this marker type for `init` accessors and records. .NET Standard 2.1, which Unity compiles
// against, does not ship it, and Core references no engine assembly that could supply it. Compile-time only.
namespace System.Runtime.CompilerServices
{
    /// <summary>Marker the C# compiler emits on <c>init</c> accessors. Polyfill for .NET Standard 2.1.</summary>
    internal static class IsExternalInit
    {
    }
}
