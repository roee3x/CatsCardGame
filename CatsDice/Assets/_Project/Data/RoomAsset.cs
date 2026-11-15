using System;
using System.Linq;
using CatsDice.Core.Rules;
using UnityEngine;
using UnityEngine.Localization;

namespace CatsDice.Data
{
    /// <summary>
    /// A room of the House as data: where it starts, how long it lasts, the hazard that guards it, its rule twist and the
    /// upgrade conquering it unlocks. The name, the twist line (the description) and the upgrade's texts come from the
    /// string tables. Maps to <see cref="RoomDefinition"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "CatsDice/Room", fileName = "NewRoom.room")]
    public sealed class RoomAsset : ContentAsset
    {
        [SerializeField] private int _firstQuest = 1;
        [SerializeField] private int _length = 1;
        [SerializeField] private HazardAsset? _boss;
        [SerializeField] private TraitEntry[] _twist = Array.Empty<TraitEntry>();
        [SerializeField] private TraitEntry[] _upgrade = Array.Empty<TraitEntry>();
        [SerializeField] private LocalizedString _upgradeName = new LocalizedString();
        [SerializeField] private LocalizedString _upgradeDescription = new LocalizedString();

        /// <summary>The first quest played in the room.</summary>
        public int FirstQuest => _firstQuest;

        /// <summary>How many quests the room lasts; the last one is the boss quest.</summary>
        public int Length => _length;

        /// <summary>The hazard that guards the room, or null while the asset is incomplete.</summary>
        public HazardAsset? Boss => _boss;

        /// <summary>The room's rule twist, as traits.</summary>
        public TraitEntry[] Twist => _twist;

        /// <summary>The upgrade conquering the room unlocks, as traits.</summary>
        public TraitEntry[] Upgrade => _upgrade;

        /// <summary>The upgrade's name, so the validator can check the text the screens look up by key.</summary>
        public LocalizedString UpgradeName => _upgradeName;

        /// <summary>The upgrade's one-line description, so the validator can check the text the screens look up by key.</summary>
        public LocalizedString UpgradeDescription => _upgradeDescription;

        /// <summary>The rules-side definition built from this asset.</summary>
        /// <returns>The definition.</returns>
        /// <exception cref="InvalidOperationException">The boss is missing.</exception>
        public RoomDefinition ToDefinition()
        {
            if (_boss is null)
            {
                throw new InvalidOperationException($"Room asset '{name}' has no boss hazard.");
            }

            return new RoomDefinition(new RoomId(Id), _firstQuest, _length, _boss.ToId())
            {
                Twist = _twist.Select(trait => trait.ToDefinition()).ToArray(),
                Upgrade = _upgrade.Select(trait => trait.ToDefinition()).ToArray(),
            };
        }

        /// <summary>Sets the span, the boss, the twist and the upgrade. Used by the content bootstrap.</summary>
        /// <param name="firstQuest">The first quest played in the room.</param>
        /// <param name="length">How many quests the room lasts.</param>
        /// <param name="boss">The hazard that guards the room.</param>
        /// <param name="twist">The twist, as traits.</param>
        /// <param name="upgrade">The upgrade conquering the room unlocks, as traits.</param>
        /// <param name="upgradeName">The upgrade's name.</param>
        /// <param name="upgradeDescription">The upgrade's one-line description.</param>
        internal void Define(int firstQuest, int length, HazardAsset boss, TraitEntry[] twist, TraitEntry[] upgrade, LocalizedString upgradeName, LocalizedString upgradeDescription)
        {
            _firstQuest = firstQuest;
            _length = length;
            _boss = boss ?? throw new ArgumentNullException(nameof(boss));
            _twist = twist ?? throw new ArgumentNullException(nameof(twist));
            _upgrade = upgrade ?? throw new ArgumentNullException(nameof(upgrade));
            _upgradeName = upgradeName ?? throw new ArgumentNullException(nameof(upgradeName));
            _upgradeDescription = upgradeDescription ?? throw new ArgumentNullException(nameof(upgradeDescription));
        }
    }
}
