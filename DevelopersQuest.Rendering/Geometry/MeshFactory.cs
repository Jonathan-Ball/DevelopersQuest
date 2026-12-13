namespace DevelopersQuest.Rendering.Geometry;

public static class MeshFactory
{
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
        (double Y, double HalfWidth, double HalfThickness)[] profile =
        [
            (-0.10, 0.26, 0.08),
        ( 2.10, 0.26, 0.08),
        ( 2.60, 0.15, 0.05)
        ];
        const double tipY = 3.00;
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

        for (int r = 0; r < rings.Length - 1; r++)
        {
            Vector3 inside = new(0, (profile[r].Y + profile[r + 1].Y) / 2, 0);

            for (int i = 0; i < 6; i++)
            {
                int next = (i + 1) % 6;
                b.AddQuad(rings[r][i], rings[r][next], rings[r + 1][next], rings[r + 1][i], Material.Metal, inside);
                b.AddEdge(rings[r][i], rings[r + 1][i], Material.Metal);
            }
        }

        int[] last = rings[^1];
        Vector3 tipInside = new(0, (profile[^1].Y + tipY) / 2, 0);

        for (int i = 0; i < 6; i++)
        {
            int next = (i + 1) % 6;
            b.AddTriangle(last[i], last[next], tip, Material.Metal, tipInside);
            b.AddEdge(last[i], tip, Material.Metal);
        }

        foreach (int[] ring in rings)
            for (int i = 0; i < 6; i++)
                b.AddEdge(ring[i], ring[(i + 1) % 6], Material.Metal);

        // Guard
        b.AddBox(new(0, -0.10, 0), new(0.50, 0.13, 0.20), Material.DarkMetal, Material.DarkMetal);

        // Grip
        b.AddBox(new(0, -0.58, 0), new(0.09, 0.40, 0.09), Material.Wood, Material.Wood);

        // Pommel
        b.AddBox(new(0, -1.10, 0), new(0.22, 0.19, 0.22), Material.DarkMetal, Material.DarkMetal);

        return b.Build(fitSize: 3.0);
    }
    public static Mesh CreateIronHelmet()
    {
        const int segments = 16;

        var b = new MeshBuilder();

        int Ring(double y, double radius, Material edgeMaterial)
        {
            int start = -1;
            for (int i = 0; i < segments; i++)
            {
                double angle = 2 * Math.PI * i / segments;
                int index = b.AddVertex(new(Math.Cos(angle) * radius, y, Math.Sin(angle) * radius));
                if (i == 0) start = index;
            }

            for (int i = 0; i < segments; i++)
                b.AddEdge(start + i, start + (i + 1) % segments, edgeMaterial);

            return start;
        }

        void Band(int lower, int upper, Vector3 inside, Material material, Material edgeMaterial)
        {
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                b.AddQuad(lower + i, lower + next, upper + next, upper + i, material, inside);

                if (i % 4 == 0)
                    b.AddEdge(lower + i, upper + i, edgeMaterial);
            }
        }

        void Cap(Vector3 center, int ring, Vector3 inside, Material material)
        {
            int c = b.AddVertex(center);
            for (int i = 0; i < segments; i++)
                b.AddTriangle(c, ring + i, ring + (i + 1) % segments, material, inside);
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
                b.AddEdge(k[i], k[next], edgeMaterial);
                b.AddEdge(f[i], k[i], edgeMaterial);
            }
        }

        // Brow band (wraps the head, dark)
        int bandBottom = Ring(-0.35, 1.00, Material.DarkMetal);
        int bandTop = Ring(0.05, 1.00, Material.DarkMetal);
        Band(bandBottom, bandTop, new(0, -0.1, 0), Material.DarkMetal, Material.DarkMetal);

        // Dome: egg-shaped, narrower than the band so the band stands proud
        (double Y, double Radius)[] dome =
        [
            (0.05, 0.88),
        (0.45, 0.85),
        (0.85, 0.72),
        (1.20, 0.48),
        (1.48, 0.22)
        ];

        int[] rings = dome.Select(p => Ring(p.Y, p.Radius, Material.Metal)).ToArray();

        // Flat ledge between the band top and the dome base
        Band(bandTop, rings[0], new(0, -0.2, 0), Material.DarkMetal, Material.DarkMetal);

        for (int i = 0; i < dome.Length - 1; i++)
        {
            double midY = (dome[i].Y + dome[i + 1].Y) / 2;
            Band(rings[i], rings[i + 1], new(0, midY, 0), Material.Metal, Material.Metal);
        }

        Cap(new(0, 1.72, 0), rings[^1], new(0, 1.0, 0), Material.Metal);

        // Crest: tall fin along the top, front to back. Points are (z, y).
        (double Z, double Y)[] fin = [(-0.60, 0.90), (-0.15, 1.95), (0.25, 1.85), (0.65, 0.80)];
        Slab(
            fin.Select(p => new Vector3(-0.08, p.Y, p.Z)).ToArray(),
            fin.Select(p => new Vector3(0.08, p.Y, p.Z)).ToArray(),
            Material.DarkMetal, Material.DarkMetal, new(0, 1.4, 0));

        // Face: the front of the helmet faces -Z, towards the camera.

        // Nose bar between the eye openings
        b.AddBox(new(0, -0.62, -1.02), new(0.09, 0.30, 0.07), Material.DarkMetal, Material.DarkMetal);

        // Side bars framing the outside of the eye openings
        b.AddBox(new(-0.82, -0.62, -0.56), new(0.10, 0.30, 0.10), Material.DarkMetal, Material.DarkMetal);
        b.AddBox(new(0.82, -0.62, -0.56), new(0.10, 0.30, 0.10), Material.DarkMetal, Material.DarkMetal);

        // Pointed lower face plate. Fan runs from the chin point.
        Vector3 chin = new(0, -1.55, -1.10);
        Vector3 left = new(-0.80, -0.90, -0.58);
        Vector3 mid = new(0, -0.90, -1.00);
        Vector3 right = new(0.80, -0.90, -0.58);

        Vector3 Inward(Vector3 v) => new(v.X * 0.88, v.Y, v.Z * 0.88);

        Slab(
            [chin, left, mid, right],
            [Inward(chin), Inward(left), Inward(mid), Inward(right)],
            Material.Metal, Material.DarkMetal, new(0, -1.1, -0.94));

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

        int[] liquidRings = liquid.Select(p => Ring(p.Y, p.Radius, Material.RedLiquid)).ToArray();

        for (int i = 0; i < liquid.Count - 1; i++)
            Band(liquidRings[i], liquidRings[i + 1], new(0, (liquid[i].Y + liquid[i + 1].Y) / 2, 0),
                 Material.RedLiquid, Material.RedLiquid);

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
