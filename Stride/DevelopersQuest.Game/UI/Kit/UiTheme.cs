using Stride.Core.Mathematics;

namespace DevelopersQuest.UI.Kit;

public static class UiTheme
{
    // Colours
    public static readonly Color Parchment = new Color(226, 208, 168);
    public static readonly Color PanelBorder = new Color(110, 80, 50);
    public static readonly Color Ink = new Color(45, 30, 20);
    public static readonly Color InkHover = new Color(140, 28, 28);
    public static readonly Color TitleRed = new Color(140, 28, 28);
    public static readonly Color DividerGold = new Color(190, 150, 70);
    public static readonly Color OverlayDim = new Color(0, 0, 0, 180);

    // Text sizes, in UI virtual pixels (1920 x 1080)
    public const float TitleSize = 60f;
    public const float MenuItemSize = 36f;
    public const float LabelSize = 28f;

    // Panels
    public const float PanelBorderWidth = 3f;
    public const float MenuPanelWidth = 680f;
    public const float MenuPanelHeight = 760f;
    public const float MenuContentTop = 70f;

    // Menu buttons
    public const float MenuButtonWidth = 380f;
    public const float MenuButtonHeight = 60f;
    public const float MenuItemSpacing = 18f;

    // Divider
    public const float DividerWidth = 400f;

    // Inventory
    public const float InventoryPanelWidth = 1600f;
    public const float InventoryPanelHeight = 950f;
    public const float InventoryListWidth = 520f;
    public const float InventoryDetailsWidth = 520f;
    public const float InventoryStatsWidth = 380f;
    public const float InventoryColumnGap = 30f;
    public const float ListRowHeight = 44f;
    public const float InventoryListHeight = 500f;
}