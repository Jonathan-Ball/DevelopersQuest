namespace DevelopersQuest.Rendering.Geometry;

/// <summary>Which screen direction FieldOfView measures.</summary>
public enum FieldOfViewAxis
{
    /// <summary>FieldOfView is the top-to-bottom angle; the side-to-side angle follows from the panel's shape.</summary>
    Vertical,

    /// <summary>FieldOfView is the side-to-side angle; the top-to-bottom angle follows from the panel's shape.
    /// Best for wide panels such as the gameplay view.</summary>
    Horizontal
}

public class Camera
{
    /// <summary>Item previews and the player model: tall, narrow panels, measured top to bottom.</summary>
    public const double PreviewFieldOfView = 60;

    /// <summary>The 3D world view: a very wide panel, so it is measured side to side.</summary>
    public const double WorldFieldOfView = 80;

    public Vector3 Position { get; set; } = new(0, 0, 0);

    // Perspective
    public double FieldOfView { get; set; } = PreviewFieldOfView;
    public FieldOfViewAxis FieldOfViewAxis { get; set; } = FieldOfViewAxis.Vertical;

    public double NearPlane { get; set; } = 0.1;
    public double FarPlane { get; set; } = 1000;

    /// <summary>Camera for rotating item and player previews in menu panels.</summary>
    public static Camera CreatePreview() => new()
    {
        FieldOfView = PreviewFieldOfView,
        FieldOfViewAxis = FieldOfViewAxis.Vertical
    };

    /// <summary>Camera for the gameplay world view.</summary>
    public static Camera CreateWorld() => new()
    {
        FieldOfView = WorldFieldOfView,
        FieldOfViewAxis = FieldOfViewAxis.Horizontal
    };
}
