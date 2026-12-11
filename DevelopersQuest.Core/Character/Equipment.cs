using DevelopersQuest.Core.Items.Equipment;

namespace DevelopersQuest.Core.Character
{
    public class Equipment
    {
        public EquipmentItem? MainHand { get; private set; }
        public EquipmentItem? OffHand { get; private set; }

        public EquipmentItem? Head { get; private set; }
        public EquipmentItem? Chest { get; private set; }
        public EquipmentItem? Hands { get; private set; }
        public EquipmentItem? Legs { get; private set; }
        public EquipmentItem? Feet { get; private set; }

        public EquipmentItem? Accessory1 { get; private set; }
        public EquipmentItem? Accessory2 { get; private set; }
    }
}
