using System;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>
/// Describes a two-dimensional GUI surface anchored in a three-dimensional semantic coordinate space.
/// </summary>
/// <remarks>
/// The surface is a placement contract for GUI content, not a scene object, renderer, or input device.
/// <see cref="SurfaceId"/> identifies the presentation surface independently of
/// <see cref="ContentRootId"/>, which identifies the GUI tree to manifest on it. Position and
/// orientation describe the surface plane in the declared coordinate space; width and height use
/// that space's caller-defined units. Hosts remain responsible for hit testing, input translation,
/// authorization, focus, and lifecycle. Renderers decide how to draw the surface and may report
/// unsupported capabilities rather than silently changing its meaning.
/// </remarks>
public sealed record GuiWorldSurface
{
    /// <summary>Creates a validated world-anchored GUI surface.</summary>
    public GuiWorldSurface(
        string surfaceId,
        string contentRootId,
        GuiSpatialPoint position,
        GuiOrientation orientation,
        double width,
        double height)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(surfaceId);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRootId);

        if (!position.IsValid)
            throw new ArgumentException(
                "Surface position must identify a coordinate space and contain finite coordinates.",
                nameof(position));
        if (!orientation.IsValid)
            throw new ArgumentException(
                "Surface orientation must be a finite unit quaternion.",
                nameof(orientation));
        if (!double.IsFinite(width) || width <= 0d)
            throw new ArgumentOutOfRangeException(
                nameof(width), "Surface width must be finite and greater than zero.");
        if (!double.IsFinite(height) || height <= 0d)
            throw new ArgumentOutOfRangeException(
                nameof(height), "Surface height must be finite and greater than zero.");

        SurfaceId = surfaceId;
        ContentRootId = contentRootId;
        Position = position;
        Orientation = orientation;
        Width = width;
        Height = height;
    }

    /// <summary>Gets the stable identity of this world-space presentation surface.</summary>
    public string SurfaceId { get; }

    /// <summary>Gets the root identity of the semantic GUI tree manifested on this surface.</summary>
    public string ContentRootId { get; }

    /// <summary>Gets the surface origin in its declared semantic coordinate space.</summary>
    public GuiSpatialPoint Position { get; }

    /// <summary>Gets the surface plane orientation as a normalized quaternion.</summary>
    public GuiOrientation Orientation { get; }

    /// <summary>Gets the surface width in the coordinate space's caller-defined units.</summary>
    public double Width { get; }

    /// <summary>Gets the surface height in the coordinate space's caller-defined units.</summary>
    public double Height { get; }

    /// <summary>Gets the coordinate-space identity in which this surface is anchored.</summary>
    public string CoordinateSpaceId => Position.CoordinateSpaceId;

    /// <summary>Gets the width-to-height ratio of the semantic surface.</summary>
    public double AspectRatio => Width / Height;
}
