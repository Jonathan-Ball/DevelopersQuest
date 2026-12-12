using DevelopersQuest.Console.UI.Rendering.Preview.Geometry;
using DevelopersQuest.Core.Items;

namespace DevelopersQuest.Console.UI.Rendering.Preview;

public class ItemPreviewRenderer
{
    private readonly WireframeRenderer _wireframeRenderer = new();
    private readonly Mesh _cube = MeshFactory.CreateCube();
    private readonly Mesh _sword = MeshFactory.CreateSword();
    private readonly Mesh _healthPotion = MeshFactory.CreateHealthPotion();
    private readonly Transform3D _transform = new()
    {
        Position = new(0, 0, 5),
        Scale = new(1.6, 1.6,1.6)
    };

    private readonly Camera _camera = new();

    public void Render(ConsoleRenderer renderer, Item item, int x, int y, int width, int height)
    {
        _wireframeRenderer.Draw(
            renderer,
            _cube,
            _transform,
            _camera,
            x,
            y,
            width,
            height - 2,
            ConsoleTheme.Highlight);

        var itemName = item.Name ?? "Unknown Item";
        var nameX = x + (width - itemName.Length) / 2;
        renderer.WriteAt(nameX, y + height - 2, itemName, ConsoleTheme.Highlight);
    }

    public void Update()
    {
        _transform.Rotation = new(0, _transform.Rotation.Y + 0.02, 0);
    }
}