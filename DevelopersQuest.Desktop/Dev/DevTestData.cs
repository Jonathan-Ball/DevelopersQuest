using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Uniques;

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

            // Weapons and armour (Common and Uncommon)
            Add(player, ItemType.IronSword, 1);
            Add(player, ItemType.SteelSword, 1);
            Add(player, ItemType.IronGauntlets, 1);
            Add(player, ItemType.SteelGauntlets, 1);
            Add(player, ItemType.IronHelmet, 1);
            Add(player, ItemType.SteelHelmet, 1);

            // Uniques
            AddUnique(player, UniqueItemType.Godhand);
            AddUnique(player, UniqueItemType.HelmetOfMagicWarding);

            // Consumables (stacks)
            Add(player, ItemType.SmallHealthPotion, 5);
            Add(player, ItemType.LargeHealthPotion, 2);
            Add(player, ItemType.SmallManaPotion, 3);
            Add(player, ItemType.LargeManaPotion, 1);
            Add(player, ItemType.SmallPoisonVial, 2);
            Add(player, ItemType.LargePoisonVial, 1);

            // Equip the uniques so the inventory shows stats from real gear:
            // Godhand → main hand, Helmet of Magic Warding → head.
            EquipUniques(player);

            return player;
        }

        private static void Add(Player player, ItemType type, int quantity)
        {
            player.Inventory.AddItem(ItemCatalog.Create(type), quantity);
        }

        private static void AddUnique(Player player, UniqueItemType type)
        {
            player.Inventory.AddItem(UniqueItemCatalog.Create(type), 1);
        }

        private static void EquipUniques(Player player)
        {
            foreach (var entry in player.Inventory.Items)
            {
                if (entry.Item.UniqueType is not null)
                    player.Equip(entry);
            }
        }
    }
}