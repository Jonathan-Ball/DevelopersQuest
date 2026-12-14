using DevelopersQuest.Rendering.Geometry;
using DevelopersQuest.Rendering.Terminal;
using static PlayerModelFactory;

namespace DevelopersQuest.Rendering.Renderers;

public class PlayerModelRenderer
{
    private const double Distance = 5;        // how far the model sits from the camera
    private const double FillFraction = 0.92; // how much of the area's height the model fills

    private Mesh _mesh;
    private PlayerBodyShape _shape = PlayerBodyShape.Default;
    private readonly MeshRenderer _wireframeRenderer = new();
    private readonly Transform3D _transform = new();
    private readonly Camera _camera = Camera.CreatePreview();
    private double _spin;

    public PlayerModelRenderer()
    {
        _mesh = BuildMesh(_shape);

        // Scale so the 1.8 tall body fills the area's height.
        double visibleHeight = 2 * Math.Tan(_camera.FieldOfView * Math.PI / 360) * Distance;
        double scale = visibleHeight * FillFraction / PlayerRig.Height;

        _transform.Position = new(0, 0, Distance);
        _transform.Scale = new(scale, scale, scale);
    }

    /// <summary>Rebuilds the body only when the shape actually changed.</summary>
    public void SetShape(PlayerBodyShape shape)
    {
        if (shape == _shape) return;

        _shape = shape;
        _mesh = BuildMesh(shape);
    }

    private static Mesh BuildMesh(PlayerBodyShape shape)
    {
        // The body is authored with its feet at y = 0. Shift it so the middle of the body
        // is the origin, otherwise it would swing around its feet when it spins.
        var body = PlayerModelFactory.CreatePlayerBody(shape);
        double half = PlayerRig.Height / 2;
        Vector3[] centred = body.Vertices.Select(v => new Vector3(v.X, v.Y - half, v.Z)).ToArray();

        return new Mesh(centred, body.Edges, body.Faces)
        {
            BackfaceCulling = body.BackfaceCulling,
            EdgeColor = body.EdgeColor
        };
    }

    public void Render(SpectreConsoleRenderer renderer, int x, int y, int width, int height)
    {
        _wireframeRenderer.Draw(renderer, _mesh, _transform, _camera, x, y, width, height);
    }

    public void Update()
    {
        _spin += 0.02;
        _transform.Rotation = new(0, _spin, 0);
    }
}