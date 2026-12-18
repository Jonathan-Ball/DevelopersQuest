using Stride.UI;

namespace DevelopersQuest.UI.Screens;

public interface IScreen
{
    UIElement Root { get; }
    bool PausesGame => false;
    bool DimsBackground => false;
}