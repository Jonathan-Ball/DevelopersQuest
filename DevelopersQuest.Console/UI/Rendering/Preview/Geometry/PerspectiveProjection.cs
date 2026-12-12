namespace DevelopersQuest.Console.UI.Rendering.Preview.Geometry;

public class PerspectiveProjection
{
    public Vector2 Project(Vector3 point, Camera camera, int width, int height)
    {
        const double characterAspectRatio = 0.5;
        double aspectRatio = ((double)width / height) * characterAspectRatio;
        double fovRadians = camera.FieldOfView * Math.PI / 180;
        double focalLength = 1 / Math.Tan(fovRadians / 2);

        double x = point.X - camera.Position.X;
        double y = point.Y - camera.Position.Y;
        double z = point.Z - camera.Position.Z;

        if (z <= camera.NearPlane || z >= camera.FarPlane)
            return new(double.NaN, double.NaN);

        double projectedX = (x * focalLength / aspectRatio) / z;
        double projectedY = (y * focalLength) / z;

        double screenX = (projectedX + 1) * width / 2;
        double screenY = (1 - projectedY) * height / 2;
        return new(screenX, screenY);
    }
}