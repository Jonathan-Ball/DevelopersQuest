using System.ComponentModel;

namespace DevelopersQuest.Core.Items
{
    public abstract class Item
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Value { get; set; }
        public double Weight { get; set; }
        public Rarity Rarity { get; set; }

        public ItemType ItemType { get; set; }
        public bool IsStackable { get; protected set; }
        public int MaxStackSize { get; protected set; } = 1;
    }
}