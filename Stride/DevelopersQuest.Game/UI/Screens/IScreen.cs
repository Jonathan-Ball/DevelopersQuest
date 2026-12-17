using Stride.UI;
using System.Threading;

namespace DevelopersQuest.UI;

public interface IScreen
{
    UIElement Root { get; }
    bool PausesGame => false;
    bool DimsBackground => false;
}