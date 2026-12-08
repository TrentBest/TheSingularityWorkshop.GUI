using System;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>
/// Immutable host-measured dimensions for one viewport observing a semantic camera.
/// </summary>
/// <remarks>
/// Width and height use the host's logical layout units (for example, browser CSS pixels or
/// desktop device-independent units). Both dimensions must use the same unit. Device-pixel
/// scaling and renderer-specific surface dimensions remain adapter/renderer responsibilities.
/// A host publishes a new snapshot when the viewport is resized; this type does not own a
/// resize event loop or apply projection matrices.
/// </remarks>
public sealed record GuiViewportMetrics
{
    /// <summary>Creates a validated viewport metrics snapshot.</summary>
    public GuiViewportMetrics(
        string viewportId,
        string observerId,
        double width,
        double height)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(viewportId);
        ArgumentException.ThrowIfNullOrWhiteSpace(observerId);

        if (!double.IsFinite(width) || width <= 0d)
            throw new ArgumentOutOfRangeException(nameof(width), "Viewport width must be finite and greater than zero.");
        if (!double.IsFinite(height) || height <= 0d)
            throw new ArgumentOutOfRangeException(nameof(height), "Viewport height must be finite and greater than zero.");

        var aspectRatio = width / height;
        if (!double.IsFinite(aspectRatio) || aspectRatio <= 0d)
            throw new ArgumentOutOfRangeException(nameof(width), "Viewport dimensions must produce a finite, positive aspect ratio.");

        ViewportId = viewportId;
        ObserverId = observerId;
        Width = width;
        Height = height;
        AspectRatio = aspectRatio;
    }

    /// <summary>Gets the stable identity of this viewport.</summary>
    public string ViewportId { get; }

    /// <summary>Gets the observer whose view is presented in this viewport.</summary>
    public string ObserverId { get; }

    /// <summary>Gets the host-measured width in logical layout units.</summary>
    public double Width { get; }

    /// <summary>Gets the host-measured height in logical layout units.</summary>
    public double Height { get; }

    /// <summary>Gets the derived width-to-height ratio for projection configuration.</summary>
    public double AspectRatio { get; }
}
