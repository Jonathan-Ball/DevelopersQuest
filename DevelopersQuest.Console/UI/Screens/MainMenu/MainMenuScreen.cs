using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Console.UI.Enums;
using DevelopersQuest.Console.UI.Navigation;
using DevelopersQuest.Console.UI.Rendering;
using DevelopersQuest.Core.Character;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Console.UI.Screens.MainMenu
{
    public class MainMenuScreen : Screen
    {
        private readonly Player? _player;
        private readonly NavigationController<MainMenuItem> _navigation;
        private readonly Func<Player?> _getPlayer;

        public event Action<MainMenuItem>? ItemSelected;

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

        public override void Render(ConsoleRenderer screenRenderer)
        {
            // Header
            screenRenderer.DrawPanel(2, 1, 156, 6, "Developers Quest");

            screenRenderer.WriteAt(
                5, 3,
                "WELCOME, ADVENTURER!",
                ConsoleTheme.Heading);

            // Main menu
            screenRenderer.DrawPanel(2, 8, 100, 30, "Main Menu");

            for (int i = 0; i < _navigation.Items.Count; i++)
            {
                bool isSelected = i == _navigation.SelectedIndex;

                string pointer = isSelected ? " > " : "   ";

                ConsoleColor color = isSelected
                    ? ConsoleTheme.Highlight
                    : ConsoleTheme.Normal;

                screenRenderer.WriteAt(
                    7,
                    12 + (i * 3),
                    pointer + _navigation.Items[i].Label,
                    color);
            }

            // Information panel
            screenRenderer.DrawPanel(104, 8, 54, 30, "Information");

            screenRenderer.WriteAt(
                108, 12,
                "Welcome to Developers Quest!");

            screenRenderer.WriteAt(
                108, 14,
                "Your adventure starts here.",
                ConsoleTheme.Secondary);

            screenRenderer.WriteAt(
                108, 19,
                $"Selected: {_navigation.SelectedItem?.Value}",
                ConsoleTheme.Accent);

            var player = _getPlayer();
            var selectedPlayerText = player != null ? $"Selected Player: {player.Name}" : "No character selected";
            screenRenderer.WriteAt(108, 23, selectedPlayerText, ConsoleTheme.Accent);

            // Footer
            screenRenderer.DrawPanel(2, 39, 156, 5, "Controls");

            screenRenderer.WriteAt(
                7, 41,
                "[UP/DOWN] Navigate",
                ConsoleTheme.Accent);

            screenRenderer.WriteAt(
                40, 41,
                "[ENTER] Select",
                ConsoleTheme.Accent);
        }

        private void HandleSelection()
        {
            if (_navigation.SelectedItem is null) return;

            MainMenuItem selectedItem = _navigation.SelectedItem.Value;

            ItemSelected?.Invoke(selectedItem);
        }
    }
}
