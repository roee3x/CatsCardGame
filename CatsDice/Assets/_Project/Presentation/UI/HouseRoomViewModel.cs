using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;
using CatsDice.Meta.House;

namespace CatsDice.Presentation.UI
{
    /// <summary>One room of the House strip on the title: the room, and whether its upgrade is owned.</summary>
    public sealed record HouseRoomViewModel
    {
        #region Constructors

        /// <summary>Creates the model.</summary>
        /// <param name="room">The room.</param>
        /// <param name="conquered">Whether the player has conquered it.</param>
        public HouseRoomViewModel(RoomId room, bool conquered)
        {
            Room = room ?? throw new ArgumentNullException(nameof(room));
            Conquered = conquered;
        }

        #endregion

        #region Properties

        /// <summary>The room; its name and its upgrade's name are looked up by this key.</summary>
        public RoomId Room { get; }

        /// <summary>Whether the player has conquered the room, so its upgrade applies to every run.</summary>
        public bool Conquered { get; }

        #endregion

        #region Public Methods

        /// <summary>The strip for a profile: every room of the rules in House order, lit when conquered.</summary>
        /// <param name="rules">The rules, rooms included.</param>
        /// <param name="house">The profile's House.</param>
        /// <returns>One model per room.</returns>
        public static IReadOnlyList<HouseRoomViewModel> ListFor(RulesDefinition rules, HouseProgress house)
        {
            if (rules is null)
            {
                throw new ArgumentNullException(nameof(rules));
            }

            if (house is null)
            {
                throw new ArgumentNullException(nameof(house));
            }

            return rules.Rooms.Select(room => new HouseRoomViewModel(room.Id, house.Has(room.Id))).ToArray();
        }

        #endregion
    }
}
