using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Items.Uniques;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Tests.Items;

public class UniqueItemCatalogTests
{
    public static TheoryData<UniqueItemType> AllUniqueTypes()
    {
        var data = new TheoryData<UniqueItemType>();
        foreach (var type in Enum.GetValues<UniqueItemType>()) data.Add(type);
        return data;
    }

    [Theory]
    [MemberData(nameof(AllUniqueTypes))]
    public void Create_Unique_KeepsItsBaseTypeAndOverridesIdentity(UniqueItemType type)
    {
        UniqueItemDefinition unique = UniqueItemCatalog.Get(type);
        ItemDefinition baseDefinition = ItemCatalog.Get(unique.BaseType);

        Item item = UniqueItemCatalog.Create(type);

        Assert.Equal(type, item.UniqueType);
        Assert.Equal(unique.BaseType, item.ItemType);          // still "is" its base underneath
        Assert.Equal(unique.Name, item.Name);
        Assert.Equal(unique.Description, item.Description);
        Assert.Equal(unique.Rarity, item.Rarity);
        Assert.Equal(unique.Value ?? baseDefinition.Value, item.Value);      // null = keep base value
        Assert.Equal(unique.Weight ?? baseDefinition.Weight, item.Weight);   // null = keep base weight
    }

    [Theory]
    [MemberData(nameof(AllUniqueTypes))]
    public void Create_Unique_NeverStacks(UniqueItemType type)
    {
        Item item = UniqueItemCatalog.Create(type);

        Assert.Equal(1, item.MaxStackSize);
        Assert.False(item.IsStackable);
    }

    [Theory]
    [MemberData(nameof(AllUniqueTypes))]
    public void Create_Unique_BaseStatsAreReplacedWhenGiven(UniqueItemType type)
    {
        UniqueItemDefinition unique = UniqueItemCatalog.Get(type);
        ItemDefinition baseDefinition = ItemCatalog.Get(unique.BaseType);

        Item item = UniqueItemCatalog.Create(type);

        if (item is Weapon weapon)
            Assert.Equal(unique.WeaponStats ?? baseDefinition.WeaponStats, weapon.Stats);

        if (item is Armor armor)
            Assert.Equal(unique.ArmorStats ?? baseDefinition.ArmorStats, armor.Stats);
    }

    [Theory]
    [MemberData(nameof(AllUniqueTypes))]
    public void Create_Unique_BonusesAreAddedOnTopOfTheBase(UniqueItemType type)
    {
        UniqueItemDefinition unique = UniqueItemCatalog.Get(type);
        ItemDefinition baseDefinition = ItemCatalog.Get(unique.BaseType);

        Item item = UniqueItemCatalog.Create(type);
        if (item is not EquipmentItem equipment) return;   // only equipment has bonuses

        IEnumerable<CombatStatModifier> expectedCombat =
            (baseDefinition.BonusCombatStatModifiers ?? []).Concat(unique.BonusCombatStatModifiers ?? []);
        IEnumerable<AttributeModifier> expectedAttributes =
            (baseDefinition.BonusAttributeModifiers ?? []).Concat(unique.BonusAttributeModifiers ?? []);

        Assert.Equal(expectedCombat, equipment.BonusCombatStatModifiers);
        Assert.Equal(expectedAttributes, equipment.BonusAttributeModifiers);
    }

    [Theory]
    [MemberData(nameof(AllUniqueTypes))]
    public void Create_Unique_DoesNotChangeTheBaseItem(UniqueItemType type)
    {
        // Building a unique must never leak its overrides into plain base items.
        UniqueItemDefinition unique = UniqueItemCatalog.Get(type);
        ItemDefinition baseDefinition = ItemCatalog.Get(unique.BaseType);

        UniqueItemCatalog.Create(type);
        Item plain = ItemCatalog.Create(unique.BaseType);

        Assert.Equal(baseDefinition.Name, plain.Name);
        Assert.Null(plain.UniqueType);
        if (plain is Weapon weapon) Assert.Equal(baseDefinition.WeaponStats, weapon.Stats);
        if (plain is Armor armor) Assert.Equal(baseDefinition.ArmorStats, armor.Stats);
    }

    [Fact]
    public void Godhand_IsTwoHanded()
    {
        var godhand = (Weapon)UniqueItemCatalog.Create(UniqueItemType.Godhand);

        Assert.Equal(WeaponHandedness.TwoHanded, godhand.Stats.Handedness);
    }
}

