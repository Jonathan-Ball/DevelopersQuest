using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace DevelopersQuest.Console.UI.Screens.MainMenu
{
    public enum MainMenuItem
    {
        [Description("Start a New Adventure")]
        PlayGame,
        [Description("Characters")]
        Characters,
        [Description("TEST - Stat Checker")]
        CharacterInventory,
        [Description("Quit")]
        Quit
    }
}
