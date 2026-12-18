namespace DevelopersQuest.Core.Items.Inventory
{
    public class InventoryItem 
    {
        public Item Item { get; }
        public int Quantity { get; private set; }

        public InventoryItem(Item item, int quantity)
        {
            Item = item;
            Quantity = quantity;
        }

        public void AddQuantity(int quantity)
        {
            if (quantity <= 0) return;
            Quantity += quantity;
        }

        public void RemoveQuantity(int quantity)
        {
            if (quantity <= 0 || quantity > Quantity) return;
            Quantity -= quantity;
        }
    }
}