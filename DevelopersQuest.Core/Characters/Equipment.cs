using DevelopersQuest.Core.Items.Equipment;

namespace DevelopersQuest.Core.Characters
{
    public class Equipment
    {
        // One dictionary instead of nine properties: a missing key = empty slot.
        private readonly Dictionary<EquipmentSlot, EquipmentItem> _slots = new();

        public EquipmentItem? Get(EquipmentSlot slot) => _slots.GetValueOrDefault(slot);

        public EquipmentItem? MainHand => Get(EquipmentSlot.MainHand);
        public EquipmentItem? OffHand => Get(EquipmentSlot.OffHand);

        /// <summary>Everything worn, each item once. This is all CombatEngine needs.</summary>
        public IEnumerable<EquipmentItem> EquippedItems => _slots.Values;

        /// <summary>True while a two-hander is held. Worked out from MainHand, never stored, so it can't go stale.</summary>
        public bool IsOffHandBlocked => MainHand is { } main && EquipmentSlotRules.IsTwoHanded(main);

        public bool IsEquipped(EquipmentItem item) => _slots.ContainsValue(item);

        /// <summary>Free = nothing in it, and (for the off-hand) not blocked by a two-hander.</summary>
        public bool IsFree(EquipmentSlot slot) => !_slots.ContainsKey(slot) && !(slot == EquipmentSlot.OffHand && IsOffHandBlocked);


        public EquipResult Equip(EquipmentItem item, EquipmentSlot slot)
        {
            if (!EquipmentSlotRules.AllowedSlots(item).Contains(slot)) return EquipResult.Fail($"{item.Name} can't be equipped in {slot}.");
            
            if (IsEquipped(item)) return EquipResult.Fail($"{item.Name} is already equipped.");

            var removed = new List<EquipmentItem>();

            // A two-hander needs both hands: whatever is in the off-hand comes off.
            if (EquipmentSlotRules.IsTwoHanded(item)) RemoveInto(EquipmentSlot.OffHand, removed);

            // Filling the off-hand while a two-hander is held: the two-hander comes off.
            // (To refuse instead, return EquipResult.Fail("Unequip your two-handed weapon first.") here.)
            if (slot == EquipmentSlot.OffHand && IsOffHandBlocked) RemoveInto(EquipmentSlot.MainHand, removed);

            // Whatever was in the target slot itself comes off.
            RemoveInto(slot, removed);

            _slots[slot] = item;
            return EquipResult.Ok(slot, removed);
        }

        /// <summary>
        /// Equip into the best slot automatically (e.g. double-click in the inventory):
        /// the first FREE allowed slot, otherwise the first allowed slot (replacing what's there).
        /// One-hander: empty main hand, then empty off-hand, else replace main hand.
        /// Accessory: slot 1, then slot 2, else replace slot 1.
        /// </summary>
        public EquipResult Equip(EquipmentItem item)
        {
            var allowed = EquipmentSlotRules.AllowedSlots(item);

            if (allowed.Count == 0) return EquipResult.Fail($"{item.Name} can't be equipped.");

            EquipmentSlot slot = allowed.Where(IsFree).DefaultIfEmpty(allowed[0]).First();
            return Equip(item, slot);
        }

        /// <summary>Empties a slot. Returns what was in it, or null if it was already empty.</summary>
        public EquipmentItem? Unequip(EquipmentSlot slot) => _slots.Remove(slot, out var item) ? item : null;

        /// <summary>Unequips a specific item wherever it is (used before dropping/selling it).</summary>
        public bool Unequip(EquipmentItem item)
        {
            foreach (var (slot, equipped) in _slots)
            {
                if (equipped == item) return _slots.Remove(slot);   // safe: we return straight away, so the loop doesn't continue
            }
            return false;
        }

        private void RemoveInto(EquipmentSlot slot, List<EquipmentItem> removed)
        {
            if (Unequip(slot) is { } item) removed.Add(item);
        }

        /// <summary>Which slot this item is in, or null if it isn't equipped.</summary>
        public EquipmentSlot? SlotOf(EquipmentItem item)
        {
            foreach (var (slot, equipped) in _slots)
            {
                if (equipped == item) return slot;
            }
            return null;
        }
    }
}

