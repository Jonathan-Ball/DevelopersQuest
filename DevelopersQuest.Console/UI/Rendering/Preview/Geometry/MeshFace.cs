namespace DevelopersQuest.Console.UI.Rendering.Preview.Geometry;

public readonly record struct MeshFace(int A, int B, int C, PreviewMaterial Material, double Shade = 1.0);
