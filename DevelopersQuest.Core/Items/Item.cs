using DevelopersQuest.Core.Items.Uniques;

namespace DevelopersQuest.Core.Items
{
    public abstract class Item
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public ItemType ItemType { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Value { get; set; }
        public double Weight { get; set; }
        public Rarity Rarity { get; set; }
        public bool IsStackable => MaxStackSize > 1;
        public int MaxStackSize { get; set; } = 1;
        public UniqueItemType? UniqueType { get; set; }

        internal void Apply(ItemDefinition d)
        {
            ItemType = d.Type;
            Name = d.Name;
            Description = d.Description;
            Value = d.Value;
            Weight = d.Weight;
            Rarity = d.Rarity;
            MaxStackSize = d.MaxStackSize;
        }
    }
}