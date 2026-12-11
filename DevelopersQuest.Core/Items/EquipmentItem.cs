using DevelopersQuest.Core.Character;

namespace DevelopersQuest.Core.Items
{
    public abstract class EquipmentItem : Item
    {
        public EquipmentType EquipmentType{ get; set; }

        public List<CombatStatModifier> CombatStatModifiers { get; init; } = new List<CombatStatModifier>();
        public List<AttributeModifier> AttributeModifiers { get; init; } = new List<AttributeModifier>();
    }
}