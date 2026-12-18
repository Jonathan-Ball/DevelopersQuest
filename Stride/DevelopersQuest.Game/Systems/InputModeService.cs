using DevelopersQuest.UI.Screens;
using Stride.Engine;
using Stride.Input;
using System;

namespace DevelopersQuest.Systems;

/// <summary>
/// The single owner of input mode. Everything else asks this service
/// what mode we're in, or asks it to change mode. Nothing else touches the mouse.
/// </summary>
public class InputModeService : SyncScript
{
    public InputMode Mode { get; private set; } = InputMode.UI;

    /// <summary>Raised after the mode changes. Listeners get the new mode.</summary>
    public event Action<InputMode> ModeChanged;

    public override void Start()
    {
        // Register so scripts in OTHER scenes (like your gameplay camera) can find us.
        Services.AddService(this);

        SetMode(InputMode.UI, force: true);

        Log.Info($"Started on '{Entity.Name}'");
    }

    public override void Cancel()
    {
        // Unregister when this script is removed, so nobody finds a dead service.
        Services.RemoveService<InputModeService>();
    }

    public void SetMode(InputMode mode, bool force = false)
    {
        if (Mode == mode && !force) return;

        var previous = Mode;
        Mode = mode;

        switch (Mode)
        {
            case InputMode.Gameplay:
                CaptureMouse();
                break;
            case InputMode.UI:
                ReleaseMouse();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unhandled input mode");
        }

        Log.Info(force ? $"Input mode set: {previous} -> {mode} (forced)" : $"Input mode changed: {previous} -> {mode}");

        ModeChanged?.Invoke(mode);
    }

    public override void Update()
    {
        if (Mode == InputMode.Gameplay
            && !Input.IsMousePositionLocked
            && Input.IsMouseButtonPressed(MouseButton.Left))
        {
            CaptureMouse();
        }
    }
    private void ReleaseMouse()
    {
        Input.UnlockMousePosition();
        Game.IsMouseVisible = true;
    }
    private void CaptureMouse()
    {
        Input.LockMousePosition(true);
        Game.IsMouseVisible = false;
    }
}