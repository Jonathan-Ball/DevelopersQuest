using DevelopersQuest.Core.Character;
using DevelopersQuest.Core.Items;

namespace DevelopersQuest.Desktop.Dev
{
    /// <summary>
    /// Test data for the development menu, in one place.
    /// Screens display data - they never invent it.
    /// </summary>
    public static class DevTestData
    {
        public static Player CreateTestPlayer()
        {
            var player = new Player();
            player.SetName("Testman");

            // Weapons and armour (Common, Uncommon and the Legendary "Godhand")
            Add(player, ItemType.IronSword, 1);
            Add(player, ItemType.SteelSword, 1);
            Add(player, ItemType.SteelGreaves, 1);   // defined as "Godhand" in ItemCatalog
            Add(player, ItemType.IronHelmet, 1);
            Add(player, ItemType.SteelHelmet, 1);

            // Consumables (stacks)
            Add(player, ItemType.SmallHealthPotion, 5);
            Add(player, ItemType.LargeHealthPotion, 2);
            Add(player, ItemType.SmallManaPotion, 3);
            Add(player, ItemType.LargeManaPotion, 1);
            Add(player, ItemType.SmallPoisonVial, 2);
            Add(player, ItemType.LargePoisonVial, 1);

            return player;
        }

        private static void Add(Player player, ItemType type, int quantity)
        {
            player.Inventory.AddItem(ItemCatalog.Create(type), quantity);
        }
    }
}