using DevelopersQuest.Core.Items;

namespace DevelopersQuest.Core.Characters
{
    public class Inventory
    {
        public List<InventoryItem> Items { get; private set; } = new();

        public bool AddItem(Item item , int quantity)
        {
            if (item == null || quantity <= 0) return false;

            Items.Add(new InventoryItem(item, quantity));
            return true;
        }

        public bool RemoveItem(InventoryItem item, int quantity)
        {
            if (item == null || quantity <= 0 || !Items.Contains(item) || item.Quantity < quantity) return false;

            item.RemoveQuantity(quantity);

            if (item.Quantity == 0) Items.Remove(item);

            return true;
        }

        public bool ContainsItem(InventoryItem item)
        {
            return Items.Contains(item);
        }
    }
}