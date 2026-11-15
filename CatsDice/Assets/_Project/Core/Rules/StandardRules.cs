namespace CatsDice.Core.Rules
{
    /// <summary>
    /// The standard rule set assembled from the standard content. Used by tests, the simulator and the Data bootstrap;
    /// at runtime the Data layer supplies an equivalent <see cref="RulesDefinition"/> loaded from assets.
    /// </summary>
    public static class StandardRules
    {
        /// <summary>
        /// The version of these rules, written into the rules asset and every save. Bump it when a rule change alters
        /// how a run plays out, so an older saved run is not replayed under rules it was not recorded with.
        /// Version 2: the Baron's loan steps by two, the tribute follows the quest number, and the House has rooms.
        /// </summary>
        public const int Version = 2;

        /// <summary>The validated standard rule set.</summary>
        public static RulesDefinition Default { get; } = Create();

        /// <summary>Builds a fresh, validated copy of the standard rule set.</summary>
        /// <returns>The rule set.</returns>
        public static RulesDefinition Create()
        {
            return new RulesDefinition(
                StandardDeeds.All,
                StandardArts.All,
                StandardRanks.All,
                StandardHazards.LifeLossOrder,
                StandardDeeds.Charge)
            {
                Rooms = StandardRooms.All,
            }.Validate();
        }
    }
}
