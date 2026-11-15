namespace CatsDice.Core.Actions
{
    /// <summary>Spends a full Whisker Sense meter to turn one pending die one face up or down.</summary>
    public sealed record NudgeDie : IRunAction
    {
        /// <summary>Creates the action.</summary>
        /// <param name="dieIndex">Which die to nudge, 0 or 1.</param>
        /// <param name="direction">+1 turns the die one face up, -1 one face down.</param>
        public NudgeDie(int dieIndex, int direction)
        {
            DieIndex = dieIndex;
            Direction = direction;
        }

        /// <summary>Which die to nudge, 0 or 1.</summary>
        public int DieIndex { get; }

        /// <summary>+1 for one face up, -1 for one face down.</summary>
        public int Direction { get; }
    }
}
