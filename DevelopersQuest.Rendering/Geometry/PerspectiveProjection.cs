namespace DevelopersQuest.Rendering.Geometry;

public class PerspectiveProjection
{
    public Vector2 Project(Vector3 point, Camera camera, int width, int height)
    {
        const double characterAspectRatio = 1.0;
        double aspectRatio = ((double)width / height) * characterAspectRatio;

        double x = point.X - camera.Position.X;
        double y = point.Y - camera.Position.Y;
        double z = point.Z - camera.Position.Z;

        if (z < camera.NearPlane || z > camera.FarPlane)
            return new(double.NaN, double.NaN);

        double projectedX, projectedY;

        if (camera.Mode == ProjectionMode.Orthographic)
        {
            // No divide by z: size is independent of distance.
            double halfHeight = camera.OrthographicHeight / 2;
            projectedX = x / (halfHeight * aspectRatio);
            projectedY = y / halfHeight;
        }
        else
        {
            double fovRadians = camera.FieldOfView * Math.PI / 180;
            double focalLength = 1 / Math.Tan(fovRadians / 2);

            projectedX = (x * focalLength / aspectRatio) / z;
            projectedY = (y * focalLength) / z;
        }

        double screenX = (projectedX + 1) * width / 2;
        double screenY = (1 - projectedY) * height / 2;
        return new(screenX, screenY);
    }
}