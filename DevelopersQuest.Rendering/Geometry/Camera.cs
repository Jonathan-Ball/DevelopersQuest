namespace DevelopersQuest.Rendering.Geometry;

public enum ProjectionMode
{
    Perspective
}

public class Camera
{
    public Vector3 Position { get; set; } = new(0, 0, 0);
    public ProjectionMode Mode { get; set; } = ProjectionMode.Perspective;

    // Perspective
    public double FieldOfView { get; set; } = 60;

    public double NearPlane { get; set; } = 0.1;
    public double FarPlane { get; set; } = 1000;
}
