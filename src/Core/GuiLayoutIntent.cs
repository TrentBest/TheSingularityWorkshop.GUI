using System;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>Describes the direction in which a layout container places its children.</summary>
public enum GuiLayoutDirection
{
    /// <summary>Place children along the vertical axis.</summary>
    Vertical,
    /// <summary>Place children along the horizontal axis.</summary>
    Horizontal
}

/// <summary>Describes cross-axis alignment for a layout container.</summary>
public enum GuiLayoutAlignment
{
    /// <summary>Align children to the start edge.</summary>
    Start,
    /// <summary>Center children in the available cross-axis space.</summary>
    Center,
    /// <summary>Align children to the end edge.</summary>
    End,
    /// <summary>Stretch children to the available cross-axis space when constraints permit.</summary>
    Stretch
}

/// <summary>Describes whether a layout container may place children on additional lines or tracks.</summary>
public enum GuiLayoutWrap
{
    /// <summary>Keep children on one line or track.</summary>
    None,
    /// <summary>Move children to another line or track when the current one is constrained.</summary>
    Wrap
}

/// <summary>Describes how content beyond a layout region's bounds is handled.</summary>
public enum GuiLayoutOverflow
{
    /// <summary>Allow content to extend beyond the region.</summary>
    Visible,
    /// <summary>Keep content within the region and expose it through scrolling.</summary>
    Scroll,
    /// <summary>Clip content at the region boundary.</summary>
    Clip,
    /// <summary>Omit non-essential content that the adapter can safely collapse.</summary>
    Collapse
}

/// <summary>Validated minimum, preferred, and maximum size constraints for one layout axis.</summary>
/// <remarks>All values use the same logical layout unit as the host-measured viewport.</remarks>
public sealed record GuiLayoutAxis
{
    /// <summary>Creates a validated axis constraint.</summary>
    public GuiLayoutAxis(
        double? minimum = null,
        double? preferred = null,
        double? maximum = null,
        double grow = 0d,
        double shrink = 1d)
    {
        ValidateOptional(minimum, nameof(minimum));
        ValidateOptional(preferred, nameof(preferred));
        ValidateOptional(maximum, nameof(maximum));
        if (!double.IsFinite(grow) || grow < 0d)
            throw new ArgumentOutOfRangeException(nameof(grow), "Grow must be finite and non-negative.");
        if (!double.IsFinite(shrink) || shrink < 0d)
            throw new ArgumentOutOfRangeException(nameof(shrink), "Shrink must be finite and non-negative.");
        if (minimum is double min && maximum is double max && min > max)
            throw new ArgumentException("Minimum size cannot exceed maximum size.");
        if (minimum is double minPreferred && preferred is double pref && minPreferred > pref)
            throw new ArgumentException("Minimum size cannot exceed preferred size.");
        if (preferred is double preferredMax && maximum is double maxPreferred && preferredMax > maxPreferred)
            throw new ArgumentException("Preferred size cannot exceed maximum size.");

        Minimum = minimum;
        Preferred = preferred;
        Maximum = maximum;
        Grow = grow;
        Shrink = shrink;
    }

    /// <summary>Gets the optional lower bound.</summary>
    public double? Minimum { get; }
    /// <summary>Gets the optional preferred size.</summary>
    public double? Preferred { get; }
    /// <summary>Gets the optional upper bound.</summary>
    public double? Maximum { get; }
    /// <summary>Gets the non-negative growth participation weight; sibling allocation is performed by a future layout pass.</summary>
    public double Grow { get; }
    /// <summary>Gets the non-negative shrink participation weight; sibling allocation is performed by a future layout pass.</summary>
    public double Shrink { get; }

    /// <summary>Resolves this axis against available space and an intrinsic content size.</summary>
    /// <remarks>
    /// The result never violates the declared minimum or maximum. If minimum size exceeds
    /// available space, the minimum is preserved and the parent overflow policy decides what
    /// happens; this method never silently clips or collapses content.
    /// </remarks>
    public double Resolve(double available, double intrinsic)
    {
        ValidateDimension(available, nameof(available));
        ValidateDimension(intrinsic, nameof(intrinsic));

        var basis = Preferred ?? intrinsic;
        basis = Math.Max(Minimum ?? 0d, basis);
        basis = Math.Min(Maximum ?? double.MaxValue, basis);

        if (available > basis && Grow > 0d)
            return Math.Min(Maximum ?? double.MaxValue, available);

        if (available < basis && Shrink > 0d)
        {
            var candidate = basis - (basis - available) * Math.Min(1d, Shrink);
            return Math.Max(Minimum ?? 0d, candidate);
        }

        return basis;
    }

    private static void ValidateOptional(double? value, string name)
    {
        if (value is double dimension)
            ValidateDimension(dimension, name);
    }

    private static void ValidateDimension(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0d)
            throw new ArgumentOutOfRangeException(name, "Layout dimensions must be finite and non-negative.");
    }
}

/// <summary>Platform-neutral layout intent for a GUI node or container.</summary>
/// <remarks>
/// The Core contract expresses meaning only. Hosts measure usable logical space and own resize
/// observation; adapters translate this intent into platform layout behavior and report
/// unsupported capabilities rather than silently changing meaning.
/// </remarks>
public sealed record GuiLayoutIntent
{
    /// <summary>Creates immutable layout intent.</summary>
    public GuiLayoutIntent(
        GuiLayoutAxis? width = null,
        GuiLayoutAxis? height = null,
        GuiLayoutDirection direction = GuiLayoutDirection.Vertical,
        GuiLayoutAlignment alignment = GuiLayoutAlignment.Stretch,
        GuiLayoutWrap wrap = GuiLayoutWrap.None,
        GuiLayoutOverflow overflow = GuiLayoutOverflow.Visible,
        double spacing = 0d)
    {
        if (!Enum.IsDefined(direction)) throw new ArgumentOutOfRangeException(nameof(direction));
        if (!Enum.IsDefined(alignment)) throw new ArgumentOutOfRangeException(nameof(alignment));
        if (!Enum.IsDefined(wrap)) throw new ArgumentOutOfRangeException(nameof(wrap));
        if (!Enum.IsDefined(overflow)) throw new ArgumentOutOfRangeException(nameof(overflow));
        if (!double.IsFinite(spacing) || spacing < 0d)
            throw new ArgumentOutOfRangeException(nameof(spacing), "Spacing must be finite and non-negative.");

        Width = width ?? new GuiLayoutAxis();
        Height = height ?? new GuiLayoutAxis();
        Direction = direction;
        Alignment = alignment;
        Wrap = wrap;
        Overflow = overflow;
        Spacing = spacing;
    }

    /// <summary>Gets width constraints.</summary>
    public GuiLayoutAxis Width { get; }
    /// <summary>Gets height constraints.</summary>
    public GuiLayoutAxis Height { get; }
    /// <summary>Gets the child placement direction.</summary>
    public GuiLayoutDirection Direction { get; }
    /// <summary>Gets cross-axis alignment intent.</summary>
    public GuiLayoutAlignment Alignment { get; }
    /// <summary>Gets wrapping intent.</summary>
    public GuiLayoutWrap Wrap { get; }
    /// <summary>Gets the content overflow policy.</summary>
    public GuiLayoutOverflow Overflow { get; }
    /// <summary>Gets spacing between adjacent children in logical layout units.</summary>
    public double Spacing { get; }
}
