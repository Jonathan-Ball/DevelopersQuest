using DevelopersQuest.Rendering.Colors;
using Spectre.Console;

namespace DevelopersQuest.Rendering.Geometry;

public class MeshRasterizer
{
    public void Draw(PixelBuffer buffer, Mesh mesh, Vector2[] projectedVertices, double[] vertexDepths)
    {
        // Pass 0 = opaque faces, pass 1 = glass (blended over what is already in the buffer).
        for (int pass = 0; pass < 2; pass++)
        {
            bool glassPass = pass == 1;

            foreach (MeshFace face in mesh.Faces)
            {
                if (GameColorPalette.IsTransparent(face.Material) != glassPass)
                    continue;

                Vector2 a = projectedVertices[face.A];
                Vector2 b = projectedVertices[face.B];
                Vector2 c = projectedVertices[face.C];

                double depthA = vertexDepths[face.A];
                double depthB = vertexDepths[face.B];
                double depthC = vertexDepths[face.C];

                if (double.IsNaN(a.X) || double.IsNaN(b.X) || double.IsNaN(c.X)) continue;
                if (double.IsNaN(depthA) || double.IsNaN(depthB) || double.IsNaN(depthC)) continue;

                Color color = GameColorPalette.Shade(face.Material, face.Shade);

                FillTriangle(buffer, a, b, c, depthA, depthB, depthC, color, glassPass);
            }
        }
    }

    public static void DrawEdge(
    PixelBuffer buffer,
    Vector2 a, double depthA,
    Vector2 b, double depthB,
    Color color, double lineWidth = 1.0)
    {
        if (!double.IsFinite(a.X + a.Y + b.X + b.Y)) return;
        if (depthA <= 0 || depthB <= 0) return;

        double half = lineWidth / 2;
        double halfSq = half * half;
        double dx = b.X - a.X, dy = b.Y - a.Y;
        double lengthSq = dx * dx + dy * dy;
        double invA = buffer.EncodeDepth(depthA), invB = buffer.EncodeDepth(depthB);

        int minX = (int)Math.Clamp(Math.Floor(Math.Min(a.X, b.X) - half - 1), 0, buffer.Width - 1);
        int maxX = (int)Math.Clamp(Math.Ceiling(Math.Max(a.X, b.X) + half + 1), 0, buffer.Width - 1);
        int minY = (int)Math.Clamp(Math.Floor(Math.Min(a.Y, b.Y) - half - 1), 0, buffer.Height - 1);
        int maxY = (int)Math.Clamp(Math.Ceiling(Math.Max(a.Y, b.Y) + half + 1), 0, buffer.Height - 1);

        for (int py = minY; py <= maxY; py++)
        {
            for (int px = minX; px <= maxX; px++)
            {
                int baseIndex = (py * buffer.Width + px) * buffer.SampleCount;

                for (int s = 0; s < buffer.SampleCount; s++)
                {
                    double sx = px + buffer.Offsets[s].X;
                    double sy = py + buffer.Offsets[s].Y;

                    // Closest point on the segment to this sample.
                    double t = lengthSq < 1e-12 ? 0 : Math.Clamp(((sx - a.X) * dx + (sy - a.Y) * dy) / lengthSq, 0, 1);
                    double ex = sx - (a.X + dx * t);
                    double ey = sy - (a.Y + dy * t);

                    if (ex * ex + ey * ey > halfSq) continue;

                    int index = baseIndex + s;
                    double stored = buffer.Depth[index];
                    double inv = invA + (invB - invA) * t;

                    // stored <= 0: no opaque face here. inv < stored * 0.98: edge is hidden behind a face.
                    // was: if (stored <= 0 || inv < stored * 0.98) continue;
                    if (buffer.IsEdgeHidden(inv, stored)) continue;

                    buffer.Colors[index] = color;
                    buffer.Covered[index] = true;
                }
            }
        }
    }

    private static void FillTriangle(
        PixelBuffer buffer,
        Vector2 a, Vector2 b, Vector2 c,
        double depthA, double depthB, double depthC,
        Color color, bool transparent)
    {
        if (depthA <= 0 || depthB <= 0 || depthC <= 0)
            return;

        double area = EdgeFunction(a, b, c);
        if (Math.Abs(area) < 0.0001)
            return;

        int minX = (int)Math.Clamp(Math.Floor(Math.Min(a.X, Math.Min(b.X, c.X))), 0, buffer.Width - 1);
        int maxX = (int)Math.Clamp(Math.Ceiling(Math.Max(a.X, Math.Max(b.X, c.X))), 0, buffer.Width - 1);
        int minY = (int)Math.Clamp(Math.Floor(Math.Min(a.Y, Math.Min(b.Y, c.Y))), 0, buffer.Height - 1);
        int maxY = (int)Math.Clamp(Math.Ceiling(Math.Max(a.Y, Math.Max(b.Y, c.Y))), 0, buffer.Height - 1);

        double invA = buffer.EncodeDepth(depthA), invB = buffer.EncodeDepth(depthB), invC = buffer.EncodeDepth(depthC);
        double absoluteArea = Math.Abs(area);
        const double epsilon = 0.000001;

        for (int py = minY; py <= maxY; py++)
        {
            for (int px = minX; px <= maxX; px++)
            {
                int baseIndex = (py * buffer.Width + px) * buffer.SampleCount;

                // The colour is the same for the whole triangle; only coverage and depth vary per sample.
                for (int s = 0; s < buffer.SampleCount; s++)
                {
                    Vector2 point = new(px + buffer.Offsets[s].X, py + buffer.Offsets[s].Y);

                    double w0 = EdgeFunction(b, c, point);
                    double w1 = EdgeFunction(c, a, point);
                    double w2 = EdgeFunction(a, b, point);

                    if (area < 0) { w0 = -w0; w1 = -w1; w2 = -w2; }

                    if (w0 < -epsilon || w1 < -epsilon || w2 < -epsilon)
                        continue;

                    double inverseDepth = (w0 * invA + w1 * invB + w2 * invC) / absoluteArea;
                    if (!double.IsFinite(inverseDepth) || inverseDepth <= 0)
                        continue;

                    int index = baseIndex + s;

                    if (inverseDepth <= buffer.Depth[index])
                        continue;

                    if (transparent)
                    {
                        if (buffer.GlassMask[index]) continue;

                        buffer.GlassMask[index] = true;
                        buffer.BlendGlass(index, color, GameColorPalette.GlassAlpha);
                        continue;
                    }

                    buffer.SetOpaque(index, color, inverseDepth);
                }
            }
        }
    }

    private static double EdgeFunction(Vector2 a, Vector2 b, Vector2 p)
    {
        return (p.X - a.X) * (b.Y - a.Y) -
               (p.Y - a.Y) * (b.X - a.X);
    }
}