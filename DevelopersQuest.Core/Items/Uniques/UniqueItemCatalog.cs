using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Core.Items.Uniques
{
    public static class UniqueItemCatalog
    {
        private static readonly Dictionary<UniqueItemType, UniqueItemDefinition> Definitions = BuildAndValidate(
        [
            new(UniqueItemType.Godhand, ItemType.SteelGauntlets,
            "Godhand", "Yeah enough said...",
            Rarity.Legendary, Value: 10000,
            WeaponStats: new(MinDamage: 950, MaxDamage: 1050, Handedness: WeaponHandedness.TwoHanded),
            BonusCombatStatModifiers: [new(CombatStatTargetType.MaxHealth, 1000, ModifierType.Flat)],
            BonusAttributeModifiers: [new(AttributeType.Strength, 10, ModifierType.Percentage)]),

        // Moved here from CombatEngine's test items. The old +10 armour bonus is now part of its base armour (8 + 10).
        new(UniqueItemType.HelmetOfMagicWarding, ItemType.IronHelmet,
            "Helmet of Magic Warding", "A basic magic resistance helmet.",
            Rarity.Rare, Value: 1000,
            ArmorStats: new(Armor: 18, MagicResist: 15),
            BonusCombatStatModifiers: [new(CombatStatTargetType.MaxHealth, 5, ModifierType.Percentage)],
            BonusAttributeModifiers:
            [
                new(AttributeType.Intelligence, 10, ModifierType.Flat),
                new(AttributeType.Constitution, 10, ModifierType.Percentage),
                new(AttributeType.Intelligence, 10, ModifierType.Percentage)
            ]),
    ]);

        public static UniqueItemDefinition Get(UniqueItemType type) => Definitions.TryGetValue(type, out var d) ? d : throw new KeyNotFoundException($"No unique definition for {type}.");

        /// <summary>Builds the base item from ItemCatalog, then applies the unique's overrides on top.</summary>
        public static Item Create(UniqueItemType type)
        {
            UniqueItemDefinition d = Get(type);
            Item item = ItemCatalog.Create(d.BaseType);

            item.UniqueType = d.Type;
            item.Name = d.Name;
            item.Description = d.Description;
            item.Rarity = d.Rarity;
            item.Value = d.Value ?? item.Value;
            item.Weight = d.Weight ?? item.Weight;
            item.MaxStackSize = 1;   // uniques never stack

            // Base stats: replace the whole record if the unique gives one.
            if (item is Weapon weapon && d.WeaponStats is not null) weapon.Stats = d.WeaponStats;
            if (item is Armor armor && d.ArmorStats is not null) armor.Stats = d.ArmorStats;

            // Bonuses: added to whatever the base already has.
            if (item is EquipmentItem equipment)
            {
                equipment.BonusCombatStatModifiers.AddRange(d.BonusCombatStatModifiers ?? []);
                equipment.BonusAttributeModifiers.AddRange(d.BonusAttributeModifiers ?? []);
            }

            return item;
        }

        /// <summary>Runs once on first use, so a broken unique crashes straight away with a clear message.</summary>
        private static Dictionary<UniqueItemType, UniqueItemDefinition> BuildAndValidate(UniqueItemDefinition[] definitions)
        {
            foreach (var d in definitions)
            {
                // Throws if the base item doesn't exist.
                ItemCategory baseCategory = ItemCatalog.Get(d.BaseType).Category;

                if (d.WeaponStats is not null && baseCategory != ItemCategory.Weapon)
                    throw new InvalidOperationException($"{d.Type} gives WeaponStats but its base {d.BaseType} is not a weapon.");

                if (d.WeaponStats is not null && d.WeaponStats.MinDamage > d.WeaponStats.MaxDamage)
                    throw new InvalidOperationException($"{d.Type}: MinDamage is higher than MaxDamage.");

                if (d.ArmorStats is not null && baseCategory != ItemCategory.Armor)
                    throw new InvalidOperationException($"{d.Type} gives ArmorStats but its base {d.BaseType} is not armour.");

                bool hasBonuses = d.BonusCombatStatModifiers is { Count: > 0 } || d.BonusAttributeModifiers is { Count: > 0 };
                bool baseIsEquipment = baseCategory is ItemCategory.Weapon or ItemCategory.Armor or ItemCategory.Accessory;

                if (hasBonuses && !baseIsEquipment)
                    throw new InvalidOperationException($"{d.Type} gives bonuses but its base {d.BaseType} is not equipment.");
            }

            return definitions.ToDictionary(d => d.Type);
        }
    }
}