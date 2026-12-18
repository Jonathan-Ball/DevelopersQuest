using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Core.Items.Uniques
{
    public static class UniqueItemCatalog
    {
        private static readonly Dictionary<UniqueItemType, UniqueItemDefinition> Definitions = BuildAndValidate(
        [
            new(UniqueItemType.Godbrand, ItemType.SteelSword,
            "Godbrand", "Yeah enough said...",
            Rarity.Legendary, Value: 10000,
            WeaponStats: new(MinDamage: 950, MaxDamage: 1050, Handedness: WeaponHandedness.TwoHanded),
            BonusCombatStatModifiers: [new(CombatStatTargetType.MaxHealth, 1000, ModifierType.Flat)],
            BonusAttributeModifiers: [new(AttributeType.Strength, 10, ModifierType.Percentage)]),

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
            UniqueItemDefinition unique = Get(type);
            Item item = ItemCatalog.Create(unique.BaseType);

            item.UniqueType = unique.Type;
            item.Name = unique.Name;
            item.Description = unique.Description;
            item.Rarity = unique.Rarity;
            item.Value = unique.Value ?? item.Value;
            item.Weight = unique.Weight ?? item.Weight;
            item.MaxStackSize = 1;   // uniques never stack

            // Base stats: replace the whole record if the unique gives one.
            if (item is Weapon weapon && unique.WeaponStats is not null) weapon.Stats = unique.WeaponStats;
            if (item is Armor armor && unique.ArmorStats is not null) armor.Stats = unique.ArmorStats;

            // Bonuses: added to whatever the base already has.
            if (item is EquipmentItem equipment)
            {
                equipment.BonusCombatStatModifiers.AddRange(unique.BonusCombatStatModifiers ?? []);
                equipment.BonusAttributeModifiers.AddRange(unique.BonusAttributeModifiers ?? []);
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