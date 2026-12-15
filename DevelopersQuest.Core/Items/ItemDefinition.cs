using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Items.Consumables;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Core.Items;

/// <summary>Fixed, shared data for one kind of item. Never changes at runtime.</summary>
public record ItemDefinition(
    ItemType Type,
    string Name,
    string Description,
    ItemCategory Category,
    Rarity Rarity,
    int Value,
    double Weight,
    int MaxStackSize = 1,
    EquipmentType? EquipmentType = null,
    WeaponStats? WeaponStats = null,          // required when Category is Weapon
    ArmorStats? ArmorStats = null,            // required when Category is Armor
    IReadOnlyList<CombatStatModifier>? BonusCombatStatModifiers = null,
    IReadOnlyList<AttributeModifier>? BonusAttributeModifiers = null,
    IReadOnlyList<ItemEffect>? Effects = null);