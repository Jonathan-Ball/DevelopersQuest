using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace DevelopersQuest.Console.UI.Screens.CharacterCreation
{
    public enum CharacterCreationSelection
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
        Charisma,
    }
}
