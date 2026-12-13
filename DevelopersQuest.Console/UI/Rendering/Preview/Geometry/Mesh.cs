
namespace DevelopersQuest.Console.UI.Rendering.Preview.Geometry;

public class Mesh
{
    public IReadOnlyList<Vector3> Vertices { get; }
    public IReadOnlyList<MeshEdge> Edges { get; }
    public IReadOnlyList<MeshFace> Faces { get; }
    public ConsoleColor? EdgeColor { get; init; }
    public bool BackfaceCulling { get; init; }

    public Mesh(
        IReadOnlyList<Vector3> vertices,
        IReadOnlyList<MeshEdge> edges,
        IReadOnlyList<MeshFace> faces)
    {
        Vertices = vertices;
        Edges = edges;
        Faces = faces;
    }
}
