using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Engines;
using DevelopersQuest.Core.Extensions;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Items.Inventory;
using DevelopersQuest.Core.Stats;
using DevelopersQuest.UI.Kit;
using Stride.Shaders.Parsing.SDSL.AST;
using Stride.UI;
using Stride.UI.Controls;
using Stride.UI.Panels;
using System;
using System.Linq;

namespace DevelopersQuest.UI.Screens;

/// <summary>
/// One humanoid's bag, the selected item, and their calculated stats.
/// Owns ALL of its own behaviour (select, equip, unequip, drop, recalculate).
/// The outside world only hears CloseRequested.
///
/// Takes a Humanoid, not a Player: a companion or shopkeeper bag works the same way.
/// </summary>
public sealed class InventoryScreen : IScreen
{
    private readonly UiKit _ui;
    private readonly Humanoid _owner;
    private readonly CombatEngine _combatEngine;

    // The three columns are built once; only their CONTENTS are rebuilt on Refresh.
    private readonly StackPanel _itemList;
    private readonly StackPanel _details;
    private readonly StackPanel _stats;
    private readonly TextBlock _message;
    private readonly StackPanel _itemRows;
    private InventoryItem? _selected;

    public string Name => "Inventory";
    public UIElement Root { get; }
    public bool PausesGame => false;
    public bool DimsBackground => true;

    public event Action? CloseRequested;

    public InventoryScreen(UiKit ui, Humanoid owner, CombatEngine combatEngine)
    {
        _ui = ui;
        _owner = owner;
        _combatEngine = combatEngine;

        _itemList = ui.Column(UiTheme.InventoryListWidth);
        _details = ui.Column(UiTheme.InventoryDetailsWidth);
        _stats = ui.Column(UiTheme.InventoryStatsWidth);
        _message = ui.Label(string.Empty, color: UiTheme.InkHover, alignment: HorizontalAlignment.Center);

        _itemRows = new StackPanel { Orientation = Orientation.Vertical, HorizontalAlignment = HorizontalAlignment.Stretch };

        _itemList.Children.Add(ui.Label("Items", color: UiTheme.TitleRed));
        _itemList.Children.Add(ui.VerticalScroll(_itemRows, UiTheme.InventoryListHeight));

        var columns = ui.HorizontalStack();
        columns.Children.Add(_itemList);
        columns.Children.Add(_details);
        columns.Children.Add(_stats);

        var content = ui.VerticalStack(new Thickness(0, UiTheme.MenuContentTop, 0, 0));
        content.Children.Add(ui.Heading($"{owner.Name}'s Inventory"));
        content.Children.Add(ui.Divider());
        content.Children.Add(columns);
        content.Children.Add(_message);
        content.Children.Add(ui.MenuButton("Back", () => CloseRequested?.Invoke()));

        Root = ui.Panel(UiTheme.InventoryPanelWidth, UiTheme.InventoryPanelHeight, content, UiTheme.Parchment, UiTheme.PanelBorder);

        Refresh();
    }

    // ── Actions ─────────────────────────────────────────────────────────

    private void Select(InventoryItem entry)
    {
        _selected = entry;
        _message.Text = string.Empty;
        Refresh();
    }

    private void ToggleEquip()
    {
        if (_selected?.Item is not EquipmentItem equipment) return;

        if (_owner.Equipment.IsEquipped(equipment))
        {
            _owner.Equipment.Unequip(equipment);
            _message.Text = $"Unequipped {equipment.Name}.";
        }
        else
        {
            EquipResult result = _owner.Equip(_selected);

            if (!result.Success) _message.Text = result.Error ?? "Couldn't equip that.";
            else if (result.Removed.Count == 0) _message.Text = $"Equipped {equipment.Name}.";
            else _message.Text = $"Equipped {equipment.Name} (replaced {string.Join(", ", result.Removed.Select(r => r.Name))}).";
        }

        Refresh();
    }

    private void DropSelected()
    {
        if (_selected is null) return;

        string name = _selected.Item.Name ?? "item";   // grab it before the item is gone
        DropResult result = _owner.Drop(_selected);

        if (!result.Success)
        {
            _message.Text = result.Error ?? "Couldn't drop that.";
            return;   // nothing changed, so nothing to refresh
        }

        _message.Text = result.UnequippedFrom is { } slot
            ? $"Dropped {name} (unequipped from {ItemText.SlotName(slot)})."
            : $"Dropped {name}.";

        if (!_owner.Inventory.ContainsItem(_selected)) _selected = null;

        Refresh();
    }

    // ── Drawing ─────────────────────────────────────────────────────────

    /// <summary>Rebuilds everything from the model. Called after every change: simple and always correct.</summary>
    private void Refresh()
    {
        RefreshItemList();
        RefreshDetails();
        RefreshStats();
    }

    private void RefreshItemList()
    {
        _itemRows.Children.Clear();

        if (_owner.Inventory.Items.Count == 0)
        {
            _itemRows.Children.Add(_ui.Label("Your bag is empty."));
            return;
        }

        foreach (var entry in _owner.Inventory.Items)
            _itemRows.Children.Add(_ui.ListRow(RowText(entry), () => Select(entry)));
    }

    private string RowText(InventoryItem entry)
    {
        string text = entry.Item.Name ?? "Unnamed item";

        if (entry.Quantity > 1) text += $" x{entry.Quantity}";

        if (entry.Item is EquipmentItem item)
        {
            var slot = _owner.Equipment.SlotOf(item);
            if (slot is not null)
            {
                var slotName = ItemText.SlotName((EquipmentSlot)slot);
                text += $" [{slotName}]";
            }
        }

        // CHALLENGE 2: equipped items get their slot as a suffix: "Iron Helmet [Head]".
        // Hints: Equipment.SlotOf, ItemText.SlotName. Only EquipmentItems can be equipped.

        return text;
    }

    private void RefreshDetails()
    {
        _details.Children.Clear();

        if (_selected is null)
        {
            _details.Children.Add(_ui.Label("Select an item."));
            return;
        }

        Item item = _selected.Item;

        _details.Children.Add(_ui.Label(item.Name ?? "Unnamed item", size: UiTheme.MenuItemSize, color: UiTheme.TitleRed));
        _details.Children.Add(_ui.Label(ItemText.Subtitle(item)));

        if (ItemText.BaseName(item) is { } baseName)
            _details.Children.Add(_ui.Label($"({baseName})"));

        foreach (var line in ItemText.BaseStatLines(item))
            _details.Children.Add(_ui.Label(line));

        foreach (var line in ItemText.BonusLines(item))
            _details.Children.Add(_ui.Label(line));

        if (!string.IsNullOrWhiteSpace(item.Description))
        {
            var description = _ui.Label(item.Description);
            description.WrapText = true;
            _details.Children.Add(description);
        }

        // Actions for the selected item
        if (item is EquipmentItem equipment)
        {
            var equipText = _owner.Equipment.IsEquipped(equipment) ? "Unequip" : "Equip";
            _details.Children.Add(_ui.MenuButton(equipText, ToggleEquip));
        }

        _details.Children.Add(_ui.MenuButton("Drop", DropSelected));
    }

    private void RefreshStats()
    {
        _stats.Children.Clear();

        // Recalculated every refresh: it's a handful of sums, so no caching needed.
        CalculatedCharacterStats calculated = _combatEngine.CalculateStats(_owner);
        CombatStats combat = calculated.CombatStats;

        _stats.Children.Add(_ui.Label("Stats", color: UiTheme.TitleRed));
        _stats.Children.Add(_ui.Label($"Health {_owner.CurrentHealth} / {combat.MaxHealth:0}"));
        _stats.Children.Add(_ui.Label($"Attack Damage {combat.AttackDamage:0}"));
        _stats.Children.Add(_ui.Label($"Magic Damage {combat.MagicDamage:0}"));
        _stats.Children.Add(_ui.Label($"Armour {combat.Armor:0}"));
        _stats.Children.Add(_ui.Label($"Magic Resistance {combat.MagicResistance:0}"));

        _stats.Children.Add(_ui.Label("Attributes", color: UiTheme.TitleRed));

        // STRETCH CHALLENGE: show what gear adds, e.g. "Strength 22 (+2)".
        // Hint: compare against _owner.BaseAttributes.GetValue(attribute).
        foreach (var (attribute, value) in calculated.Attributes)
        {
            var baseAttribute = _owner.BaseAttributes.GetValue(attribute);
            var sign = '+';
            if (baseAttribute > value) sign = '-';
            _stats.Children.Add(_ui.Label($"{attribute.GetDescription()} {value:0} {sign}{baseAttribute}"));
        }
    }
}
