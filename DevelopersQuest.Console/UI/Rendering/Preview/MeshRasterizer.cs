
using DevelopersQuest.Console.UI.Rendering.Preview.Geometry;

namespace DevelopersQuest.Console.UI.Rendering.Preview;

public class MeshRasterizer
{
    public void Draw(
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

            ConsoleColor color = GetMaterialColor(face.Material);

            FillTriangle(
                renderer,
                a, b, c,
                depthA, depthB, depthC,
                color,
                depthBuffer,
                x, y, width, height);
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

                renderer.WriteAt(px, py, "█", color);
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
            PreviewMaterial.Wood => ConsoleColor.DarkYellow,
            PreviewMaterial.Cork => ConsoleColor.DarkYellow,
            _ => ConsoleColor.White
        };
    }
}
