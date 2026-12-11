using System.ComponentModel;

namespace DevelopersQuest.Console.UI.Screens.ManageCharacterScreen
{
    public enum ManageCharacterItem
    {
        [Description("Create a Character")]
        CreateCharacter,
        [Description("Select a Character")]
        LoadCharacter
    }
}