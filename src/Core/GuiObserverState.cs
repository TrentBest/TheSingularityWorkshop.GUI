using System;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>Identifies the projection used by a semantic observer.</summary>
public enum GuiProjectionKind
{
    /// <summary>Perspective projection with a vertical field of view.</summary>
    Perspective,
    /// <summary>Orthographic projection with a declared vertical extent.</summary>
    Orthographic
}

/// <summary>
/// Immutable observer state for viewing a scene through a GUI viewport.
/// </summary>
/// <remarks>
/// Observer identity, scene identity, pose, and projection are semantic values. A platform adapter
/// decides how to manifest them. This contract does not contain a graphics API camera, viewport
/// handle, native surface, or rendering callback. Multiple observers may reference the same scene
/// while retaining independent poses and projection settings.
/// </remarks>
public sealed record GuiObserverState
{
    /// <summary>Creates a semantic observer state.</summary>
    public GuiObserverState(
        string observerId,
        string sceneId,
        GuiSpatialPoint position,
        GuiOrientation orientation,
        GuiProjectionKind projection,
        double nearClip,
        double farClip,
        double? verticalFieldOfViewDegrees = null,
        double? orthographicHeight = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(observerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(sceneId);

        if (!position.IsValid)
            throw new ArgumentException("Observer position must identify a coordinate space and contain finite coordinates.", nameof(position));
        if (!orientation.IsValid)
            throw new ArgumentException("Observer orientation must be a finite unit quaternion.", nameof(orientation));
        if (!Enum.IsDefined(projection))
            throw new ArgumentOutOfRangeException(nameof(projection), "Projection kind is not defined.");
        if (!double.IsFinite(nearClip) || nearClip <= 0d)
            throw new ArgumentOutOfRangeException(nameof(nearClip), "Near clip must be finite and greater than zero.");
        if (!double.IsFinite(farClip) || farClip <= nearClip)
            throw new ArgumentOutOfRangeException(nameof(farClip), "Far clip must be finite and greater than near clip.");

        if (projection == GuiProjectionKind.Perspective)
        {
            if (verticalFieldOfViewDegrees is not double fov
                || !double.IsFinite(fov) || fov <= 0d || fov >= 180d)
                throw new ArgumentOutOfRangeException(nameof(verticalFieldOfViewDegrees),
                    "Perspective projection requires a finite vertical field of view greater than zero and less than 180 degrees.");
            if (orthographicHeight is not null)
                throw new ArgumentException("Perspective projection cannot specify an orthographic height.", nameof(orthographicHeight));
        }
        else
        {
            if (orthographicHeight is not double height
                || !double.IsFinite(height) || height <= 0d)
                throw new ArgumentOutOfRangeException(nameof(orthographicHeight),
                    "Orthographic projection requires a finite height greater than zero.");
            if (verticalFieldOfViewDegrees is not null)
                throw new ArgumentException("Orthographic projection cannot specify a perspective field of view.", nameof(verticalFieldOfViewDegrees));
        }

        ObserverId = observerId;
        SceneId = sceneId;
        Position = position;
        Orientation = orientation;
        Projection = projection;
        NearClip = nearClip;
        FarClip = farClip;
        VerticalFieldOfViewDegrees = verticalFieldOfViewDegrees;
        OrthographicHeight = orthographicHeight;
    }

    /// <summary>Gets the stable identity of this observer.</summary>
    public string ObserverId { get; }

    /// <summary>Gets the stable identity of the observed scene.</summary>
    public string SceneId { get; }

    /// <summary>Gets the camera position in its declared coordinate space.</summary>
    public GuiSpatialPoint Position { get; }

    /// <summary>Gets the normalized camera orientation.</summary>
    public GuiOrientation Orientation { get; }

    /// <summary>Gets the projection kind.</summary>
    public GuiProjectionKind Projection { get; }

    /// <summary>Gets the positive near clipping distance.</summary>
    public double NearClip { get; }

    /// <summary>Gets the far clipping distance, greater than <see cref="NearClip"/>.</summary>
    public double FarClip { get; }

    /// <summary>Gets the perspective vertical field of view, when perspective is selected.</summary>
    public double? VerticalFieldOfViewDegrees { get; }

    /// <summary>Gets the orthographic vertical extent, when orthographic is selected.</summary>
    public double? OrthographicHeight { get; }
}
