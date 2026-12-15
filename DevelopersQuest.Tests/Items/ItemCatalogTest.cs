using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Consumables;
using DevelopersQuest.Core.Items.Equipment;

namespace DevelopersQuest.Tests.Items;

public class ItemCatalogTests
{
    /// <summary>Every ItemType except Unknown - feeds the [Theory] tests below, one run per type.</summary>
    public static TheoryData<ItemType> AllItemTypes()
    {
        var data = new TheoryData<ItemType>();
        foreach (var type in Enum.GetValues<ItemType>())
        {
            if (type != ItemType.Unknown) data.Add(type);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(AllItemTypes))]
    public void Create_EveryItemType_BuildsTheRightKindOfItem(ItemType type)
    {
        ItemDefinition definition = ItemCatalog.Get(type);

        Item item = ItemCatalog.Create(type);

        Type expectedClass = definition.Category switch
        {
            ItemCategory.Weapon => typeof(Weapon),
            ItemCategory.Armor => typeof(Armor),
            ItemCategory.Accessory => typeof(Accessory),
            ItemCategory.Consumable => typeof(Consumable),
            _ => throw new InvalidOperationException($"Test doesn't know category {definition.Category}.")
        };

        Assert.IsType(expectedClass, item);
        Assert.Equal(type, item.ItemType);
        Assert.Equal(definition.Name, item.Name);
        Assert.Equal(definition.Rarity, item.Rarity);
        Assert.Null(item.UniqueType);   // catalog items are never uniques
    }

    [Theory]
    [MemberData(nameof(AllItemTypes))]
    public void Create_Equipment_GetsSlotTypeAndStatsFromDefinition(ItemType type)
    {
        ItemDefinition definition = ItemCatalog.Get(type);

        Item item = ItemCatalog.Create(type);

        if (item is EquipmentItem equipment)
            Assert.Equal(definition.EquipmentType, equipment.EquipmentType);

        if (item is Weapon weapon)
        {
            Assert.Equal(definition.WeaponStats, weapon.Stats);   // records compare by value
            Assert.True(weapon.Stats.MinDamage > 0);
            Assert.True(weapon.Stats.MinDamage <= weapon.Stats.MaxDamage);
        }

        if (item is Armor armor)
            Assert.Equal(definition.ArmorStats, armor.Stats);
    }

    [Fact]
    public void Create_SameTypeTwice_GivesTwoSeparateItems()
    {
        Item first = ItemCatalog.Create(ItemType.IronSword);
        Item second = ItemCatalog.Create(ItemType.IronSword);

        Assert.NotSame(first, second);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Create_Consumables_EachGetTheirOwnEffectsList()
    {
        // If two potions shared one list, changing one would change the other.
        var first = (Consumable)ItemCatalog.Create(ItemType.SmallHealthPotion);
        var second = (Consumable)ItemCatalog.Create(ItemType.SmallHealthPotion);

        first.Effects.Clear();

        Assert.NotEmpty(second.Effects);
    }

    [Fact]
    public void Unknown_HasNoDefinition()
    {
        Assert.False(ItemCatalog.TryGet(ItemType.Unknown, out _));
    }


}
