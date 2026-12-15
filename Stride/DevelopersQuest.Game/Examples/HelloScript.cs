using DevelopersQuest.Characters;
using DevelopersQuest.Core.Characters;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Rendering;

namespace DevelopersQuest.Examples
{
    public class HelloScript : SyncScript
    {
        private float _elapsed;

        public override void Start()
        {
            Log.Info("HelloScript started");

            var player = new Player();
            player.SetName("TestMan");

            Log.Info($"{player.Name} has been created");

            var testManEntity = new Entity { new CharacterHost { Character = player } };

            testManEntity.Transform.Position = new Vector3(2, 0.5f, 0);

            var model = Content.Load<Model>("Sphere");

            testManEntity.Add(new ModelComponent(model));

            Entity.Scene.Entities.Add(testManEntity);
        }

        public override void Update()
        {
            _elapsed += (float)Game.UpdateTime.Elapsed.TotalSeconds;

            DebugText.Print($"Running for {_elapsed:0.0} seconds", new Int2(20, 20));
        }
    }
}
