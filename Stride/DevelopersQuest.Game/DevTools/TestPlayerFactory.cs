using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Items.Uniques;
using System;

namespace DevelopersQuest.DevTools;

/// <summary>
/// A hard-coded player for testing screens. Dev-only: the real starting kit
/// for new characters is a game rule and will live in Core later.
/// </summary>
public static class TestPlayerFactory
{
    public static Player Create()
    {
        var player = new Player();
        player.SetName("TestMan");

        // Worn
        Give(player, ItemCatalog.Create(ItemType.IronSword), equip: true);
        Give(player, ItemCatalog.Create(ItemType.IronHelmet), equip: true);
        Give(player, ItemCatalog.Create(ItemType.IronCuirass), equip: true);

        // Carried: upgrades to try, a two-hander, uniques and a few stacks
        Give(player, ItemCatalog.Create(ItemType.SteelSword));
        Give(player, ItemCatalog.Create(ItemType.IronGauntlets));
        Give(player, ItemCatalog.Create(ItemType.SteelBoots));
        Give(player, ItemCatalog.Create(ItemType.SteelBoots));
        Give(player, ItemCatalog.Create(ItemType.SteelBoots));
        Give(player, ItemCatalog.Create(ItemType.SteelBoots));
        Give(player, ItemCatalog.Create(ItemType.SteelBoots));
        Give(player, ItemCatalog.Create(ItemType.SteelBoots));
        Give(player, ItemCatalog.Create(ItemType.SteelBoots));
        Give(player, ItemCatalog.Create(ItemType.SteelBoots));
        Give(player, ItemCatalog.Create(ItemType.SteelBoots));
        Give(player, ItemCatalog.Create(ItemType.SteelBoots));
        Give(player, ItemCatalog.Create(ItemType.SteelBoots));
        Give(player, ItemCatalog.Create(ItemType.SteelBoots));
        Give(player, UniqueItemCatalog.Create(UniqueItemType.HelmetOfMagicWarding));
        Give(player, UniqueItemCatalog.Create(UniqueItemType.Godbrand));
        Give(player, ItemCatalog.Create(ItemType.SmallHealthPotion), quantity: 5);
        Give(player, ItemCatalog.Create(ItemType.SmallManaPotion), quantity: 3);

        return player;
    }

    // Fails loudly: a broken test player should crash on start, not show a half-empty screen.
    private static void Give(Player player, Item item, int quantity = 1, bool equip = false)
    {
        if (!player.Inventory.AddItem(item, quantity))
            throw new InvalidOperationException($"Test player: couldn't add {item.Name}.");

        if (!equip) return;

        EquipResult result = player.Equip(player.Inventory.Items[^1]);
        if (!result.Success)
            throw new InvalidOperationException($"Test player: {result.Error}");
    }
}
