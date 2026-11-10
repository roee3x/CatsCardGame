using System;

namespace CatsDice.Core.Random
{
    /// <summary>
    /// PCG-XSH-RR 32-bit generator (O'Neill, 2014). Small state, good statistical quality, and identical output on every
    /// platform, which the replay and the daily seed depend on. Bounded draws use rejection sampling so they are unbiased.
    /// </summary>
    public sealed class Pcg32 : IRandomSource
    {
        #region Constants

        private const ulong Multiplier = 6364136223846793005UL;
        private const ulong DefaultStream = 0x853C49E6748FEA9BUL;

        #endregion

        #region Fields

        private readonly ulong _increment;
        private ulong _state;

        #endregion

        #region Constructors

        /// <summary>Creates a generator on the default stream.</summary>
        /// <param name="seed">The seed. Equal seeds give equal sequences.</param>
        public Pcg32(ulong seed)
            : this(seed, DefaultStream)
        {
        }

        /// <summary>Creates a generator on a chosen stream.</summary>
        /// <param name="seed">The seed.</param>
        /// <param name="stream">Selects one of 2^63 independent sequences for the same seed.</param>
        public Pcg32(ulong seed, ulong stream)
        {
            _increment = (stream << 1) | 1UL;
            _state = 0UL;
            NextUInt32();
            _state += seed;
            NextUInt32();
        }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public uint NextUInt32()
        {
            ulong oldState = _state;
            _state = unchecked(oldState * Multiplier + _increment);
            uint xorShifted = (uint)(((oldState >> 18) ^ oldState) >> 27);
            int rotation = (int)(oldState >> 59);
            return (xorShifted >> rotation) | (xorShifted << ((-rotation) & 31));
        }

        /// <inheritdoc />
        /// <exception cref="ArgumentOutOfRangeException">The range is empty.</exception>
        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), maxExclusive, "The range must hold at least one value.");
            }

            uint range = (uint)((long)maxExclusive - minInclusive);
            uint threshold = (uint)((0x1_0000_0000UL - range) % range);
            while (true)
            {
                uint draw = NextUInt32();
                if (draw >= threshold)
                {
                    return (int)(minInclusive + (long)(draw % range));
                }
            }
        }

        #endregion
    }
}
