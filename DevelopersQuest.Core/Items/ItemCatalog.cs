using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Items.Consumables;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Core.Items;

public static class ItemCatalog
{
    private static readonly Dictionary<ItemType, ItemDefinition> Definitions = BuildAndValidate(
    [
        // ---------------------------------------------------------------------------
        // Weapons (placeholder numbers, tune later)
        // ---------------------------------------------------------------------------
        new(ItemType.IronSword, "Iron Sword", "A plain, pitted iron blade.",
            ItemCategory.Weapon, Rarity.Common, Value: 25, Weight: 5,
            EquipmentType: EquipmentType.Weapon,
            WeaponStats: new(MinDamage: 8, MaxDamage: 12)),

        new(ItemType.IronGauntlets, "Iron Gauntlets", "A heavy iron fist for brawling.",
            ItemCategory.Weapon, Rarity.Common, Value: 20, Weight: 3,
            EquipmentType: EquipmentType.Weapon,
            WeaponStats: new(MinDamage: 5, MaxDamage: 9, Handedness: WeaponHandedness.TwoHanded)),

        new(ItemType.SteelSword, "Steel Sword", "A well-balanced blade of folded steel.",
            ItemCategory.Weapon, Rarity.Uncommon, Value: 80, Weight: 4.5,
            EquipmentType: EquipmentType.Weapon,
            WeaponStats: new(MinDamage: 16, MaxDamage: 20)),

        new(ItemType.SteelGauntlets, "Steel Gauntlets", "A riveted steel fist with reinforced knuckles.",
            ItemCategory.Weapon, Rarity.Uncommon, Value: 70, Weight: 2.5,
            EquipmentType: EquipmentType.Weapon,
            WeaponStats: new(MinDamage: 10, MaxDamage: 14, Handedness: WeaponHandedness.TwoHanded)),

        // ---------------------------------------------------------------------------
        // Iron armour
        // ---------------------------------------------------------------------------
        new(ItemType.IronHelmet, "Iron Helmet", "A crested iron helmet.",
            ItemCategory.Armor, Rarity.Common, Value: 40, Weight: 6,
            EquipmentType: EquipmentType.Helmet,
            ArmorStats: new(Armor: 8)),

        new(ItemType.IronCuirass, "Iron Cuirass", "A dented iron breastplate.",
            ItemCategory.Armor, Rarity.Common, Value: 90, Weight: 18,
            EquipmentType: EquipmentType.ChestArmor,
            ArmorStats: new(Armor: 20)),

        new(ItemType.IronGloves, "Iron Gloves", "Stiff iron-plated gloves.",
            ItemCategory.Armor, Rarity.Common, Value: 25, Weight: 3,
            EquipmentType: EquipmentType.Gloves,
            ArmorStats: new(Armor: 4)),

        new(ItemType.IronGreaves, "Iron Greaves", "Heavy iron leg guards.",
            ItemCategory.Armor, Rarity.Common, Value: 50, Weight: 9,
            EquipmentType: EquipmentType.LegArmor,
            ArmorStats: new(Armor: 10)),

        new(ItemType.IronBoots, "Iron Boots", "Clunky iron-shod boots.",
            ItemCategory.Armor, Rarity.Common, Value: 30, Weight: 5,
            EquipmentType: EquipmentType.Boots,
            ArmorStats: new(Armor: 5)),

        // ---------------------------------------------------------------------------
        // Steel armour
        // ---------------------------------------------------------------------------
        new(ItemType.SteelHelmet, "Steel Helmet", "A sturdy steel helmet with long cheek guards.",
            ItemCategory.Armor, Rarity.Uncommon, Value: 100, Weight: 5.5,
            EquipmentType: EquipmentType.Helmet,
            ArmorStats: new(Armor: 14)),

        new(ItemType.SteelCuirass, "Steel Cuirass", "A polished steel breastplate.",
            ItemCategory.Armor, Rarity.Uncommon, Value: 220, Weight: 16,
            EquipmentType: EquipmentType.ChestArmor,
            ArmorStats: new(Armor: 32)),

        new(ItemType.SteelGloves, "Steel Gloves", "Articulated steel gauntlets for protection, not punching.",
            ItemCategory.Armor, Rarity.Uncommon, Value: 60, Weight: 2.5,
            EquipmentType: EquipmentType.Gloves,
            ArmorStats: new(Armor: 7)),

        new(ItemType.SteelGreaves, "Steel Greaves", "Fitted steel leg guards.",
            ItemCategory.Armor, Rarity.Uncommon, Value: 120, Weight: 8,
            EquipmentType: EquipmentType.LegArmor,
            ArmorStats: new(Armor: 16)),

        new(ItemType.SteelBoots, "Steel Boots", "Steel-capped boots with a solid sole.",
            ItemCategory.Armor, Rarity.Uncommon, Value: 70, Weight: 4.5,
            EquipmentType: EquipmentType.Boots,
            ArmorStats: new(Armor: 8)),

        // ---------------------------------------------------------------------------
        // Consumables
        // ---------------------------------------------------------------------------
        new(ItemType.LargeHealthPotion, "Large Health Potion", "Restores a great deal of health.",
            ItemCategory.Consumable, Rarity.Uncommon, Value: 60, Weight: 0.6, MaxStackSize: 10,
            Effects: [new(EffectType.RestoreHealth, 100)]),

        new(ItemType.SmallHealthPotion, "Small Health Potion", "Restores a little health.",
            ItemCategory.Consumable, Rarity.Common, Value: 20, Weight: 0.3, MaxStackSize: 20,
            Effects: [new(EffectType.RestoreHealth, 40)]),

        new(ItemType.LargeManaPotion, "Large Mana Potion", "Restores a great deal of mana.",
            ItemCategory.Consumable, Rarity.Uncommon, Value: 60, Weight: 0.6, MaxStackSize: 10,
            Effects: [new(EffectType.RestoreMana, 100)]),

        new(ItemType.SmallManaPotion, "Small Mana Potion", "Restores a little mana.",
            ItemCategory.Consumable, Rarity.Common, Value: 20, Weight: 0.3, MaxStackSize: 20,
            Effects: [new(EffectType.RestoreMana, 40)]),

        new(ItemType.LargePoisonVial, "Large Poison Vial", "Applies poison for a greater time.",
            ItemCategory.Consumable, Rarity.Common, Value: 25, Weight: 0.3, MaxStackSize: 20,
            Effects: [new(EffectType.Poisoned, 50, DurationSeconds: 60)]),

        new(ItemType.SmallPoisonVial, "Small Poison Vial", "Applies poison for a short time.",
            ItemCategory.Consumable, Rarity.Common, Value: 25, Weight: 0.3, MaxStackSize: 20,
            Effects: [new(EffectType.Poisoned, 50, DurationSeconds: 30)]),
    ]);

    public static bool TryGet(ItemType type, out ItemDefinition definition) => Definitions.TryGetValue(type, out definition!);

    public static ItemDefinition Get(ItemType type) =>
        Definitions.TryGetValue(type, out var d) ? d : throw new KeyNotFoundException($"No item definition for {type}.");

    /// <summary>Builds a fresh runtime item from its definition.</summary>
    public static Item Create(ItemType type)
    {
        ItemDefinition d = Get(type);

        // Validation already guaranteed the stats exist for weapons/armour, hence the `!`.
        Item item = d.Category switch
        {
            ItemCategory.Weapon => new Weapon { Stats = d.WeaponStats! },
            ItemCategory.Armor => new Armor { Stats = d.ArmorStats! },
            ItemCategory.Accessory => new Accessory(),
            ItemCategory.Consumable => new Consumable { Effects = (d.Effects ?? []).ToList() },
            _ => throw new NotSupportedException($"Unhandled category {d.Category}.")
        };

        item.Apply(d);

        if (item is EquipmentItem equipment)
        {
            equipment.EquipmentType = d.EquipmentType ?? EquipmentType.Weapon;
            equipment.BonusCombatStatModifiers.AddRange(d.BonusCombatStatModifiers ?? []);
            equipment.BonusAttributeModifiers.AddRange(d.BonusAttributeModifiers ?? []);
        }

        return item;
    }

    /// <summary>
    /// Runs once, the first time ItemCatalog is used. A broken definition crashes straight away
    /// with a clear message, instead of turning up later as a weird bug.
    /// </summary>
    private static Dictionary<ItemType, ItemDefinition> BuildAndValidate(ItemDefinition[] definitions)
    {
        foreach (var d in definitions)
        {
            switch (d.Category)
            {
                case ItemCategory.Weapon when d.WeaponStats is null:
                    throw new InvalidOperationException($"{d.Type} is a weapon but has no WeaponStats.");

                case ItemCategory.Weapon when d.WeaponStats.MinDamage > d.WeaponStats.MaxDamage:
                    throw new InvalidOperationException($"{d.Type}: MinDamage is higher than MaxDamage.");

                case ItemCategory.Armor when d.ArmorStats is null:
                    throw new InvalidOperationException($"{d.Type} is armour but has no ArmorStats.");
            }
        }

        var dictionary = definitions.ToDictionary(d => d.Type);

        var missing = Enum.GetValues<ItemType>()
            .Where(type => type != ItemType.Unknown && !dictionary.ContainsKey(type))
            .ToList();

        if (missing.Count > 0) throw new InvalidOperationException($"ItemTypes with no definition in ItemCatalog: {string.Join(", ", missing)}.");

        return dictionary;
    }
}