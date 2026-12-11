using DevelopersQuest.Console.UI.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Console.UI.Core
{
    public class ScreenManager
    {
        private bool _isRunning;
        private Screen? _currentScreen;
        private readonly ConsoleRenderer _renderer = new();

        public void SetScreen(Screen screen)
        {
            ArgumentNullException.ThrowIfNull(screen);

            _currentScreen = screen;
        }

        public void Run()
        {
            if (_currentScreen is null) throw new InvalidOperationException("No screen has been assigned.");

            _isRunning = true;
            while (_isRunning)
            {
                _renderer.BeginFrame();
                _currentScreen.Render(_renderer);
                _renderer.EndFrame();

                var key = System.Console.ReadKey(true);
                _currentScreen.HandleInput(key);
            }
        }

        public void Quit()
        {
            _isRunning = false;
        }
    }
}
