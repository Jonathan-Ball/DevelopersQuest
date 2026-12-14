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
        const int S = 2;                 // segment multiplier (24 -> 48 around the ring)
        const int Sub = 2;               // each original profile band is split into this many
        const int segments = 24 * S;
        var b = new MeshBuilder();

        // Dents: (angle, y, angular width, vertical width, depth as a fraction of the radius).
        // Index 18 of 24 is the front, so two of these now sit on the visible front dome.
        (double Angle, double Y, double AngleWidth, double YWidth, double Depth)[] dents =
        [
            (18 * 2 * Math.PI / 24,  0.95, 0.30, 0.28, 0.09),   // front dome, just above the brow
        (15.5 * 2 * Math.PI / 24, 1.15, 0.28, 0.25, 0.08),  // front-left of the dome
        ( 3 * 2 * Math.PI / 24, -0.10, 0.30, 0.40, 0.08)    // side of the cheek
        ];

        double Dent(double angle, double y)
        {
            double total = 0;
            foreach (var d in dents)
            {
                double da = Math.Abs(angle - d.Angle);
                da = Math.Min(da, 2 * Math.PI - da);
                double dy = y - d.Y;
                total += d.Depth * Math.Exp(-Math.Pow(da / d.AngleWidth, 2) - Math.Pow(dy / d.YWidth, 2));
            }
            return total;
        }

        int Ring(double y, double radius)
        {
            int start = -1;
            for (int i = 0; i < segments; i++)
            {
                double angle = 2 * Math.PI * i / segments;
                double r = radius * (1 - Dent(angle, y));
                int index = b.AddVertex(new(Math.Cos(angle) * r, y, Math.Sin(angle) * r));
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

        // Original skull profile: (y, radius).
        (double Y, double Radius)[] baseProfile =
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

        // Split every band into Sub bands by interpolating, so the shape is unchanged.
        var profileList = new List<(double Y, double Radius)>();
        for (int p = 0; p < baseProfile.Length - 1; p++)
        {
            for (int s = 0; s < Sub; s++)
            {
                double t = (double)s / Sub;
                profileList.Add((
                    baseProfile[p].Y + (baseProfile[p + 1].Y - baseProfile[p].Y) * t,
                    baseProfile[p].Radius + (baseProfile[p + 1].Radius - baseProfile[p].Radius) * t));
            }
        }
        profileList.Add(baseProfile[^1]);
        var profile = profileList.ToArray();

        int[] rings = profile.Select(p => Ring(p.Y, p.Radius)).ToArray();

        // Vertex at an ORIGINAL ring number and ORIGINAL segment number.
        int V(int origRing, int origSeg) => rings[origRing * Sub] + origSeg * S;

        // Front of the helmet faces -Z. Openings are defined on the original 24-segment grid
        // and scaled up: quads First..Last (original) become First*S .. (Last+1)*S - 1.
        static (int First, int Last)? Opening(int band)
        {
            int orig = band / Sub;
            return orig switch
            {
                <= 1 => (16 * S, 20 * S - 1),
                <= 3 => (15 * S, 21 * S - 1),
                _ => null
            };
        }

        static int Hash(int a, int c)
        {
            unchecked
            {
                uint h = (uint)(a * 374761393 + c * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                return (int)((h ^ (h >> 16)) & 0x7FFFFFFF);
            }
        }

        // Wear, weighted towards the front so it shows in the inspection view.
        // Only iron-family materials, so everything stays the same metal.
        static Material Surface(int band, int i)
        {
            // How close this quad is to the front (1 = dead centre, 0 = 14+ segments away).
            const int front = 18 * S - 1;
            int d = Math.Abs(i - front);
            d = Math.Min(d, 24 * S - d);
            double w = Math.Max(0, 1 - d / 14.0);

            // Worn edges: bright scraped metal on the quads framing the visor and brow.
            bool aroundVisor = (band >= 4 * Sub && band <= 4 * Sub + 1 && i >= 14 * S && i < 22 * S)
                            || (band >= 2 * Sub && band < 4 * Sub && (i == 15 * S - 2 || i == 15 * S - 1 || i == 21 * S || i == 21 * S + 1));
            if (aroundVisor && Hash(band, i + 300) % 100 < 70)
                return Material.IronScraped;

            // Rust: low down and around the sides, kept light
            if (band < 3 * Sub
                && Hash(band / 2 + 100, i / 3) % 100 < 16
                && Hash(band, i + 500) % 100 < 60)
                return Material.RustIron;

            // Scuffs: bright worn iron, much more common on the front
            if (Hash(band / 2 + 200, i / 3) % 100 < 8 + (int)(32 * w)
                && Hash(band, i + 900) % 100 < 60)
                return Material.IronScraped;

            // Dings and grime: darker iron patches (not lines), also front-weighted
            if (Hash(band / 2 + 400, i / 2) % 100 < 6 + (int)(22 * w)
                && Hash(band, i + 700) % 100 < 55)
                return Material.IronDark;

            return band < Sub ? Material.IronDark : Material.Iron;
        }

        // Small chip out of the bottom rim at the back.
        static bool IsChipped(int band, int i) =>
            band == 0 && i is 7 or 8;

        for (int k = 0; k < profile.Length - 1; k++)
        {
            Vector3 inside = new(0, (profile[k].Y + profile[k + 1].Y) / 2, 0);
            var opening = Opening(k);

            for (int i = 0; i < segments; i++)
            {
                if (opening is { } o && i >= o.First && i <= o.Last)
                    continue;

                if (IsChipped(k, i))
                    continue;

                int next = (i + 1) % segments;
                b.AddQuad(rings[k] + i, rings[k] + next, rings[k + 1] + next, rings[k + 1] + i,
                          Surface(k, i), inside);
            }

            // Rim lines up both sides of the opening
            if (opening is { } r)
            {
                b.AddEdge(rings[k] + r.First, rings[k + 1] + r.First, Material.Metal);
                b.AddEdge(rings[k] + r.Last + 1, rings[k + 1] + r.Last + 1, Material.Metal);
            }
        }

        // Rim along the brow (top of the opening): original ring 4, segments 15..21
        for (int i = 15 * S; i < 21 * S; i++)
            b.AddEdge(rings[4 * Sub] + i, rings[4 * Sub] + i + 1, Material.Metal);

        // The step where the opening narrows: original ring 2
        b.AddEdge(V(2, 15), V(2, 16), Material.Metal);
        b.AddEdge(V(2, 20), V(2, 21), Material.Metal);

        // Top cap
        int capTip = b.AddVertex(new(0, 1.68, 0));
        for (int i = 0; i < segments; i++)
            b.AddTriangle(capTip, rings[^1] + i, rings[^1] + (i + 1) % segments, Material.Iron, new(0, 1.2, 0));

        // Low ridge along the top, front to back. Points are (z, y).
        // Front end slightly knocked back, otherwise close to the original.
        (double Z, double Y)[] ridge = [(-0.50, 1.12), (-0.28, 1.45), (0.10, 1.66), (0.55, 1.35), (0.82, 0.75)];
        Slab(
            ridge.Select(p => new Vector3(-0.045, p.Y, p.Z)).ToArray(),
            ridge.Select(p => new Vector3(0.045, p.Y, p.Z)).ToArray(),
            Material.IronDark, Material.IronDark, new(0, 1.2, 0));

        // Neck guard: a curved plate wrapping the back of the skull, built from rows of lames.
        // It's wider and flares further out towards the hem, with a ragged bottom edge and wear to match the skull.
        const int guardRows = 5;
        const int guardCols = 10;
        const double guardThickness = 0.07;

        double GuardY(int r, int c)
        {
            double y = -0.30 - 1.25 * r / guardRows;
            if (r == guardRows)
                y -= 0.09 * (Hash(c, 77) % 100) / 100.0;   // ragged hem
            return y;
        }

        double GuardAngle(int r, int c)
        {
            double t = (double)r / guardRows;
            double half = (50 + 12 * t) * Math.PI / 180;   // wraps further round at the bottom
            return Math.PI / 2 - half + 2 * half * c / guardCols;   // PI/2 is the back (+Z)
        }

        double GuardRadius(int r, int c)
        {
            double t = (double)r / guardRows;
            double radius = 0.97 + 0.25 * Math.Pow(t, 1.3);   // flares out
            double a = GuardAngle(r, c);
            double y = GuardY(r, c);
            double dent = 0.08 * Math.Exp(-Math.Pow((a - 100 * Math.PI / 180) / 0.3, 2) - Math.Pow((y + 0.9) / 0.3, 2));
            return radius * (1 - dent);
        }

        Vector3 GuardPoint(int r, int c, double inset) =>
            new(Math.Cos(GuardAngle(r, c)) * (GuardRadius(r, c) - inset),
                GuardY(r, c),
                Math.Sin(GuardAngle(r, c)) * (GuardRadius(r, c) - inset));

        static Material GuardSurface(int r, int c)
        {
            if (Hash(r + 300, c / 2) % 100 < 14 + 8 * r && Hash(r, c + 610) % 100 < 65)
                return Material.RustIron;
            if (Hash(r + 50, c / 2) % 100 < 14 && Hash(r, c + 920) % 100 < 60)
                return Material.IronScraped;
            if (Hash(r + 80, c) % 100 < 12)
                return Material.IronDark;
            return Material.Iron;
        }

        int[,] outer = new int[guardRows + 1, guardCols + 1];
        int[,] inner = new int[guardRows + 1, guardCols + 1];

        for (int r = 0; r <= guardRows; r++)
            for (int c = 0; c <= guardCols; c++)
            {
                outer[r, c] = b.AddVertex(GuardPoint(r, c, 0));
                inner[r, c] = b.AddVertex(GuardPoint(r, c, guardThickness));
            }

        for (int r = 0; r < guardRows; r++)
        {
            double yMid = (GuardY(r, 0) + GuardY(r + 1, 0)) / 2;

            for (int c = 0; c < guardCols; c++)
            {
                double aMid = (GuardAngle(r, c) + GuardAngle(r, c + 1)) / 2;

                // Outer face: normal points away from the helmet's axis
                b.AddQuad(outer[r, c], outer[r, c + 1], outer[r + 1, c + 1], outer[r + 1, c],
                          GuardSurface(r, c), new(0, yMid, 0));

                // Inner face: normal points back towards the axis
                b.AddQuad(inner[r, c], inner[r, c + 1], inner[r + 1, c + 1], inner[r + 1, c],
                          Material.IronDark, new(Math.Cos(aMid) * 2.5, yMid, Math.Sin(aMid) * 2.5));
            }

            // Both side edges
            foreach (int c in new[] { 0, guardCols })
                b.AddQuad(outer[r, c], outer[r + 1, c], inner[r + 1, c], inner[r, c],
                          Material.IronDark, new(0, yMid, 1.1));

            // Lines between the lames
            if (r > 0)
                for (int c = 0; c < guardCols; c++)
                    b.AddEdge(outer[r, c], outer[r, c + 1], Material.Iron);
        }

        // Top and bottom rims
        for (int c = 0; c < guardCols; c++)
        {
            b.AddQuad(outer[0, c], outer[0, c + 1], inner[0, c + 1], inner[0, c],
                      Material.IronDark, new(0, -1.5, 0));
            b.AddQuad(outer[guardRows, c], outer[guardRows, c + 1], inner[guardRows, c + 1], inner[guardRows, c],
                      Material.IronDark, new(0, 0, 0));
            b.AddEdge(outer[guardRows, c], outer[guardRows, c + 1], Material.Metal);
        }

        return b.Build(fitSize: 2.8);
    }
    public static Mesh CreateSteelHelmet()
    {
        const int S = 2;                 // segment multiplier (24 -> 48 around the ring)
        const int Sub = 2;               // each original profile band is split into this many
        const int segments = 24 * S;
        const int front = 18 * S;        // ring vertex facing -Z
        const int back = 6 * S;          // ring vertex facing +Z
        var b = new MeshBuilder();

        // Two faint dents: (angle, y, angular width, vertical width, depth as a fraction of the radius).
        (double Angle, double Y, double AngleWidth, double YWidth, double Depth)[] dents =
        [
            (17 * 2 * Math.PI / 24,  1.00, 0.30, 0.28, 0.05),   // front dome
        (22.5 * 2 * Math.PI / 24, -0.80, 0.25, 0.30, 0.06)  // cheek guard
        ];

        double Dent(double angle, double y)
        {
            double total = 0;
            foreach (var d in dents)
            {
                double da = Math.Abs(angle - d.Angle);
                da = Math.Min(da, 2 * Math.PI - da);
                double dy = y - d.Y;
                total += d.Depth * Math.Exp(-Math.Pow(da / d.AngleWidth, 2) - Math.Pow(dy / d.YWidth, 2));
            }
            return total;
        }

        int Ring(double y, double radius)
        {
            int start = -1;
            for (int i = 0; i < segments; i++)
            {
                double angle = 2 * Math.PI * i / segments;
                double r = radius * (1 - Dent(angle, y));
                int index = b.AddVertex(new(Math.Cos(angle) * r, y, Math.Sin(angle) * r));
                if (i == 0) start = index;
            }
            return start;
        }

        // Extrudes a convex polygon between a front and back copy (fan from vertex 0).
        void Slab(Vector3[] frontFace, Vector3[] backFace, Material material, Material edgeMaterial, Vector3 inside)
        {
            int[] f = frontFace.Select(b.AddVertex).ToArray();
            int[] k = backFace.Select(b.AddVertex).ToArray();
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

        // Skull profile: (y, radius). The dome matches the iron helmet; the bottom three bands
        // continue down and curve in, and become the cheek guards.
        (double Y, double Radius)[] baseProfile =
        [
            (-1.60, 0.62),
        (-1.20, 0.74),
        (-0.70, 0.85),
        (-0.25, 0.93),
        ( 0.10, 0.95),
        ( 0.55, 0.90),
        ( 0.95, 0.76),
        ( 1.30, 0.52),
        ( 1.55, 0.26)
        ];

        var profileList = new List<(double Y, double Radius)>();
        for (int p = 0; p < baseProfile.Length - 1; p++)
        {
            for (int s = 0; s < Sub; s++)
            {
                double t = (double)s / Sub;
                profileList.Add((
                    baseProfile[p].Y + (baseProfile[p + 1].Y - baseProfile[p].Y) * t,
                    baseProfile[p].Radius + (baseProfile[p + 1].Radius - baseProfile[p].Radius) * t));
            }
        }
        profileList.Add(baseProfile[^1]);
        var profile = profileList.ToArray();

        int[] rings = profile.Select(p => Ring(p.Y, p.Radius)).ToArray();

        // Which quads exist. Bands 0-7 are the lower part (cheek guards and eye slit), 8+ is the closed dome.
        //   bands 6-7: eye slit, wide opening in the front
        //   bands 4-5: open face, full ring kept to the sides and back
        //   bands 0-3: only the two cheek guards (tapering) and a short back plate remain
        static int OpenHalf(int band) => band switch { >= 8 => 0, >= 6 => 8, _ => 6 };
        static int PlateWidth(int band) => band switch { 0 => 2, 1 => 3, 2 => 5, 3 => 7, _ => 99 };
        static int BackHalf(int band) => band switch { 0 => 0, 1 => 5, 2 => 8, 3 => 10, _ => 99 };

        static double Dist(double a, double c)
        {
            double d = Math.Abs(a - c);
            return Math.Min(d, segments - d);
        }

        static bool Keep(int band, int i)
        {
            double centre = i + 0.5;
            int h = OpenHalf(band);
            double df = Dist(centre, front);

            if (df < h) return false;                 // the opening
            if (band >= 4) return true;               // full ring
            return df < h + PlateWidth(band) || Dist(centre, back) < BackHalf(band);
        }

        static int Hash(int a, int c)
        {
            unchecked
            {
                uint h = (uint)(a * 374761393 + c * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                return (int)((h ^ (h >> 16)) & 0x7FFFFFFF);
            }
        }

        // Light wear: a little rust low down, a few dull dings. Mostly clean steel.
        static Material Surface(int band, int i)
        {
            if (band < 6
                && Hash(band / 2 + 100, i / 3) % 100 < 9
                && Hash(band, i + 500) % 100 < 60)
                return Material.RustSteel;

            if (Hash(band / 2 + 400, i / 2) % 100 < 7
                && Hash(band, i + 700) % 100 < 55)
                return Material.SteelDark;

            return Material.Steel;
        }

        for (int k = 0; k < profile.Length - 1; k++)
        {
            Vector3 inside = new(0, (profile[k].Y + profile[k + 1].Y) / 2, 0);

            for (int i = 0; i < segments; i++)
            {
                if (!Keep(k, i))
                    continue;

                int next = (i + 1) % segments;
                b.AddQuad(rings[k] + i, rings[k] + next, rings[k + 1] + next, rings[k + 1] + i,
                          Surface(k, i), inside);
            }

            // Rim lines down both sides of the opening
            int h = OpenHalf(k);
            if (h > 0 && k < 8)
            {
                b.AddEdge(rings[k] + front - h, rings[k + 1] + front - h, Material.Metal);
                b.AddEdge(rings[k] + front + h, rings[k + 1] + front + h, Material.Metal);
            }
        }

        // Rim along the brow (top of the eye slit)
        for (int i = front - 8; i < front + 8; i++)
            b.AddEdge(rings[8] + i, rings[8] + i + 1, Material.Metal);

        // The step where the slit narrows to the open face
        for (int i = front - 8; i < front - 6; i++)
            b.AddEdge(rings[6] + i, rings[6] + i + 1, Material.Metal);
        for (int i = front + 6; i < front + 8; i++)
            b.AddEdge(rings[6] + i, rings[6] + i + 1, Material.Metal);

        // Top cap
        int capTip = b.AddVertex(new(0, 1.68, 0));
        for (int i = 0; i < segments; i++)
            b.AddTriangle(capTip, rings[^1] + i, rings[^1] + (i + 1) % segments, Material.Steel, new(0, 1.2, 0));

        // Crest along the top, front to back. Points are (z, y).
        (double Z, double Y)[] ridge = [(-0.50, 1.12), (-0.28, 1.45), (0.10, 1.66), (0.55, 1.35), (0.82, 0.75)];
        Slab(
            ridge.Select(p => new Vector3(-0.045, p.Y, p.Z)).ToArray(),
            ridge.Select(p => new Vector3(0.045, p.Y, p.Z)).ToArray(),
            Material.SteelDark, Material.SteelDark, new(0, 1.2, 0));

        return b.Build(fitSize: 3.0);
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
