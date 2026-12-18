using DevelopersQuest.Cameras;
using DevelopersQuest.Core.Engines;
using DevelopersQuest.Systems;
using DevelopersQuest.UI.Kit;
using Stride.Core.Serialization;
using Stride.Engine;
using Stride.Graphics;
using Stride.Input;
using Stride.UI;
using Stride.UI.Panels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DevelopersQuest.UI.Screens;

public class ScreenManager : SyncScript
{
    // Assigned in Game Studio's Property Grid
    public SpriteFont? TitleFont;
    public SpriteFont? BodyFont;
    public SceneLoader SceneLoader = null!;
    public UrlReference<Scene>? GameplayScene;
    public UrlReference<Scene>? MenuScene;
    public InputModeService InputModeService { get; set; } = null!;

    public Keys InventoryKey = Keys.I;
    public Keys PauseKey = Keys.Pause;
    public Keys EscapeKey = Keys.Escape;

    private readonly Stack<IScreen> _stack = new();
    private bool _inGame;

    // Stateless, so one is enough. This is ScreenManager's first GAME dependency:
    // fine for now, but it's the signal from the review. More of these = time for step 2/3.
    private readonly CombatEngine _combatEngine = new();

    private UiKit _ui = null!;
    private Grid _root = null!;
    private UIElement _dim = null!;
    private UIComponent _uiComponent = null!;
    private MenuScreen<MainMenuOption> _mainMenu = null!;
    private MenuScreen<SettingsMenuOption> _settingsMenu = null!;
    private MenuScreen<PauseMenuOption> _pauseMenu = null!;
    private MenuScreen<DevMenuOption> _devMenu = null!;

    public override void Start()
    {
        if (TitleFont is null) throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(TitleFont)} is not assigned. Assign it in Game Studio.");
        if (BodyFont is null) throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(BodyFont)} is not assigned. Assign it in Game Studio.");
        if (SceneLoader is null) throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(SceneLoader)} is not assigned. Assign it in Game Studio.");
        if (InputModeService is null) throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(InputModeService)} is not assigned. Assign it in Game Studio.");
        if (GameplayScene is null) throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(GameplayScene)} is not assigned. Assign it in Game Studio.");
        if (MenuScene is null) throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(MenuScene)} is not assigned. Assign it in Game Studio.");

        _ui = new UiKit(new UiFonts(TitleFont, BodyFont));
        _dim = _ui.Dim();

        _root = new Grid();
        _uiComponent = Entity.Get<UIComponent>();
        _uiComponent.Page = new UIPage { RootElement = _root };

        _mainMenu = MenuDefinitions.MainMenu(_ui);
        _settingsMenu = MenuDefinitions.SettingsMenu(_ui);
        _pauseMenu = MenuDefinitions.PauseMenu(_ui);
        _devMenu = MenuDefinitions.DevMenu(_ui);

        _mainMenu.OptionSelected += OnMainMenuOptionSelected;
        _settingsMenu.OptionSelected += OnSettingsMenuOptionSelected;
        _devMenu.OptionSelected += OnDevMenuOptionSelected;
        _pauseMenu.OptionSelected += OnPauseMenuOptionSelected;

        Push(_mainMenu);

        Log.Info($"Started on '{Entity.Name}'");
    }

    /// <summary>Builds a fresh inventory for whoever is being played right now.</summary>
    private void OpenInventory()
    {
        var player = Services.GetService<GameSession>()?.Player;
        if (player is null)
        {
            Log.Warning("Inventory: no current player (is GameBootstrap on the GameManager entity?)");
            return;
        }

        var screen = new InventoryScreen(_ui, player, _combatEngine);

        // No unsubscribe needed: the screen points at us, not the other way round,
        // so once it's popped nothing holds it and it's garbage collected.
        screen.CloseRequested += Pop;

        Push(screen);
    }

    private void OnMainMenuOptionSelected(MainMenuOption option)
    {
        switch (option)
        {
            case MainMenuOption.StartGame: StartGame(); break;
            case MainMenuOption.Settings: Push(_settingsMenu); break;
            case MainMenuOption.Dev: Push(_devMenu); break;
            case MainMenuOption.Quit: ((Game)Game).Exit(); break;
            default: Log.Warning($"Main menu option '{option}' not implemented; ignored"); break;

        }
    }

    private void OnSettingsMenuOptionSelected(SettingsMenuOption option)
    {
        switch (option)
        {
            case SettingsMenuOption.Back: Pop(); break;
            default: Log.Warning($"Settings menu option '{option}' not implemented; ignored"); break;
        }
    }

    private void OnDevMenuOptionSelected(DevMenuOption option)
    {
        switch (option)
        {
            case DevMenuOption.InventoryTest: OpenInventory(); break;
            case DevMenuOption.Back: Pop(); break;
            default: Log.Warning($"Dev menu option '{option}' not implemented; ignored"); break;
        }
    }

    public void OnPauseMenuOptionSelected(PauseMenuOption option)
    {
        switch (option)
        {
            case PauseMenuOption.Resume: Pop(); break;
            case PauseMenuOption.Settings: Push(_settingsMenu); break;
            case PauseMenuOption.MainMenu: ReturnToMainMenu(); break;
            case PauseMenuOption.Quit: ((Game)Game).Exit(); break;
            default: Log.Warning($"Pause menu option '{option}' not implemented; ignored"); break;
        }
    }

    private void StartGame()
    {
        ClearAll();
        _inGame = true;
        SceneLoader.Load(GameplayScene);
    }

    // ── Hotkeys ─────────────────────────────────────────────────────────
    public override void Update()
    {
        if (!_inGame) return;

        var pausePressed = Input.IsKeyPressed(EscapeKey) || Input.IsKeyPressed(PauseKey);
        var inventoryPressed = Input.IsKeyPressed(InventoryKey);

        if (pausePressed)
        {
            if (_stack.Count > 0) Pop();
            else Push(_pauseMenu);
        }
        else if (inventoryPressed)
        {
            if (_stack.TryPeek(out var top) && top is InventoryScreen) Pop();
            else if (_stack.Count == 0) OpenInventory();
        }
    }

    /// <summary>Throw away everything and show one screen (main menu flow).</summary>
    private void Replace(IScreen screen)
    {
        _stack.Clear();
        Log.Info("Screens cleared");
        Push(screen);
    }

    /// <summary>Open a screen on top of whatever is showing.</summary>
    private void Push(IScreen screen)
    {
        // EXERCISE 3a: two lines. What must ALWAYS happen after the stack changes?
        _stack.Push(screen);
        Log.Info($"Screen pushed: '{screen.Name}' (stack={_stack.Count})");
        Refresh();
    }

    /// <summary>Close the top screen.</summary>
    private void Pop()
    {
        if (_stack.Count == 0) return;

        var screen = _stack.Pop();
        Log.Info($"Screen popped: '{screen.Name}' (stack={_stack.Count})");

        Refresh();
    }

    /// <summary>No screens at all (gameplay).</summary>
    private void ClearAll()
    {
        _stack.Clear();
        Log.Info("Screens cleared");
        Refresh();
    }

    /// <summary>
    /// THE ONE PLACE that turns the stack into what the player sees.
    /// Navigation code never sets input mode or pause directly.
    /// </summary>
    private void Refresh()
    {
        _root.Children.Clear();
        if (_stack.TryPeek(out var top))
        {
            // "any" (not just top), so Pause -> Settings stays dimmed, same rule as pausing
            if (_stack.Any(s => s.DimsBackground))
                _root.Children.Add(_dim);   // added first = drawn underneath

            _root.Children.Add(top.Root);
        }

        _uiComponent.Enabled = _stack.Count > 0;

        InputModeService.SetMode(_stack.Count > 0 ? InputMode.UI : InputMode.Gameplay);
        Game.UpdateTime.Factor = _stack.Any(s => s.PausesGame) ? 0 : 1;
    }

    private void ReturnToMainMenu()
    {
        _inGame = false;
        Replace(_mainMenu);
        SceneLoader.Load(MenuScene);
    }
}