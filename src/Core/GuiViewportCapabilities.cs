using System;
using System.Collections.Generic;
using System.Linq;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>Describes a capability relevant to hosting an interactive viewport.</summary>
public enum GuiViewportCapability
{
    /// <summary>The host can capture and release a pointer for a viewport.</summary>
    PointerCapture,
    /// <summary>The host can resolve a pointer position to a stable scene target.</summary>
    HitTesting,
    /// <summary>The host can convert viewport input into a declared scene coordinate space.</summary>
    CoordinateProjection,
    /// <summary>The renderer accepts validated observer pose updates.</summary>
    ObserverPoseUpdates,
    /// <summary>The renderer applies perspective projection parameters.</summary>
    PerspectiveProjection,
    /// <summary>The renderer applies orthographic projection parameters.</summary>
    OrthographicProjection,
    /// <summary>The renderer can present multiple independent observers of one scene.</summary>
    MultipleObservers,
    /// <summary>The host reports viewport size changes.</summary>
    ResizeObservation,
    /// <summary>The host provides a keyboard-accessible alternative to pointer interaction.</summary>
    KeyboardInteraction
}

/// <summary>Describes whether a reported viewport capability is supported, unsupported, or unknown.</summary>
public enum GuiCapabilityStatus
{
    /// <summary>The capability is explicitly supported by the reporting host or renderer.</summary>
    Supported,
    /// <summary>The capability is explicitly not supported by the reporting host or renderer.</summary>
    Unsupported,
    /// <summary>No claim has been made about the capability.</summary>
    Unknown
}

/// <summary>
/// An immutable, scoped report of known viewport capabilities.
/// </summary>
/// <remarks>
/// Capabilities are reported by the host/adapter after inspecting the actual runtime. A capability
/// omitted from both sets is Unknown, not Unsupported. This report is descriptive, not an
/// authorization grant, and does not prove that a capability is currently healthy or performant.
/// </remarks>
public sealed class GuiViewportCapabilities
{
    private readonly HashSet<GuiViewportCapability> _supported;
    private readonly HashSet<GuiViewportCapability> _unsupported;
    private readonly IReadOnlyCollection<GuiViewportCapability> _supportedView;
    private readonly IReadOnlyCollection<GuiViewportCapability> _unsupportedView;

    /// <summary>Creates a validated capability report for one adapter and viewport.</summary>
    public GuiViewportCapabilities(
        string adapterId,
        string viewportId,
        IEnumerable<GuiViewportCapability>? supported = null,
        IEnumerable<GuiViewportCapability>? unsupported = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(adapterId);
        ArgumentException.ThrowIfNullOrWhiteSpace(viewportId);

        _supported = Validate(supported, nameof(supported));
        _unsupported = Validate(unsupported, nameof(unsupported));
        if (_supported.Overlaps(_unsupported))
            throw new ArgumentException("A capability cannot be both supported and unsupported.");

        AdapterId = adapterId;
        ViewportId = viewportId;
        _supportedView = Array.AsReadOnly(_supported.OrderBy(x => x).ToArray());
        _unsupportedView = Array.AsReadOnly(_unsupported.OrderBy(x => x).ToArray());
    }

    /// <summary>Gets the stable identity of the reporting adapter.</summary>
    public string AdapterId { get; }

    /// <summary>Gets the viewport to which this report applies.</summary>
    public string ViewportId { get; }

    /// <summary>Gets the explicitly supported capabilities.</summary>
    public IReadOnlyCollection<GuiViewportCapability> Supported => _supportedView;

    /// <summary>Gets the explicitly unsupported capabilities.</summary>
    public IReadOnlyCollection<GuiViewportCapability> Unsupported => _unsupportedView;

    /// <summary>Gets the reported status; omitted capabilities remain unknown.</summary>
    public GuiCapabilityStatus GetStatus(GuiViewportCapability capability)
    {
        if (!Enum.IsDefined(capability))
            throw new ArgumentOutOfRangeException(nameof(capability));
        if (_supported.Contains(capability))
            return GuiCapabilityStatus.Supported;
        return _unsupported.Contains(capability)
            ? GuiCapabilityStatus.Unsupported
            : GuiCapabilityStatus.Unknown;
    }

    private static HashSet<GuiViewportCapability> Validate(
        IEnumerable<GuiViewportCapability>? values,
        string parameterName)
    {
        var result = new HashSet<GuiViewportCapability>();
        if (values is null)
            return result;

        foreach (var value in values)
        {
            if (!Enum.IsDefined(value))
                throw new ArgumentOutOfRangeException(parameterName, value, "Capability is not defined.");
            result.Add(value);
        }

        return result;
    }
}
