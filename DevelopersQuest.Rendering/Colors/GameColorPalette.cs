// DevelopersQuest.Rendering/Colors/GameColorPalette.cs
using DevelopersQuest.Core.Items;
using DevelopersQuest.Rendering.Geometry;
using Spectre.Console;

namespace DevelopersQuest.Rendering.Colors;

/// <summary>Colours used to shade one material: lit face, shadowed face, and edge lines.</summary>
public readonly record struct MaterialColors(Color Lit, Color Shadow, Color Edge, bool Smooth = false, int Steps = 2);

public static class GameColorPalette
{
    // Shade values at or above this get the full Lit colour in stepped materials.
    // Lower it to make stepped materials brighter overall, raise it to make them darker.
    private const double SteppedLitShade = 0.8;

    // Primary
    public static readonly Color Primary = CreateColor(176, 136, 82);   // #B08852 warm tan-brown
    public static readonly Color Heading = CreateColor(232, 216, 168);          // #E8D8A8 aged parchment
    public static readonly Color Accent = CreateColor(176, 136, 82);



    // Text
    public static readonly Color Normal = Color.Silver;             // 192,192,192
    public static readonly Color Highlight = CreateColor(245, 235, 200);        // #F5EBC8 light parchment for selected text
    public static readonly Color Secondary = Color.Grey;            // 128,128,128

    // Status
    public static readonly Color Success = CreateColor(60, 200, 80);          // custom: nothing named is close
    public static readonly Color Danger = Color.Red3_1;             // 215,0,0
    public static readonly Color Warning = Color.DarkGoldenrod;

    // RPG
    public static readonly Color Health = Color.Red3_1;
    public static readonly Color Mana = Color.DarkTurquoise;        // 0,215,215
    public static readonly Color Experience = Color.Gold1;
    public static readonly Color Equipment = Color.Turquoise4;      // 0,135,135
    public static readonly Color Bonus = CreateColor(60, 200, 80);
    public static readonly Color Negative = Color.DarkRed_1;        // 135,0,0
                                                                    // Rarity
    public static readonly Color Common = Color.Silver;                       // same grey as normal text
    public static readonly Color Uncommon = CreateColor(80, 200, 90);         // green
    public static readonly Color Rare = CreateColor(80, 150, 235);            // blue
    public static readonly Color Epic = CreateColor(255, 150, 40);            // orange
    public static readonly Color Legendary = CreateColor(160, 60, 220);       // purple

    // Layout
    public static readonly Color Border = Color.White;
    public static readonly Color SelectedBorder = CreateColor(222, 196, 140);   // #DEC48C slightly darker, so selected frames stand out
    public static readonly Color Background = Color.Black;

    public static readonly Color SelectionBackground = CreateColor(60, 50, 10);   // custom dark gold, no named equivalent

    public const double GlassAlpha = 0.35;          // glass over empty background: keeps the bottle visible
    public const double GlassOverAlpha = 0.18;      // glass over something (the liquid): only a light sheen

    public static bool IsTransparent(Material material) => material == Material.Glass;
    private static Color CreateColor(byte r, byte g, byte b) => new(r, g, b);


    public static Color Blend(Color under, Color over, double alpha)
    {
        static byte Mix(byte u, byte o, double a) => (byte)Math.Round(u + (o - u) * a);

        return new Color(Mix(under.R, over.R, alpha), Mix(under.G, over.G, alpha), Mix(under.B, over.B, alpha));
    }

    private static readonly Dictionary<Material, MaterialColors> Materials = new()
    {
        [Material.Glass] = new(CreateColor(235, 245, 250), CreateColor(170, 185, 195), CreateColor(90, 110, 130), Smooth: true),
        [Material.RedLiquid] = new(CreateColor(210, 25, 35), CreateColor(90, 0, 10), CreateColor(75, 0, 8), Smooth: true),
        [Material.BlueLiquid] = new(CreateColor(50, 90, 230), Color.DarkBlue, Color.DarkBlue, Smooth: true),
        [Material.GreenLiquid] = new(CreateColor(60, 200, 80), Color.DarkGreen, Color.DarkGreen, Smooth: true),
        [Material.Metal] = new(Color.White, Color.Silver, Color.Grey),
        [Material.DarkMetal] = new(Color.Turquoise4, Color.Grey, Color.Silver),
        [Material.Wood] = new(Color.DarkGoldenrod, Color.DarkRed_1, Color.Grey),
        [Material.Cork] = new(CreateColor(190, 150, 95), CreateColor(120, 85, 50), CreateColor(80, 55, 30)),
        [Material.Foliage] = new(CreateColor(60, 200, 80), Color.DarkGreen, Color.DarkGoldenrod),
        [Material.Steel] = new(CreateColor(225, 232, 240), CreateColor(140, 150, 165), CreateColor(90, 100, 115), Steps: 4),
        [Material.SteelDark] = new(CreateColor(170, 180, 195), CreateColor(95, 105, 120), CreateColor(70, 78, 90), Steps: 4),
        [Material.RustSteel] = new(CreateColor(205, 178, 158), CreateColor(135, 110, 95), CreateColor(95, 76, 65), Steps: 4),
        [Material.Brass] = new(CreateColor(214, 170, 70), CreateColor(140, 100, 35), CreateColor(100, 70, 25)),
        [Material.Leather] = new(CreateColor(130, 85, 50), CreateColor(80, 50, 30), CreateColor(50, 30, 20)),
        [Material.LeatherDark] = new(CreateColor(95, 60, 35), CreateColor(60, 38, 22), CreateColor(40, 25, 15)),
        [Material.RedGem] = new(CreateColor(220, 40, 70), CreateColor(130, 15, 40), CreateColor(90, 10, 30)),
        [Material.GreenGem] = new(CreateColor(60, 220, 120), CreateColor(20, 130, 70), CreateColor(10, 85, 45)),
        [Material.BlueGem] = new(CreateColor(70, 130, 240), CreateColor(30, 70, 160), CreateColor(20, 45, 110)),
        [Material.AmberGem] = new(CreateColor(255, 190, 50), CreateColor(180, 110, 20), CreateColor(120, 70, 10)),
        [Material.Iron] = new(CreateColor(165, 168, 172), CreateColor(105, 107, 112), CreateColor(78, 80, 85), Steps: 4),
        [Material.IronDark] = new(CreateColor(128, 131, 136), CreateColor(80, 82, 88), CreateColor(58, 60, 65), Steps: 4),
        [Material.IronScraped] = new(CreateColor(214, 216, 220), CreateColor(128, 130, 135), CreateColor(92, 94, 99), Steps: 4),
        [Material.RustIron] = new(CreateColor(150, 118, 98), CreateColor(100, 78, 66), CreateColor(72, 56, 48), Steps: 4),
        [Material.Skin] = new(CreateColor(224, 172, 135), CreateColor(150, 105, 80), CreateColor(110, 75, 55), Steps: 4),
    };

    private static readonly MaterialColors DefaultMaterial = new(Color.White, Color.Grey, Color.Silver);

    

    public static MaterialColors ForMaterial(Material material) =>
        Materials.TryGetValue(material, out var colors) ? colors : DefaultMaterial;

    public static Color Shade(Material material, double shade)
    {
        var colors = ForMaterial(material);

        if (colors.Smooth)
        {
            // shade runs from _ambient (0.2) to 1.0, so remap it to 0..1.
            double smooth = Math.Clamp((shade - 0.2) / 0.8, 0, 1);
            return Blend(colors.Shadow, colors.Lit, smooth);
        }

        if (colors.Steps <= 2) return shade >= 0.55 ? colors.Lit : colors.Shadow;   // hard-edged, as before

        // Stepped: split the shade range into bands, each a fixed blend of Shadow -> Lit.
        double t = Math.Clamp((shade - 0.2) / (SteppedLitShade - 0.2), 0, 1);
        int step = (int)Math.Round(t * (colors.Steps - 1));
        return Blend(colors.Shadow, colors.Lit, step / (double)(colors.Steps - 1));
    }

    public static Color Edge(Material material) => ForMaterial(material).Edge;

    public static Color ForRarity(Rarity rarity) => rarity switch
    {
        Rarity.Uncommon => Uncommon,
        Rarity.Rare => Rare,
        Rarity.Epic => Epic,
        Rarity.Legendary => Legendary,
        _ => Common
    };
}