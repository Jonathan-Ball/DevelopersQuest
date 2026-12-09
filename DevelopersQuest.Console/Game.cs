using DevelopersQuest.Console.Character;
using DevelopersQuest.Console.Engines;
using DevelopersQuest.Console.Menus;
using DevelopersQuest.Console.Renderer;
using System.Text.Json;

namespace DevelopersQuest.Console
{
    public class Game
    {
        public Player? Player { get; set; }
        public MenuMaster MenuMaster { get; set; } = new MenuMaster();
        public EngineMaster EngineMaster { get; set; } = new EngineMaster();

        public Game()
        {
            EngineMaster.CombatEngine.Player = Player;
            EngineMaster.MarketEngine.Player = Player;
            EngineMaster.InventoryEngine.Player = Player;
        }

        public void Launch()
        {
            while (true)
            {
                var input = MenuMaster.MainMenu.Run();

                switch (input)
                {
                    case MainMenuItem.PlayGame:
                        if (Player is null)
                        {
                            System.Console.WriteLine("Please load a player");
                            continue;
                        }
                        Play();
                        break;
                    case MainMenuItem.CreateCharacter:
                        Player = MenuMaster.CharacterCreationMenu.Run();
                        break;
                    case MainMenuItem.LoadCharacter:
                        Player = MenuMaster.LoadCharacterMenu.Run();
                        break;
                    case MainMenuItem.CharacterInventory:
                        if (Player is null) continue;
                        var stats = EngineMaster.CombatEngine.CalculateStats(Player);
                        MenuMaster.CharacterInventoryMenu.Run(Player, stats);
                        break;
                    case MainMenuItem.Quit:
                        System.Console.WriteLine("Quitting the game. Goodbye!");
                        return;
                    default:
                        System.Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        public void Play()
        {

        }
    }
    
    
}