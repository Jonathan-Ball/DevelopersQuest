using DevelopersQuest.Core.Items.Equipment;

namespace DevelopersQuest.Core.Characters
{
    /// <summary>What happened when equipping: where it went and what came off, or why it failed.</summary>
    public sealed record EquipResult(
        bool Success,
        EquipmentSlot? Slot,
        IReadOnlyList<EquipmentItem> Removed,
        string? Error)
    {
        public static EquipResult Ok(EquipmentSlot slot, IReadOnlyList<EquipmentItem> removed) =>
            new(true, slot, removed, null);

        public static EquipResult Fail(string error) =>
            new(false, null, [], error);
    }
}
