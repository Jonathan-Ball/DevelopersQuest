using DevelopersQuest.Console.UI.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Console.UI.Core
{
    public abstract class Screen
    {
        public abstract void Render(ConsoleRenderer screenRenderer);
        public abstract void HandleInput(ConsoleKeyInfo key);
    }
}
