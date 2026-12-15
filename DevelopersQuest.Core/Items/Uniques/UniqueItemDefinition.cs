using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Core.Items.Uniques
{
    /// <summary>
    /// A named item built on a base item. Anything left null comes from the base.
    /// Base stats are replaced as a whole record; bonuses are added on top of the base's.
    /// </summary>
    public record UniqueItemDefinition(
        UniqueItemType Type,
        ItemType BaseType,
        string Name,
        string Description,
        Rarity Rarity,
        int? Value = null,
        double? Weight = null,
        WeaponStats? WeaponStats = null,      // only allowed if the base is a weapon
        ArmorStats? ArmorStats = null,        // only allowed if the base is armour
        IReadOnlyList<CombatStatModifier>? BonusCombatStatModifiers = null,
        IReadOnlyList<AttributeModifier>? BonusAttributeModifiers = null);
}