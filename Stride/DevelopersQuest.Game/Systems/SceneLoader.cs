using Stride.Core.Serialization;
using Stride.Engine;
using System;

namespace DevelopersQuest.Systems;

/// <summary>
/// Lives on the GameManager entity in the persistent Root scene.
/// Keeps exactly one child scene loaded under the root (Hall, Gameplay, ...)
/// and swaps it on request. The root scene itself is never unloaded.
/// </summary>
public class SceneLoader : SyncScript
{
    public UrlReference<Scene>? InitialScene;

    private Scene? _currentChild;
    private UrlReference<Scene>? _pendingScene;

    public override void Start()
    {
        if (InitialScene is null) throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(InitialScene)} is not assigned. Assign it in Game Studio.");

        Log.Info($"Started on '{Entity.Name}'");

        Load(InitialScene);
    }

    /// <summary>
    /// Requests a scene change. The swap happens on the loader's next update,
    /// never in the middle of whatever code called this (e.g. a button click).
    /// </summary>
    public void Load(UrlReference<Scene> scene)
    {
        _pendingScene = scene;
    }

    public override void Update()
    {
        if (_pendingScene == null) return;

        var next = _pendingScene;
        _pendingScene = null;
        SwapChild(next);
    }

    private void SwapChild(UrlReference<Scene> next)
    {
        var root = SceneSystem.SceneInstance.RootScene;

        // Detach and unload the old child scene, if there is one.
        if (_currentChild != null)
        {
            var oldName = _currentChild.Name;
            _currentChild.Parent = null;
            Content.Unload(_currentChild);
            _currentChild = null;
            Log.Info($"Unloaded scene '{oldName}'");
        }

        // Load the new child and attach it under the root.
        _currentChild = Content.Load(next);
        root.Children.Add(_currentChild);

        Log.Info($"Loaded scene '{next.Url}'");
    }
}