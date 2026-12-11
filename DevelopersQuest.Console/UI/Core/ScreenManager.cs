using DevelopersQuest.Console.UI.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Console.UI.Core
{
    public class ScreenManager
    {
        private readonly List<Screen> _screens = new(); // index 0 = bottom, last = top
        private readonly ConsoleRenderer _renderer = new();
        private bool _isRunning;
        public Screen? Current => _screens.Count > 0 ? _screens[^1] : null;
        public int Depth => _screens.Count;

        public void Push(Screen screen)
        {
            ArgumentNullException.ThrowIfNull(screen);

            Current?.OnPause();
            _screens.Add(screen);
            screen.OnEnter();
        }

        public void Pop()
        {
            if (_screens.Count == 0) return;

            var top = _screens[^1];
            _screens.RemoveAt(_screens.Count - 1);
            top.OnExit();

            Current?.OnResume();
        }

        //public void SetScreen(Screen screen)
        //{
        //    ArgumentNullException.ThrowIfNull(screen);

        //    _currentScreen = screen;
        //}

        /// <summary>Swap the top screen (e.g. Combat -> Victory) without growing the stack.</summary>
        public void Replace(Screen screen)
        {
            ArgumentNullException.ThrowIfNull(screen);

            if (_screens.Count > 0)
            {
                var top = _screens[^1];
                _screens.RemoveAt(_screens.Count - 1);
                top.OnExit();
            }

            _screens.Add(screen);
            screen.OnEnter();
        }

        /// <summary>Pop everything except the root screen.</summary>
        public void PopToRoot()
        {
            while (_screens.Count > 1)
            {
                var top = _screens[^1];
                _screens.RemoveAt(_screens.Count - 1);
                top.OnExit();
            }

            Current?.OnResume();
        }
        public void Run()
        {
            if (_screens.Count == 0)
                throw new InvalidOperationException("No screen has been pushed.");

            _isRunning = true;

            while (_isRunning && _screens.Count > 0)
            {
                if (!RenderStack())
                {
                    // Window too small: show a message, ignore keys, and keep checking until it's resized.
                    _renderer.ShowResizeMessage();

                    while (!_renderer.CanDraw())
                    {
                        while (System.Console.KeyAvailable) System.Console.ReadKey(true);
                        Thread.Sleep(100);
                    }

                    continue;   // window is big enough now, redraw everything
                }

                var key = System.Console.ReadKey(true);
                Current?.HandleInput(key);
            }
        }
        public void Quit()
        {
            _isRunning = false;
        }

        private bool RenderStack()
        {
            if (!_renderer.BeginFrame()) return false;

            // Find the lowest screen we need to draw: walk down through overlays
            int first = _screens.Count - 1;
            while (first > 0 && _screens[first].IsOverlay)
                first--;

            for (int i = first; i < _screens.Count; i++)
                _screens[i].Render(_renderer);

            _renderer.EndFrame();
            return true;
        }
    }
}
