using System;
using System.Collections.Generic;
using CatsDice.Core.Random;

namespace CatsDice.Tests.EditMode.Support
{
    /// <summary>Hands out pre-written die faces in order, so a test decides every roll. Throws when the script runs dry.</summary>
    internal sealed class ScriptedRandomSource : IRandomSource
    {
        private readonly Queue<int> _faces;

        public ScriptedRandomSource(params int[] faces)
        {
            _faces = new Queue<int>(faces);
        }

        public int Remaining => _faces.Count;

        public uint NextUInt32() => throw new NotSupportedException("Scripted dice only answer NextInt.");

        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (_faces.Count == 0)
            {
                throw new InvalidOperationException("The test script ran out of die faces.");
            }

            int face = _faces.Dequeue();
            if (face < minInclusive || face >= maxExclusive)
            {
                throw new InvalidOperationException($"Scripted face {face} is outside [{minInclusive}, {maxExclusive}).");
            }

            return face;
        }
    }
}
