using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Console.UI.Navigation;
using DevelopersQuest.Console.UI.Navigation.Enums;
using DevelopersQuest.Core.Character;
using DevelopersQuest.Core.Engines;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Consumables;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;
using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Terminal;

namespace DevelopersQuest.Console.UI.Screens.CharacterInventory
{
    public class CharacterInventoryScreen : Screen
    {
        public event Action<Item> OnInspectItem;

        private InventoryPanel _selectedPanel = InventoryPanel.Attributes;
        private readonly Character _character;
        private readonly CombatEngine _combatEngine;
        private CalculatedCharacterStats _calculatedStats;
        private bool _isInventoryFocused;
        private readonly NavigationController<DevelopersQuest.Core.Character.Attribute> _attributeNavigation;
        private readonly NavigationController<CombatStatType> _combatStatNavigation;
        private readonly NavigationController<InventoryItem> _inventoryNavigation;
        private InventoryFocus _selectedInventoryFocus = InventoryFocus.Equipped;

        public CharacterInventoryScreen(Character character, CombatEngine combatEngine)
        {
            _character = character;
            _combatEngine = combatEngine;
            _calculatedStats = _combatEngine.CalculateStats(_character);
            var attributeItems = Enum.GetValues<DevelopersQuest.Core.Character.Attribute>().Select(item => new NavigationItem<DevelopersQuest.Core.Character.Attribute>(item, item.GetDescription())).ToList();
            var combatStatItems = Enum.GetValues<CombatStatType>().Select(item => new NavigationItem<CombatStatType>(item, item.GetDescription())).ToList();

            TESTInventory();

            //var equipmentItems = Enum.GetValues<EquipmentItem>().Select(item => new NavigationItem<EquipmentItem>(item, item.GetDescription())).ToList();
            var inventoryItems = _character.Inventory.Items.Select(item => new NavigationItem<InventoryItem>(item, item?.Item?.Name ?? string.Empty)).ToList();
            _attributeNavigation = new NavigationController<DevelopersQuest.Core.Character.Attribute>(attributeItems);
            _combatStatNavigation = new NavigationController<CombatStatType>(combatStatItems);
            //_equipmentNavigation = new NavigationController<EquipmentItem>(attributeItems);
            _inventoryNavigation = new NavigationController<InventoryItem>(inventoryItems);
        }

        private void TESTInventory()
        {
            // Replaces the hardcoded test items in CharacterInventoryScreen:
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.SmallHealthPotion), 3);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.IronSword), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.SteelSword), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.LargeHealthPotion), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.SmallManaPotion), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.LargeManaPotion), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.LargePoisonVial), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.SmallPoisonVial), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.IronHelmet), 1);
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
            if (_selectedPanel == InventoryPanel.Inventory && _isInventoryFocused)
            {
                HandleInventoryInput(key.Key);
                return;
            }
            switch (key.Key)
            {
                case ConsoleKey.LeftArrow:
                    MoveToPreviousPanel();
                    return;
                case ConsoleKey.RightArrow:
                    MoveToNextPanel();
                    return;
                case ConsoleKey.Escape:
                    RequestBack();
                    return;
                case ConsoleKey.Enter:
                    if (_selectedPanel == InventoryPanel.Inventory) _isInventoryFocused = true;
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
                    HandleInventoryInput(key.Key);
                    break;
                default:
                    break;
            }
        }
        private void HandleInventoryInput(ConsoleKey key)
        {
            switch (key)
            {
                case ConsoleKey.Escape:
                    _isInventoryFocused = false;
                    break;
                case ConsoleKey.LeftArrow:
                    _selectedInventoryFocus = InventoryFocus.Equipped;
                    break;
                case ConsoleKey.RightArrow:
                    _selectedInventoryFocus = InventoryFocus.Inventory;
                    break;
                case ConsoleKey.UpArrow:
                    if (_selectedInventoryFocus == InventoryFocus.Inventory) _inventoryNavigation.MoveUp();
                    break;
                case ConsoleKey.DownArrow:
                    if (_selectedInventoryFocus == InventoryFocus.Inventory) _inventoryNavigation.MoveDown();
                    break;
                case ConsoleKey.I:
                    if (_selectedInventoryFocus == InventoryFocus.Inventory && _inventoryNavigation.SelectedItem != null) OnInspectItem?.Invoke(_inventoryNavigation.SelectedItem.Value.Item);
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
        public override void Render(SpectreConsoleRenderer screenRenderer)
        {
            RenderHeader(screenRenderer);
            RenderAttributes(screenRenderer);
            RenderCombatStats(screenRenderer);
            RenderInventory(screenRenderer);
            RenderFooter(screenRenderer);
        }
        private void RenderHeader(SpectreConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(2, 1, 156, 6, "Developers Quest");
            screenRenderer.WriteAt(5, 3, $"CHARACTER: {_character.Name.ToUpper()}", GameColorPalette.Heading);
            screenRenderer.WriteAt(110, 3, $"LEVEL: {_character.Level}", GameColorPalette.Accent);
            screenRenderer.WriteAt(5, 4, $"Carry Capacity: {_character.CarryCapacity:0.0} kg", GameColorPalette.Normal);
        }
        private void RenderAttributes(SpectreConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(2, 8, 38, 30, "Base Attributes", _selectedPanel == InventoryPanel.Attributes);

            int index = 0;

            foreach (var attribute in _character.BaseAttributes.Attributes)
            {
                var baseValue = attribute.Value;
                var calculatedValue = _calculatedStats.Attributes[attribute.Key];
                var bonus = calculatedValue - baseValue;
                var isSelected = _attributeNavigation.SelectedItem?.Value == attribute.Key;
                var color = isSelected ? GameColorPalette.Highlight : GameColorPalette.Normal;

                screenRenderer.WriteAt(5, 12 + index, $"{attribute.Key,-14}", color);
                screenRenderer.WriteAt(20, 12 + index, $"{baseValue,4}", color);
                screenRenderer.WriteAt(25, 12 + index, $"{(bonus >= 0 ? "+" : "")}{bonus,4}", bonus > 0 ? GameColorPalette.Bonus : bonus < 0 ? GameColorPalette.Negative : GameColorPalette.Secondary);
                screenRenderer.WriteAt(31, 12 + index, $"={calculatedValue,4}", isSelected ? GameColorPalette.Heading : GameColorPalette.Normal);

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
                    screenRenderer.WriteAt(5, 24, "── Attribute Bonuses ──────────", GameColorPalette.Heading);
                    // Item bonus details will go here later.
                }
            }
        }
        private void RenderCombatStats(SpectreConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(42, 8, 38, 30, "Combat Stats", _selectedPanel == InventoryPanel.CombatStats);

            var selectedStat = _combatStatNavigation.SelectedItem?.Value;

            var stats = new Dictionary<CombatStatType, double>
            {
                [CombatStatType.MaxHealth] = _calculatedStats.CombatStats.MaxHealth,
                [CombatStatType.AttackDamage] = _calculatedStats.CombatStats.AttackDamage,
                [CombatStatType.MagicDamage] = _calculatedStats.CombatStats.MagicDamage,
                [CombatStatType.Armor] = _calculatedStats.CombatStats.Armor,
                [CombatStatType.MagicResistance] = _calculatedStats.CombatStats.MagicResistance
            };

            int index = 0;

            foreach (var stat in stats)
            {
                var isSelected = selectedStat == stat.Key;
                var color = isSelected ? GameColorPalette.Highlight : GameColorPalette.Normal;

                screenRenderer.WriteAt(46, 12 + index * 2, $"{stat.Key.GetDescription(),-20}", color);
                screenRenderer.WriteAt(68, 12 + index * 2, $"{stat.Value,5}", isSelected ? GameColorPalette.Heading : GameColorPalette.Normal);

                index++;
            }

            screenRenderer.WriteAt(46, 24, $"── {selectedStat?.GetDescription()} Bonuses ──", GameColorPalette.Heading);

            //TODO what is this shit
            if (selectedStat == CombatStatType.AttackDamage)
            {
                screenRenderer.WriteAt(46, 26, "Iron Longsword", GameColorPalette.Normal);
                screenRenderer.WriteAt(72, 26, "+15", GameColorPalette.Bonus);
                screenRenderer.WriteAt(46, 27, "Enchantment", GameColorPalette.Normal);
                screenRenderer.WriteAt(72, 27, "+10%", GameColorPalette.Bonus);
            }
        }
        private void RenderInventory(SpectreConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(82, 8, 76, 30, "Inventory", _selectedPanel == InventoryPanel.Inventory);

            screenRenderer.WriteAt(86, 11, "EQUIPPED", _selectedInventoryFocus == InventoryFocus.Equipped && _isInventoryFocused ? GameColorPalette.Heading : GameColorPalette.Highlight);
            screenRenderer.WriteAt(86, 12, "------------------------------", GameColorPalette.Normal);




            screenRenderer.WriteAt(122, 11, "INVENTORY", _selectedInventoryFocus == InventoryFocus.Inventory && _isInventoryFocused ? GameColorPalette.Heading : GameColorPalette.Highlight);
            screenRenderer.WriteAt(122, 12, "------------------------------", GameColorPalette.Normal);

            var selectedItem = _inventoryNavigation.SelectedItem?.Value;

            int index = 0;

            foreach (var item in _inventoryNavigation.Items)
            {
                var isSelected = _isInventoryFocused && _selectedInventoryFocus == InventoryFocus.Inventory && selectedItem == item.Value;

                var color = isSelected ? GameColorPalette.Highlight : GameColorPalette.Normal;

                screenRenderer.WriteAt(122, 13 + index, $"{item.Label,-16} x{item.Value.Quantity}", color);

                index++;
            }
        }
        private void RenderFooter(SpectreConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(2, 39, 156, 5, "Controls");

            //TODO maybe need work when adding equipment 
            if (_selectedPanel == InventoryPanel.Inventory)
            {
                if (!_isInventoryFocused)
                {
                    screenRenderer.WriteAt(7, 41, "[ENTER] Enter Inventory", GameColorPalette.Accent);
                }
                else if (_inventoryNavigation.SelectedItem != null)
                {
                    screenRenderer.WriteAt(7, 41, "[ESC] Exit Inventory", GameColorPalette.Accent);
                    screenRenderer.WriteAt(40, 41, "[I] Inspect Item", GameColorPalette.Accent);
                }
                else
                {
                    screenRenderer.WriteAt(7, 41, "[ESC] Exit Inventory", GameColorPalette.Accent);
                }
            }
            else
            {
                screenRenderer.WriteAt(7, 41, "[UP/DOWN] Navigate Panel Items", GameColorPalette.Accent);
                screenRenderer.WriteAt(40, 41, "[LEFT/RIGHT] Select Panel", GameColorPalette.Accent);
            }

            screenRenderer.WriteAt(73, 41, "[ESC] Return to Main Menu", GameColorPalette.Accent);
        }
    }
}
