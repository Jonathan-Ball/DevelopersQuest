using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Inventory;

namespace DevelopersQuest.Tests.Items;

public class InventoryTests
{
    [Fact]
    public void AddItem_AddsAnEntryWithQuantity()
    {
        var inventory = new Inventory();
        Item potion = ItemCatalog.Create(ItemType.SmallHealthPotion);

        bool added = inventory.AddItem(potion, 5);

        Assert.True(added);
        InventoryItem entry = Assert.Single(inventory.Items);
        Assert.Same(potion, entry.Item);
        Assert.Equal(5, entry.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_ZeroOrNegativeQuantity_IsRejected(int quantity)
    {
        var inventory = new Inventory();

        bool added = inventory.AddItem(ItemCatalog.Create(ItemType.IronSword), quantity);

        Assert.False(added);
        Assert.Empty(inventory.Items);
    }

    [Fact]
    public void AddItem_Null_IsRejected()
    {
        var inventory = new Inventory();

        Assert.False(inventory.AddItem(null!, 1));
    }

    [Fact]
    public void RemoveItem_PartOfAStack_LowersQuantity()
    {
        var inventory = new Inventory();
        inventory.AddItem(ItemCatalog.Create(ItemType.SmallHealthPotion), 5);
        InventoryItem entry = inventory.Items[0];

        bool removed = inventory.RemoveItem(entry, 2);

        Assert.True(removed);
        Assert.Equal(3, entry.Quantity);
    }

    [Fact]
    public void RemoveItem_WholeStack_RemovesTheEntry()
    {
        var inventory = new Inventory();
        inventory.AddItem(ItemCatalog.Create(ItemType.SmallHealthPotion), 2);
        InventoryItem entry = inventory.Items[0];

        inventory.RemoveItem(entry, 2);

        Assert.Empty(inventory.Items);
    }

    [Fact]
    public void RemoveItem_MoreThanYouHave_FailsAndChangesNothing()
    {
        var inventory = new Inventory();
        inventory.AddItem(ItemCatalog.Create(ItemType.SmallHealthPotion), 2);
        InventoryItem entry = inventory.Items[0];

        bool removed = inventory.RemoveItem(entry, 3);

        Assert.False(removed);
        Assert.Equal(2, entry.Quantity);
    }

    [Fact]
    public void RemoveItem_EntryFromAnotherInventory_Fails()
    {
        var inventory = new Inventory();
        var stranger = new InventoryItem(ItemCatalog.Create(ItemType.IronSword), 1);

        Assert.False(inventory.RemoveItem(stranger, 1));
    }

    [Fact(Skip = "Stacking not built yet - AddItem always makes a new row. Remove Skip when implementing.")]
    public void AddItem_SameStackableTypeTwice_MergesIntoOneStack()
    {
        var inventory = new Inventory();

        inventory.AddItem(ItemCatalog.Create(ItemType.SmallHealthPotion), 3);
        inventory.AddItem(ItemCatalog.Create(ItemType.SmallHealthPotion), 2);

        InventoryItem entry = Assert.Single(inventory.Items);
        Assert.Equal(5, entry.Quantity);
    }
}