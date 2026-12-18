using DevelopersQuest.Cameras;
using DevelopersQuest.Core.Characters;
using DevelopersQuest.UI.Screens;
using Stride.Core;
using Stride.Engine;
using System;

namespace DevelopersQuest.Characters
{
    public class PlayerSpawner : StartupScript
    {
        public CharacterSpawner? Spawner { get; set; }
        public PlayerCamera? PlayerCamera { get; set; }
        public Entity? PlayerSpawn { get; set; }
        [DataMemberIgnore]
        public Entity? PlayerEntity { get; private set; }
        public override void Start()
        {
            base.Start();

            if (PlayerCamera is null) throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(PlayerCamera)} is not assigned. Assign it in Game Studio.");
            if (PlayerSpawn is null) throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(PlayerSpawn)} is not assigned. Assign it in Game Studio.");
            if (Spawner is null) throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(Spawner)} is not assigned. Assign it in Game Studio.");
            if (Spawner.CharacterModel is null)
            {
                throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(Spawner.CharacterModel)} is not assigned. Assign it in Game Studio.");
            }

            var character = new Player();
            character.SetName("TestMan");

            PlayerEntity = Spawner.Spawn(character, PlayerSpawn.Transform.Position);
            PlayerEntity.Add(new PlayerController { Camera = PlayerCamera });
            PlayerCamera.Target = PlayerEntity;

            Log.Info($"{nameof(PlayerSpawner)}: initialized successfully.");
        }
    }
}
