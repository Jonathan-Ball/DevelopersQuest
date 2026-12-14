using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Terminal;
using Spectre.Console;

namespace DevelopersQuest.Rendering.Geometry;

/// <summary>
/// Offscreen buffer with several coverage samples per pixel (MSAA).
/// Width x Height are final pixels; Height is two per terminal row (half-blocks).
/// </summary>
public class PixelBuffer
{
    // Depth encoding. Larger key = closer, and 0 is reserved for "nothing here".
    private const double OrthoEdgeBias = 0.05;   // world units an edge may sit behind a face and still show
    private ProjectionMode _mode = ProjectionMode.Perspective;
    private double _near = 0.1;
    private double _far = 1000;
    // Pixel positions inside a cell: TL = bit 1, TR = bit 2, BL = bit 4, BR = bit 8.
    // The glyph at index n draws exactly the pixels in mask n in the foreground colour.
    private static readonly char[] QuadrantGlyphs =
        [' ', '▘', '▝', '▀', '▖', '▌', '▞', '▛', '▗', '▚', '▐', '▜', '▄', '▙', '▟', '█'];

    // A fully covered cell whose colours are this close to uniform is drawn as one solid block.
    // Raise it for fewer splits (smoother), lower it for more.
    private const double UniformError = 200;
    // A pixel is drawn only if at least this fraction of its samples are covered.
    // Lower it to keep thin details (sword tips, edge lines); raise it for a cleaner silhouette.
    private const double MinCoverage = 0.5;

    private readonly Color[] _cell = new Color[4];

    // Sample positions inside a pixel (0..1), standard rotated-grid patterns.
    private static readonly (double X, double Y)[] Pattern4 =
        [(-2 / 16.0, -6 / 16.0), (6 / 16.0, -2 / 16.0), (-6 / 16.0, 2 / 16.0), (2 / 16.0, 6 / 16.0)];

    private static readonly (double X, double Y)[] Pattern8 =
        [(1 / 16.0, -3 / 16.0), (-1 / 16.0, 3 / 16.0), (5 / 16.0, 1 / 16.0), (-3 / 16.0, -5 / 16.0),
         (-5 / 16.0, 5 / 16.0), (-7 / 16.0, -1 / 16.0), (3 / 16.0, 7 / 16.0), (7 / 16.0, -7 / 16.0)];

    public int Width { get; }
    public int Height { get; }
    public int SampleCount { get; }

    /// <summary>Sample offsets from the pixel's top-left corner.</summary>
    public readonly (double X, double Y)[] Offsets;

    // All arrays are indexed [pixel * SampleCount + sample].
    public readonly Color[] Colors;
    public readonly double[] Depth;      // 1/z, 0 = nothing opaque here
    public readonly bool[] Covered;      // anything drawn (opaque or glass)
    public readonly bool[] GlassMask;    // stops shared triangle edges blending twice

    public PixelBuffer(int width, int height, int samples = 8)
    {
        Width = width;
        Height = height;

        var pattern = samples <= 4 ? Pattern4 : Pattern8;
        SampleCount = pattern.Length;
        Offsets = pattern.Select(p => (0.5 + p.X, 0.5 + p.Y)).ToArray();

        int total = width * height * SampleCount;
        Colors = new Color[total];
        Depth = new double[total];
        Covered = new bool[total];
        GlassMask = new bool[total];
    }

    public void Clear()
    {
        Array.Clear(Depth);
        Array.Clear(Covered);
        Array.Clear(GlassMask);
    }

    public void SetOpaque(int sampleIndex, Color color, double inverseDepth)
    {
        Colors[sampleIndex] = color;
        Depth[sampleIndex] = inverseDepth;
        Covered[sampleIndex] = true;
    }

    public void BlendGlass(int sampleIndex, Color glass, double alpha)
    {
        Color under = Covered[sampleIndex] ? Colors[sampleIndex] : GameColorPalette.Background;
        Colors[sampleIndex] = GameColorPalette.Blend(under, glass, alpha);
        Covered[sampleIndex] = true;
    }

    /// <summary>Averages each pixel's samples, then packs a 2x2 block of pixels into each cell.</summary>
    public void Resolve(SpectreConsoleRenderer renderer, int cellX, int cellY, int cellW, int cellH)
    {
        for (int cy = 0; cy < cellH; cy++)
        {
            for (int cx = 0; cx < cellW; cx++)
            {
                int covered = 0;

                for (int q = 0; q < 4; q++)
                {
                    if (ResolvePixel(cx * 2 + (q & 1), cy * 2 + (q >> 1), out Color c))
                    {
                        covered |= 1 << q;
                        _cell[q] = c;
                    }
                }

                if (covered == 0)
                    continue;

                int sx = cellX + cx, sy = cellY + cy;

                // Partly covered cell: draw only the covered pixels and let the background show through.
                if (covered != 15)
                {
                    Measure(covered, out Color average);
                    renderer.WriteAt(sx, sy, QuadrantGlyphs[covered].ToString(), average);
                    continue;
                }

                // Fully covered, nearly one colour: a solid block.
                if (Measure(15, out Color solid) < UniformError)
                {
                    renderer.WriteAt(sx, sy, "█", solid);
                    continue;
                }

                // Fully covered: try every way of splitting the four pixels into two groups
                // and keep the one where each group is closest to a single colour.
                int bestMask = 1;
                double bestError = double.MaxValue;
                Color bestFg = default, bestBg = default;

                for (int mask = 1; mask <= 7; mask++)
                {
                    double error = Measure(mask, out Color fg) + Measure(15 ^ mask, out Color bg);

                    if (error < bestError)
                    {
                        bestError = error;
                        bestMask = mask;
                        bestFg = fg;
                        bestBg = bg;
                    }
                }

                renderer.WriteAt(sx, sy, QuadrantGlyphs[bestMask].ToString(), bestFg, bestBg);
            }
        }
    }

    /// <summary>Average colour of the pixels in a group, and how far they are from it (squared).</summary>
    private double Measure(int group, out Color average)
    {
        int n = 0, r = 0, g = 0, b = 0;

        for (int q = 0; q < 4; q++)
        {
            if ((group & (1 << q)) == 0) continue;
            r += _cell[q].R; g += _cell[q].G; b += _cell[q].B;
            n++;
        }

        average = new Color((byte)(r / n), (byte)(g / n), (byte)(b / n));

        double error = 0;
        for (int q = 0; q < 4; q++)
        {
            if ((group & (1 << q)) == 0) continue;
            double dr = _cell[q].R - average.R, dg = _cell[q].G - average.G, db = _cell[q].B - average.B;
            error += dr * dr + dg * dg + db * db;
        }

        return error;
    }

    private bool ResolvePixel(int px, int py, out Color result)
    {
        int baseIndex = (py * Width + px) * SampleCount;
        int n = 0, r = 0, g = 0, b = 0;

        for (int s = 0; s < SampleCount; s++)
        {
            if (!Covered[baseIndex + s]) continue;

            Color c = Colors[baseIndex + s];
            r += c.R; g += c.G; b += c.B;
            n++;
        }

        // Slivers of coverage are what blink on and off at the silhouette, so drop them.
        if (n == 0 || n < SampleCount * MinCoverage)
        {
            result = default;
            return false;
        }

        // Drawn at full colour: the glyph shape already carries the soft edge, and fading
        // toward the background only made the outline dim and unstable.
        result = new Color((byte)(r / n), (byte)(g / n), (byte)(b / n));
        return true;
    }

    /// <summary>Call once per frame before rasterizing.</summary>
    public void Configure(Camera camera)
    {
        _mode = camera.Mode;
        _near = camera.NearPlane;
        _far = camera.FarPlane;
    }

    /// <summary>Camera-relative depth (z) to a key that interpolates linearly in screen space.</summary>
    public double EncodeDepth(double z) =>
        _mode == ProjectionMode.Orthographic
            ? 1.0 + (_far - z) / (_far - _near)   // always in [1, 2] inside the clip range
            : 1.0 / z;

    /// <summary>True when an edge at this depth key is hiding behind what is already stored.</summary>
    public bool IsEdgeHidden(double edgeKey, double storedKey)
    {
        if (storedKey <= 0) return true;   // no opaque face here

        return _mode == ProjectionMode.Orthographic
            ? edgeKey < storedKey - OrthoEdgeBias / (_far - _near)
            : edgeKey < storedKey * 0.98;
    }
}