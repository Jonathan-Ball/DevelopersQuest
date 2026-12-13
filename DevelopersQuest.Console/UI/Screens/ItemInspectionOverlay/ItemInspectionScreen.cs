using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Rendering;
using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Terminal;

namespace DevelopersQuest.Console.UI.Screens.ItemInspectionOverlay;

public class ItemInspectionScreen : Screen
{
    private readonly Item _item;
    private readonly ItemPreviewRenderer _previewRenderer;

    public override bool IsOverlay => true;

    public ItemInspectionScreen(Item item)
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
        renderer.DrawPanel(x, y, width, height, "Item Information");

        int contentX = x + 5;
        int contentY = y + 2;

        renderer.WriteAt(contentX, contentY, "GENERAL", GameColorPalette.Heading);
        renderer.WriteAt(contentX + 25, contentY, "ATTRIBUTES", GameColorPalette.Heading);

        renderer.WriteAt(contentX, contentY + 2, "Type:", GameColorPalette.Normal);
        renderer.WriteAt(contentX, contentY + 3, "Rarity:", GameColorPalette.Normal);
        renderer.WriteAt(contentX, contentY + 4, "Weight:", GameColorPalette.Normal);
        renderer.WriteAt(contentX, contentY + 5, "Value:", GameColorPalette.Normal);

        renderer.WriteAt(contentX + 25, contentY + 2, "Strength:", GameColorPalette.Normal);
        renderer.WriteAt(contentX + 25, contentY + 3, "Dexterity:", GameColorPalette.Normal);
    }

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