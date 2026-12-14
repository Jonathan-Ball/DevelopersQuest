namespace DevelopersQuest.Desktop.UI.Screens
{
    public sealed class ScreenStack
    {
        private enum StackChange { Push, Pop, Replace, Clear }

        private readonly List<Screen> _screens = [];
        private readonly List<StackRequest> _pendingRequest = [];

        /// <summary>The top screen, or null if the stack is empty.</summary>
        public Screen? Current => _screens.Count > 0 ? _screens[^1] : null;

        private readonly record struct StackRequest(StackChange Change, Screen? Screen);

        public void Push(Screen screen)
        {
            ArgumentNullException.ThrowIfNull(screen);
            _pendingRequest.Add(new StackRequest(StackChange.Push, screen));
        }
        public void Pop()
        {
            _pendingRequest.Add(new StackRequest(StackChange.Pop, null));
        }
        public void Replace(Screen screen)
        {
            ArgumentNullException.ThrowIfNull(screen);
            _pendingRequest.Add(new StackRequest(StackChange.Replace, screen));
        }
        public void Clear()
        {
            _pendingRequest.Add(new StackRequest(StackChange.Clear, null));
        }

        /// <summary>
        /// Clears the stack right now (not deferred). Only for shutdown,
        /// when there is no "next frame" to apply the request in.
        /// </summary>
        public void ClearImmediately()
        {
            _pendingRequest.Clear();
            ExitAll();
        }

        // --- Per frame -----------------------------------------------------------

        public void Update(GameTime gameTime, MouseInputSnapshot mouse)
        {
            ApplyPending();

            // Only the top screen receives updates/input.
            Current?.Update(gameTime, mouse);
        }

        public void Render()
        {
            // Bottom first, so screens higher up draw over the ones below.
            for (int i = 0; i < _screens.Count; i++)
            {
                _screens[i].Render();
            }
        }

        private void ApplyPending()
        {
            if (_pendingRequest.Count == 0) return;

            // Copy, then clear: a screen's OnEnter/OnExit may queue new requests,
            // and changing a list while looping over it throws. New requests wait for next frame.
            var requests = _pendingRequest.ToArray();
            _pendingRequest.Clear();

            foreach (var request in requests)
            {
                switch (request.Change)
                {
                    case StackChange.Push:
                        Current?.OnPause();
                        _screens.Add(request.Screen!);
                        request.Screen!.OnEnter();
                        break;
                    case StackChange.Pop:
                        if (_screens.Count == 0) break;
                        RemoveTop();
                        Current?.OnResume();
                        break;
                    case StackChange.Replace:
                        if (_screens.Count > 0) RemoveTop();   // the screen below never notices: no pause/resume
                        _screens.Add(request.Screen!);
                        request.Screen!.OnEnter();
                        break;
                    case StackChange.Clear:
                        ExitAll();
                        break;
                }
            }
        }

        private void RemoveTop()
        {
            var top = _screens[^1];
            _screens.RemoveAt(_screens.Count - 1);
            top.OnExit();
        }

        private void ExitAll()
        {
            // Top to bottom, like unloading in reverse order.
            while (_screens.Count > 0)
            {
                RemoveTop();
            }
        }
    }
}
