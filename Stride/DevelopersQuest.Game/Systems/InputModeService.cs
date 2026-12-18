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
        // Note: AddService throws if a service of this type is already registered.
        Services.AddService(this);

        // EXERCISE 1: Make sure the mouse state matches Mode when the game starts.
        //   The game boots into the main menu, so UI mode is right... but look closely
        //   at SetMode below: it returns early if the mode isn't changing.
        //   So what happens if you call SetMode(InputMode.UI) here?
        //   Options:
        //     A) Call ReleaseMouse() directly here
        //     B) Give SetMode a 'force' parameter: SetMode(InputMode.UI, force: true)
        //   Which is cleaner, and why? B release mouse only caters for InputMode.Gameplay and not InputMode.UI where as option be can be usefull for all cases
        SetMode(InputMode.UI, force: true);

        Log.Info($"{nameof(InputModeService)}: initialized successfully.");
    }

    public override void Cancel()
    {
        // Unregister when this script is removed, so nobody finds a dead service.
        Services.RemoveService<InputModeService>();
    }

    public void SetMode(InputMode mode, bool force = false)
    {
        if (Mode == mode && !force) return;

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