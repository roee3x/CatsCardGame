using System;

namespace CatsDice.Core.State
{
    /// <summary>Two six-sided dice as rolled. Immutable; a reroll produces a new instance.</summary>
    public sealed record DiceRoll
    {
        /// <summary>Faces on a die run from 1 to this.</summary>
        public const int Faces = 6;

        /// <summary>Creates a roll.</summary>
        /// <param name="die1">The first die, 1 to 6.</param>
        /// <param name="die2">The second die, 1 to 6.</param>
        /// <exception cref="ArgumentOutOfRangeException">A die shows a face outside 1 to 6.</exception>
        public DiceRoll(int die1, int die2)
        {
            Die1 = Checked(die1, nameof(die1));
            Die2 = Checked(die2, nameof(die2));
        }

        /// <summary>The first die.</summary>
        public int Die1 { get; }

        /// <summary>The second die.</summary>
        public int Die2 { get; }

        /// <summary>The sum of both dice.</summary>
        public int Total => Die1 + Die2;

        /// <summary>True when both dice show one.</summary>
        public bool IsDoubleOnes => Die1 == 1 && Die2 == 1;

        /// <summary>True when both dice show the same face.</summary>
        public bool IsDoubles => Die1 == Die2;

        /// <summary>Reads a die by index.</summary>
        /// <param name="index">0 for the first die, 1 for the second.</param>
        /// <returns>The face.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The index is not 0 or 1.</exception>
        public int Die(int index) => index switch
        {
            0 => Die1,
            1 => Die2,
            _ => throw new ArgumentOutOfRangeException(nameof(index), index, "A roll has two dice: 0 and 1."),
        };

        /// <summary>Returns a copy with one die replaced.</summary>
        /// <param name="index">0 for the first die, 1 for the second.</param>
        /// <param name="face">The new face.</param>
        /// <returns>The new roll.</returns>
        public DiceRoll WithDie(int index, int face) => index switch
        {
            0 => new DiceRoll(face, Die2),
            1 => new DiceRoll(Die1, face),
            _ => throw new ArgumentOutOfRangeException(nameof(index), index, "A roll has two dice: 0 and 1."),
        };

        /// <inheritdoc />
        public override string ToString() => $"{Die1}+{Die2}";

        private static int Checked(int face, string name)
        {
            if (face < 1 || face > Faces)
            {
                throw new ArgumentOutOfRangeException(name, face, "A die shows 1 to 6.");
            }

            return face;
        }
    }
}
