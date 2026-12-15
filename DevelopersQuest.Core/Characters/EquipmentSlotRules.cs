using DevelopersQuest.Core.Items.Equipment;

namespace DevelopersQuest.Core.Characters
{
    public static class EquipmentSlotRules
    {
        /// <summary>
        /// The slots this item may go in, in order of preference.
        /// Order matters: the default Equip picks the first free one.
        /// </summary>
        public static IReadOnlyList<EquipmentSlot> AllowedSlots(EquipmentItem item) => item.EquipmentType switch
        {
            // Two-handers live in MainHand only (OffHand is "blocked", never filled).
            EquipmentType.Weapon when IsTwoHanded(item) => [EquipmentSlot.MainHand],

            // One-handers: either hand, so dual wielding works.
            EquipmentType.Weapon => [EquipmentSlot.MainHand, EquipmentSlot.OffHand],

            EquipmentType.Shield => [EquipmentSlot.OffHand],
            EquipmentType.Helmet => [EquipmentSlot.Head],
            EquipmentType.ChestArmor => [EquipmentSlot.Chest],
            EquipmentType.Gloves => [EquipmentSlot.Hands],
            EquipmentType.LegArmor => [EquipmentSlot.Legs],
            EquipmentType.Boots => [EquipmentSlot.Feet],
            EquipmentType.Accessory => [EquipmentSlot.Accessory1, EquipmentSlot.Accessory2],
            _ => []
        };

        /// <summary>
        /// A property pattern: "is it a Weapon whose Stats.Handedness is TwoHanded?"
        /// Handedness is a weapon base stat, so it's read from WeaponStats.
        /// </summary>
        public static bool IsTwoHanded(EquipmentItem item) => item is Weapon { Stats.Handedness: WeaponHandedness.TwoHanded };
    }
}
