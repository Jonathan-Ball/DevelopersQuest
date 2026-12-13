using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Core.Character;
using DevelopersQuest.Core.Map;
using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Terminal;

namespace DevelopersQuest.Console.UI.Screens.World
{
    public class GameScreen : Screen
    {
        private readonly Player _player;
        private readonly TileMap _map;
        private readonly WorldRenderer _worldRenderer = new();
        private int _playerX;
        private int _playerY;

        public GameScreen(Player player)
        {
            _player = player;
            _map = TileMap.CreateTest();
            _playerX = _map.Width / 2;
            _playerY = _map.Height / 2;
        }

        public override void Render(SpectreConsoleRenderer screenRenderer)
        {
            // Camera follows the player, so it is just the player's tile.
            _worldRenderer.Render(screenRenderer, _map, _playerX, _playerY, _playerX, _playerY);

            // Border drawn after the world so it sits on top of any clipped edge.
            screenRenderer.DrawPanel(2, 1, 156, 38, $"World - {_player.Name}");

            screenRenderer.DrawPanel(2, 39, 156, 5, "Controls");
            screenRenderer.WriteAt(7, 41, "[ESC] Return to Main menu", GameColorPalette.Accent);
        }

        public override void HandleInput(ConsoleKeyInfo key)
        {
            if (key.Key == ConsoleKey.Escape)
                RequestBack();
        }
    }
}