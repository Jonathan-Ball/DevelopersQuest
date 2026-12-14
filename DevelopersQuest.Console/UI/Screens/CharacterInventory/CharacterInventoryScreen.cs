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
using DevelopersQuest.Rendering.Renderers;
using DevelopersQuest.Rendering.Terminal;
using Spectre.Console;
using static PlayerModelFactory;

namespace DevelopersQuest.Console.UI.Screens.CharacterInventory
{
    public class CharacterInventoryScreen : Screen
    {
        private const int AttributesPanelWidth = 50;
        private const int CombatStatsPanelWidth = 50;
        private const int InventoryPanelX = ConsoleLayout.Margin;
        private const int InventoryPanelWidth = ConsoleLayout.ContentWidth - AttributesPanelWidth - CombatStatsPanelWidth - 4;
        private const int AttributesPanelX = InventoryPanelX + InventoryPanelWidth + 2;
        private const int CombatStatsPanelX = AttributesPanelX + AttributesPanelWidth + 2;
        private const int InventoryListX = InventoryPanelX + 4;
        private const int EquippedAreaX = InventoryPanelX + 44;
        private const int InventoryListTopRow = 13;      // first item row; the row above is kept for the "more above" marker
        private const int InventoryListRowCount = 28;    // rows 14 to 42; the row below is kept for the "more below" marker


        public event Action<Item>? OnInspectItem;

        private InventoryPanel _selectedPanel = InventoryPanel.Inventory;
        private readonly Character _character;
        private readonly CombatEngine _combatEngine;
        private CalculatedCharacterStats _calculatedStats;
        private bool _isInventoryFocused;
        private readonly NavigationController<DevelopersQuest.Core.Character.Attribute> _attributeNavigation;
        private readonly NavigationController<CombatStatType> _combatStatNavigation;
        private readonly NavigationController<InventoryItem> _inventoryNavigation;
        private InventoryFocus _selectedInventoryFocus = InventoryFocus.Inventory;
        private readonly PlayerModelRenderer _modelRenderer = new();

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

            _inventoryNavigation.VisibleCount = InventoryListRowCount; 
            _inventoryNavigation.WrapAround = false;
        }

        private void TESTInventory()
        {
            // Replaces the hardcoded test items in CharacterInventoryScreen:
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.SmallHealthPotion), 3);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.IronSword), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.SteelSword), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.SteelGreaves), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.LargeHealthPotion), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.SmallManaPotion), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.LargeManaPotion), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.LargePoisonVial), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.SmallPoisonVial), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.IronHelmet), 1);
            _character.Inventory.AddItem(ItemCatalog.Create(ItemType.SteelHelmet), 1);
        }

        private void MoveToPreviousPanel()
        {
            if (_selectedPanel > InventoryPanel.Inventory)
                _selectedPanel--;
        }
        private void MoveToNextPanel()
        {
            if (_selectedPanel < InventoryPanel.CombatStats)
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
                    _selectedInventoryFocus = InventoryFocus.Inventory;
                    break;
                case ConsoleKey.RightArrow:
                    _selectedInventoryFocus = InventoryFocus.Equipped;
                    break;
                case ConsoleKey.UpArrow:
                    if (_isInventoryFocused && _selectedInventoryFocus == InventoryFocus.Inventory) _inventoryNavigation.MoveUp();
                    break;
                case ConsoleKey.DownArrow:
                    if (_isInventoryFocused && _selectedInventoryFocus == InventoryFocus.Inventory) _inventoryNavigation.MoveDown();
                    break;
                case ConsoleKey.PageUp:
                    if (_selectedInventoryFocus == InventoryFocus.Inventory) _inventoryNavigation.PageUp();
                    break;
                case ConsoleKey.PageDown:
                    if (_selectedInventoryFocus == InventoryFocus.Inventory) _inventoryNavigation.PageDown();
                    break;
                case ConsoleKey.Home:
                    if (_selectedInventoryFocus == InventoryFocus.Inventory) _inventoryNavigation.MoveToStart();
                    break;
                case ConsoleKey.End:
                    if (_selectedInventoryFocus == InventoryFocus.Inventory) _inventoryNavigation.MoveToEnd();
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
            screenRenderer.DrawPanel(ConsoleLayout.Margin, ConsoleLayout.HeaderY, ConsoleLayout.ContentWidth, ConsoleLayout.HeaderHeight, "Developers Quest");
            screenRenderer.WriteAt(5, 3, $"CHARACTER: {_character.Name.ToUpper()}", GameColorPalette.Heading);
            screenRenderer.WriteAt(150, 3, $"LEVEL: {_character.Level}", GameColorPalette.Accent);
            screenRenderer.WriteAt(5, 4, $"Carry Capacity: {_character.CarryCapacity:0.0} kg", GameColorPalette.Normal);
        }
        private void RenderAttributes(SpectreConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(AttributesPanelX, ConsoleLayout.BodyY, AttributesPanelWidth, ConsoleLayout.BodyHeight, "Base Attributes", _selectedPanel == InventoryPanel.Attributes);

            int index = 0;

            foreach (var attribute in _character.BaseAttributes.Attributes)
            {
                var baseValue = attribute.Value;
                var calculatedValue = _calculatedStats.Attributes[attribute.Key];
                var bonus = calculatedValue - baseValue;
                var isSelected = _attributeNavigation.SelectedItem?.Value == attribute.Key;
                var color = isSelected ? GameColorPalette.Highlight : GameColorPalette.Normal;

                screenRenderer.WriteAt(AttributesPanelX + 5, 12 + index, $"{attribute.Key,-14}", color);
                screenRenderer.WriteAt(AttributesPanelX + 22, 12 + index, $"{baseValue,4}", color);
                screenRenderer.WriteAt(AttributesPanelX + 28, 12 + index, $"{(bonus >= 0 ? "+" : "")}{bonus,4}", bonus > 0 ? GameColorPalette.Bonus : bonus < 0 ? GameColorPalette.Negative : GameColorPalette.Secondary);
                screenRenderer.WriteAt(AttributesPanelX + 35, 12 + index, $"={calculatedValue,4}", isSelected ? GameColorPalette.Heading : GameColorPalette.Normal);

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
                    screenRenderer.WriteAt(AttributesPanelX + 5, 24, "── Attribute Bonuses ──────────", GameColorPalette.Heading);
                }
            }
        }
        private void RenderCombatStats(SpectreConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(CombatStatsPanelX, ConsoleLayout.BodyY, CombatStatsPanelWidth, ConsoleLayout.BodyHeight, "Combat Stats", _selectedPanel == InventoryPanel.CombatStats);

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

                screenRenderer.WriteAt(CombatStatsPanelX + 4, 12 + index * 2, $"{stat.Key.GetDescription(),-20}", color);
                screenRenderer.WriteAt(CombatStatsPanelX + 32, 12 + index * 2, $"{stat.Value,5}", isSelected ? GameColorPalette.Heading : GameColorPalette.Normal);

                index++;
            }

            screenRenderer.WriteAt(CombatStatsPanelX + 4, 24, $"── {selectedStat?.GetDescription()} Bonuses ──", GameColorPalette.Heading);

            if (selectedStat == CombatStatType.AttackDamage)
            {
                screenRenderer.WriteAt(CombatStatsPanelX + 4, 26, "Iron Longsword", GameColorPalette.Normal);
                screenRenderer.WriteAt(CombatStatsPanelX + 30, 26, "+15", GameColorPalette.Bonus);
                screenRenderer.WriteAt(CombatStatsPanelX + 4, 27, "Enchantment", GameColorPalette.Normal);
                screenRenderer.WriteAt(CombatStatsPanelX + 30, 27, "+10%", GameColorPalette.Bonus);
            }
        }
        private void RenderInventory(SpectreConsoleRenderer screenRenderer)
        {
            screenRenderer.DrawPanel(InventoryPanelX, ConsoleLayout.BodyY, InventoryPanelWidth, ConsoleLayout.BodyHeight, "Inventory", _selectedPanel == InventoryPanel.Inventory);

            screenRenderer.WriteAt(InventoryListX, 11, "INVENTORY ITEMS", _selectedInventoryFocus == InventoryFocus.Inventory && _isInventoryFocused ? GameColorPalette.Heading : GameColorPalette.Highlight);
            screenRenderer.WriteAt(InventoryListX, 12, "------------------------------", GameColorPalette.Normal);

            var selectedItem = _inventoryNavigation.SelectedItem?.Value;

            int index = 0;
            foreach (var visible in _inventoryNavigation.VisibleItems)
            {
                int row = InventoryListTopRow + (visible.Index - _inventoryNavigation.ScrollOffset);
                var isSelected = _isInventoryFocused && _selectedInventoryFocus == InventoryFocus.Inventory && visible.IsSelected;
                var rarityColor = GameColorPalette.ForRarity(visible.Item.Value.Item.Rarity);

                if (isSelected)
                    screenRenderer.FillRect(InventoryListX, row, 40, 1, ' ', null, GameColorPalette.SelectionBackground);

                Color? background = isSelected ? GameColorPalette.SelectionBackground : null;

                screenRenderer.WriteAt(InventoryListX, row, $"{(isSelected ? "> " : "  ")}{visible.Item.Label,-24}", rarityColor, background);
                screenRenderer.WriteAt(InventoryListX + 28, row, $"x{visible.Item.Value.Quantity}", isSelected ? GameColorPalette.Highlight : GameColorPalette.Secondary, background);
            }

            if (_inventoryNavigation.HasMoreAbove)
                screenRenderer.WriteAt(InventoryListX, InventoryListTopRow - 1, "▲ more", GameColorPalette.Secondary);

            if (_inventoryNavigation.HasMoreBelow)
                screenRenderer.WriteAt(InventoryListX, InventoryListTopRow + InventoryListRowCount, "▼ more", GameColorPalette.Secondary);

            _modelRenderer.SetShape(PlayerBodyShape.FromAttributes(_calculatedStats.Attributes));
            _modelRenderer.Render(screenRenderer, EquippedAreaX - 2, 11, 54, 30);
        }
        private void RenderFooter(SpectreConsoleRenderer screenRenderer)
        {
            ScreenFrame.Controls(screenRenderer);

            if (_selectedPanel == InventoryPanel.Inventory)
            {
                if (!_isInventoryFocused)
                {
                    screenRenderer.WriteAt(7, ScreenFrame.ControlsTextY, "[ENTER] Enter Inventory", GameColorPalette.Accent);
                }
                else if (_inventoryNavigation.SelectedItem != null)
                {
                    screenRenderer.WriteAt(7, ScreenFrame.ControlsTextY, "[ESC] Exit Inventory", GameColorPalette.Accent);
                    screenRenderer.WriteAt(40, ScreenFrame.ControlsTextY, "[I] Inspect Item", GameColorPalette.Accent);
                }
                else
                {
                    screenRenderer.WriteAt(7, ScreenFrame.ControlsTextY, "[ESC] Exit Inventory", GameColorPalette.Accent);
                }
            }
            else
            {
                screenRenderer.WriteAt(7, ScreenFrame.ControlsTextY, "[UP/DOWN] Navigate Panel Items", GameColorPalette.Accent);
                screenRenderer.WriteAt(40, ScreenFrame.ControlsTextY, "[LEFT/RIGHT] Select Panel", GameColorPalette.Accent);
            }

            screenRenderer.WriteAt(73, ScreenFrame.ControlsTextY, "[ESC] Return to Main Menu", GameColorPalette.Accent);
        }
        public override void Update()
        {
            _modelRenderer.Update();
        }
    }
}
