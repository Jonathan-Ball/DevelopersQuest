using DevelopersQuest.Core.Items;
using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Geometry;
using DevelopersQuest.Rendering.Terminal;

namespace DevelopersQuest.Rendering;

public class ItemPreviewRenderer
{
    private readonly WireframeRenderer _wireframeRenderer = new();

    private Dictionary<ItemType, Mesh> _meshes = new();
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

    public ItemPreviewRenderer()
    {
        _meshes = new Dictionary<ItemType, Mesh>
        {
            [ItemType.IronSword] = MeshFactory.CreateIronSword(),
            [ItemType.IronHelmet] = MeshFactory.CreateIronHelmet(),
            [ItemType.LargeHealthPotion] = MeshFactory.CreateHealthPotion(),
            [ItemType.SmallHealthPotion] = MeshFactory.CreateSmallHealthVial(),
            [ItemType.SmallManaPotion] = MeshFactory.CreateManaVial(),
            [ItemType.SmallPoisonPotion] = MeshFactory.CreatePoisonVial(),
        };
    }

    public void Render(SpectreConsoleRenderer renderer, Item item, int x, int y, int width, int height)
    {
        var selectedMesh = _meshes[item.ItemType];

        _wireframeRenderer.Draw(
            renderer,
            selectedMesh,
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
        _transform.Rotation = new(-0.5, _transform.Rotation.Y + 0.02, 0);
    }
}