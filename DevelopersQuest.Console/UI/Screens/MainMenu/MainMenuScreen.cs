using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Console.UI.Navigation;
using DevelopersQuest.Console.UI.Navigation.Enums;
using DevelopersQuest.Core.Character;
using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Terminal;
using Spectre.Console;

namespace DevelopersQuest.Console.UI.Screens.MainMenu
{
    public class MainMenuScreen : Screen
    {
        private readonly NavigationController<MainMenuItem> _navigation;
        private readonly Func<Player?> _getPlayer;

        public event Action<MainMenuItem>? OnItemSelected;

        public MainMenuScreen(Func<Player?> getPlayer)
        {
            var items = Enum.GetValues<MainMenuItem>()
                .Select(item => new NavigationItem<MainMenuItem>(
                    item,
                    item.GetDescription()))
                .ToList();

            _navigation = new NavigationController<MainMenuItem>(items);
            _getPlayer = getPlayer;
        }

        public override void HandleInput(ConsoleKeyInfo key)
        {
            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    _navigation.MoveUp();
                    break;
                case ConsoleKey.DownArrow:
                    _navigation.MoveDown();
                    break;
                case ConsoleKey.Enter:
                    HandleSelection();
                    break;
            }
        }

        public override void Render(SpectreConsoleRenderer screenRenderer)
        {
            ScreenFrame.Header(screenRenderer, "WELCOME, ADVENTURER!");

            screenRenderer.DrawPanel(ConsoleLayout.Margin, ConsoleLayout.BodyY, ConsoleLayout.MainWidth, ConsoleLayout.BodyHeight, "Main Menu");

            for (int i = 0; i < _navigation.Items.Count; i++)
            {
                bool isSelected = i == _navigation.SelectedIndex;
                string pointer = isSelected ? " > " : "   ";
                Color color = isSelected ? GameColorPalette.Highlight : GameColorPalette.Normal;

                screenRenderer.WriteAt(7, 12 + (i * 4), pointer + _navigation.Items[i].Label, color);
            }

            int x = ConsoleLayout.SideX + 4;
            screenRenderer.DrawPanel(ConsoleLayout.SideX, ConsoleLayout.BodyY, ConsoleLayout.SideWidth, ConsoleLayout.BodyHeight, "Information");
            screenRenderer.WriteAt(x, 12, "Welcome to Developers Quest!");
            screenRenderer.WriteAt(x, 14, "Your adventure starts here.", GameColorPalette.Secondary);
            screenRenderer.WriteAt(x, 19, $"Selected: {_navigation.SelectedItem?.Value}", GameColorPalette.Accent);

            var player = _getPlayer();
            var selectedPlayerText = player != null ? $"Selected Player: {player.Name}" : "No character selected";
            screenRenderer.WriteAt(x, 23, selectedPlayerText, GameColorPalette.Accent);

            ScreenFrame.Controls(screenRenderer);
            screenRenderer.WriteAt(7, ScreenFrame.ControlsTextY, "[UP/DOWN] Navigate", GameColorPalette.Accent);
            screenRenderer.WriteAt(40, ScreenFrame.ControlsTextY, "[ENTER] Select", GameColorPalette.Accent);
        }

        private void HandleSelection()
        {
            if (_navigation.SelectedItem is null) return;

            MainMenuItem selectedItem = _navigation.SelectedItem.Value;

            OnItemSelected?.Invoke(selectedItem);
        }
    }
}
