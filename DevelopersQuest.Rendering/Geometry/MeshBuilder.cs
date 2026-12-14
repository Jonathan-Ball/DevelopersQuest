namespace DevelopersQuest.Rendering.Geometry
{
    public class MeshBuilder
    {
        private readonly List<Vector3> _vertices = [];
        private readonly List<MeshEdge> _edges = [];
        private readonly List<MeshFace> _faces = [];

        public int AddVertex(Vector3 vertex)
        {
            _vertices.Add(vertex);
            return _vertices.Count - 1;
        }

        public void AddEdge(int a, int b, Material material) => _edges.Add(new(a, b, material));

        /// <summary>Adds a triangle, flipping its winding so the normal points away from 'inside'.</summary>
        public void AddTriangle(int a, int b, int c, Material material, Vector3 inside)
        {
            Vector3 va = _vertices[a], vb = _vertices[b], vc = _vertices[c];
            Vector3 normal = vc.Minus(va).Cross(vb.Minus(va));

            if (normal.Dot(inside.Minus(va)) > 0)
                (b, c) = (c, b);

            _faces.Add(new MeshFace(a, b, c, material));
        }

        public void AddQuad(int a, int b, int c, int d, Material material, Vector3 inside)
        {
            AddTriangle(a, b, c, material, inside);
            AddTriangle(a, c, d, material, inside);
        }

        public void AddBox(Vector3 center, Vector3 half, Material material, Material edgeMaterial)
        {
            int[] v = new int[8];
            for (int i = 0; i < 8; i++)
            {
                v[i] = AddVertex(new(
                    center.X + ((i & 1) == 0 ? -half.X : half.X),
                    center.Y + ((i & 2) == 0 ? -half.Y : half.Y),
                    center.Z + ((i & 4) == 0 ? -half.Z : half.Z)));
            }

            int[][] quads = [[0, 1, 3, 2], [4, 5, 7, 6], [0, 1, 5, 4], [2, 3, 7, 6], [0, 2, 6, 4], [1, 3, 7, 5]];
            foreach (int[] q in quads)
                AddQuad(v[q[0]], v[q[1]], v[q[2]], v[q[3]], material, center);

            for (int i = 0; i < 8; i++)
                foreach (int bit in new[] { 1, 2, 4 })
                    if ((i & bit) == 0)
                        AddEdge(v[i], v[i | bit], edgeMaterial);
        }

        /// <summary>Recentres on the origin and scales the largest dimension to fitSize.</summary>
        public Mesh Build(bool backfaceCulling = true, double fitSize = 2.0)
        {
            double minX = _vertices.Min(v => v.X), maxX = _vertices.Max(v => v.X);
            double minY = _vertices.Min(v => v.Y), maxY = _vertices.Max(v => v.Y);
            double minZ = _vertices.Min(v => v.Z), maxZ = _vertices.Max(v => v.Z);

            double cx = (minX + maxX) / 2, cy = (minY + maxY) / 2, cz = (minZ + maxZ) / 2;
            double extent = Math.Max(maxX - minX, Math.Max(maxY - minY, maxZ - minZ));
            double scale = extent < 1e-9 ? 1 : fitSize / extent;

            Vector3[] vertices = _vertices
                .Select(v => new Vector3((v.X - cx) * scale, (v.Y - cy) * scale, (v.Z - cz) * scale))
                .ToArray();

            return new Mesh(vertices, _edges, _faces) { BackfaceCulling = backfaceCulling };
        }

        /// <summary>Builds the mesh exactly as authored: no recentring, no rescaling.</summary>
        public Mesh BuildAsIs(bool backfaceCulling = true) => new Mesh(_vertices, _edges, _faces) { BackfaceCulling = backfaceCulling };
    }
}
