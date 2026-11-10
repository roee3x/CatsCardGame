using System;
using System.Linq;
using CatsDice.Core.Random;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Random
{
    public sealed class Pcg32Tests
    {
        [Test]
        public void NextUInt32_SameSeed_SameSequence()
        {
            var first = new Pcg32(2026UL);
            var second = new Pcg32(2026UL);

            uint[] a = Enumerable.Range(0, 32).Select(_ => first.NextUInt32()).ToArray();
            uint[] b = Enumerable.Range(0, 32).Select(_ => second.NextUInt32()).ToArray();

            Assert.That(a, Is.EqualTo(b));
        }

        [Test]
        public void NextUInt32_DifferentSeeds_DifferentSequences()
        {
            var first = new Pcg32(1UL);
            var second = new Pcg32(2UL);

            uint[] a = Enumerable.Range(0, 8).Select(_ => first.NextUInt32()).ToArray();
            uint[] b = Enumerable.Range(0, 8).Select(_ => second.NextUInt32()).ToArray();

            Assert.That(a, Is.Not.EqualTo(b));
        }

        [Test]
        public void NextUInt32_ReferenceVector_MatchesPcgRandomOrg()
        {
            // pcg32_random_r with the reference seeding (initstate 42, initseq 54) from the PCG paper's sample code.
            var generator = new Pcg32(42UL, 54UL);

            Assert.That(generator.NextUInt32(), Is.EqualTo(0xa15c02b7u));
            Assert.That(generator.NextUInt32(), Is.EqualTo(0x7b47f409u));
            Assert.That(generator.NextUInt32(), Is.EqualTo(0xba1d3330u));
        }

        [Test]
        public void NextInt_StaysInRange_AndHitsEveryFace()
        {
            var generator = new Pcg32(7UL);
            int[] counts = new int[6];
            for (int i = 0; i < 6000; i++)
            {
                int face = generator.NextInt(1, 7);
                Assert.That(face, Is.InRange(1, 6));
                counts[face - 1]++;
            }

            Assert.That(counts, Has.All.GreaterThan(800));
        }

        [Test]
        public void NextInt_EmptyRange_Throws()
        {
            var generator = new Pcg32(1UL);

            Assert.That(() => generator.NextInt(3, 3), Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}
