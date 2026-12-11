namespace DevelopersQuest.Core.Items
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
            Quantity += quantity;
        }

        public void RemoveQuantity(int quantity)
        {
            Quantity -= quantity;
        }
    }
}