using System.ComponentModel;

namespace DevelopersQuest.Core.Character
{
    public enum Attribute
    {
        [Description("Strength")]
        Strength,
        [Description("Dexterity")]
        Dexterity,
        [Description("Constitution")]
        Constitution,
        [Description("Intelligence")]
        Intelligence,
        [Description("Wisdom")]
        Wisdom,
        [Description("Charisma")]
        Charisma
    }
}
