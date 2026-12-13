using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace DevelopersQuest.Console.UI.Screens.MainMenu
{
    public enum MainMenuItem
    {
        [Description("Start a New Adventure")]
        StartGame,
        [Description("Load Game")]
        LoadGame,
        [Description("TEST - Characters")]
        Characters,
        [Description("TEST - Stat Checker")]
        CharacterInventory,
        [Description("Quit")]
        Quit
    }
}
