
namespace DevelopersQuest.Console.UI.Rendering.Preview.Geometry;

public static class MeshFactory
{
    public static Mesh CreateCube()
    {
        Vector3[] vertices =
        [
            new(-1, -1, -1),
        new( 1, -1, -1),
        new( 1,  1, -1),
        new(-1,  1, -1),

        new(-1, -1,  1),
        new( 1, -1,  1),
        new( 1,  1,  1),
        new(-1,  1,  1)
        ];

        MeshEdge[] edges =
        [
            new(0, 1, PreviewMaterial.Metal),
        new(1, 2, PreviewMaterial.Metal),
        new(2, 3, PreviewMaterial.Metal),
        new(3, 0, PreviewMaterial.Metal),

        new(4, 5, PreviewMaterial.Metal),
        new(5, 6, PreviewMaterial.Metal),
        new(6, 7, PreviewMaterial.Metal),
        new(7, 4, PreviewMaterial.Metal),

        new(0, 4, PreviewMaterial.Metal),
        new(1, 5, PreviewMaterial.Metal),
        new(2, 6, PreviewMaterial.Metal),
        new(3, 7, PreviewMaterial.Metal)
        ];

        MeshFace[] faces =
        [
            // Front
            new(0, 1, 2, PreviewMaterial.Metal),
        new(0, 2, 3, PreviewMaterial.Metal),

        // Back
        new(5, 4, 7, PreviewMaterial.Metal),
        new(5, 7, 6, PreviewMaterial.Metal),

        // Left
        new(4, 0, 3, PreviewMaterial.Metal),
        new(4, 3, 7, PreviewMaterial.Metal),

        // Right
        new(1, 5, 6, PreviewMaterial.Metal),
        new(1, 6, 2, PreviewMaterial.Metal),

        // Top
        new(3, 2, 6, PreviewMaterial.Metal),
        new(3, 6, 7, PreviewMaterial.Metal),

        // Bottom
        new(4, 5, 1, PreviewMaterial.Metal),
        new(4, 1, 0, PreviewMaterial.Metal)
        ];

        return new Mesh(vertices, edges, faces);
    }

    public static Mesh CreateSword()
    {
        Vector3[] vertices =
        [
            // Blade front
            new(-0.25,  0.0, -0.05), // 0
        new( 0.25,  0.0, -0.05), // 1
        new( 0.25,  1.8, -0.05), // 2
        new( 0.0,   2.3, -0.05), // 3
        new(-0.25,  1.8, -0.05), // 4

        // Blade back
        new(-0.25,  0.0,  0.05), // 5
        new( 0.25,  0.0,  0.05), // 6
        new( 0.25,  1.8,  0.05), // 7
        new( 0.0,   2.3,  0.05), // 8
        new(-0.25,  1.8,  0.05), // 9

        // Crossguard
        new(-0.75, -0.15, 0),
        new( 0.75, -0.15, 0),
        new(-0.75, -0.30, 0),
        new( 0.75, -0.30, 0),

        // Handle
        new(-0.12, -0.30, 0),
        new( 0.12, -0.30, 0),
        new(-0.12, -1.0,  0),
        new( 0.12, -1.0,  0),

        // Pommel
        new(-0.2, -1.0, 0),
        new( 0.2, -1.0, 0),
        new( 0.0, -1.3, 0)
        ];

        MeshEdge[] edges =
        [
            // Blade
            new(0, 1, PreviewMaterial.Metal),
        new(1, 2, PreviewMaterial.Metal),
        new(2, 3, PreviewMaterial.Metal),
        new(3, 4, PreviewMaterial.Metal),
        new(4, 0, PreviewMaterial.Metal),

        new(5, 6, PreviewMaterial.Metal),
        new(6, 7, PreviewMaterial.Metal),
        new(7, 8, PreviewMaterial.Metal),
        new(8, 9, PreviewMaterial.Metal),
        new(9, 5, PreviewMaterial.Metal),

        new(0, 5, PreviewMaterial.Metal),
        new(1, 6, PreviewMaterial.Metal),
        new(2, 7, PreviewMaterial.Metal),
        new(3, 8, PreviewMaterial.Metal),
        new(4, 9, PreviewMaterial.Metal),

        // Crossguard
        new(10, 11, PreviewMaterial.Metal),
        new(10, 12, PreviewMaterial.Metal),
        new(11, 13, PreviewMaterial.Metal),
        new(12, 13, PreviewMaterial.Metal),

        // Handle
        new(14, 15, PreviewMaterial.Wood),
        new(15, 17, PreviewMaterial.Wood),
        new(17, 16, PreviewMaterial.Wood),
        new(16, 14, PreviewMaterial.Wood),

        // Pommel
        new(18, 19, PreviewMaterial.Metal),
        new(19, 20, PreviewMaterial.Metal),
        new(20, 18, PreviewMaterial.Metal)
        ];

        MeshFace[] faces =
        [
            // Blade front
            new(0, 1, 2, PreviewMaterial.Metal),
        new(0, 2, 3, PreviewMaterial.Metal),
        new(0, 3, 4, PreviewMaterial.Metal),

        // Blade back
        new(6, 5, 7, PreviewMaterial.Metal),
        new(5, 9, 7, PreviewMaterial.Metal),
        new(7, 9, 8, PreviewMaterial.Metal),

        // Blade sides
        new(0, 5, 6, PreviewMaterial.Metal),
        new(0, 6, 1, PreviewMaterial.Metal),
        new(1, 6, 7, PreviewMaterial.Metal),
        new(1, 7, 2, PreviewMaterial.Metal),
        new(2, 7, 8, PreviewMaterial.Metal),
        new(2, 8, 3, PreviewMaterial.Metal),
        new(3, 8, 9, PreviewMaterial.Metal),
        new(3, 9, 4, PreviewMaterial.Metal),
        new(4, 9, 5, PreviewMaterial.Metal),
        new(4, 5, 0, PreviewMaterial.Metal),

        // Crossguard
        new(10, 11, 13, PreviewMaterial.Metal),
        new(10, 13, 12, PreviewMaterial.Metal),

        // Handle
        new(14, 15, 17, PreviewMaterial.Wood),
        new(14, 17, 16, PreviewMaterial.Wood),

        // Pommel
        new(18, 19, 20, PreviewMaterial.Metal)
        ];

        return new Mesh(vertices, edges, faces);
    }



    public static Mesh CreateHealthPotion()
    {
        const int segments = 12;

        List<Vector3> vertices = [];
        List<MeshEdge> edges = [];
        List<MeshFace> faces = [];

        // Rounded flask profile.
        (double Y, double Radius)[] rings =
        [
            (-0.95, 0.15),
        (-0.85, 0.38),
        (-0.60, 0.62),
        (-0.25, 0.78),
        ( 0.10, 0.76),
        ( 0.38, 0.60),
        ( 0.55, 0.35),
        ( 0.62, 0.20),
        ( 0.95, 0.20)
        ];

        // Create glass bottle rings.
        foreach (var ring in rings)
        {
            int start = vertices.Count;

            for (int i = 0; i < segments; i++)
            {
                double angle = 2 * Math.PI * i / segments;

                vertices.Add(new(
                    Math.Cos(angle) * ring.Radius,
                    ring.Y,
                    Math.Sin(angle) * ring.Radius));
            }

            // Ring edges.
            for (int i = 0; i < segments; i++)
            {
                edges.Add(new(
                    start + i,
                    start + (i + 1) % segments,
                    PreviewMaterial.Glass));
            }

            // Connect this ring to the previous ring.
            if (start >= segments)
            {
                int previousStart = start - segments;

                for (int i = 0; i < segments; i++)
                {
                    int next = (i + 1) % segments;

                    edges.Add(new(previousStart + i, start + i, PreviewMaterial.Glass));

                    // Two triangles per quad.
                    faces.Add(new(previousStart + i, previousStart + next, start + next, PreviewMaterial.Glass));
                    faces.Add(new(previousStart + i, start + next, start + i, PreviewMaterial.Glass));
                }
            }
        }

        // Liquid inset on the front of the flask.
        // The negative Z position places it in front of the glass surface.
        int liquidStart = vertices.Count;

        Vector3[] liquidVertices =
        [
            new(-0.38, -0.78, -0.67),
        new( 0.38, -0.78, -0.67),
        new( 0.58, -0.55, -0.67),
        new( 0.66, -0.20, -0.67),
        new(-0.66, -0.20, -0.67),
        new(-0.58, -0.55, -0.67)
        ];

        vertices.AddRange(liquidVertices);

        // Liquid triangles.
        faces.Add(new(liquidStart, liquidStart + 1, liquidStart + 2, PreviewMaterial.RedLiquid));
        faces.Add(new(liquidStart, liquidStart + 2, liquidStart + 5, PreviewMaterial.RedLiquid));
        faces.Add(new(liquidStart + 5, liquidStart + 2, liquidStart + 3, PreviewMaterial.RedLiquid));
        faces.Add(new(liquidStart + 5, liquidStart + 3, liquidStart + 4, PreviewMaterial.RedLiquid));

        // Cork stopper.
        int corkBottom = vertices.Count;

        for (int i = 0; i < segments; i++)
        {
            double angle = 2 * Math.PI * i / segments;

            vertices.Add(new(
                Math.Cos(angle) * 0.24,
                0.92,
                Math.Sin(angle) * 0.24));
        }

        int corkTop = vertices.Count;

        for (int i = 0; i < segments; i++)
        {
            double angle = 2 * Math.PI * i / segments;

            vertices.Add(new(
                Math.Cos(angle) * 0.24,
                1.25,
                Math.Sin(angle) * 0.24));
        }

        // Cork edges and faces.
        for (int i = 0; i < segments; i++)
        {
            int next = (i + 1) % segments;

            edges.Add(new(corkBottom + i, corkBottom + next, PreviewMaterial.Cork));
            edges.Add(new(corkTop + i, corkTop + next, PreviewMaterial.Cork));
            edges.Add(new(corkBottom + i, corkTop + i, PreviewMaterial.Cork));

            faces.Add(new(corkBottom + i, corkBottom + next, corkTop + next, PreviewMaterial.Cork));
            faces.Add(new(corkBottom + i, corkTop + next, corkTop + i, PreviewMaterial.Cork));
        }

        return new Mesh(vertices, edges, faces);
    }

}
