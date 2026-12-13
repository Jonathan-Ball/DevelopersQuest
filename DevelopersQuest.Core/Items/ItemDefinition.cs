using DevelopersQuest.Core.Character;
using DevelopersQuest.Core.Items.Consumables;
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
    IReadOnlyList<CombatStatModifier>? CombatStatModifiers = null,
    IReadOnlyList<AttributeModifier>? AttributeModifiers = null,
    IReadOnlyList<ItemEffect>? Effects = null);
