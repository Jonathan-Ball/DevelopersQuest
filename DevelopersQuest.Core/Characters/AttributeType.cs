using System.ComponentModel;

namespace DevelopersQuest.Core.Characters
{
    public enum AttributeType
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
