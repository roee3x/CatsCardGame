// Unity's .NET profile predates C# 9 records and init-only setters; the compiler needs this marker type to exist.
// Each noEngineReferences assembly that uses records carries its own internal copy.
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit
    {
    }
}
