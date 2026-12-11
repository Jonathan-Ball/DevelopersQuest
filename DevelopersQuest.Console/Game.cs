using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Console.UI.Screens.CharacterCreation;
using DevelopersQuest.Console.UI.Screens.Inventory;
using DevelopersQuest.Console.UI.Screens.MainMenu;
using DevelopersQuest.Console.UI.Screens.ManageCharacterScreen;
using DevelopersQuest.Core.Character;
using DevelopersQuest.Core.Engines;
using DevelopersQuest.Core.Interfaces;

namespace DevelopersQuest.Console
{
    public class Game
    {
        private readonly IPlayerRepository _playerRepository;
        private readonly CombatEngine _combatEngine;
        public Player? Player { get; set; }
        public ScreenManager ScreenManager { get; set; } = new ScreenManager();

        public Game(IPlayerRepository playerRepository)
        {
            _playerRepository = playerRepository;
            _combatEngine = new CombatEngine();
        }

        public void Launch()
        {
            ShowMainMenu();

            ScreenManager.Run();
        }
        private void HandleMainMenuSelection(MainMenuItem selectedItem)
        {
            switch (selectedItem)
            {
                case MainMenuItem.PlayGame:
                    break;
                case MainMenuItem.Characters:
                    ShowManageCharacters();
                    break;
                case MainMenuItem.CharacterInventory:
                    ShowInventory();
                    break;
                case MainMenuItem.Quit:
                    Quit();
                    break;
                default:
                    break;
            }
        }
        private void Quit()
        {
            ScreenManager.Quit();
        }

        private void HandleManageCharacterSelection(ManageCharacterItem selectedItem)
        {
            switch (selectedItem)
            {
                case ManageCharacterItem.CreateCharacter:
                    ShowCharacterCreation();
                    break;
                case ManageCharacterItem.LoadCharacter:
                    ShowSelectCharacter();
                    break;
                default:
                    break;
            }
        }

        private void ShowSelectCharacter()
        {
            var players = _playerRepository.LoadAll();
            var screen = new SelectCharacterScreen(players);

            screen.BackRequested += ShowManageCharacters;
            screen.ItemSelected += OnCharacterSelected;

            ScreenManager.SetScreen(screen);
        }
        private void ShowMainMenu()
        {
            var screen = new MainMenuScreen(Player);

            screen.ItemSelected += HandleMainMenuSelection;

            ScreenManager.SetScreen(screen);
        }
        private void ShowManageCharacters()
        {
            var screen = new ManageCharacterScreen();

            screen.BackRequested += ShowMainMenu;
            screen.ItemSelected += HandleManageCharacterSelection;

            ScreenManager.SetScreen(screen);
        }
        private void ShowCharacterCreation()
        {
            var screen = new CreateCharacterScreen();

            screen.BackRequested += ShowManageCharacters;
            screen.CharacterCreated += OnCharacterCreated;

            ScreenManager.SetScreen(screen);
        }
        private void ShowInventory()
        {
            if (Player != null)
            {
                var screen = new CharacterInventoryScreen(Player, _combatEngine);
                ScreenManager.SetScreen(screen);
            }
        }
        private void OnCharacterCreated(Player player)
        {
            _playerRepository.Save(player);
            Player = player;
            ShowMainMenu();
        }
        private void OnCharacterSelected(Player player)
        {
            Player = player;
            ShowMainMenu();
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