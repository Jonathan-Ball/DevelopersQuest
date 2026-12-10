using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Console.UI.Screens.CharacterCreation;
using DevelopersQuest.Console.UI.Screens.MainMenu;
using DevelopersQuest.Core.Character;

namespace DevelopersQuest.Console
{
    public class Game
    {
        public Player? Player { get; set; }
        public ScreenManager ScreenManager { get; set; } = new ScreenManager();

        public Game()
        {

        }

        public void Launch()
        {
            SetConsoleDimensions();

            ShowMainMenu();

            ScreenManager.Run();
            //while (true)
            //{
            //    var input = MenuMaster.MainMenu.Run();

            //    switch (input)
            //    {
            //        case MainMenuItem.PlayGame:
            //            if (Player is null)
            //            {
            //                System.Console.WriteLine("Please load a player");
            //                continue;
            //            }
            //            Play();
            //            break;
            //        case MainMenuItem.CreateCharacter:
            //            var newPlayer = MenuMaster.CharacterCreationMenu.Run();
            //            if (newPlayer is not null) SetPlayer(newPlayer);
            //            break;
            //        case MainMenuItem.LoadCharacter:
            //            var loadedPlayer = MenuMaster.LoadCharacterMenu.Run();
            //            if (loadedPlayer is not null) SetPlayer(loadedPlayer);
            //            break;
            //        case MainMenuItem.CharacterInventory:
            //            if (Player is null) continue;
            //            var stats = EngineMaster.CombatEngine.CalculateStats(Player);

            //            //ScreenManager.SetScreen(new CharacterInventoryScreen(Player, stats));
            //            MenuMaster.CharacterInventoryMenu.Run(Player, stats);
            //            break;
            //        case MainMenuItem.Quit:
            //            System.Console.WriteLine("Quitting the game. Goodbye!");
            //            return;
            //        default:
            //            System.Console.WriteLine("Invalid option. Please try again.");
            //            break;
            //    }
            //}
        }
        private void HandleMainMenuSelection(MainMenuItem selectedItem)
        {
            switch (selectedItem)
            {
                case MainMenuItem.PlayGame:
                    System.Console.WriteLine("Starting game...");
                    break;
                case MainMenuItem.CreateCharacter:
                    ShowCharacterCreation();
                    System.Console.WriteLine("Creating character...");
                    break;
                case MainMenuItem.LoadCharacter:
                    System.Console.WriteLine("Loading character...");
                    break;
                case MainMenuItem.CharacterInventory:
                    System.Console.WriteLine("Opening inventory...");
                    break;
                case MainMenuItem.Quit:
                    System.Console.WriteLine("Quitting game...");
                    break;
                default:
                    break;
            }
        }
        private void ShowMainMenu()
        {
            var screen = new MainMenuScreen();

            screen.ItemSelected += HandleMainMenuSelection;

            ScreenManager.SetScreen(screen);
        }
        private void ShowCharacterCreation()
        {
            var screen = new CreateCharacterScreen();

            screen.BackRequested += ShowMainMenu;

            ScreenManager.SetScreen(screen);
        }
        private static void SetConsoleDimensions()
        {
            System.Console.WindowWidth = 160;
            System.Console.WindowHeight = 45;
        }
        private void SetPlayer(Player player)
        {
            Player = player;
        }
        public void Play()
        {

        }
    }
    
    
}