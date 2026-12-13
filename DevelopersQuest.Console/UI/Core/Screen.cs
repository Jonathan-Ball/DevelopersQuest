using DevelopersQuest.Console.UI.Rendering;
using DevelopersQuest.Rendering.Terminal;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Console.UI.Core
{
    public abstract class Screen
    {
        public event Action? OnBackRequested;
        /// <summary>
        /// If true, the screen underneath is drawn first (popups, item menus over combat).
        /// </summary>
        public virtual bool IsOverlay => false;
        public virtual void OnEnter() { }   // pushed onto the stack
        public virtual void OnExit() { }    // popped off the stack
        public virtual void OnPause() { }   // another screen was pushed on top
        public virtual void OnResume() { }  // the screen above was popped
        public abstract void Render(ConsoleRenderer screenRenderer);
        public abstract void HandleInput(ConsoleKeyInfo key);
        public virtual void Update() { }
        protected void RequestBack() => OnBackRequested?.Invoke();
    }
}
