using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Rendering;

namespace DevelopersQuest.Examples;

public class SpawnScript : SyncScript
{
    public override void Start()
    {
        // 1. Create an entity (like "Empty entity" in the editor)
        var box = new Entity("CodeBox");

        // 2. Set its position (the Transform every entity has)
        box.Transform.Position = new Vector3(0, 5, 0);

        // 3. Give it a model loaded from your project's assets
        var model = Content.Load<Model>("Sphere");
        box.Add(new ModelComponent(model));

        // 4. Add it to the scene this script is in
        Entity.Scene.Entities.Add(box);
    }

    public override void Update() { }
}