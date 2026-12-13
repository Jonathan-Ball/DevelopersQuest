using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Console.UI.Navigation;
using DevelopersQuest.Console.UI.Navigation.Enums;
using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Terminal;
using Spectre.Console;

namespace DevelopersQuest.Console.UI.Screens.ManageCharacterScreen
{
    internal class ManageCharacterScreen : Screen
    {
        private readonly NavigationController<ManageCharacterItem> _navigation;

        public event Action<ManageCharacterItem>? OnItemSelected;

        public ManageCharacterScreen()
        {
            var items = Enum.GetValues<ManageCharacterItem>()
                .Select(item => new NavigationItem<ManageCharacterItem>(
                    item,
                    item.GetDescription()))
                .ToList();

            _navigation = new NavigationController<ManageCharacterItem>(items);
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
            screenRenderer.DrawPanel(2, 8, 100, 30, "Manage Characters");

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
            screenRenderer.DrawPanel(104, 8, 54, 30, "Information");

            screenRenderer.WriteAt(
                108, 12,
                "Manage Characters");

            screenRenderer.WriteAt(
                108, 14,
                "The world is for your taking.",
                GameColorPalette.Secondary);

            screenRenderer.WriteAt(
                108, 19,
                $"Selected: {_navigation.SelectedItem?.Value}",
                GameColorPalette.Accent);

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
