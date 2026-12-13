using DevelopersQuest.Console.UI.Core;
using DevelopersQuest.Console.UI.Rendering;
using DevelopersQuest.Console.UI.Rendering.Preview;
using DevelopersQuest.Console.UI.Screens.CharacterInventory;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Rendering.Terminal;

namespace DevelopersQuest.Console.UI.Screens.ItemInspectionOverlay;

public class ItemInspectionScreen : Screen
{
    private readonly Item _item;
    private readonly ItemPreviewRenderer _previewRenderer = new();

    public override bool IsOverlay => true;

    public ItemInspectionScreen(Item item)
    {
        _item = item;
    }

    public override void Render(ConsoleRenderer renderer)
    {
        int x = (ConsoleLayout.Width - ConsoleLayout.OverlayWidth) / 2;
        int y = (ConsoleLayout.Height - ConsoleLayout.OverlayHeight) / 2;

        renderer.FillRect(x, y, ConsoleLayout.OverlayWidth, ConsoleLayout.OverlayHeight);

        renderer.DrawPanel(x, y, ConsoleLayout.OverlayWidth, ConsoleLayout.OverlayHeight, "Item Inspection", false, ConsoleTheme.SelectedBorder);

        int contentX = x + 2;
        int contentY = y + 2;
        int contentWidth = ConsoleLayout.OverlayWidth - 4;
        int contentHeight = ConsoleLayout.OverlayHeight - 5;
        int gap = 2;

        int previewWidth = (int)(contentWidth * 0.58);
        int infoWidth = contentWidth - previewWidth - gap;

        RenderPreview(renderer, contentX, contentY, previewWidth, contentHeight);
        RenderItemStats(renderer, contentX + previewWidth + gap, contentY, infoWidth, contentHeight);

        renderer.WriteAt(x + 3, y + ConsoleLayout.OverlayHeight - 2, "[ESC / I] Close", ConsoleTheme.Highlight);
    }
    private void RenderPreview(
    ConsoleRenderer renderer,
    int x,
    int y,
    int width,
    int height)
    {
        renderer.DrawPanel(x, y, width, height, "Preview");
        _previewRenderer.Render(renderer, _item, x + 2, y + 2, width - 4, height - 3);
    }

    private void RenderItemStats(
        ConsoleRenderer renderer,
        int x,
        int y,
        int width,
        int height)
    {
        renderer.DrawPanel(x, y, width, height, "Item Information");

        int contentX = x + 5;
        int contentY = y + 2;

        renderer.WriteAt(contentX, contentY, "GENERAL", ConsoleTheme.Heading);
        renderer.WriteAt(contentX + 25, contentY, "ATTRIBUTES", ConsoleTheme.Heading);

        renderer.WriteAt(contentX, contentY + 2, "Type:", ConsoleTheme.Normal);
        renderer.WriteAt(contentX, contentY + 3, "Rarity:", ConsoleTheme.Normal);
        renderer.WriteAt(contentX, contentY + 4, "Weight:", ConsoleTheme.Normal);
        renderer.WriteAt(contentX, contentY + 5, "Value:", ConsoleTheme.Normal);

        renderer.WriteAt(contentX + 25, contentY + 2, "Strength:", ConsoleTheme.Normal);
        renderer.WriteAt(contentX + 25, contentY + 3, "Dexterity:", ConsoleTheme.Normal);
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