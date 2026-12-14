using DevelopersQuest.Core.Character;
using DevelopersQuest.Core.Items.Consumables;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Core.Items;

public static class ItemCatalog
{
    private static readonly Dictionary<ItemType, ItemDefinition> Definitions = new ItemDefinition[]
    {
        // Weapons (placeholder numbers, tune later)
        new(ItemType.IronSword, "Iron Sword", "A plain, pitted iron blade.",
            ItemCategory.Weapon, Rarity.Common, Value: 25, Weight: 5,
            EquipmentType: EquipmentType.Weapon,
            CombatStatModifiers: [new(CombatStatTargetType.AttackDamage, 10, ModifierType.Flat)]),

        new(ItemType.SteelSword, "Steel Sword", "A well-balanced blade of folded steel.",
            ItemCategory.Weapon, Rarity.Uncommon, Value: 80, Weight: 4.5,
            EquipmentType: EquipmentType.Weapon,
            CombatStatModifiers: [new(CombatStatTargetType.AttackDamage, 18, ModifierType.Flat)]),
        
        new(ItemType.SteelGreaves, "Godhand", "Yeah enough said...",
            ItemCategory.Weapon, Rarity.Legendary, Value: 10000, Weight: 4.5,
            EquipmentType: EquipmentType.Weapon,
            CombatStatModifiers: [new(CombatStatTargetType.AttackDamage, 1000, ModifierType.Flat), new(CombatStatTargetType.MaxHealth, 1000, ModifierType.Flat)],
            AttributeModifiers: [new(Character.Attribute.Strength, 10, ModifierType.Percentage)]),

        // Armour
        new(ItemType.IronHelmet, "Iron Helmet", "A crested iron helmet.",
            ItemCategory.Armor, Rarity.Common, Value: 40, Weight: 6,
            EquipmentType: EquipmentType.Helmet,
            CombatStatModifiers: [new(CombatStatTargetType.Armor, 8, ModifierType.Flat)]),

        new(ItemType.SteelHelmet, "Steel Helmet", "A sturdy steel helmet with long cheek guards.",
            ItemCategory.Armor, Rarity.Uncommon, Value: 100, Weight: 5.5,
            EquipmentType: EquipmentType.Helmet,
            CombatStatModifiers: [new(CombatStatTargetType.Armor, 14, ModifierType.Flat)]),

        // Consumables
        new(ItemType.LargeHealthPotion, "Large Health Potion", "Restores a great deal of health.",
            ItemCategory.Consumable, Rarity.Uncommon, Value: 60, Weight: 0.6, MaxStackSize: 10,
            Effects: [new(EffectType.RestoreHealth, 100)]),

        new(ItemType.SmallHealthPotion, "Small Health Potion", "Restores a little health.",
            ItemCategory.Consumable, Rarity.Common, Value: 20, Weight: 0.3, MaxStackSize: 20,
            Effects: [new(EffectType.RestoreHealth, 40)]),

        new(ItemType.LargeManaPotion, "Large Mana Potion", "Restores a great deal of mana.",
            ItemCategory.Consumable, Rarity.Common, Value: 20, Weight: 0.3, MaxStackSize: 20,
            Effects: [new(EffectType.RestoreMana, 40)]),

        new(ItemType.SmallManaPotion, "Small Mana Potion", "Restores a little mana.",
            ItemCategory.Consumable, Rarity.Common, Value: 20, Weight: 0.3, MaxStackSize: 20,
            Effects: [new(EffectType.RestoreMana, 40)]),

        new(ItemType.LargePoisonVial, "Large Poison Vial", "Applies poison for a greater time.",
            ItemCategory.Consumable, Rarity.Common, Value: 25, Weight: 0.3, MaxStackSize: 20,
            Effects: [new(EffectType.Poisoned, 50, DurationSeconds: 60)]),

        new(ItemType.SmallPoisonVial, "Small Poison Vial", "Applies poison for a short time.",
            ItemCategory.Consumable, Rarity.Common, Value: 25, Weight: 0.3, MaxStackSize: 20,
            Effects: [new(EffectType.Poisoned, 50, DurationSeconds: 30)]),
    }.ToDictionary(d => d.Type);

    public static bool TryGet(ItemType type, out ItemDefinition definition) => Definitions.TryGetValue(type, out definition!);

    public static ItemDefinition Get(ItemType type) => Definitions.TryGetValue(type, out var d) ? d : throw new KeyNotFoundException($"No item definition for {type}.");

    /// <summary>Builds a fresh runtime item from its definition.</summary>
    public static Item Create(ItemType type)
    {
        ItemDefinition d = Get(type);

        Item item = d.Category switch
        {
            ItemCategory.Weapon => new Weapon(),
            ItemCategory.Armor => new Armor(),
            ItemCategory.Accessory => new Accessory(),
            ItemCategory.Consumable => new Consumable { Effects = (d.Effects ?? []).ToList() },
            _ => throw new NotSupportedException($"Unhandled category {d.Category}.")
        };

        item.Apply(d);

        if (item is EquipmentItem equipment)
        {
            equipment.EquipmentType = d.EquipmentType ?? EquipmentType.Weapon;
            equipment.CombatStatModifiers.AddRange(d.CombatStatModifiers ?? []);
            equipment.AttributeModifiers.AddRange(d.AttributeModifiers ?? []);
        }

        return item;
    }
}