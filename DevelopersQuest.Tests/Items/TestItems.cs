using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Items.Equipment;

namespace DevelopersQuest.Tests.Items;

/// <summary>
/// Simple hand-made items for testing equipment rules.
/// Independent of the catalog on purpose: rebalancing items never breaks rule tests.
/// </summary>
internal static class TestItems
{
    public static Weapon OneHander(string name = "Test Sword") => new()
    {
        Name = name,
        EquipmentType = EquipmentType.Weapon,
        Stats = new WeaponStats(5, 10)
    };

    public static Weapon TwoHander(string name = "Test Greatsword") => new()
    {
        Name = name,
        EquipmentType = EquipmentType.Weapon,
        Stats = new WeaponStats(10, 20, WeaponHandedness.TwoHanded)
    };

    public static Armor Helmet() => new()
    {
        Name = "Test Helmet",
        EquipmentType = EquipmentType.Helmet,
        Stats = new ArmorStats(5)
    };

    public static Armor Shield() => new()
    {
        Name = "Test Shield",
        EquipmentType = EquipmentType.Shield,
        Stats = new ArmorStats(10)
    };

    public static Accessory Ring(string name = "Test Ring") => new()
    {
        Name = name,
        EquipmentType = EquipmentType.Accessory
    };
}