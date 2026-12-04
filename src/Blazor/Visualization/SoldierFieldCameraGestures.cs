using System;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>
/// Deterministic host-side camera transforms for the published Soldier Field world frame.
/// These functions transform observer snapshots; Visualize remains responsible for applying
/// the resulting pose and constructing its projection/GPU uniforms.
/// </summary>
public static class SoldierFieldCameraGestures
{
    /// <summary>Orbits an observer around an explicit world-space focus point.</summary>
    /// <param name="observer">Current perspective observer.</param>
    /// <param name="focus">Explicit orbit pivot in the observer's coordinate space.</param>
    /// <param name="deltaX">Horizontal pointer movement in logical viewport pixels.</param>
    /// <param name="deltaY">Vertical pointer movement in logical viewport pixels.</param>
    /// <param name="radiansPerPixel">Angular sensitivity.</param>
    public static GuiObserverState Orbit(
        GuiObserverState observer,
        GuiSpatialPoint focus,
        double deltaX,
        double deltaY,
        double radiansPerPixel = 0.005d)
    {
        Validate(observer, focus);
        ValidateFinite(deltaX, nameof(deltaX));
        ValidateFinite(deltaY, nameof(deltaY));
        if (!double.IsFinite(radiansPerPixel) || radiansPerPixel <= 0d || radiansPerPixel > 0.1d)
            throw new ArgumentOutOfRangeException(nameof(radiansPerPixel));

        var offset = Subtract(observer.Position, focus);
        var distance = Length(offset);
        if (distance <= 1e-9)
            throw new ArgumentException("Orbit requires the observer to be away from its focus point.", nameof(focus));

        var forward = Rotate(observer.Orientation, (0d, 0d, 1d));
        var yaw = Math.Atan2(forward.X, forward.Z) + deltaX * radiansPerPixel;
        var pitch = Math.Asin(Math.Clamp(forward.Y, -1d, 1d)) - deltaY * radiansPerPixel;
        pitch = Math.Clamp(pitch, -1.45d, 1.45d);

        var cosPitch = Math.Cos(pitch);
        var nextForward = (Math.Sin(yaw) * cosPitch, Math.Sin(pitch), Math.Cos(yaw) * cosPitch);
        var nextPosition = Add(ToVector(focus), Scale(nextForward, -distance));
        var right = Normalize(Cross((0d, 1d, 0d), nextForward));
        var up = Normalize(Cross(nextForward, right));
        var orientation = FromBasis(right, up, nextForward);

        return Copy(observer, new GuiSpatialPoint(focus.CoordinateSpaceId,
            nextPosition.X, nextPosition.Y, nextPosition.Z), orientation);
    }

    /// <summary>Pans observer position parallel to its image plane using perspective scale.</summary>
    public static GuiObserverState Pan(
        GuiObserverState observer,
        GuiSpatialPoint focus,
        double deltaX,
        double deltaY,
        double viewportHeight)
    {
        Validate(observer, focus);
        ValidateFinite(deltaX, nameof(deltaX));
        ValidateFinite(deltaY, nameof(deltaY));
        if (!double.IsFinite(viewportHeight) || viewportHeight <= 0d)
            throw new ArgumentOutOfRangeException(nameof(viewportHeight));
        if (observer.Projection != GuiProjectionKind.Perspective)
            throw new ArgumentException("Pan currently requires perspective projection.", nameof(observer));

        var right = Rotate(observer.Orientation, (1d, 0d, 0d));
        var up = Rotate(observer.Orientation, (0d, 1d, 0d));
        var focusDistance = Length(Subtract(observer.Position, focus));
        if (focusDistance <= 1e-9)
            throw new ArgumentException("Pan requires the observer to be away from its focus point.", nameof(focus));
        var scale = 2d * focusDistance * Math.Tan(observer.VerticalFieldOfViewDegrees!.Value * Math.PI / 360d) / viewportHeight;
        var translation = Add(Scale(right, -deltaX * scale), Scale(up, deltaY * scale));
        var position = Add(ToVector(observer.Position), translation);

        return Copy(observer, new GuiSpatialPoint(observer.Position.CoordinateSpaceId,
            position.X, position.Y, position.Z), observer.Orientation);
    }

    /// <summary>Moves the observer along its view axis while preserving orientation.</summary>
    /// <param name="distanceFactor">A factor greater than one moves away from the focus.</param>
    public static GuiObserverState Dolly(
        GuiObserverState observer,
        GuiSpatialPoint focus,
        double distanceFactor,
        double minimumDistance = 0.25d,
        double maximumDistance = 500d)
    {
        Validate(observer, focus);
        if (!double.IsFinite(distanceFactor) || distanceFactor <= 0d)
            throw new ArgumentOutOfRangeException(nameof(distanceFactor));
        if (!double.IsFinite(minimumDistance) || minimumDistance <= 0d ||
            !double.IsFinite(maximumDistance) || maximumDistance <= minimumDistance)
            throw new ArgumentOutOfRangeException(nameof(minimumDistance));

        var offset = Subtract(observer.Position, focus);
        var distance = Math.Clamp(Length(offset) * distanceFactor, minimumDistance, maximumDistance);
        var direction = Normalize(offset);
        var position = Add(ToVector(focus), Scale(direction, distance));

        return Copy(observer, new GuiSpatialPoint(focus.CoordinateSpaceId,
            position.X, position.Y, position.Z), observer.Orientation);
    }

    private static void Validate(GuiObserverState observer, GuiSpatialPoint focus)
    {
        Validate(observer);
        if (!focus.IsValid || !string.Equals(focus.CoordinateSpaceId,
                observer.Position.CoordinateSpaceId, StringComparison.Ordinal))
            throw new ArgumentException("Focus must use the observer's declared coordinate space.", nameof(focus));
    }

    private static void Validate(GuiObserverState observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (observer.Projection != GuiProjectionKind.Perspective)
            throw new ArgumentException("Soldier Field camera gestures currently require perspective projection.", nameof(observer));
    }

    private static void ValidateFinite(double value, string name)
    {
        if (!double.IsFinite(value))
            throw new ArgumentOutOfRangeException(name);
    }

    private static GuiObserverState Copy(GuiObserverState source, GuiSpatialPoint position, GuiOrientation orientation)
        => new(source.ObserverId, source.SceneId, position, orientation, source.Projection,
            source.NearClip, source.FarClip, source.VerticalFieldOfViewDegrees, source.OrthographicHeight);

    private static (double X, double Y, double Z) Rotate(GuiOrientation q, (double X, double Y, double Z) v)
    {
        var u = (q.X, q.Y, q.Z);
        var uv = Cross(u, v);
        var uuv = Cross(u, uv);
        return Add(v, Add(Scale(uv, 2d * q.W), Scale(uuv, 2d)));
    }

    private static GuiOrientation FromBasis(
        (double X, double Y, double Z) right,
        (double X, double Y, double Z) up,
        (double X, double Y, double Z) forward)
    {
        var m00 = right.X; var m01 = up.X; var m02 = forward.X;
        var m10 = right.Y; var m11 = up.Y; var m12 = forward.Y;
        var m20 = right.Z; var m21 = up.Z; var m22 = forward.Z;
        var trace = m00 + m11 + m22;
        double x, y, z, w;
        if (trace > 0d)
        {
            var s = Math.Sqrt(trace + 1d) * 2d;
            w = 0.25d * s; x = (m21 - m12) / s; y = (m02 - m20) / s; z = (m10 - m01) / s;
        }
        else if (m00 > m11 && m00 > m22)
        {
            var s = Math.Sqrt(1d + m00 - m11 - m22) * 2d;
            w = (m21 - m12) / s; x = 0.25d * s; y = (m01 + m10) / s; z = (m02 + m20) / s;
        }
        else if (m11 > m22)
        {
            var s = Math.Sqrt(1d + m11 - m00 - m22) * 2d;
            w = (m02 - m20) / s; x = (m01 + m10) / s; y = 0.25d * s; z = (m12 + m21) / s;
        }
        else
        {
            var s = Math.Sqrt(1d + m22 - m00 - m11) * 2d;
            w = (m10 - m01) / s; x = (m02 + m20) / s; y = (m12 + m21) / s; z = 0.25d * s;
        }

        var length = Math.Sqrt(x * x + y * y + z * z + w * w);
        return new GuiOrientation(x / length, y / length, z / length, w / length);
    }

    private static (double X, double Y, double Z) ToVector(GuiSpatialPoint p) => (p.X, p.Y, p.Z);
    private static (double X, double Y, double Z) Add((double X, double Y, double Z) a, (double X, double Y, double Z) b)
        => (a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    private static (double X, double Y, double Z) Subtract(GuiSpatialPoint a, GuiSpatialPoint b)
        => (a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    private static (double X, double Y, double Z) Scale((double X, double Y, double Z) v, double s)
        => (v.X * s, v.Y * s, v.Z * s);
    private static (double X, double Y, double Z) Cross((double X, double Y, double Z) a, (double X, double Y, double Z) b)
        => (a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
    private static double Length((double X, double Y, double Z) v) => Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
    private static (double X, double Y, double Z) Normalize((double X, double Y, double Z) v)
    {
        var length = Length(v);
        if (length <= 1e-12) throw new ArgumentException("Cannot normalize a zero-length vector.");
        return Scale(v, 1d / length);
    }
}
