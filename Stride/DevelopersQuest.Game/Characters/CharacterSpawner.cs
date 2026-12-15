using DevelopersQuest.Core.Characters;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Rendering;
using System;

namespace DevelopersQuest.Characters
{
    public class CharacterSpawner : StartupScript
    {
        public Model? CharacterModel { get; set; }

        public override void Start()
        {
            base.Start();

            if (CharacterModel is null)
            {
                throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(CharacterModel)} is not assigned. Assign it in Game Studio.");
            }
        }

        public Entity Spawn(Character character, Vector3 position = new Vector3())
        {
            ArgumentNullException.ThrowIfNull(character);
            if (CharacterModel is null)
            {
                throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(CharacterModel)} is not assigned. Assign it in Game Studio.");
            }

            var entity = new Entity { new CharacterHost { Character = character } };

            entity.Transform.Position = position;

            entity.Add(new ModelComponent(CharacterModel));

            Entity.Scene.Entities.Add(entity);

            Log.Info($"Character: {character.Name} spawned.");

            return entity;
        }
    }
}
