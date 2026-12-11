using DevelopersQuest.Core.Items;

namespace DevelopersQuest.Core.Character
{
    public class Inventory
    {
        public List<Item> Items { get; private set; } = new();

        public bool AddItem(Item item , int qty)
        {
            if (item == null) return false;

            Items.Add(item);
            return true;
        }

        public bool RemoveItem(Item item, int qty)
        {
            return Items.Remove(item);
        }

        public bool ContainsItem(Item item)
        {
            return Items.Contains(item);
        }
    }
}