using System.ComponentModel;

namespace DevelopersQuest.Core.Items
{
    public enum ItemType
    {
        [Description("Unknown")]
        Unknown,

        // iron weapons
        [Description("Iron Sword")]
        IronSword,

        [Description("Iron Gauntlets")]
        IronGauntlets,

        // steel weapons
        [Description("Steel Sword")]
        SteelSword,

        [Description("Steel Gauntlets")]
        SteelGauntlets,

        // iron armor
        [Description("Iron Helmet")]
        IronHelmet,

        [Description("Iron Cuirass")]
        IronCuirass,

        [Description("Iron Gloves")]
        IronGloves,

        [Description("Iron Greaves")]
        IronGreaves,

        [Description("Iron Boots")]
        IronBoots,

        // steel armor
        [Description("Steel Helmet")]
        SteelHelmet,

        [Description("Steel Cuirass")]
        SteelCuirass,

        [Description("Steel Gloves")]
        SteelGloves,

        [Description("Steel Greaves")]
        SteelGreaves,

        [Description("Steel Boots")]
        SteelBoots,

        // consumables
        [Description("Large Health Potion")]
        LargeHealthPotion,

        [Description("Small Health Potion")]
        SmallHealthPotion,

        [Description("Large Mana Potion")]
        LargeManaPotion,

        [Description("Small Mana Potion")]
        SmallManaPotion,

        [Description("Large Poison Vial")]
        LargePoisonVial,

        [Description("Small Poison Vial")]
        SmallPoisonVial,
    }
}