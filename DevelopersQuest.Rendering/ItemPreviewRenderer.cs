using DevelopersQuest.Core.Items;
using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Geometry;
using DevelopersQuest.Rendering.Terminal;

namespace DevelopersQuest.Rendering;

public class ItemPreviewRenderer
{
    private readonly WireframeRenderer _wireframeRenderer = new();
    private readonly Mesh _cube = MeshFactory.CreateCube();
    private readonly Mesh _sword = MeshFactory.CreateIronSword();
    private readonly Mesh _helmet = MeshFactory.CreateIronHelmet();
    private readonly Mesh _healthPotion = MeshFactory.CreateHealthPotion();
    private readonly Mesh _pineTree = MeshFactory.CreatePineTree();
    private readonly Transform3D _transform = new()
    {
        Position = new(0, 0, 5),
        Scale = new(1.6, 1.6, 1.6)
    };

    private readonly Camera _camera = new();

    public void Render(SpectreConsoleRenderer renderer, Item item, int x, int y, int width, int height)
    {
        _wireframeRenderer.Draw(
            renderer,
            _healthPotion,
            _transform,
            _camera,
            x,
            y,
            width,
            height - 2);

        var itemName = item.Name ?? "Unknown Item";
        var nameX = x + (width - itemName.Length) / 2;
        renderer.WriteAt(nameX, y + height - 2, itemName, GameColorPalette.Highlight);
    }

    public void Update()
    {
        _transform.Rotation = new(0.5, _transform.Rotation.Y + 0.02, 0);
    }
}