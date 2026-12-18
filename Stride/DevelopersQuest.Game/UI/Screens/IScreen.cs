using Stride.UI;

namespace DevelopersQuest.UI.Screens;

public interface IScreen
{
    string Name { get; }
    UIElement Root { get; }
    bool PausesGame => false;
    bool DimsBackground => false;
}