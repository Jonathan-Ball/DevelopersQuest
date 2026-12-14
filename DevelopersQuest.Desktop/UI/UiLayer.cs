using DevelopersQuest.Desktop;
using DevelopersQuest.Desktop.UI;
using DevelopersQuest.Desktop.UI.Screens;
using Raylib_cs;
using System.Numerics;

public class UiLayer : IGameLayer
{
    public const float DesignWidth = 1920f;
    public const float DesignHeight = 1080f;

    private readonly IGameHost _host;
    private readonly ScreenStack _stack = new();
    private UiTheme? _theme;
    private float _scale = 1f;

    public UiLayer(IGameHost host)
    {
        _host = host;
    }

    public void Dispose()
    {
        // No "next frame" at shutdown, so clear right away (screens still get OnExit).
        _stack.ClearImmediately();
        _theme?.Dispose();
        _theme = null;
    }

    public void Load()
    {
        _theme = UiTheme.Load();
        _stack.Push(new MainMenuScreen(_stack, _host, _theme));
    }

    public void Render2D(GameTime gameTime)
    {
        // Everything between BeginMode2D/EndMode2D is multiplied by Zoom,
        // so screens draw in 1920x1080 numbers and Raylib scales them.
        var camera = new Camera2D
        {
            Offset = Vector2.Zero,
            Target = Vector2.Zero,
            Rotation = 0f,
            Zoom = _scale
        };

        Raylib.BeginMode2D(camera);
        _stack.Render();
        Raylib.EndMode2D();
    }

    public void Update(GameTime gameTime)
    {
        // 1. Scale: the smaller of the two, so the whole 1920x1080 design always fits.
        _scale = MathF.Min(
            Raylib.GetScreenWidth() / DesignWidth,
            Raylib.GetScreenHeight() / DesignHeight);

        // 2. Mouse in 1920x1080 coordinates (divided by the same scale).
        var mouse = MouseInputSnapshot.Capture(_scale);

        // 3. Top screen gets time + mouse.
        _stack.Update(gameTime, mouse);
    }
}