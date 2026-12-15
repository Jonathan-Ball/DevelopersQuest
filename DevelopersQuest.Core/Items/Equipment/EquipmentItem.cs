using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Core.Items.Equipment
{
    public abstract class EquipmentItem : Item
    {
        public EquipmentType EquipmentType { get; set; }

        // Enchantments on top of the base stats. A unique appends to these.
        public List<CombatStatModifier> BonusCombatStatModifiers { get; init; } = new();
        public List<AttributeModifier> BonusAttributeModifiers { get; init; } = new();
    }
}