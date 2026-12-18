using DevelopersQuest.Cameras;
using DevelopersQuest.Core.Characters;
using DevelopersQuest.UI.Screens;
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using System;

namespace DevelopersQuest.Characters
{
    public class CharacterHost : SyncScript
    {
        [DataMemberIgnore]
        public Character? Character { get; set; }

        public override void Start()
        {
            base.Start();

            if (Character is null)
            {
                throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(Character)} is not assigned. It must be set in code before the entity is added to the scene.");
            }

            Entity.Name = Character.Name;

            Log.Info($"{nameof(CharacterHost)}: initialized successfully.");
        }
        public override void Update()
        {
            if (Character is not null)
            {
                DebugText.Print($"Name: {Character.Name}", new Int2(20, 50));
                DebugText.Print($"HP: {Character.CurrentHealth} / {Character.MaxHealth}", new Int2(20, 70));
                DebugText.Print($"Level: {Character.Level} / {Character.MaxHealth}", new Int2(20, 90));
            }
        }
    }
}
