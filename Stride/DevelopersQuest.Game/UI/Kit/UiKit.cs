using DevelopersQuest.UI.Kit;
using Stride.Core.Mathematics;
using Stride.Graphics;
using Stride.UI;
using Stride.UI.Controls;
using Stride.UI.Panels;
using System;

namespace DevelopersQuest.UI.Kit;

/// <summary>
/// Builds the game's standard UI pieces. One instance is created by the ScreenManager
/// (it holds the loaded fonts) and passed to every screen.
/// </summary>
public sealed class UiKit
{
    private readonly UiFonts _fonts;

    public UiKit(UiFonts fonts) => _fonts = fonts;

    /// <summary>The parchment panel. Pass float.NaN for width/height to size to content.</summary>
    public Border Panel(float width, float height, UIElement content, Color backgroundColor, Color borderColor)
    {
        var b = UiTheme.PanelBorderWidth;
        return new Border
        {
            Width = width,
            Height = height,
            BackgroundColor = backgroundColor,
            BorderColor = borderColor,
            BorderThickness = new Thickness(b, b, b, b),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Content = content,
        };
    }

    public StackPanel VerticalStack(Thickness? margin = null) => new StackPanel
    {
        Orientation = Orientation.Vertical,
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Top,
        Margin = margin ?? new Thickness(0, 0, 0, 0),
    };

    public TextBlock Heading(string text, float? size = null, Color? color = null) => new TextBlock
    {
        Text = text,
        Font = _fonts.Title,
        TextSize = size ?? UiTheme.TitleSize,
        TextColor = color ?? UiTheme.TitleRed,
        TextAlignment = TextAlignment.Center,
        HorizontalAlignment = HorizontalAlignment.Center,
    };

    public TextBlock Label(string text, float? size = null, Color? color = null,
                           HorizontalAlignment alignment = HorizontalAlignment.Left) => new TextBlock
                           {
                               Text = text,
                               Font = _fonts.Body,
                               TextSize = size ?? UiTheme.LabelSize,
                               TextColor = color ?? UiTheme.Ink,
                               HorizontalAlignment = alignment,
                           };

    public Border Divider(float? width = null) => new Border
    {
        Width = width ?? UiTheme.DividerWidth,
        Height = 2,
        BackgroundColor = UiTheme.DividerGold,
        HorizontalAlignment = HorizontalAlignment.Center,
        Margin = new Thickness(0, 30, 0, 40),
    };

    public Button MenuButton(string text, Action onClick)
    {
        var label = new TextBlock
        {
            Text = text,
            Font = _fonts.Body,
            TextSize = UiTheme.MenuItemSize,
            TextColor = UiTheme.Ink,
            TextAlignment = TextAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };

        var half = UiTheme.MenuItemSpacing / 2;
        var button = new Button
        {
            Content = label,
            Width = UiTheme.MenuButtonWidth,
            Height = UiTheme.MenuButtonHeight,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, half, 0, half),
            BackgroundColor = Color.Transparent,
        };

        button.MouseOverStateChanged += (sender, args) =>
            label.TextColor = button.MouseOverState != MouseOverState.MouseOverNone
                ? UiTheme.InkHover
                : UiTheme.Ink;

        button.Click += (sender, args) => onClick();

        return button;
    }

    /// <summary>Lays children out left to right, centred.</summary>
    public StackPanel HorizontalStack() => new StackPanel
    {
        Orientation = Orientation.Horizontal,
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Top,
    };

    /// <summary>A fixed-width vertical column, with half the column gap on each side.</summary>
    public StackPanel Column(float width)
    {
        var half = UiTheme.InventoryColumnGap / 2;
        return new StackPanel
        {
            Orientation = Orientation.Vertical,
            Width = width,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(half, 0, half, 0),
        };
    }

    /// <summary>A clickable, left-aligned row for lists (inventory items, save slots...).</summary>
    public Button ListRow(string text, Action onClick)
    {
        var label = new TextBlock
        {
            Text = text,
            Font = _fonts.Body,
            TextSize = UiTheme.LabelSize,
            TextColor = UiTheme.Ink,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(10, 0, 10, 0),
        };

        var button = new Button
        {
            Content = label,
            Height = UiTheme.ListRowHeight,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            BackgroundColor = Color.Transparent,
        };

        // Same hover rule as MenuButton. If a third control needs it, pull it into one helper.
        button.MouseOverStateChanged += (sender, args) =>
            label.TextColor = button.MouseOverState != MouseOverState.MouseOverNone
                ? UiTheme.InkHover
                : UiTheme.Ink;

        button.Click += (sender, args) => onClick();



        // CHALLENGE 3: the selected row should look selected.
        // Hint: give this method a `bool selected` parameter and use it for BackgroundColor.

        return button;
    }

    /// <summary>Scrolls its content vertically inside a fixed height.</summary>
    public ScrollViewer VerticalScroll(UIElement content, float height) => new ScrollViewer
    {
        Content = content,
        ScrollMode = ScrollingMode.Vertical,
        Height = height,
        HorizontalAlignment = HorizontalAlignment.Stretch,
    };

    /// <summary>Full-screen darkening layer placed behind overlays.</summary>
    public Border Dim() => new Border
    {
        BackgroundColor = UiTheme.OverlayDim,
        HorizontalAlignment = HorizontalAlignment.Stretch,
        VerticalAlignment = VerticalAlignment.Stretch,
    };
}