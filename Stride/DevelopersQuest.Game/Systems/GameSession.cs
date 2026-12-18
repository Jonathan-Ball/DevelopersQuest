using DevelopersQuest.Core.Characters;
using System;

namespace DevelopersQuest.Systems;

/// <summary>
/// Who is being played right now. Plain C# with no Stride types, so it never needs
/// the engine to be tested. GameBootstrap creates it and registers it in Services.
/// Later, Load Game will call Begin with the chosen player.
/// </summary>
public sealed class GameSession
{
    public Player? Player { get; private set; }

    public void Begin(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);
        Player = player;
    }

    public void End() => Player = null;
}
