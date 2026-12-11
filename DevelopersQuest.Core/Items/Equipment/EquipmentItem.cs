using DevelopersQuest.Core.Character;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Core.Items.Equipment
{
    public abstract class EquipmentItem : Item
    {
        public EquipmentType EquipmentType { get; set; }
        public List<CombatStatModifier> CombatStatModifiers { get; init; } = new List<CombatStatModifier>();
        public List<AttributeModifier> AttributeModifiers { get; init; } = new List<AttributeModifier>();
    }
}