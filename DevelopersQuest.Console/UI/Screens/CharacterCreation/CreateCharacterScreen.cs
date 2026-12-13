using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Console.UI.Navigation;
using DevelopersQuest.Console.UI.Navigation.Enums;
using DevelopersQuest.Core.Character;
using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Terminal;
using Spectre.Console;

namespace DevelopersQuest.Console.UI.Screens.CharacterCreation
{
    public class CreateCharacterScreen : Screen
    {
        private readonly NavigationController<DevelopersQuest.Core.Character.Attribute> _navigation;
        private readonly CharacterCreator _creator = new();
        private string _characterName = string.Empty;
        private bool _isEditingName;
        private CharacterCreationFocus _focus = CharacterCreationFocus.Name;
        private readonly DevelopersQuest.Core.Character.Attribute[] _attributes = Enum.GetValues<DevelopersQuest.Core.Character.Attribute>();

        public event Action<Player>? OnCharacterCreated;

        public CreateCharacterScreen()
        {
            var items = Enum.GetValues<DevelopersQuest.Core.Character.Attribute>()
                .Select(item => new NavigationItem<DevelopersQuest.Core.Character.Attribute>(
                    item,
                    item.GetDescription()))
                .ToList();

            _navigation = new NavigationController<DevelopersQuest.Core.Character.Attribute>(items);
        }

        public override void HandleInput(ConsoleKeyInfo key)
        {
            if (_isEditingName)
            {
                HandleNameInput(key);
                return;
            }

            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    HandleNavigateUp();
                    break;
                case ConsoleKey.DownArrow:
                    HandleNavigateDown();
                    break;
                case ConsoleKey.Enter:
                    HandleSelection();
                    break;
                case ConsoleKey.LeftArrow:
                case ConsoleKey.RightArrow:
                    if (_focus == CharacterCreationFocus.Attributes) HandleAdjustment(key.Key);
                    break;
                case ConsoleKey.Escape:
                    RequestBack();
                    break;
            }
        }

        private void HandleNavigateUp()
        {
            switch (_focus)
            {
                case CharacterCreationFocus.Name:
                    return;
                case CharacterCreationFocus.Confirm:
                    _focus = CharacterCreationFocus.Attributes;
                    _navigation.Select(_navigation.Items[^1].Value);
                    return;
                case CharacterCreationFocus.Attributes:
                    if (_navigation.SelectedIndex == 0)
                    {
                        _focus = CharacterCreationFocus.Name;
                        return;
                    }
                    _navigation.MoveUp();
                    break;
            }
        }

        private void HandleNavigateDown()
        {
            switch (_focus)
            {
                case CharacterCreationFocus.Name:
                    _focus = CharacterCreationFocus.Attributes;
                    _navigation.Select(_navigation.Items[0].Value);
                    break;
                case CharacterCreationFocus.Attributes:
                    if (_navigation.SelectedIndex == _navigation.Items.Count - 1)
                    {
                        _focus = CharacterCreationFocus.Confirm;
                        return;
                    }
                    _navigation.MoveDown();
                    break;
                case CharacterCreationFocus.Confirm:
                    return;
            }
        }

        private void HandleAdjustment(ConsoleKey key)
        {
            switch (key)
            {
                case ConsoleKey.LeftArrow:
                    _creator.DecreaseStat(_attributes[_navigation.SelectedIndex]);
                    break;
                case ConsoleKey.RightArrow:
                    _creator.IncreaseStat(_attributes[_navigation.SelectedIndex]);
                    break;
            }
        }

        public override void Render(SpectreConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(2, 1, 156, 6, "Developers Quest");
            
            screenRenderer.WriteAt(
                5, 3, "CREATE YOUR CHARACTER", GameColorPalette.Heading);

            screenRenderer.DrawPanel(2, 8, 156, 30, "Character Creation");

            // Character name
            // Character name
            screenRenderer.WriteAt(
                7, 10, "CHARACTER NAME", GameColorPalette.Accent);

            bool nameSelected = _focus == CharacterCreationFocus.Name;
            Color? bg = _isEditingName ? GameColorPalette.SelectionBackground : null;

            if (_isEditingName)
                screenRenderer.FillRect(7, 12, 60, 1, ' ', null, GameColorPalette.SelectionBackground);

            screenRenderer.WriteAt(7, 12, $"{(nameSelected ? " > " : "   ")}Name: {_characterName}",
                nameSelected ? GameColorPalette.Highlight : GameColorPalette.Normal, bg);

            // Attribute points
            // Attribute points
            screenRenderer.WriteAt(
                7, 15, "DISTRIBUTE BASE STATS", GameColorPalette.Accent);

            screenRenderer.WriteAt(
                7, 17,
                $"Available points: {_creator.AvailablePoints} / {CharacterCreator.StartingBonusPoints}",
                GameColorPalette.Normal);

            for (int i = 0; i < _navigation.Items.Count; i++)
            {
                var item = _navigation.Items[i];
                const int barWidth = 21;

                bool isSelected = _focus == CharacterCreationFocus.Attributes && i == _navigation.SelectedIndex;

                string pointer = isSelected ? " > " : "   ";

                Color color = isSelected
                    ? GameColorPalette.Highlight
                    : GameColorPalette.Normal;

                var attribute = _attributes[i];

                var value = _creator.Player.BaseAttributes.GetValue(attribute);

                int filledWidth = Math.Clamp((int)Math.Round(value), 0, barWidth);

                string bar = new string('█', filledWidth) + new string('░', barWidth - filledWidth);

                string label = $"{item.Label,-20} [{bar}] {value,3}";

                screenRenderer.WriteAt(
                    7,
                    19 + (i * 2),
                    pointer + label,
                    color);
            }

            bool confirmSelected = _focus == CharacterCreationFocus.Confirm;
            screenRenderer.WriteAt(7, 33, $"{(confirmSelected ? " > " : "   ")}Confirm", _creator.CanComplete() ? GameColorPalette.Success : GameColorPalette.Secondary);

            screenRenderer.DrawPanel(2, 39, 156, 5, "Controls");

            screenRenderer.WriteAt(
                7, 41, "[UP/DOWN] Navigate",
                GameColorPalette.Accent);

            screenRenderer.WriteAt(
                40, 41, "[LEFT/RIGHT] Adjust",
                GameColorPalette.Accent);

            screenRenderer.WriteAt(
                73, 41, "[ENTER] Select",
                GameColorPalette.Accent);

            screenRenderer.WriteAt(
                106, 41, "[ESC] Return to Main menu",
                GameColorPalette.Accent);
        }
        private void HandleSelection()
        {
            if (_focus == CharacterCreationFocus.Name)
            {
                _isEditingName = true;
                return;
            }

            if (_focus == CharacterCreationFocus.Confirm) ConfirmCharacter();
        }
        private void HandleNameInput(ConsoleKeyInfo key)
        {
            switch (key.Key)
            {
                case ConsoleKey.Enter:
                    _isEditingName = false;
                    break;
                case ConsoleKey.Backspace:
                    if (_characterName.Length > 0)
                    {
                        _characterName = _characterName[..^1];
                    }
                    _creator.Player.SetName(_characterName.Trim());
                    break;
                case ConsoleKey.Escape:
                    _isEditingName = false;
                    break;
                default:
                    if (!char.IsControl(key.KeyChar))
                    {
                        _characterName += key.KeyChar;
                    }
                    _creator.Player.SetName(_characterName.Trim());
                    break;
            }
        }
        private void ConfirmCharacter()
        {
            if (!_creator.CanComplete()) return;

            var player = _creator.Complete();

            player.SetName(_characterName.Trim());

            OnCharacterCreated?.Invoke(player);
        }
    }
}
