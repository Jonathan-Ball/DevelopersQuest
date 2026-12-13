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

    /// <summary>Averages each pixel's samples, then packs two vertical pixels into each cell.</summary>
    public void Resolve(SpectreConsoleRenderer renderer, int cellX, int cellY, int cellW, int cellH)
    {
        for (int cy = 0; cy < cellH; cy++)
        {
            for (int cx = 0; cx < cellW; cx++)
            {
                bool topHas = ResolvePixel(cx, cy * 2, out Color top);
                bool botHas = ResolvePixel(cx, cy * 2 + 1, out Color bottom);

                if (!topHas && !botHas)
                    continue;

                int sx = cellX + cx, sy = cellY + cy;

                if (topHas && botHas)
                    renderer.WriteAt(sx, sy, "▀", top, bottom);
                else if (topHas)
                    renderer.WriteAt(sx, sy, "▀", top);
                else
                    renderer.WriteAt(sx, sy, "▄", bottom);
            }
        }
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

        if (n == 0)
        {
            result = default;
            return false;
        }

        Color average = new((byte)(r / n), (byte)(g / n), (byte)(b / n));

        // Partly covered pixels fade toward the background, which smooths edges.
        result = n == SampleCount
            ? average
            : GameColorPalette.Blend(GameColorPalette.Background, average, n / (double)SampleCount);

        return true;
    }
}