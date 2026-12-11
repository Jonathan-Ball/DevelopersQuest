using System.ComponentModel;

namespace DevelopersQuest.Core.Character
{
    public enum Attribute
    {
        [Description("STRENGTH")]
        Strength,
        [Description("DEXTERITY")]
        Dexterity,
        [Description("CONSTITUTION")]
        Constitution,
        [Description("INTELLIGENCE")]
        Intelligence,
        [Description("WISDOM")]
        Wisdom,
        [Description("CHARISMA")]
        Charisma
    }
}
