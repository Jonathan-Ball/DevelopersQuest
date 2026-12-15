using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;
using System.Text.Json.Serialization;

namespace DevelopersQuest.Core.Characters
{
    public abstract class Character
    {
        [JsonInclude]
        public Guid Id { get; private set; }
        [JsonInclude]
        public string Name { get; private set; }
        [JsonInclude]
        public int CurrentHealth { get; private set; }
        [JsonInclude]
        public int MaxHealth { get; private set; }
        [JsonInclude]
        public int Level { get; private set; }
        [JsonInclude]
        public int Experience { get; private set; }
        [JsonIgnore]
        public double CarryCapacity => 30 + (BaseAttributes.Attributes[AttributeType.Strength] * 2);
        [JsonInclude]
        public CharacterAttributes BaseAttributes { get; private set; }
        [JsonInclude]
        public Inventory Inventory { get; private set; } = new();
        [JsonInclude]
        public Equipment Equipment { get; private set; } = new();

        public Character()
        {
            Name = string.Empty;
            CurrentHealth = 100;
            MaxHealth = 100;
            Level = 1;
            Experience = 0;
            Id = Guid.NewGuid();
            BaseAttributes = new CharacterAttributes();
        }

        public void SetName(string name)
        {
            Name = name;
        }

        public EquipResult Equip(InventoryItem entry, EquipmentSlot? slot = null)
        {
            if (!Inventory.ContainsItem(entry)) return EquipResult.Fail("That item isn't in your inventory.");

            if (entry.Item is not EquipmentItem item) return EquipResult.Fail($"{entry.Item.Name} isn't equipment.");

            // Items stay in the inventory; Equipment only points at them (so the list can show "[Head]").
            return slot is { } chosen ? Equipment.Equip(item, chosen) : Equipment.Equip(item);
        }
    }
}
