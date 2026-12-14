using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Console.UI.Screens.CharacterCreation;
using DevelopersQuest.Console.UI.Screens.CharacterInventory;
using DevelopersQuest.Console.UI.Screens.ItemInspectionOverlay;
using DevelopersQuest.Console.UI.Screens.MainMenu;
using DevelopersQuest.Console.UI.Screens.ManageCharacterScreen;
using DevelopersQuest.Console.UI.Screens.World;
using DevelopersQuest.Core.Character;
using DevelopersQuest.Core.Engines;
using DevelopersQuest.Core.Interfaces;
using DevelopersQuest.Core.Items;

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
            try
            {
                var menu = new MainMenuScreen(() => Player);

                menu.OnItemSelected += HandleMainMenuSelection;

                ScreenManager.Push(menu);

                ScreenManager.Run();
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex);
                throw;
            }
        }
        private void HandleMainMenuSelection(MainMenuItem selectedItem)
        {
            switch (selectedItem)
            {
                case MainMenuItem.StartGame:
                    ShowStartGame();
                    break;
                case MainMenuItem.LoadGame:
                    ShowLoadGame();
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

        private void ShowStartGame()
        {
            var screen = new CreateCharacterScreen();

            screen.OnCharacterCreated += OnNewGameCharacterCreated;

            ScreenManager.Push(screen);
        }

        private void OnNewGameCharacterCreated(Player player)
        {
            _playerRepository.Save(player);
            Player = player;

            ScreenManager.Replace(new GameScreen(player));
        }

        private void ShowLoadGame()
        {
            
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

            screen.OnItemSelected += OnCharacterSelected;

            ScreenManager.Push(screen);
        }
        private void ShowManageCharacters()
        {
            var screen = new ManageCharacterScreen();

            screen.OnItemSelected += HandleManageCharacterSelection;

            ScreenManager.Push(screen);
        }
        private void ShowCharacterCreation()
        {
            var screen = new CreateCharacterScreen();

            screen.OnCharacterCreated += OnCharacterCreated;

            ScreenManager.Push(screen);
        }
        private void ShowInventory()
        {
            //TODO testing
            if (Player == null)
            {
                Player = new Player();
                Player.SetName("Testman");
            }
            if (Player != null)
            {
                var screen = new CharacterInventoryScreen(Player, _combatEngine);

                screen.OnInspectItem += ShowInspectionItem;

                ScreenManager.Push(screen);
            }
        }
        private void ShowInspectionItem(Item item)
        {
            var screen = new ItemInspectionOverlay(item);

            ScreenManager.Push(screen);
        }
        private void OnCharacterCreated(Player player)
        {
            _playerRepository.Save(player);
            Player = player;

            ScreenManager.PopToRoot();
        }
        private void OnCharacterSelected(Player player)
        {
            Player = player;
            ScreenManager.PopToRoot();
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