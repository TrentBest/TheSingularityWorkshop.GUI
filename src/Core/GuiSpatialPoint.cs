using System;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>
/// Identifies a finite point in an explicitly named semantic coordinate space.
/// </summary>
/// <remarks>
/// The coordinate-space identity is supplied by the producer. This type does not
/// assume an origin, axis direction, unit, projection, or platform coordinate system.
/// </remarks>
public readonly record struct GuiSpatialPoint
{
    /// <summary>Creates a point in the supplied semantic coordinate space.</summary>
    public GuiSpatialPoint(string coordinateSpaceId, double x, double y, double z = 0d)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(coordinateSpaceId);

        if (!double.IsFinite(x))
            throw new ArgumentOutOfRangeException(nameof(x), "Spatial coordinates must be finite.");
        if (!double.IsFinite(y))
            throw new ArgumentOutOfRangeException(nameof(y), "Spatial coordinates must be finite.");
        if (!double.IsFinite(z))
            throw new ArgumentOutOfRangeException(nameof(z), "Spatial coordinates must be finite.");

        CoordinateSpaceId = coordinateSpaceId;
        X = x;
        Y = y;
        Z = z;
    }

    /// <summary>Gets the stable identity of the coordinate space containing this point.</summary>
    public string CoordinateSpaceId { get; }

    /// <summary>Gets the horizontal coordinate in the declared coordinate space.</summary>
    public double X { get; }

    /// <summary>Gets the vertical coordinate in the declared coordinate space.</summary>
    public double Y { get; }

    /// <summary>Gets the depth coordinate in the declared coordinate space.</summary>
    public double Z { get; }

    /// <summary>Gets whether this value contains a coordinate-space identity and finite coordinates.</summary>
    public bool IsValid =>
        !string.IsNullOrWhiteSpace(CoordinateSpaceId) &&
        double.IsFinite(X) && double.IsFinite(Y) && double.IsFinite(Z);
}
