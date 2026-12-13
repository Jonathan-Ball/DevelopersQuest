namespace DevelopersQuest.Rendering.Geometry;

public readonly record struct MeshFace(int A, int B, int C, PreviewMaterial Material, double Shade = 1.0);
