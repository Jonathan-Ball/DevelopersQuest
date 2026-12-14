namespace DevelopersQuest.Rendering.Geometry;

public class Projection
{
    /// <summary>Width / height of one pixel as it appears on screen. Half-blocks are square (1.0), quadrants are half as wide as tall (0.5).</summary>
    public double PixelAspect { get; init; } = 1.0;

    public Vector2 Project(Vector3 point, Camera camera, int width, int height)
    {
        double aspectRatio = ((double)width / height) * PixelAspect;

        double x = point.X - camera.Position.X;
        double y = point.Y - camera.Position.Y;
        double z = point.Z - camera.Position.Z;

        if (z < camera.NearPlane || z > camera.FarPlane)
            return new(double.NaN, double.NaN);

        double fovRadians = camera.FieldOfView * Math.PI / 180;
        double focalLength = 1 / Math.Tan(fovRadians / 2);

        // Vertical: the angle fixes the height, the width follows from the aspect ratio.
        // Horizontal: the angle fixes the width, the height follows from the aspect ratio.
        double focalX, focalY;

        if (camera.FieldOfViewAxis == FieldOfViewAxis.Horizontal)
        {
            focalX = focalLength;
            focalY = focalLength * aspectRatio;
        }
        else
        {
            focalX = focalLength / aspectRatio;
            focalY = focalLength;
        }

        double projectedX = (x * focalX) / z;
        double projectedY = (y * focalY) / z;

        double screenX = (projectedX + 1) * width / 2;
        double screenY = (1 - projectedY) * height / 2;
        return new(screenX, screenY);
    }
}