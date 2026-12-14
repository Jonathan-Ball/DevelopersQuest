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
            ScreenFrame.Header(screenRenderer, "WELCOME, ADVENTURER!");

            screenRenderer.DrawPanel(ConsoleLayout.Margin, ConsoleLayout.BodyY, ConsoleLayout.MainWidth, ConsoleLayout.BodyHeight, "Manage Characters");

            for (int i = 0; i < _navigation.Items.Count; i++)
            {
                bool isSelected = i == _navigation.SelectedIndex;
                string pointer = isSelected ? " > " : "   ";
                Color color = isSelected ? GameColorPalette.Highlight : GameColorPalette.Normal;

                screenRenderer.WriteAt(7, 12 + (i * 4), pointer + _navigation.Items[i].Label, color);
            }

            int x = ConsoleLayout.SideX + 4;
            screenRenderer.DrawPanel(ConsoleLayout.SideX, ConsoleLayout.BodyY, ConsoleLayout.SideWidth, ConsoleLayout.BodyHeight, "Information");
            screenRenderer.WriteAt(x, 12, "Manage Characters");
            screenRenderer.WriteAt(x, 14, "The world is for your taking.", GameColorPalette.Secondary);
            screenRenderer.WriteAt(x, 19, $"Selected: {_navigation.SelectedItem?.Value}", GameColorPalette.Accent);

            ScreenFrame.Controls(screenRenderer);
            screenRenderer.WriteAt(7, ScreenFrame.ControlsTextY, "[UP/DOWN] Navigate", GameColorPalette.Accent);
            screenRenderer.WriteAt(40, ScreenFrame.ControlsTextY, "[ENTER] Select", GameColorPalette.Accent);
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
