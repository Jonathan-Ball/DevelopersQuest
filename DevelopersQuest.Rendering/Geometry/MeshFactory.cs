using System.Net.NetworkInformation;

namespace DevelopersQuest.Rendering.Geometry;

public static class MeshFactory
{
    public static Mesh CreateSmallHealthVial() => CreateVial(Material.RedLiquid);
    public static Mesh CreatePoisonVial() => CreateVial(Material.GreenLiquid);
    public static Mesh CreateManaVial() => CreateVial(Material.BlueLiquid);
    private static Mesh CreateVial(Material liquidMaterial)
    {
        const int segments = 16;
        const double fillY = -0.10;   // liquid level
        const double topY = 0.86;     // top of the glass tube

        var b = new MeshBuilder();

        int Ring(double y, double radius, Material edgeMaterial, bool edges = true)
        {
            int start = -1;
            for (int i = 0; i < segments; i++)
            {
                double angle = 2 * Math.PI * i / segments;
                int index = b.AddVertex(new(Math.Cos(angle) * radius, y, Math.Sin(angle) * radius));
                if (i == 0) start = index;
            }

            if (edges)
                for (int i = 0; i < segments; i++)
                    b.AddEdge(start + i, start + (i + 1) % segments, edgeMaterial);

            return start;
        }

        void Band(int lower, int upper, Vector3 inside, Material material, Material edgeMaterial, bool edges = true)
        {
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                b.AddQuad(lower + i, lower + next, upper + next, upper + i, material, inside);

                if (edges && i % 4 == 0)
                    b.AddEdge(lower + i, upper + i, edgeMaterial);
            }
        }

        void Cap(Vector3 center, int ring, Vector3 inside, Material material)
        {
            int c = b.AddVertex(center);
            for (int i = 0; i < segments; i++)
                b.AddTriangle(c, ring + i, ring + (i + 1) % segments, material, inside);
        }

        // Liquid body: inset copy of the tube up to the fill level, with a flat surface.
        (double Y, double Radius)[] liquid =
        [
            (-0.96, 0.10), (-0.91, 0.22), (-0.81, 0.30), (-0.66, 0.34), (-0.46, 0.36), (fillY, 0.36)
        ];

        int[] liquidRings = liquid.Select(p => Ring(p.Y, p.Radius, liquidMaterial, edges: false)).ToArray();

        for (int i = 0; i < liquid.Length - 1; i++)
            Band(liquidRings[i], liquidRings[i + 1], new(0, (liquid[i].Y + liquid[i + 1].Y) / 2, 0),
                 liquidMaterial, liquidMaterial, edges: false);

        Cap(new(0, liquid[0].Y, 0), liquidRings[0], new(0, liquid[0].Y + 0.2, 0), liquidMaterial);
        Cap(new(0, fillY, 0), liquidRings[^1], new(0, fillY - 0.3, 0), liquidMaterial);

        // Glass tube: rounded bottom, straight sides, open top hidden by the cork.
        (double Y, double Radius)[] glass =
        [
            (-1.00, 0.12), (-0.95, 0.28), (-0.85, 0.37), (-0.70, 0.41), (-0.50, 0.42), (topY, 0.42)
        ];

        int[] glassRings = glass.Select(p => Ring(p.Y, p.Radius, Material.Glass, edges: false)).ToArray();

        for (int i = 0; i < glass.Length - 1; i++)
            Band(glassRings[i], glassRings[i + 1], new(0, (glass[i].Y + glass[i + 1].Y) / 2, 0),
                 Material.Glass, Material.Glass, edges: false);

        Cap(new(0, glass[0].Y, 0), glassRings[0], new(0, glass[0].Y + 0.2, 0), Material.Glass);

        // Brass cord ring around the neck
        int cordLow = Ring(0.60, 0.45, Material.Brass, edges: false);
        int cordHigh = Ring(0.70, 0.45, Material.Brass, edges: false);
        Band(cordLow, cordHigh, new(0, 0.65, 0), Material.Brass, Material.Brass, edges: false);

        // Steel collar with a flat top
        int collarLow = Ring(0.80, 0.47, Material.Steel);
        int collarHigh = Ring(0.98, 0.47, Material.Steel);
        int collarInner = Ring(0.98, 0.36, Material.SteelDark);
        Band(collarLow, collarHigh, new(0, 0.89, 0), Material.Steel, Material.Steel);
        Band(collarHigh, collarInner, new(0, 0.90, 0), Material.Steel, Material.SteelDark);

        // Cork, flaring slightly towards the top
        int corkLow = Ring(0.86, 0.34, Material.Cork);
        int corkTop = Ring(1.30, 0.40, Material.Cork);
        Band(corkLow, corkTop, new(0, 1.08, 0), Material.Cork, Material.Cork);
        Cap(new(0, 1.30, 0), corkTop, new(0, 1.1, 0), Material.Cork);

        return b.Build(fitSize: 1.6);
    }
    public static Mesh CreateCube()
    {
        var b = new MeshBuilder();

        b.AddBox(new(0, 0, 0), new(1, 1, 1), Material.Metal, Material.Metal);

        return b.Build();
    }
    public static Mesh CreateIronSword()
    {
        var b = new MeshBuilder();

        // Blade: hexagonal cross-section. (y, half-width, half-thickness)
        // Straight, swells near the tip, pinches in, then runs to the point.
        (double Y, double HalfWidth, double HalfThickness)[] profile =
        [
            (-0.10, 0.19, 0.07),   // base at the guard
        ( 1.95, 0.19, 0.07),   // end of the straight section
        ( 2.35, 0.25, 0.08),   // swell
        ( 2.75, 0.17, 0.06),   // pinch
        ( 3.15, 0.14, 0.045)   // start of the point
        ];
        const double tipY = 3.65;
        const double bevel = 0.5;

        int[][] rings = profile.Select(p => new[]
        {
        b.AddVertex(new(-p.HalfWidth, p.Y, 0)),
        b.AddVertex(new(-p.HalfWidth * bevel, p.Y, -p.HalfThickness)),
        b.AddVertex(new( p.HalfWidth * bevel, p.Y, -p.HalfThickness)),
        b.AddVertex(new( p.HalfWidth, p.Y, 0)),
        b.AddVertex(new( p.HalfWidth * bevel, p.Y,  p.HalfThickness)),
        b.AddVertex(new(-p.HalfWidth * bevel, p.Y,  p.HalfThickness))
    }).ToArray();

        int tip = b.AddVertex(new(0, tipY, 0));

        // Faces 1 and 4 are the flat sides (darker, pitted). The rest are the lighter bevels.
        static Material BladeFace(int i) => i is 1 or 4 ? Material.IronDark : Material.Iron;

        for (int r = 0; r < rings.Length - 1; r++)
        {
            Vector3 inside = new(0, (profile[r].Y + profile[r + 1].Y) / 2, 0);

            for (int i = 0; i < 6; i++)
            {
                int next = (i + 1) % 6;
                b.AddQuad(rings[r][i], rings[r][next], rings[r + 1][next], rings[r + 1][i], BladeFace(i), inside);

                // Edge lines only along the two cutting edges
                if (i is 0 or 3)
                    b.AddEdge(rings[r][i], rings[r + 1][i], Material.Iron);
            }
        }

        int[] last = rings[^1];
        Vector3 tipInside = new(0, (profile[^1].Y + tipY) / 2, 0);

        for (int i = 0; i < 6; i++)
        {
            int next = (i + 1) % 6;
            b.AddTriangle(last[i], last[next], tip, BladeFace(i), tipInside);

            if (i is 0 or 3)
                b.AddEdge(last[i], tip, Material.Iron);
        }

        // Guard: centre boss with arms that step down and flare at the ends
        b.AddBox(new(0, -0.10, 0), new(0.14, 0.16, 0.17), Material.IronDark, Material.IronDark);

        foreach (int side in new[] { -1, 1 })
        {
            b.AddBox(new(side * 0.32, -0.10, 0), new(0.20, 0.07, 0.12), Material.Iron, Material.IronDark);
            b.AddBox(new(side * 0.54, -0.18, 0), new(0.11, 0.07, 0.12), Material.Iron, Material.IronDark);
            b.AddBox(new(side * 0.68, -0.28, 0), new(0.06, 0.14, 0.13), Material.IronDark, Material.IronDark);
        }

        // Grip: short, wrapped in alternating leather
        for (int i = 0; i < 3; i++)
        {
            Material wrap = i % 2 == 0 ? Material.Leather : Material.LeatherDark;
            b.AddBox(new(0, -0.34 - i * 0.17, 0), new(0.085, 0.085, 0.085), wrap, wrap);
        }

        // Pommel: wide disc over a smaller cap
        b.AddBox(new(0, -0.90, 0), new(0.15, 0.06, 0.15), Material.Iron, Material.IronDark);
        b.AddBox(new(0, -1.03, 0), new(0.19, 0.08, 0.19), Material.IronDark, Material.IronDark);

        return b.Build(fitSize: 3.2);
    }
    public static Mesh CreateSteelSword()
    {
        const int segments = 12;
        var b = new MeshBuilder();

        // Blade: hexagonal cross-section that tapers the whole way. (y, half-width, half-thickness)
        (double Y, double HalfWidth, double HalfThickness)[] profile =
        [
            (-0.10, 0.25, 0.075),   // base at the guard
        ( 1.00, 0.22, 0.070),
        ( 2.00, 0.18, 0.062),
        ( 2.90, 0.11, 0.045)
        ];
        const double tipY = 3.55;
        const double bevel = 0.5;

        int[][] rings = profile.Select(p => new[]
        {
        b.AddVertex(new(-p.HalfWidth, p.Y, 0)),
        b.AddVertex(new(-p.HalfWidth * bevel, p.Y, -p.HalfThickness)),
        b.AddVertex(new( p.HalfWidth * bevel, p.Y, -p.HalfThickness)),
        b.AddVertex(new( p.HalfWidth, p.Y, 0)),
        b.AddVertex(new( p.HalfWidth * bevel, p.Y,  p.HalfThickness)),
        b.AddVertex(new(-p.HalfWidth * bevel, p.Y,  p.HalfThickness))
    }).ToArray();

        int tip = b.AddVertex(new(0, tipY, 0));

        // Faces 1 and 4 are the flat sides (darker fuller). The rest are the bright bevels.
        static Material BladeFace(int i) => i is 1 or 4 ? Material.SteelDark : Material.Steel;

        for (int r = 0; r < rings.Length - 1; r++)
        {
            Vector3 inside = new(0, (profile[r].Y + profile[r + 1].Y) / 2, 0);

            for (int i = 0; i < 6; i++)
            {
                int next = (i + 1) % 6;
                b.AddQuad(rings[r][i], rings[r][next], rings[r + 1][next], rings[r + 1][i], BladeFace(i), inside);

                // Edge lines only along the two cutting edges
                if (i is 0 or 3)
                    b.AddEdge(rings[r][i], rings[r + 1][i], Material.Steel);
            }
        }

        int[] last = rings[^1];
        Vector3 tipInside = new(0, (profile[^1].Y + tipY) / 2, 0);

        for (int i = 0; i < 6; i++)
        {
            int next = (i + 1) % 6;
            b.AddTriangle(last[i], last[next], tip, BladeFace(i), tipInside);

            if (i is 0 or 3)
                b.AddEdge(last[i], tip, Material.Steel);
        }

        // Solid cylinder along Y, used for the grip, rings and pommel.
        void Cylinder(double y0, double y1, double radius, Material material)
        {
            int Ring(double y)
            {
                int start = -1;
                for (int i = 0; i < segments; i++)
                {
                    double angle = 2 * Math.PI * i / segments;
                    int index = b.AddVertex(new(Math.Cos(angle) * radius, y, Math.Sin(angle) * radius));
                    if (i == 0) start = index;
                }
                return start;
            }

            int low = Ring(y0), high = Ring(y1);
            Vector3 inside = new(0, (y0 + y1) / 2, 0);

            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                b.AddQuad(low + i, low + next, high + next, high + i, material, inside);
            }

            int bottom = b.AddVertex(new(0, y0, 0));
            int top = b.AddVertex(new(0, y1, 0));

            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                b.AddTriangle(bottom, low + i, low + next, material, inside);
                b.AddTriangle(top, high + i, high + next, material, inside);
            }
        }

        // Guard: slim crossbar with tips that curve up towards the blade
        b.AddBox(new(0, -0.10, 0), new(0.13, 0.13, 0.15), Material.Steel, Material.SteelDark);
        b.AddBox(new(0, -0.14, 0), new(0.46, 0.05, 0.09), Material.SteelDark, Material.SteelDark);

        foreach (int side in new[] { -1, 1 })
        {
            b.AddBox(new(side * 0.50, -0.10, 0), new(0.07, 0.08, 0.08), Material.Steel, Material.SteelDark);
            b.AddBox(new(side * 0.55, -0.01, 0), new(0.05, 0.09, 0.07), Material.Steel, Material.SteelDark);
        }

        // Grip: leather with a steel ring at each end and one in the middle
        Cylinder(-0.86, -0.24, 0.075, Material.Leather);
        Cylinder(-0.30, -0.24, 0.10, Material.SteelDark);
        Cylinder(-0.58, -0.52, 0.095, Material.SteelDark);
        Cylinder(-0.86, -0.80, 0.10, Material.SteelDark);

        // Pommel: round disc with a darker boss underneath
        Cylinder(-1.00, -0.86, 0.21, Material.Steel);
        Cylinder(-1.08, -1.00, 0.10, Material.SteelDark);

        return b.Build(fitSize: 3.2);
    }
    public static Mesh CreateIronHelmet()
    {
        const int segments = 24;
        var b = new MeshBuilder();

        int Ring(double y, double radius)
        {
            int start = -1;
            for (int i = 0; i < segments; i++)
            {
                double angle = 2 * Math.PI * i / segments;
                int index = b.AddVertex(new(Math.Cos(angle) * radius, y, Math.Sin(angle) * radius));
                if (i == 0) start = index;
            }
            return start;
        }

        // Extrudes a convex polygon between a front and back copy (fan from vertex 0).
        void Slab(Vector3[] front, Vector3[] back, Material material, Material edgeMaterial, Vector3 inside)
        {
            int[] f = front.Select(b.AddVertex).ToArray();
            int[] k = back.Select(b.AddVertex).ToArray();
            int n = f.Length;

            for (int i = 1; i < n - 1; i++)
            {
                b.AddTriangle(f[0], f[i], f[i + 1], material, inside);
                b.AddTriangle(k[0], k[i], k[i + 1], material, inside);
            }

            for (int i = 0; i < n; i++)
            {
                int next = (i + 1) % n;
                b.AddQuad(f[i], f[next], k[next], k[i], material, inside);
                b.AddEdge(f[i], f[next], edgeMaterial);
            }
        }

        // Skull profile: (y, radius). Fullest around the brow, closing to a rounded point.
        (double Y, double Radius)[] profile =
        [
            (-1.30, 0.80),
        (-0.90, 0.86),
        (-0.40, 0.92),
        ( 0.10, 0.95),
        ( 0.55, 0.90),
        ( 0.95, 0.76),
        ( 1.30, 0.52),
        ( 1.55, 0.26)
        ];

        int[] rings = profile.Select(p => Ring(p.Y, p.Radius)).ToArray();

        // Front of the helmet faces -Z, which is vertex index 18 of 24.
        // Bands 0-1 (chin to cheek) get a narrow opening, bands 2-3 (eyes) a wide one.
        // Band 4 and above are closed, which forms the brow.
        static (int First, int Last)? Opening(int band) => band switch
        {
            <= 1 => (16, 19),
            <= 3 => (15, 20),
            _ => null
        };

        for (int k = 0; k < profile.Length - 1; k++)
        {
            Vector3 inside = new(0, (profile[k].Y + profile[k + 1].Y) / 2, 0);
            var opening = Opening(k);

            for (int i = 0; i < segments; i++)
            {
                if (opening is { } o && i >= o.First && i <= o.Last)
                    continue;

                int next = (i + 1) % segments;
                b.AddQuad(rings[k] + i, rings[k] + next, rings[k + 1] + next, rings[k + 1] + i,
                          k <= 0 ? Material.IronDark : Material.Iron, inside);
            }

            // Rim lines up both sides of the opening
            if (opening is { } r)
            {
                b.AddEdge(rings[k] + r.First, rings[k + 1] + r.First, Material.Metal);
                b.AddEdge(rings[k] + r.Last + 1, rings[k + 1] + r.Last + 1, Material.Metal);
            }
        }

        // Rim along the brow (top of the opening) and the step where the opening narrows
        for (int i = 15; i <= 20; i++)
            b.AddEdge(rings[4] + i, rings[4] + i + 1, Material.Metal);

        b.AddEdge(rings[2] + 15, rings[2] + 16, Material.Metal);
        b.AddEdge(rings[2] + 20, rings[2] + 21, Material.Metal);

        // Top cap
        int capTip = b.AddVertex(new(0, 1.68, 0));
        for (int i = 0; i < segments; i++)
            b.AddTriangle(capTip, rings[^1] + i, rings[^1] + (i + 1) % segments, Material.Iron, new(0, 1.2, 0));

        // Low ridge along the top, front to back. Points are (z, y).
        (double Z, double Y)[] ridge = [(-0.55, 1.15), (-0.30, 1.50), (0.10, 1.72), (0.55, 1.35), (0.82, 0.75)];
        Slab(
            ridge.Select(p => new Vector3(-0.045, p.Y, p.Z)).ToArray(),
            ridge.Select(p => new Vector3(0.045, p.Y, p.Z)).ToArray(),
            Material.IronDark, Material.IronDark, new(0, 1.2, 0));

        // Neck guard: plate at the back that flares outwards and downwards
        Slab(
            [new(-0.62, -0.30, 0.90), new(0.62, -0.30, 0.90), new(0.82, -1.55, 1.20), new(-0.82, -1.55, 1.20)],
            [new(-0.58, -0.30, 0.80), new(0.58, -0.30, 0.80), new(0.76, -1.55, 1.08), new(-0.76, -1.55, 1.08)],
            Material.IronDark, Material.Iron, new(0, -0.9, 0.95));

        return b.Build(fitSize: 2.8);
    }
    public static Mesh CreateHealthPotion()
    {
        const int segments = 16;
        const double fillY = 0.30;   // liquid level
        const double wall = 0.08;    // gap between liquid and glass

        var b = new MeshBuilder();

        (double Y, double Radius)[] profile =
        [
            (-0.92, 0.32), (-0.86, 0.52), (-0.68, 0.70), (-0.40, 0.80), (-0.10, 0.80),
        ( 0.20, 0.66), ( 0.48, 0.38), ( 0.62, 0.22), ( 1.00, 0.20), ( 1.06, 0.27), ( 1.16, 0.27)
        ];

        int Ring(double y, double radius, Material edgeMaterial, bool edges = true)
        {
            int start = -1;
            for (int i = 0; i < segments; i++)
            {
                double angle = 2 * Math.PI * i / segments;
                int index = b.AddVertex(new(Math.Cos(angle) * radius, y, Math.Sin(angle) * radius));
                if (i == 0) start = index;
            }

            if (edges)
                for (int i = 0; i < segments; i++)
                    b.AddEdge(start + i, start + (i + 1) % segments, edgeMaterial);

            return start;
        }

        void Band(int lower, int upper, Vector3 inside, Material material, Material edgeMaterial, bool edges = true)
        {
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                b.AddQuad(lower + i, lower + next, upper + next, upper + i, material, inside);

                if (edges && i % 4 == 0)
                    b.AddEdge(lower + i, upper + i, edgeMaterial);
            }
        }

        void Cap(Vector3 center, int ring, Vector3 inside, Material material)
        {
            int c = b.AddVertex(center);
            for (int i = 0; i < segments; i++)
                b.AddTriangle(c, ring + i, ring + (i + 1) % segments, material, inside);
        }

        double RadiusAt(double y)
        {
            for (int i = 0; i < profile.Length - 1; i++)
            {
                var p = profile[i];
                var q = profile[i + 1];
                if (y >= p.Y && y <= q.Y)
                    return p.Radius + (q.Radius - p.Radius) * (y - p.Y) / (q.Y - p.Y);
            }
            return profile[^1].Radius;
        }

        // Liquid body: inset copy of the bottle up to the fill level, with a flat surface.
        var liquid = profile
            .Where(p => p.Y + 0.04 < fillY)
            .Select(p => (Y: p.Y + 0.04, Radius: p.Radius - wall))
            .ToList();
        liquid.Add((fillY, RadiusAt(fillY) - wall));

        int[] liquidRings = liquid.Select(p => Ring(p.Y, p.Radius, Material.RedLiquid, edges: false)).ToArray();

        for (int i = 0; i < liquid.Count - 1; i++)
            Band(liquidRings[i], liquidRings[i + 1], new(0, (liquid[i].Y + liquid[i + 1].Y) / 2, 0),
                 Material.RedLiquid, Material.RedLiquid, edges: false);

        Cap(new(0, liquid[0].Y, 0), liquidRings[0], new(0, liquid[0].Y + 0.2, 0), Material.RedLiquid);
        Cap(new(0, fillY, 0), liquidRings[^1], new(0, fillY - 0.3, 0),  Material.RedLiquid);

        // Glass shell: full bottle outline, no edge lines so it reads as a tint.
        int[] shell = profile.Select(p => Ring(p.Y, p.Radius, Material.Glass, edges: false)).ToArray();

        for (int i = 0; i < profile.Length - 1; i++)
            Band(shell[i], shell[i + 1], new(0, (profile[i].Y + profile[i + 1].Y) / 2, 0),
                 Material.Glass, Material.Glass, edges: false);

        Cap(new(0, profile[0].Y, 0), shell[0], new(0, profile[0].Y + 0.2, 0), Material.Glass);

        // Cork (opaque)
        int corkBottom = Ring(1.16, 0.18, Material.Cork);
        int corkTop = Ring(1.55, 0.22, Material.Cork);

        Band(shell[^1], corkBottom, new(0, 1.0, 0), Material.Glass, Material.Glass, edges: false);
        Band(corkBottom, corkTop, new(0, 1.35, 0), Material.Cork, Material.Cork);
        Cap(new(0, 1.55, 0), corkTop, new(0, 1.3, 0), Material.Cork);

        return b.Build();
    }
    public static Mesh CreatePineTree()
    {
        const int segments = 8;   // low count suits the coarse grid and gives faceted shading

        var b = new MeshBuilder();

        // Trunk (top overlaps the first tier so there is no gap)
        b.AddBox(new(0, -0.55, 0), new(0.20, 0.50, 0.20), Material.Wood, Material.Wood);

        // Foliage tiers: (base Y, base radius, apex Y). Each tier starts inside the one below.
        (double BaseY, double Radius, double ApexY)[] tiers =
        [
            (-0.20, 1.00, 0.80),
        ( 0.50, 0.80, 1.60),
        ( 1.20, 0.58, 2.30),
        ( 1.80, 0.36, 2.90)
        ];

        foreach (var tier in tiers)
        {
            int apex = b.AddVertex(new(0, tier.ApexY, 0));
            int ring = -1;

            for (int i = 0; i < segments; i++)
            {
                double angle = 2 * Math.PI * i / segments;
                int index = b.AddVertex(new(Math.Cos(angle) * tier.Radius, tier.BaseY, Math.Sin(angle) * tier.Radius));
                if (i == 0) ring = index;
            }

            int baseCenter = b.AddVertex(new(0, tier.BaseY, 0));

            Vector3 coneInside = new(0, tier.BaseY + (tier.ApexY - tier.BaseY) * 0.3, 0);
            Vector3 underInside = new(0, tier.BaseY + 0.3, 0);

            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;

                b.AddTriangle(ring + i, ring + next, apex, Material.Foliage, coneInside);
                b.AddTriangle(baseCenter, ring + i, ring + next, Material.Foliage, underInside);

                b.AddEdge(ring + i, ring + next, Material.Foliage);

                if (i % 2 == 0)
                    b.AddEdge(ring + i, apex, Material.Foliage);
            }
        }

        return b.Build(fitSize: 3.0);
    }
}
