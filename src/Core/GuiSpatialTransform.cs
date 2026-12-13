using System;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>
/// Maps points from one named semantic coordinate space into another using uniform scale,
/// quaternion rotation, and translation.
/// </summary>
/// <remarks>
/// Points are scaled and rotated about the source-space origin, then translated in the
/// destination space. This contract uses right-handed quaternion algebra and does not assign
/// physical units or an axis-up convention to either space. Uniform scale is intentional:
/// it keeps composition closed without silently introducing shear. Non-uniform scale and
/// general affine matrices remain separate future contracts.
/// </remarks>
public sealed record GuiSpatialTransform
{
    /// <summary>Creates a transform between two explicitly named coordinate spaces.</summary>
    /// <param name="sourceSpaceId">Coordinate space accepted by this transform.</param>
    /// <param name="destinationSpaceId">Coordinate space produced by this transform.</param>
    /// <param name="translation">Translation expressed in the destination coordinate space.</param>
    /// <param name="rotation">Normalized rotation applied after scaling.</param>
    /// <param name="scale">Positive, finite, uniform scale factor.</param>
    public GuiSpatialTransform(
        string sourceSpaceId,
        string destinationSpaceId,
        GuiSpatialPoint translation,
        GuiOrientation rotation,
        double scale = 1d)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceSpaceId);
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationSpaceId);

        if (!translation.IsValid
            || !string.Equals(translation.CoordinateSpaceId, destinationSpaceId, StringComparison.Ordinal))
            throw new ArgumentException(
                "Translation must be a valid point in the destination coordinate space.",
                nameof(translation));
        if (!rotation.IsValid)
            throw new ArgumentException("Rotation must be a valid unit quaternion.", nameof(rotation));
        if (!double.IsFinite(scale) || scale <= 0d)
            throw new ArgumentOutOfRangeException(nameof(scale), "Scale must be finite and greater than zero.");

        SourceSpaceId = sourceSpaceId;
        DestinationSpaceId = destinationSpaceId;
        Translation = translation;
        Rotation = rotation;
        Scale = scale;
    }

    /// <summary>Gets the coordinate space accepted by this transform.</summary>
    public string SourceSpaceId { get; }

    /// <summary>Gets the coordinate space produced by this transform.</summary>
    public string DestinationSpaceId { get; }

    /// <summary>Gets translation expressed in the destination coordinate space.</summary>
    public GuiSpatialPoint Translation { get; }

    /// <summary>Gets the normalized rotation applied after scaling.</summary>
    public GuiOrientation Rotation { get; }

    /// <summary>Gets the positive, finite, uniform scale factor.</summary>
    public double Scale { get; }

    /// <summary>Transforms a point from the declared source space into the destination space.</summary>
    public GuiSpatialPoint TransformPoint(GuiSpatialPoint point)
    {
        ArgumentNullException.ThrowIfNull(point);

        if (!point.IsValid
            || !string.Equals(point.CoordinateSpaceId, SourceSpaceId, StringComparison.Ordinal))
            throw new ArgumentException(
                "Point must be valid and belong to the transform's source coordinate space.",
                nameof(point));

        var scaledX = point.X * Scale;
        var scaledY = point.Y * Scale;
        var scaledZ = point.Z * Scale;
        Rotate(Rotation, scaledX, scaledY, scaledZ, out var x, out var y, out var z);

        return new GuiSpatialPoint(
            DestinationSpaceId,
            x + Translation.X,
            y + Translation.Y,
            z + Translation.Z);
    }

    /// <summary>Gets the mathematically inverse mapping from destination back to source space.</summary>
    public GuiSpatialTransform Inverse()
    {
        var inverseRotation = Conjugate(Rotation);
        Rotate(
            inverseRotation,
            -Translation.X,
            -Translation.Y,
            -Translation.Z,
            out var x,
            out var y,
            out var z);

        return new GuiSpatialTransform(
            DestinationSpaceId,
            SourceSpaceId,
            new GuiSpatialPoint(SourceSpaceId, x / Scale, y / Scale, z / Scale),
            inverseRotation,
            1d / Scale);
    }

    /// <summary>
    /// Applies this transform and then <paramref name="next"/>, returning the composed mapping.
    /// </summary>
    /// <exception cref="ArgumentNullException">The next transform is null.</exception>
    /// <exception cref="ArgumentException">The coordinate spaces do not connect.</exception>
    /// <remarks>
    /// Composition order is explicit: <c>a.Then(b)</c> means first apply <c>a</c>, then <c>b</c>.
    /// Because scale is uniform, the result remains representable without introducing shear.
    /// </remarks>
    public GuiSpatialTransform Then(GuiSpatialTransform next)
    {
        ArgumentNullException.ThrowIfNull(next);

        if (!string.Equals(DestinationSpaceId, next.SourceSpaceId, StringComparison.Ordinal))
            throw new ArgumentException(
                "The next transform must accept this transform's destination coordinate space.",
                nameof(next));

        var translation = next.TransformPoint(Translation);
        var rotation = Multiply(next.Rotation, Rotation);
        var scale = Scale * next.Scale;
        if (!double.IsFinite(scale))
            throw new ArgumentOutOfRangeException(nameof(next), "Composed scale is outside the finite numeric range.");

        return new GuiSpatialTransform(
            SourceSpaceId,
            next.DestinationSpaceId,
            translation,
            rotation,
            scale);
    }

    private static GuiOrientation Conjugate(GuiOrientation value) =>
        new(-value.X, -value.Y, -value.Z, value.W);

    private static GuiOrientation Multiply(GuiOrientation left, GuiOrientation right) =>
        new(
            left.W * right.X + left.X * right.W + left.Y * right.Z - left.Z * right.Y,
            left.W * right.Y - left.X * right.Z + left.Y * right.W + left.Z * right.X,
            left.W * right.Z + left.X * right.Y - left.Y * right.X + left.Z * right.W,
            left.W * right.W - left.X * right.X - left.Y * right.Y - left.Z * right.Z);

    private static void Rotate(
        GuiOrientation rotation,
        double x,
        double y,
        double z,
        out double resultX,
        out double resultY,
        out double resultZ)
    {
        var tx = 2d * (rotation.Y * z - rotation.Z * y);
        var ty = 2d * (rotation.Z * x - rotation.X * z);
        var tz = 2d * (rotation.X * y - rotation.Y * x);

        resultX = x + rotation.W * tx + rotation.Y * tz - rotation.Z * ty;
        resultY = y + rotation.W * ty + rotation.Z * tx - rotation.X * tz;
        resultZ = z + rotation.W * tz + rotation.X * ty - rotation.Y * tx;
    }
}
