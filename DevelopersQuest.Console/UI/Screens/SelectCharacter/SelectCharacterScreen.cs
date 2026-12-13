using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Console.UI.Navigation;
using DevelopersQuest.Core.Character;
using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Terminal;
using Spectre.Console;

namespace DevelopersQuest.Console.UI.Screens.ManageCharacterScreen
{
    internal class SelectCharacterScreen : Screen
    {
        private readonly NavigationController<Player> _navigation;

        public event Action<Player>? OnItemSelected;

        public SelectCharacterScreen(List<Player> players)
        {
            var items = players.Select(player => new NavigationItem<Player>(player, player.Name)).ToList();

            _navigation = new NavigationController<Player>(items);
        }

        public override void Render(SpectreConsoleRenderer screenRenderer)
        {
            // Header
            screenRenderer.DrawPanel(2, 1, 156, 6, "Developers Quest");

            screenRenderer.WriteAt(
                5, 3,
                "WELCOME, ADVENTURER!",
                GameColorPalette.Heading);

            // Main menu
            screenRenderer.DrawPanel(2, 8, 100, 30, "Select a Character");

            for (int i = 0; i < _navigation.Items.Count; i++)
            {
                bool isSelected = i == _navigation.SelectedIndex;

                string pointer = isSelected ? " > " : "   ";

                Color color = isSelected
                    ? GameColorPalette.Highlight
                    : GameColorPalette.Normal;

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
                screenRenderer.WriteAt(108, 11, selectedPlayer.Name, GameColorPalette.Heading);
                screenRenderer.WriteAt(108, 13, $"Level: {selectedPlayer.Level}", GameColorPalette.Accent);
                screenRenderer.WriteAt(108, 15, "BASE ATTRIBUTES", GameColorPalette.Secondary);

                const int barWidth = 21;
                int index = 0;

                foreach (var attribute in selectedPlayer.BaseAttributes.Attributes)
                {
                    var value = attribute.Value;
                    int filledWidth = Math.Clamp((int)Math.Round(value), 0, barWidth);
                    string bar = new string('█', filledWidth) + new string('░', barWidth - filledWidth);
                    string label = $"{attribute.Key,-15} [{bar}] {value,3}";

                    screenRenderer.WriteAt(108, 17 + index, label, GameColorPalette.Normal);
                    index++;
                }
            }

            // Footer
            screenRenderer.DrawPanel(2, 39, 156, 5, "Controls");

            screenRenderer.WriteAt(
                7, 41,
                "[UP/DOWN] Navigate",
                GameColorPalette.Accent);

            screenRenderer.WriteAt(
                40, 41,
                "[ENTER] Select",
                GameColorPalette.Accent);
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
                    RequestBack();
                    break;
            }
        }

        private void HandleSelection()
        {
            if (_navigation.SelectedItem is null) return;

            var selectedItem = _navigation.SelectedItem.Value;

            OnItemSelected?.Invoke(selectedItem);
        }
    }
}
