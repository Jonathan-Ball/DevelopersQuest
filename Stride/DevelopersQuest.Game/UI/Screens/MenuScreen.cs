using System;
using System.Collections.Generic;
using DevelopersQuest.UI.Kit;
using Stride.UI;

namespace DevelopersQuest.UI.Screens;

public sealed record MenuEntry<TOption>(string Label, TOption Option) where TOption : struct, Enum;

public sealed class MenuScreen<TOption> : IScreen where TOption : struct, Enum
{
    public UIElement Root { get; }
    public bool PausesGame { get; }
    public bool DimsBackground { get; }
    public string Name { get; }

    public event Action<TOption>? OptionSelected;

    public MenuScreen(UiKit ui, string title, IEnumerable<MenuEntry<TOption>> entries, bool pausesGame = false, bool dimsBackground = false)
    {
        Name = title;
        PausesGame = pausesGame;
        DimsBackground = dimsBackground;

        var content = ui.VerticalStack(new Thickness(0, UiTheme.MenuContentTop, 0, 0));

        content.Children.Add(ui.Heading(title));
        content.Children.Add(ui.Divider());

        foreach (var entry in entries)
            content.Children.Add(ui.MenuButton(entry.Label, () => OptionSelected?.Invoke(entry.Option)));

        Root = ui.Panel(UiTheme.MenuPanelWidth, UiTheme.MenuPanelHeight, content, UiTheme.Parchment, UiTheme.PanelBorder);
    }
}