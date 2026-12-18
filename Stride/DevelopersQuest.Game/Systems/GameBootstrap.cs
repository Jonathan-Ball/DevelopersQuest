using DevelopersQuest.DevTools;
using Stride.Engine;

namespace DevelopersQuest.Systems;

/// <summary>
/// Lives on the GameManager entity in the persistent Root scene.
/// Creates the plain C# services the game needs and registers them,
/// so scripts in any scene can find them through Services.
/// </summary>
public class GameBootstrap : StartupScript
{
    public override void Start()
    {
        var session = new GameSession();
        Services.AddService(session);

        #if DEBUG
        // Until Load Game exist, every debug run plays the test character.
        session.Begin(TestPlayerFactory.Create());
        #endif

        Log.Info($"Started on '{Entity.Name}' (player: {session.Player?.Name ?? "none"})");
    }

    public override void Cancel()
    {
        // Unregister when removed, so nobody finds a dead service (same as InputModeService).
        Services.RemoveService<GameSession>();
    }
}
