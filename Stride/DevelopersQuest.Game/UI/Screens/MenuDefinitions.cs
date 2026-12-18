using DevelopersQuest.UI.Kit;

namespace DevelopersQuest.UI.Screens;

public enum MainMenuOption { StartGame, LoadGame, Characters, Settings, Dev, Quit }
public enum SettingsMenuOption { Back }
public enum DevMenuOption { InventoryTest, Back }
public enum PauseMenuOption { Resume, Settings, MainMenu, Quit }

public static class MenuDefinitions
{
    public static MenuScreen<MainMenuOption> MainMenu(UiKit ui) => new(ui, "Godbrand", new MenuEntry<MainMenuOption>[]
    {
        new("Start Game", MainMenuOption.StartGame),
        new("Load Game",  MainMenuOption.LoadGame),
        new("Characters", MainMenuOption.Characters),
        new("Settings",   MainMenuOption.Settings),
        #if DEBUG
        new("Dev",        MainMenuOption.Dev),
        #endif
        new("Quit",       MainMenuOption.Quit),
    });

    public static MenuScreen<DevMenuOption> DevMenu(UiKit ui) => new(ui, "Development", new MenuEntry<DevMenuOption>[]
    {
        new("Inventory (test character)", DevMenuOption.InventoryTest),
        new("Back",                       DevMenuOption.Back),
    });

    public static MenuScreen<SettingsMenuOption> SettingsMenu(UiKit ui) => new(ui, "Settings", new MenuEntry<SettingsMenuOption>[]
    {
        new("Back", SettingsMenuOption.Back),
    });

    public static MenuScreen<PauseMenuOption> PauseMenu(UiKit ui) => new(ui, "Pause", new MenuEntry<PauseMenuOption>[]
    {
        new("Resume",   PauseMenuOption.Resume),
        new("Settings", PauseMenuOption.Settings),
        new("Main Menu",PauseMenuOption.MainMenu),
        new("Quit",     PauseMenuOption.Quit),
    }, pausesGame: true, dimsBackground: true);
}