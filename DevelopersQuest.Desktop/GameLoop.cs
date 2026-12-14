using DevelopersQuest.Desktop.UI;
using R3D_cs;
using Raylib_cs;

namespace DevelopersQuest.Desktop
{
    public class GameLoop : IGameHost
    {
        private const float MaxDeltaTime = 0.1f; // seconds, to avoid physics issues when debugging
        private readonly GameLoopSettings _settings;
        private bool _windowInitialized;
        private bool _r3dInitialized;
        private float _totalTime;
        private long _frameCount;
        private readonly List<IGameLayer> _layers = new();
        private readonly List<IGameLayer> _loadedLayers = new();
        private IGame3DLayer? _activeScene;
        private bool _quitRequested;

        public GameLoop(GameLoopSettings settings)
        {
            _settings = settings;
        }

        private void StartUp()
        {
            try
            {
                Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint | ConfigFlags.ResizableWindow);

                Raylib.InitWindow(_settings.WindowSize.Width, _settings.WindowSize.Height, _settings.WindowTitle);
                _windowInitialized = true;

                Raylib.SetTargetFPS(_settings.TargetFps);
                if (_settings.IsBorderless) Raylib.ToggleBorderlessWindowed();

                // --- 2. R3D renderer + environment -------------------------------------------
                var r3dInit = R3D.Init(Raylib.GetScreenWidth(), Raylib.GetScreenHeight());
                if (!r3dInit) throw new InvalidOperationException("R3D failed to initialize.");

                _r3dInitialized = true;
                R3D.SetAntiAliasingMode(_settings.AntiAliasingMode);

                foreach (var layer in _layers)
                {
                    layer.Load();
                    _loadedLayers.Add(layer);   // only reached if Load() didn't throw
                }

                _activeScene = _loadedLayers.OfType<IGame3DLayer>().FirstOrDefault();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Game loop startup exception: {ex}");
                Shutdown();
                throw;
            }
        }
        public void Run()
        {
            StartUp();
            try
            {
                while (!Raylib.WindowShouldClose() && !_quitRequested)
                {
                    float rawDeltaTime = Raylib.GetFrameTime();
                    var deltaTime = Math.Min(rawDeltaTime, MaxDeltaTime);
                    _totalTime += deltaTime;
                    _frameCount++;

                    var gameTime = new GameTime(deltaTime, _totalTime, _frameCount);

                    foreach (var layer in _loadedLayers)
                    {
                        layer.Update(gameTime);
                    }

                    // --- Draw ---
                    Raylib.BeginDrawing();
                    Raylib.ClearBackground(Color.Black);

                    if (_activeScene is not null)
                    {
                        R3D.Begin(_activeScene.Camera);
                        _activeScene.Render3D(gameTime);
                        R3D.End();
                    }

                    foreach (var layer in _loadedLayers)
                    {
                        layer.Render2D(gameTime);
                    }

                    Raylib.DrawText($"Frame: {gameTime.FrameCount}", 10, 10, 20, Color.White);
                    Raylib.DrawText($"Delta: {gameTime.DeltaTime:F4}s", 10, 35, 20, Color.White);
                    Raylib.DrawText($"Total: {gameTime.TotalTime:F2}s", 10, 60, 20, Color.White);

                    Raylib.EndDrawing();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Game loop exception: {ex}");
                throw;
            }
            finally
            {
                Shutdown();
            }
            
        }
        private void Shutdown()
        {
            for (int i = _loadedLayers.Count - 1; i >= 0; i--)   // backwards = reverse order
            {
                _loadedLayers[i].Dispose();
            }
            _loadedLayers.Clear();
            _activeScene = null;

            if (_r3dInitialized) R3D.Close();

            if (_windowInitialized) Raylib.CloseWindow();

            _r3dInitialized = false;
            _windowInitialized = false;
        }
        public void AddLayer(IGameLayer layer) => _layers.Add(layer);
        public void RequestQuit() => _quitRequested = true;
    }
}
