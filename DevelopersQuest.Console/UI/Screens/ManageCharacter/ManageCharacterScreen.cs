using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Console.UI.Enums;
using DevelopersQuest.Console.UI.Navigation;
using DevelopersQuest.Console.UI.Rendering;
using DevelopersQuest.Console.UI.Screens.MainMenu;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Console.UI.Screens.ManageCharacterScreen
{
    internal class ManageCharacterScreen : Screen
    {
        private readonly NavigationController<ManageCharacterItem> _navigation;

        public event Action<ManageCharacterItem>? ItemSelected;
        public event Action? BackRequested;

        public ManageCharacterScreen()
        {
            var items = Enum.GetValues<ManageCharacterItem>()
                .Select(item => new NavigationItem<ManageCharacterItem>(
                    item,
                    item.GetDescription()))
                .ToList();

            _navigation = new NavigationController<ManageCharacterItem>(items);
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
            screenRenderer.DrawPanel(2, 8, 100, 30, "Manage Characters");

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
                "Manage Characters");

            screenRenderer.WriteAt(
                108, 14,
                "The world is for your taking.",
                ConsoleTheme.Secondary);

            screenRenderer.WriteAt(
                108, 19,
                $"Selected: {_navigation.SelectedItem?.Value}",
                ConsoleTheme.Accent);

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
                case ConsoleKey.Escape:
                    BackRequested?.Invoke();
                    break;
            }
        }

        private void HandleSelection()
        {
            if (_navigation.SelectedItem is null) return;

            var selectedItem = _navigation.SelectedItem.Value;

            ItemSelected?.Invoke(selectedItem);
        }
    }
}
