using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Console.UI.Enums;
using DevelopersQuest.Console.UI.Navigation;
using DevelopersQuest.Console.UI.Rendering;
using DevelopersQuest.Console.UI.Screens.CharacterCreation;
using DevelopersQuest.Core.Character;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Console.UI.Screens.ManageCharacterScreen
{
    internal class SelectCharacterScreen : Screen
    {
        private readonly NavigationController<Player> _navigation;

        public event Action<Player>? ItemSelected;
        public event Action? BackRequested;

        public SelectCharacterScreen(List<Player> players)
        {
            var items = players.Select(player => new NavigationItem<Player>(player, player.Name)).ToList();

            _navigation = new NavigationController<Player>(items);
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
            screenRenderer.DrawPanel(2, 8, 100, 30, "Select a Character");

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
            screenRenderer.DrawPanel(104, 8, 54, 30, "Character Information");

            var selectedPlayer = _navigation.SelectedItem?.Value;

            if (selectedPlayer != null)
            {
                screenRenderer.WriteAt(108, 11, selectedPlayer.Name, ConsoleTheme.Heading);
                screenRenderer.WriteAt(108, 13, $"Level: {selectedPlayer.Level}", ConsoleTheme.Accent);
                screenRenderer.WriteAt(108, 15, "BASE ATTRIBUTES", ConsoleTheme.Secondary);

                const int barWidth = 21;
                int index = 0;

                foreach (var attribute in selectedPlayer.BaseAttributes.Attributes)
                {
                    var value = attribute.Value;
                    int filledWidth = Math.Clamp((int)Math.Round(value), 0, barWidth);
                    string bar = new string('█', filledWidth) + new string('░', barWidth - filledWidth);
                    string label = $"{attribute.Key,-15} [{bar}] {value,3}";

                    screenRenderer.WriteAt(108, 17 + index, label, ConsoleTheme.Normal);
                    index++;
                }
            }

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
