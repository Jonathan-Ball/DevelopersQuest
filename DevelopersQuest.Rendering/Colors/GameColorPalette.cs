// DevelopersQuest.Rendering/Colors/GameColorPalette.cs
using DevelopersQuest.Rendering.Geometry;
using Spectre.Console;

namespace DevelopersQuest.Rendering.Colors;

/// <summary>Colours used to shade one material: lit face, shadowed face, and edge lines.</summary>
public readonly record struct MaterialColors(Color Lit, Color Shadow, Color Edge);

public static class GameColorPalette
{
    private static Color C(byte r, byte g, byte b) => new(r, g, b);

    // Primary
    public static readonly Color Primary = C(184, 134, 11);
    public static readonly Color Heading = C(255, 215, 0);
    public static readonly Color Accent = C(184, 134, 11);

    // Text
    public static readonly Color Normal = C(192, 192, 192);
    public static readonly Color Highlight = C(255, 255, 255);
    public static readonly Color Secondary = C(128, 128, 128);

    // Status
    public static readonly Color Success = C(60, 200, 80);
    public static readonly Color Danger = C(220, 50, 47);
    public static readonly Color Warning = C(184, 134, 11);

    // RPG
    public static readonly Color Health = C(220, 50, 47);
    public static readonly Color Mana = C(0, 200, 220);
    public static readonly Color Experience = C(255, 215, 0);
    public static readonly Color Equipment = C(0, 139, 139);
    public static readonly Color Bonus = C(60, 200, 80);
    public static readonly Color Negative = C(139, 0, 0);
    public static readonly Color Legendary = C(160, 60, 200);

    // Layout
    public static readonly Color Border = C(255, 255, 255);
    public static readonly Color SelectedBorder = C(255, 215, 0);
    public static readonly Color Background = C(0, 0, 0);

    public static readonly Color SelectionBackground = C(60, 50, 10);

    public const double GlassAlpha = 0.35;

    public static bool IsTransparent(Material material) => material == Material.Glass;

    public static Color Blend(Color under, Color over, double alpha)
    {
        static byte Mix(byte u, byte o, double a) => (byte)Math.Round(u + (o - u) * a);

        return new Color(Mix(under.R, over.R, alpha), Mix(under.G, over.G, alpha), Mix(under.B, over.B, alpha));
    }

    private static readonly Dictionary<Material, MaterialColors> Materials = new()
    {
        [Material.Glass] = new(C(204, 255, 255), C(0, 139, 139), C(0, 0, 139)),
        [Material.RedLiquid] = new(C(220, 50, 47), C(139, 0, 0), C(139, 0, 0)),
        [Material.BlueLiquid] = new(C(50, 90, 230), C(0, 0, 139), C(0, 0, 139)),
        [Material.GreenLiquid] = new(C(60, 200, 80), C(0, 100, 0), C(0, 100, 0)),
        [Material.Metal] = new(C(255, 255, 255), C(192, 192, 192), C(128, 128, 128)),
        [Material.DarkMetal] = new(C(0, 139, 139), C(128, 128, 128), C(192, 192, 192)),
        [Material.Wood] = new(C(184, 134, 11), C(139, 0, 0), C(128, 128, 128)),
        [Material.Cork] = new(C(184, 134, 11), C(139, 0, 0), C(128, 128, 128)),
        [Material.Foliage] = new(C(60, 200, 80), C(0, 100, 0), C(184, 134, 11)),
    };

    private static readonly MaterialColors DefaultMaterial = new(C(255, 255, 255), C(128, 128, 128), C(192, 192, 192));

    public static MaterialColors ForMaterial(Material material) => Materials.TryGetValue(material, out var colors) ? colors : DefaultMaterial;

    public static Color Shade(Material material, double shade) => shade >= 0.55 ? ForMaterial(material).Lit : ForMaterial(material).Shadow;

    public static Color Edge(Material material) => ForMaterial(material).Edge;
}