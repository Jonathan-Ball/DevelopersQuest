using DevelopersQuest.Rendering.Terminal;

namespace DevelopersQuest.Rendering.Geometry;

public class MeshRasterizer
{
    private static readonly string[] ShadeGlyphs = ["░", "▒", "▓", "█"];

    private static (string Glyph, ConsoleColor Color) ShadeStyle(ConsoleColor baseColor, double shade)
    {
        bool lit = shade >= 0.55;

        ConsoleColor color = baseColor switch
        {
            ConsoleColor.Gray => lit ? ConsoleColor.White : ConsoleColor.Gray,
            ConsoleColor.Cyan => lit ? ConsoleColor.Cyan : ConsoleColor.DarkCyan,
            ConsoleColor.Red => lit ? ConsoleColor.Red : ConsoleColor.DarkRed,
            ConsoleColor.Blue => lit ? ConsoleColor.Blue : ConsoleColor.DarkBlue,
            ConsoleColor.Green => lit ? ConsoleColor.Green : ConsoleColor.DarkGreen,
            ConsoleColor.DarkYellow => lit ? ConsoleColor.DarkYellow : ConsoleColor.DarkRed,
            ConsoleColor.DarkGray => lit ? ConsoleColor.DarkCyan : ConsoleColor.DarkGray,
            _ => lit ? baseColor : ConsoleColor.DarkGray
        };

        return ("█", color);
    }
    public double[] Draw(
        ConsoleRenderer renderer,
        Mesh mesh,
        Vector2[] projectedVertices,
        double[] vertexDepths,
        int x,
        int y,
        int width,
        int height)
    {
        // Create a fresh depth buffer for this rendering pass.
        double[] depthBuffer = new double[width * height];

        foreach (MeshFace face in mesh.Faces)
        {
            Vector2 a = projectedVertices[face.A];
            Vector2 b = projectedVertices[face.B];
            Vector2 c = projectedVertices[face.C];

            double depthA = vertexDepths[face.A];
            double depthB = vertexDepths[face.B];
            double depthC = vertexDepths[face.C];

            if (double.IsNaN(a.X) || double.IsNaN(b.X) || double.IsNaN(c.X))
                continue;

            if (double.IsNaN(depthA) || double.IsNaN(depthB) || double.IsNaN(depthC))
                continue;

            var (glyph, color) = ShadeStyle(GetMaterialColor(face.Material), face.Shade);

            FillTriangle(renderer, a, b, c, depthA, depthB, depthC, color, glyph, depthBuffer, x, y, width, height);
        }

        return depthBuffer;
    }

    public static void DrawEdge(
    ConsoleRenderer renderer, double[] depthBuffer,
    Vector2 a, double depthA, Vector2 b, double depthB,
    int vx, int vy, int vw, int vh, ConsoleColor color)
    {
        if (!double.IsFinite(a.X + a.Y + b.X + b.Y)) return;

        double dx = b.X - a.X, dy = b.Y - a.Y;
        int steps = Math.Clamp((int)Math.Ceiling(Math.Max(Math.Abs(dx), Math.Abs(dy))), 1, 2000);
        double invA = 1.0 / depthA, invB = 1.0 / depthB;

        for (int i = 0; i <= steps; i++)
        {
            double t = (double)i / steps;
            int px = (int)Math.Floor(a.X + dx * t);   // Floor, matching the fill
            int py = (int)Math.Floor(a.Y + dy * t);

            if (px < vx || px >= vx + vw || py < vy || py >= vy + vh) continue;

            double inv = invA + (invB - invA) * t;     // 1/z is linear in screen space
                                                       // Small bias so an edge lying on its own face isn't rejected.

            double stored = depthBuffer[(py - vy) * vw + (px - vx)];
            if (stored <= 0 || inv < stored * 0.98) continue;   // stored <= 0: no face here, so no edge

            renderer.WriteAt(px, py, "█", color);
        }
    }

    private static void FillTriangle(
        ConsoleRenderer renderer,
        Vector2 a,
        Vector2 b,
        Vector2 c,
        double depthA,
        double depthB,
        double depthC,
        ConsoleColor color,
        string glyph,
        double[] depthBuffer,
        int viewportX,
        int viewportY,
        int viewportWidth,
        int viewportHeight)
    {
        double area = EdgeFunction(a, b, c);

        if (Math.Abs(area) < 0.0001)
            return;

        int minX = Math.Max(viewportX, (int)Math.Floor(Math.Min(a.X, Math.Min(b.X, c.X))));
        int maxX = Math.Min(viewportX + viewportWidth - 1, (int)Math.Ceiling(Math.Max(a.X, Math.Max(b.X, c.X))));

        int minY = Math.Max(viewportY, (int)Math.Floor(Math.Min(a.Y, Math.Min(b.Y, c.Y))));
        int maxY = Math.Min(viewportY + viewportHeight - 1, (int)Math.Ceiling(Math.Max(a.Y, Math.Max(b.Y, c.Y))));

        if (depthA <= 0 || depthB <= 0 || depthC <= 0)
            return;

        double inverseDepthA = 1.0 / depthA;
        double inverseDepthB = 1.0 / depthB;
        double inverseDepthC = 1.0 / depthC;

        double absoluteArea = Math.Abs(area);

        for (int py = minY; py <= maxY; py++)
        {
            for (int px = minX; px <= maxX; px++)
            {
                Vector2 point = new(px + 0.5, py + 0.5);

                double w0 = EdgeFunction(b, c, point);
                double w1 = EdgeFunction(c, a, point);
                double w2 = EdgeFunction(a, b, point);

                if (area < 0)
                {
                    w0 = -w0;
                    w1 = -w1;
                    w2 = -w2;
                }

                const double epsilon = 0.000001;

                if (w0 < -epsilon || w1 < -epsilon || w2 < -epsilon)
                    continue;

                // Calculate barycentric weights.
                double weightA = w0 / absoluteArea;
                double weightB = w1 / absoluteArea;
                double weightC = w2 / absoluteArea;

                // Perspective-correct depth interpolation.
                double inverseDepth =
                    weightA * inverseDepthA +
                    weightB * inverseDepthB +
                    weightC * inverseDepthC;

                if (!double.IsFinite(inverseDepth) || inverseDepth <= 0)
                    continue;

                int bufferIndex = (py - viewportY) * viewportWidth + (px - viewportX);

                // Only draw if this fragment is closer.
                if (inverseDepth <= depthBuffer[bufferIndex])
                    continue;

                depthBuffer[bufferIndex] = inverseDepth;

                renderer.WriteAt(px, py, glyph, color);
            }
        }
    }

    private static double EdgeFunction(Vector2 a, Vector2 b, Vector2 p)
    {
        return (p.X - a.X) * (b.Y - a.Y) -
               (p.Y - a.Y) * (b.X - a.X);
    }

    private static ConsoleColor GetMaterialColor(PreviewMaterial material)
    {
        return material switch
        {
            PreviewMaterial.Glass => ConsoleColor.Cyan,
            PreviewMaterial.RedLiquid => ConsoleColor.Red,
            PreviewMaterial.BlueLiquid => ConsoleColor.Blue,
            PreviewMaterial.GreenLiquid => ConsoleColor.Green,
            PreviewMaterial.Metal => ConsoleColor.Gray,
            PreviewMaterial.DarkMetal => ConsoleColor.DarkGray,
            PreviewMaterial.Wood => ConsoleColor.DarkYellow,
            PreviewMaterial.Cork => ConsoleColor.DarkYellow,
            PreviewMaterial.Foliage => ConsoleColor.Green,
            _ => ConsoleColor.White
        };
    }
}
