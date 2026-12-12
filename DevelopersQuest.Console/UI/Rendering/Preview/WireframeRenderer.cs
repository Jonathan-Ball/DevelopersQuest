using DevelopersQuest.Console.UI.Rendering.Preview.Geometry;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Console.UI.Rendering.Preview
{
    public class WireframeRenderer
    {
        private readonly PerspectiveProjection _projection = new();
        private readonly MeshRasterizer _rasterizer = new();


        public void Draw(
            ConsoleRenderer renderer,
            Mesh mesh,
            Transform3D transform,
            Camera camera,
            int x,
            int y,
            int width,
            int height,
            ConsoleColor color = ConsoleColor.Cyan)
        {
            Vector3[] transformedVertices = new Vector3[mesh.Vertices.Count];

            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                Vector3 vertex = mesh.Vertices[i];

                // Apply scale
                vertex = new(
                    vertex.X * transform.Scale.X,
                    vertex.Y * transform.Scale.Y,
                    vertex.Z * transform.Scale.Z);

                // Apply rotation (X, Y, Z)
                double cosX = Math.Cos(transform.Rotation.X);
                double sinX = Math.Sin(transform.Rotation.X);
                double cosY = Math.Cos(transform.Rotation.Y);
                double sinY = Math.Sin(transform.Rotation.Y);
                double cosZ = Math.Cos(transform.Rotation.Z);
                double sinZ = Math.Sin(transform.Rotation.Z);

                double rotatedY = vertex.Y * cosX - vertex.Z * sinX;
                double rotatedZ = vertex.Y * sinX + vertex.Z * cosX;
                vertex = new(vertex.X, rotatedY, rotatedZ);

                double rotatedX = vertex.X * cosY + vertex.Z * sinY;
                rotatedZ = -vertex.X * sinY + vertex.Z * cosY;
                vertex = new(rotatedX, vertex.Y, rotatedZ);

                rotatedX = vertex.X * cosZ - vertex.Y * sinZ;
                rotatedY = vertex.X * sinZ + vertex.Y * cosZ;
                vertex = new(rotatedX, rotatedY, vertex.Z);

                // Apply position
                vertex = new(
                    vertex.X + transform.Position.X,
                    vertex.Y + transform.Position.Y,
                    vertex.Z + transform.Position.Z);

                transformedVertices[i] = vertex;
            }

            var clippedVertices = new List<Vector3>();
            var clippedEdges = new List<MeshEdge>();
            var clippedFaces = new List<MeshFace>();

            foreach (MeshFace face in mesh.Faces)
            {
                List<Vector3> polygon = ClipTriangle(
                    transformedVertices[face.A],
                    transformedVertices[face.B],
                    transformedVertices[face.C],
                    camera);

                if (polygon.Count < 3)
                    continue;

                int startIndex = clippedVertices.Count;
                clippedVertices.AddRange(polygon);

                for (int i = 1; i < polygon.Count - 1; i++)
                {
                    clippedFaces.Add(new MeshFace(
                        startIndex,
                        startIndex + i,
                        startIndex + i + 1,
                        face.Material));
                }
            }

            Vector2[] projectedVertices = new Vector2[clippedVertices.Count];
            double[] vertexDepths = new double[clippedVertices.Count];

            for (int i = 0; i < clippedVertices.Count; i++)
            {
                Vector3 vertex = clippedVertices[i];

                Vector2 projected = _projection.Project(vertex, camera, width, height);

                projectedVertices[i] = new Vector2(
                    projected.X + x,
                    projected.Y + y);

                vertexDepths[i] = vertex.Z - camera.Position.Z;
            }


            Mesh clippedMesh = new(
                clippedVertices,
                clippedEdges,
                clippedFaces);

            _rasterizer.Draw(
                renderer,
                clippedMesh,
                projectedVertices,
                vertexDepths,
                x,
                y,
                width,
                height);

            // Draw original mesh edges.
            int left = x;
            int top = y;
            int right = x + width - 1;
            int bottom = y + height - 1;

            foreach (MeshEdge edge in mesh.Edges)
            {
                Vector3 startVertex = transformedVertices[edge.Start];
                Vector3 endVertex = transformedVertices[edge.End];

                List<Vector3> clippedLine = ClipLineDepth(
                    startVertex,
                    endVertex,
                    camera);

                if (clippedLine.Count < 2)
                    continue;

                Vector2 start = _projection.Project(clippedLine[0], camera, width, height);
                Vector2 end = _projection.Project(clippedLine[1], camera, width, height);

                double x1 = start.X + x;
                double y1 = start.Y + y;
                double x2 = end.X + x;
                double y2 = end.Y + y;

                if (!ClipLine(ref x1, ref y1, ref x2, ref y2, left, top, right, bottom))
                    continue;

                renderer.DrawLine(
                    (int)Math.Round(x1),
                    (int)Math.Round(y1),
                    (int)Math.Round(x2),
                    (int)Math.Round(y2),
                    color);
            }
        }


        private static List<Vector3> ClipLineDepth(
            Vector3 start,
            Vector3 end,
            Camera camera)
        {
            double nearZ = camera.Position.Z + camera.NearPlane;
            double farZ = camera.Position.Z + camera.FarPlane;

            double deltaZ = end.Z - start.Z;

            double tMin = 0;
            double tMax = 1;

            if (Math.Abs(deltaZ) < 0.000001)
            {
                if (start.Z < nearZ || start.Z > farZ)
                    return new List<Vector3>();

                return new List<Vector3> { start, end };
            }

            double tNear = (nearZ - start.Z) / deltaZ;
            double tFar = (farZ - start.Z) / deltaZ;

            tMin = Math.Max(tMin, Math.Min(tNear, tFar));
            tMax = Math.Min(tMax, Math.Max(tNear, tFar));

            if (tMin > tMax)
                return new List<Vector3>();

            Vector3 direction = new(
                end.X - start.X,
                end.Y - start.Y,
                end.Z - start.Z);

            Vector3 clippedStart = new(
                start.X + direction.X * tMin,
                start.Y + direction.Y * tMin,
                start.Z + direction.Z * tMin);

            Vector3 clippedEnd = new(
                start.X + direction.X * tMax,
                start.Y + direction.Y * tMax,
                start.Z + direction.Z * tMax);

            return new List<Vector3> { clippedStart, clippedEnd };
        }


        private static bool ClipLine(ref double x1, ref double y1, ref double x2, ref double y2, int left, int top, int right, int bottom)
        {
            const int Inside = 0;
            const int Left = 1;
            const int Right = 2;
            const int Top = 4;
            const int Bottom = 8;

            int GetCode(double px, double py)
            {
                int code = Inside;

                if (px < left) code |= Left;
                else if (px > right) code |= Right;

                if (py < top) code |= Top;
                else if (py > bottom) code |= Bottom;

                return code;
            }

            while (true)
            {
                int code1 = GetCode(x1, y1);
                int code2 = GetCode(x2, y2);

                if ((code1 | code2) == 0)
                    return true;

                if ((code1 & code2) != 0)
                    return false;

                int codeOut = code1 != 0 ? code1 : code2;

                double x = 0;
                double y = 0;

                if ((codeOut & Top) != 0)
                {
                    x = x1 + (x2 - x1) * (top - y1) / (y2 - y1);
                    y = top;
                }
                else if ((codeOut & Bottom) != 0)
                {
                    x = x1 + (x2 - x1) * (bottom - y1) / (y2 - y1);
                    y = bottom;
                }
                else if ((codeOut & Right) != 0)
                {
                    y = y1 + (y2 - y1) * (right - x1) / (x2 - x1);
                    x = right;
                }
                else if ((codeOut & Left) != 0)
                {
                    y = y1 + (y2 - y1) * (left - x1) / (x2 - x1);
                    x = left;
                }

                if (codeOut == code1)
                {
                    x1 = x;
                    y1 = y;
                }
                else
                {
                    x2 = x;
                    y2 = y;
                }
            }
        }

        private static List<Vector3> ClipTriangle(
    Vector3 a,
    Vector3 b,
    Vector3 c,
    Camera camera)
        {
            var polygon = new List<Vector3> { a, b, c };

            polygon = ClipAgainstPlane(polygon, camera.Position.Z + camera.NearPlane, true);
            polygon = ClipAgainstPlane(polygon, camera.Position.Z + camera.FarPlane, false);

            return polygon;
        }

        private static List<Vector3> ClipAgainstPlane(
            List<Vector3> polygon,
            double planeZ,
            bool keepGreater)
        {
            var result = new List<Vector3>();

            if (polygon.Count == 0)
                return result;

            Vector3 previous = polygon[^1];
            bool previousInside = keepGreater
                ? previous.Z >= planeZ
                : previous.Z <= planeZ;

            foreach (Vector3 current in polygon)
            {
                bool currentInside = keepGreater
                    ? current.Z >= planeZ
                    : current.Z <= planeZ;

                if (currentInside != previousInside)
                {
                    double t = (planeZ - previous.Z) / (current.Z - previous.Z);

                    result.Add(new Vector3(
                        previous.X + (current.X - previous.X) * t,
                        previous.Y + (current.Y - previous.Y) * t,
                        planeZ));
                }

                if (currentInside)
                    result.Add(current);

                previous = current;
                previousInside = currentInside;
            }

            return result;
        }
    }
}
