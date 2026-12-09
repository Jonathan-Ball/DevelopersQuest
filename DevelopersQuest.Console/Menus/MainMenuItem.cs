using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace DevelopersQuest.Console.Menus
{
    public enum MainMenuItem
    {
        [Description("Start a New Adventure")]
        PlayGame,
        [Description("Create a Character")]
        CreateCharacter,
        [Description("Load a Character")]
        LoadCharacter,
        [Description("TEST - Stat Checker")]
        CharacterInventory,
        [Description("Quit")]
        Quit
    }
}
