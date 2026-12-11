using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Console.UI.Enums;
using DevelopersQuest.Console.UI.Navigation;
using DevelopersQuest.Console.UI.Rendering;
using DevelopersQuest.Console.UI.Screens.CharacterInventory;
using DevelopersQuest.Core.Character;
using DevelopersQuest.Core.Engines;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Console.UI.Screens.Inventory
{
    public class CharacterInventoryScreen : Screen
    {
        private InventoryPanel _selectedPanel = InventoryPanel.Attributes;
        private readonly Character _character;
        private readonly CombatEngine _combatEngine;
        private CalculatedCharacterStats _calculatedStats;
        private readonly NavigationController<DevelopersQuest.Core.Character.Attribute> _attributeNavigation;
        private readonly NavigationController<CombatStatType> _combatStatNavigation;

        public event Action? BackRequested;

        //private readonly NavigationController<MainMenuItem> _inventoryNavigation;

        public CharacterInventoryScreen(Character character, CombatEngine combatEngine)
        {
            _character = character;
            _combatEngine = combatEngine;
            _calculatedStats = _combatEngine.CalculateStats(_character);
            var attributeItems = Enum.GetValues<DevelopersQuest.Core.Character.Attribute>().Select(item => new NavigationItem<DevelopersQuest.Core.Character.Attribute>( item, item.GetDescription())).ToList();
            var combatStatItems = Enum.GetValues<CombatStatType>().Select(item => new NavigationItem<CombatStatType>(item, item.GetDescription())).ToList();
            _attributeNavigation = new NavigationController<DevelopersQuest.Core.Character.Attribute>(attributeItems);
            _combatStatNavigation = new NavigationController<CombatStatType>(combatStatItems);
            //_inventoryNavigation = new NavigationController<DevelopersQuest.Core.Character.Attribute>(attributeItems);
        }
        private void MoveToPreviousPanel()
        {
            if (_selectedPanel > InventoryPanel.Attributes)
                _selectedPanel--;
        }

        private void MoveToNextPanel()
        {
            if (_selectedPanel < InventoryPanel.Inventory)
                _selectedPanel++;
        }
        public override void HandleInput(ConsoleKeyInfo key)
        {
            switch (key.Key)
            {
                case ConsoleKey.LeftArrow:
                    MoveToPreviousPanel();
                    return;
                case ConsoleKey.RightArrow:
                    MoveToNextPanel();
                    return;
                case ConsoleKey.Escape:
                    BackRequested?.Invoke();
                    return;
            }

            switch (_selectedPanel)
            {
                case InventoryPanel.Attributes:
                    HandleAttributeInput(key.Key);
                    break;
                case InventoryPanel.CombatStats:
                    HandleCombatStatInput(key.Key);
                    break;
                case InventoryPanel.Inventory:
                    break;
                default:
                    break;
            }
        }
        private void HandleAttributeInput(ConsoleKey key)
        {
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    _attributeNavigation.MoveUp();
                    break;
                case ConsoleKey.DownArrow:
                    _attributeNavigation.MoveDown();
                    break;
            }
        }
        private void HandleCombatStatInput(ConsoleKey key)
        {
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    _combatStatNavigation.MoveUp();
                    break;
                case ConsoleKey.DownArrow:
                    _combatStatNavigation.MoveDown();
                    break;
            }
        }

        public override void Render(ConsoleRenderer screenRenderer)
        {
            RenderHeader(screenRenderer);
            RenderAttributes(screenRenderer);
            RenderCombatStats(screenRenderer);
            RenderInventory(screenRenderer);
            RenderFooter(screenRenderer);
        }

        private void RenderHeader(ConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(2, 1, 156, 6, "Developers Quest");
            screenRenderer.WriteAt(5, 3, $"CHARACTER: {_character.Name.ToUpper()}", ConsoleTheme.Heading);
            screenRenderer.WriteAt(110, 3, $"LEVEL: {_character.Level}", ConsoleTheme.Accent);
            screenRenderer.WriteAt(5, 4, $"Carry Capacity: {_character.CarryCapacity:0.0} kg", ConsoleTheme.Normal);
        }

        private void RenderAttributes(ConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(2, 8, 38, 30, "Base Attributes", _selectedPanel == InventoryPanel.Attributes);

            int index = 0;

            foreach (var attribute in _character.BaseAttributes.Attributes)
            {
                var baseValue = attribute.Value;
                var calculatedValue = _calculatedStats.Attributes[attribute.Key];
                var bonus = calculatedValue - baseValue;
                var isSelected = _attributeNavigation.SelectedItem?.Value == attribute.Key;
                var color = isSelected ? ConsoleTheme.Highlight : ConsoleTheme.Normal;

                screenRenderer.WriteAt(5, 12 + index, $"{attribute.Key,-14}", color);
                screenRenderer.WriteAt(20, 12 + index, $"{baseValue,4}", color);
                screenRenderer.WriteAt(25, 12 + index, $"{(bonus >= 0 ? "+" : "")}{bonus,4}", bonus > 0 ? ConsoleTheme.Bonus : bonus < 0 ? ConsoleTheme.Negative : ConsoleTheme.Secondary);
                screenRenderer.WriteAt(31, 12 + index, $"={calculatedValue,4}", isSelected ? ConsoleTheme.Heading : ConsoleTheme.Normal);

                index++;
            }

            var selectedAttribute = _attributeNavigation.SelectedItem?.Value;
            if (selectedAttribute.HasValue)
            {
                var baseValue = _character.BaseAttributes.Attributes[selectedAttribute.Value];
                var calculatedValue = _calculatedStats.Attributes[selectedAttribute.Value];
                var bonus = calculatedValue - baseValue;

                if (bonus != 0)
                {
                    screenRenderer.WriteAt(5, 24, "── Attribute Bonuses ──────────", ConsoleTheme.Heading);
                    // Item bonus details will go here later.
                }
            }
        }

        private void RenderCombatStats(ConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(42, 8, 38, 30, "Combat Stats", _selectedPanel == InventoryPanel.CombatStats);

            var selectedStat = _combatStatNavigation.SelectedItem?.Value;

            var stats = new Dictionary<CombatStatType, double>
            {
                [CombatStatType.MaxHealth] = _calculatedStats.CombatStats.MaxHealth,
                [CombatStatType.AttackDamage] = _calculatedStats.CombatStats.AttackDamage,
                [CombatStatType.AbilityPower] = _calculatedStats.CombatStats.AbilityPower,
                [CombatStatType.Armor] = _calculatedStats.CombatStats.Armor,
                [CombatStatType.MagicResistance] = _calculatedStats.CombatStats.MagicResistance
            };

            int index = 0;

            foreach (var stat in stats)
            {
                var isSelected = selectedStat == stat.Key;
                var color = isSelected ? ConsoleTheme.Highlight : ConsoleTheme.Normal;

                screenRenderer.WriteAt(46, 12 + index * 2, $"{stat.Key.GetDescription(),-20}", color);
                screenRenderer.WriteAt(68, 12 + index * 2, $"{stat.Value,5}", isSelected ? ConsoleTheme.Heading : ConsoleTheme.Normal);

                index++;
            }

            screenRenderer.WriteAt(46, 24, $"── {selectedStat?.GetDescription()} Bonuses ──", ConsoleTheme.Heading);

            //TODO what is this shit
            if (selectedStat == CombatStatType.AttackDamage)
            {
                screenRenderer.WriteAt(46, 26, "Iron Longsword", ConsoleTheme.Normal);
                screenRenderer.WriteAt(72, 26, "+15", ConsoleTheme.Bonus);
                screenRenderer.WriteAt(46, 27, "Enchantment", ConsoleTheme.Normal);
                screenRenderer.WriteAt(72, 27, "+10%", ConsoleTheme.Bonus);
            }
        }

        private void RenderInventory(ConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(82, 8, 76, 30, "Inventory", _selectedPanel == InventoryPanel.Inventory);

            screenRenderer.WriteAt(86, 11, "EQUIPPED", ConsoleTheme.Heading);
            screenRenderer.WriteAt(86, 12, "------------------------------", ConsoleTheme.Normal);

            screenRenderer.WriteAt(122, 11, "INVENTORY", ConsoleTheme.Heading);
            screenRenderer.WriteAt(122, 12, "------------------------------", ConsoleTheme.Normal);
        }

        private void RenderFooter(ConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(2, 39, 156, 5, "Controls");

            screenRenderer.WriteAt(
                7, 41, "[UP/DOWN] Navigate Panel Items",
                ConsoleTheme.Accent);

            screenRenderer.WriteAt(
                40, 41, "[LEFT/RIGHT] Select Panel",
                ConsoleTheme.Accent);

            screenRenderer.WriteAt(
                73, 41, "[ESC] Return to Main menu",
                ConsoleTheme.Accent);
        }
    }
}
