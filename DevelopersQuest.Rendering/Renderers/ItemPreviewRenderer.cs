using DevelopersQuest.Core.Items;
using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Geometry;
using DevelopersQuest.Rendering.Terminal;

namespace DevelopersQuest.Rendering.Renderers;

public readonly record struct PreviewSettings(
    double Scale = 1.6,
    double TiltX = -0.5,    // forward/back tilt
    double TiltZ = 0.0,     // lean in the screen plane (diagonal)
    double OffsetY = 0.0);  // nudge up (+) or down (-)

public class ItemPreviewRenderer
{
    private sealed record Entry(Mesh Mesh, PreviewSettings Settings);

    // Built once for the whole app. Adding an item means adding one line here.
    private static readonly Dictionary<ItemType, Entry> ItemEntries = new()
    {
        // Swords: long and thin, so less tilt and a slight lean to use the height
        [ItemType.IronSword] = new(MeshFactory.CreateIronSword(), new(Scale: 1.8, TiltX: -0.15, TiltZ: -0.25)),
        [ItemType.SteelSword] = new(MeshFactory.CreateSteelSword(), new(Scale: 1.8, TiltX: -0.15, TiltZ: -0.25)),

        // Armour
        [ItemType.IronHelmet] = new(MeshFactory.CreateIronHelmet(), new(Scale: 1.8, TiltX: -0.3)),
        [ItemType.SteelHelmet] = new(MeshFactory.CreateSteelHelmet(), new(Scale: 1.8, TiltX: -0.3)),

        // Potions: the large bottle stays as it is, the small vials are scaled up and leaned
        [ItemType.LargeHealthPotion] = new(MeshFactory.CreateHealthPotion(), new(Scale: 1.6, TiltX: -0.5)),
        [ItemType.SmallHealthPotion] = new(MeshFactory.CreateSmallHealthVial(), new(Scale: 2.0, TiltX: -0.3, TiltZ: 0.4)),
        [ItemType.SmallManaPotion] = new(MeshFactory.CreateManaVial(), new(Scale: 2.0, TiltX: -0.3, TiltZ: 0.4)),
        [ItemType.SmallPoisonVial] = new(MeshFactory.CreatePoisonVial(), new(Scale: 2.0, TiltX: -0.3, TiltZ: 0.4)),
    };

    // Anything without an entry (Unknown, unfinished items) shows this.
    private static readonly Entry Fallback = new(MeshFactory.CreateCube(), new(Scale: 1.6, TiltX: -0.5));

    private Item _item;
    private readonly MeshRenderer _wireframeRenderer = new();
    private readonly Transform3D _transform = new();
    private readonly Camera _camera = Camera.CreatePreview();
    private readonly Entry _entry;
    private double _spin;

    public ItemPreviewRenderer(Item item)
    {
        _item = item;
        _entry = ItemEntries.TryGetValue(item.ItemType, out var found) ? found : Fallback;
        Apply(); ;
    }

    public void Render(SpectreConsoleRenderer renderer, int x, int y, int width, int height)
    {
        _wireframeRenderer.Draw(
            renderer,
            _entry.Mesh,
            _transform,
            _camera,
            x,
            y,
            width,
            height - 2);

        var itemName = _item.Name ?? "Unknown Item";
        var nameX = x + (width - itemName.Length) / 2;
        renderer.WriteAt(nameX, y + height - 2, itemName, GameColorPalette.Highlight);
    }

    public void Update()
    {
        _spin += 0.02;
        Apply();
    }

    private void Apply()
    {
        var s = _entry.Settings;

        _transform.Position = new(0, s.OffsetY, 5);
        _transform.Scale = new(s.Scale, s.Scale, s.Scale);
        _transform.Rotation = new(s.TiltX, _spin, s.TiltZ);
    }
}