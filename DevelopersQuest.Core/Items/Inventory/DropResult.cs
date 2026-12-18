using DevelopersQuest.Core.Items.Equipment;

namespace DevelopersQuest.Core.Items.Inventory
{
    /// <summary>What happened when dropping: which slot it was unequipped from (if any), or why it failed.</summary>
    public sealed record DropResult(bool Success, EquipmentSlot? UnequippedFrom, string? Error)
    {
        public static DropResult Ok(EquipmentSlot? unequippedFrom = null) => new(true, unequippedFrom, null);

        public static DropResult Fail(string error) => new(false, null, error);
    }
}
