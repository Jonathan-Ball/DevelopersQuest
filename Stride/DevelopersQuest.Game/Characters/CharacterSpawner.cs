using DevelopersQuest.Core.Characters;
using Stride.BepuPhysics;
using Stride.BepuPhysics.Definitions.Colliders;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Rendering;
using System;

namespace DevelopersQuest.Characters
{
    public class CharacterSpawner : StartupScript
    {
        public Model? CharacterModel { get; set; }

        /// <summary>Radius of the character's capsule, in metres.</summary>
        public float CapsuleRadius { get; set; } = 0.3f;

        /// <summary>Length of the capsule's straight middle part. Total height = Length + 2 × Radius.</summary>
        public float CapsuleLength { get; set; } = 1.2f;

        /// <summary>Movement speed in metres per second.</summary>
        public float MoveSpeed { get; set; } = 4.5f;

        /// <summary>How far above the spawn point to place the character, so it doesn't start inside the ground.</summary>
        public float SpawnHeightOffset { get; set; } = 0.05f;

        public override void Start()
        {
            base.Start();

            if (CharacterModel is null)
            {
                throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(CharacterModel)} is not assigned. Assign it in Game Studio.");
            }

            Log.Info($"Started on '{Entity.Name}'");
        }

        public Entity Spawn(Character character, Vector3 position = new Vector3())
        {
            ArgumentNullException.ThrowIfNull(character);
            if (CharacterModel is null)
            {
                throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(CharacterModel)} is not assigned. Assign it in Game Studio.");
            }

            // Half the total capsule height, so the capsule's bottom sits at the root's origin (the feet).
            var capsuleCentreHeight = CapsuleLength / 2f + CapsuleRadius;

            // Named at creation, so any script on this entity can use the name from its first frame.
            var rootEntity = new Entity(character.Name)
            {
                new CharacterHost { Character = character },
                new CharacterComponent
                {
                    Speed = MoveSpeed,
                    Collider = new CompoundCollider
                    {
                        Colliders =
                        {
                            new CapsuleCollider
                            {
                                Radius = CapsuleRadius,
                                Length = CapsuleLength,
                                PositionLocal = new Vector3(0, capsuleCentreHeight, 0)
                            }
                        }
                    }
                }
            };
            var modelEntity = new Entity("Model") { new ModelComponent(CharacterModel) };

            rootEntity.Transform.Position = position;

            rootEntity.AddChild(modelEntity);

            Entity.Scene.Entities.Add(rootEntity);

            Log.Info($"Spawned character '{character.Name}' (position={position})");

            return rootEntity;
        }
    }
}
