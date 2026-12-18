using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Items.Inventory;
using System.Net.Http.Headers;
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

        /// <summary>
        /// The ONLY way items should leave this humanoid's bag. Keeps the rule:
        /// anything equipped is also in the inventory.
        /// </summary>
        public DropResult Drop(InventoryItem entry, int quantity = 1)
        {
            // 1. Check everything that could fail BEFORE changing anything.
            if (!Inventory.ContainsItem(entry)) return DropResult.Fail("That item isn't in your inventory.");
            if (quantity <= 0) return DropResult.Fail("You must drop at least one.");
            if (quantity > entry.Quantity) return DropResult.Fail($"You only have {entry.Quantity} {entry.Item.Name}.");

            // 2. Only a drop that empties the entry can affect equipment.
            bool leavesBag = quantity == entry.Quantity;

            // 3. null = not equipment, not equipped, or not leaving the bag.
            EquipmentSlot? slot = leavesBag && entry.Item is EquipmentItem item ? Equipment.SlotOf(item) : null;

            // 4. Change state. The checks above guarantee these succeed.
            if (slot is { } equippedIn) Equipment.Unequip(equippedIn);

            if (!Inventory.RemoveItem(entry, quantity)) throw new InvalidOperationException("Drop passed validation but RemoveItem failed. This is a bug.");

            return DropResult.Ok(slot);
        }
    }
}
