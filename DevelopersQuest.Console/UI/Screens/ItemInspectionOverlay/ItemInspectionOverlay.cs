using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Core.Extensions;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Consumables;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;
using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Renderers;
using DevelopersQuest.Rendering.Terminal;
using System.Text.RegularExpressions;

namespace DevelopersQuest.Console.UI.Screens.ItemInspectionOverlay;

public class ItemInspectionOverlay : Screen
{
    private readonly Item _item;
    private readonly ItemPreviewRenderer _previewRenderer;

    public override bool IsOverlay => true;

    public ItemInspectionOverlay(Item item)
    {
        _item = item;
        _previewRenderer = new(_item);
    }

    public override void Render(SpectreConsoleRenderer renderer)
    {
        int x = (ConsoleLayout.Width - ConsoleLayout.OverlayWidth) / 2;
        int y = (ConsoleLayout.Height - ConsoleLayout.OverlayHeight) / 2;

        renderer.FillRect(x, y, ConsoleLayout.OverlayWidth, ConsoleLayout.OverlayHeight);

        renderer.DrawPanel(x, y, ConsoleLayout.OverlayWidth, ConsoleLayout.OverlayHeight, "Item Inspection", false, GameColorPalette.SelectedBorder);

        int contentX = x + 2;
        int contentY = y + 2;
        int contentWidth = ConsoleLayout.OverlayWidth - 4;
        int contentHeight = ConsoleLayout.OverlayHeight - 5;
        int gap = 2;

        int previewWidth = (int)(contentWidth * 0.58);
        int infoWidth = contentWidth - previewWidth - gap;

        RenderPreview(renderer, contentX, contentY, previewWidth, contentHeight);
        RenderItemStats(renderer, contentX + previewWidth + gap, contentY, infoWidth, contentHeight);

        renderer.WriteAt(x + 3, y + ConsoleLayout.OverlayHeight - 2, "[ESC / I] Close", GameColorPalette.Highlight);
    }
    private void RenderPreview(
    SpectreConsoleRenderer renderer,
    int x,
    int y,
    int width,
    int height)
    {
        renderer.DrawPanel(x, y, width, height, "Preview");
        _previewRenderer.Render(renderer, x + 2, y + 2, width - 4, height - 3);
    }

    private void RenderItemStats(
    SpectreConsoleRenderer renderer,
    int x,
    int y,
    int width,
    int height)
    {
        //renderer.DrawPanel(x, y, width, height, "Item Information");

        //int cx = x + 3;
        //int cw = width - 6;
        //int row = y + 2;

        //renderer.WriteAt(cx, row++, _item.Name ?? "Unknown Item", GameColorPalette.ForRarity(_item.Rarity));
        //row += renderer.WriteWrapped(cx, row, cw, _item.Description ?? string.Empty, GameColorPalette.Secondary, 3);
        //row++;

        //renderer.DrawDivider(cx, row++, cw, "General");
        //renderer.DrawRow(cx, row++, cw, "Type", _item.ItemType.GetDescription());
        //renderer.DrawRow(cx, row++, cw, "Rarity", _item.Rarity.ToString(), valueColor: GameColorPalette.ForRarity(_item.Rarity));
        //renderer.DrawRow(cx, row++, cw, "Weight", $"{_item.Weight:0.0} kg");
        //renderer.DrawRow(cx, row++, cw, "Value", $"{_item.Value} gold");

        //if (_item is EquipmentItem equipment)
        //{
        //    if (equipment.CombatStatModifiers.Count > 0)
        //    {
        //        row++;
        //        renderer.DrawDivider(cx, row++, cw, "Combat");

        //        foreach (var m in equipment.CombatStatModifiers)
        //            renderer.DrawRow(cx, row++, cw, Pretty(m.Target.ToString()), FormatModifier(m.ModifierValue, m.ModifierType),
        //                             valueColor: m.ModifierValue >= 0 ? GameColorPalette.Bonus : GameColorPalette.Negative);
        //    }

        //    if (equipment.AttributeModifiers.Count > 0)
        //    {
        //        row++;
        //        renderer.DrawDivider(cx, row++, cw, "Attributes");

        //        foreach (var m in equipment.AttributeModifiers)
        //            renderer.DrawRow(cx, row++, cw, Pretty(m.Target.ToString()), FormatModifier(m.ModifierValue, m.ModifierType),
        //                             valueColor: m.ModifierValue >= 0 ? GameColorPalette.Bonus : GameColorPalette.Negative);
        //    }
        //}

        //if (_item is Consumable consumable && consumable.Effects.Count > 0)
        //{
        //    row++;
        //    renderer.DrawDivider(cx, row++, cw, "Effects");

        //    foreach (var e in consumable.Effects)
        //        renderer.DrawRow(cx, row++, cw, Pretty(e.Type.ToString()),
        //                         e.DurationSeconds > 0 ? $"{e.Amount:0} for {e.DurationSeconds:0}s" : $"{e.Amount:0}",
        //                         valueColor: GameColorPalette.Bonus);
        //}
    }

    private static string FormatModifier(double value, ModifierType type) =>
        $"{(value >= 0 ? "+" : "")}{value:0.##}{(type == ModifierType.Percentage ? "%" : "")}";

    private static string Pretty(string pascalCase) =>
        Regex.Replace(pascalCase, "(?<!^)([A-Z])", " $1");

    public override void HandleInput(ConsoleKeyInfo key)
    {
        switch (key.Key)
        {
            case ConsoleKey.Escape:
                RequestBack();
                return;
            case ConsoleKey.I:
                RequestBack();
                return;
        }
    }

    public override void Update()
    {
        _previewRenderer.Update();
    }
}