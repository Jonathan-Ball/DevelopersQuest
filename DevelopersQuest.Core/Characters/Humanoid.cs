using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Equipment;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace DevelopersQuest.Core.Characters
{
    public abstract class Humanoid : Character
    {
        [JsonIgnore]
        public double CarryCapacity => 30 + (BaseAttributes.Attributes[AttributeType.Strength] * 2);
        [JsonInclude]
        public Inventory Inventory { get; private set; } = new();
        [JsonInclude]
        public Equipment Equipment { get; private set; } = new();

        public EquipResult Equip(InventoryItem entry, EquipmentSlot? slot = null)
        {
            if (!Inventory.ContainsItem(entry)) return EquipResult.Fail("That item isn't in your inventory.");

            if (entry.Item is not EquipmentItem item) return EquipResult.Fail($"{entry.Item.Name} isn't equipment.");

            // Items stay in the inventory; Equipment only points at them (so the list can show "[Head]").
            return slot is { } chosen ? Equipment.Equip(item, chosen) : Equipment.Equip(item);
        }
    }
}
