using DevelopersQuest.Core.Extensions;
using DevelopersQuest.Core.Items.Consumables;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Core.Items
{
    /// <summary>Turns Core item data into display text. Shared by every screen that shows items.</summary>
    public static class ItemText
    {
        public static string Kind(Item item) => item switch
        {
            Weapon => "Weapon",
            Armor => "Armour",
            Accessory => "Accessory",
            Consumable => "Consumable",
            _ => "Item"
        };

        /// <summary>"Legendary Weapon", "Common Armour"...</summary>
        public static string Subtitle(Item item) => $"{item.Rarity} {Kind(item)}";

        /// <summary>The base item's name when it differs from the item's own (uniques), otherwise null.</summary>
        public static string? BaseName(Item item)
        {
            if (!ItemCatalog.TryGet(item.ItemType, out var definition)) return null;
            return definition.Name == item.Name ? null : definition.Name;
        }

        /// <summary>The item's own stats: damage range + handedness, or armour + magic resist.</summary>
        public static IReadOnlyList<string> BaseStatLines(Item item) => item switch
        {
            Weapon w => [$"Damage {w.Stats.MinDamage:0}-{w.Stats.MaxDamage:0}", Handedness(w.Stats.Handedness)],
            Armor a when a.Stats.MagicResist > 0 => [$"Armour {a.Stats.Armor:0}", $"Magic Resist {a.Stats.MagicResist:0}"],
            Armor a => [$"Armour {a.Stats.Armor:0}"],
            _ => []
        };

        /// <summary>Enchantments (equipment) or effects (consumables).</summary>
        public static IReadOnlyList<string> BonusLines(Item item) => item switch
        {
            EquipmentItem equipment =>
            [
                .. equipment.BonusCombatStatModifiers.Select(m => FormatBonus(m.ModifierValue, m.ModifierType, m.Target.GetDescription())),
                .. equipment.BonusAttributeModifiers.Select(m => FormatBonus(m.ModifierValue, m.ModifierType, m.Target.GetDescription()))
            ],
            Consumable consumable => consumable.Effects.Select(FormatEffect).ToList(),
            _ => []
        };

        public static string SlotName(EquipmentSlot slot) => slot switch
        {
            EquipmentSlot.MainHand => "Main Hand",
            EquipmentSlot.OffHand => "Off Hand",
            EquipmentSlot.Hands => "Accessory 1",
            EquipmentSlot.Head => "Accessory 2",
            EquipmentSlot.Chest => "Accessory 2",
            EquipmentSlot.Legs => "Legs",
            EquipmentSlot.Feet => "Feet",
            EquipmentSlot.Accessory1 => "Accessory 1",
            EquipmentSlot.Accessory2 => "Accessory 2",
            _ => slot.ToString()
        };

        private static string Handedness(WeaponHandedness handedness) => handedness switch
        {
            WeaponHandedness.TwoHanded => "Two-handed",
            _ => "One-handed"
        };

        // "+10 Attack Damage", "+10% Strength", "-5 Armour"
        private static string FormatBonus(double value, ModifierType type, string target)
        {
            string sign = value >= 0 ? "+" : "";
            string amount = type == ModifierType.Percentage ? $"{value:0.#}%" : $"{value:0.#}";
            return $"{sign}{amount} {target}";
        }

        // "Restore Health: 40", "Poison: 50 for 30 seconds"
        private static string FormatEffect(ItemEffect effect)
        {
            string text = $"{effect.Type.GetDescription()}: {effect.Amount:0.#}";
            return effect.DurationSeconds > 0 ? $"{text} for {effect.DurationSeconds:0.#} seconds" : text;
        }
    }
}

