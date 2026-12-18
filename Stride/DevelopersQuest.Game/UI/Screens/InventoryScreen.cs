using DevelopersQuest.UI.Kit;
using Stride.UI;
using System;

namespace DevelopersQuest.UI.Screens;

public sealed class InventoryScreen : IScreen
{
    public UIElement Root { get; }
    public bool PausesGame => false;
    public bool DimsBackground => true;
    public string Name { get; }

    public event Action? CloseRequested;

    public InventoryScreen(UiKit ui)
    {
        Name = "Inventory";
        var content = ui.VerticalStack(new Thickness(0, UiTheme.MenuContentTop, 0, 0));

        content.Children.Add(ui.Heading("Inventory"));
        content.Children.Add(ui.Divider());

        content.Children.Add(ui.MenuButton("Back", () => CloseRequested?.Invoke()));

        Root = ui.Panel(UiTheme.InventoryPanelWidth, UiTheme.InventoryPanelHeight, content, UiTheme.Parchment, UiTheme.PanelBorder);
    }
}