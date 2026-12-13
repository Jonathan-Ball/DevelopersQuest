namespace DevelopersQuest.Console.UI.Rendering.Preview.Geometry;

public readonly record struct Vector3(double X, double Y, double Z);
public static class Vector3Extensions
{
    public static Vector3 Minus(this Vector3 a, Vector3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static Vector3 Negate(this Vector3 v) => new(-v.X, -v.Y, -v.Z);
    public static double Dot(this Vector3 a, Vector3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

    public static Vector3 Cross(this Vector3 a, Vector3 b) => new(
        a.Y * b.Z - a.Z * b.Y,
        a.Z * b.X - a.X * b.Z,
        a.X * b.Y - a.Y * b.X);

    public static Vector3 Normalized(this Vector3 v)
    {
        double length = Math.Sqrt(v.Dot(v));
        return length < 1e-9 ? new(0, 0, 0) : new(v.X / length, v.Y / length, v.Z / length);
    }
}