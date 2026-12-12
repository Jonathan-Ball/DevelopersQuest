
namespace DevelopersQuest.Console.UI.Rendering.Preview.Geometry;

public class Transform3D
{
    public Vector3 Position { get; set; } = new(0, 0, 0);
    public Vector3 Rotation { get; set; } = new(0, 0, 0);
    public Vector3 Scale { get; set; } = new(1, 1, 1);
}
