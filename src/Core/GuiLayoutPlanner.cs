using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>Measured intrinsic content dimensions supplied by the host or adapter.</summary>
/// <remarks>Dimensions use the same logical unit as <see cref="GuiViewportMetrics"/>. Core does not measure fonts.</remarks>
public sealed record GuiIntrinsicSize
{
    /// <summary>Creates a validated intrinsic size.</summary>
    public GuiIntrinsicSize(double width, double height)
    {
        if (!double.IsFinite(width) || width < 0d) throw new ArgumentOutOfRangeException(nameof(width));
        if (!double.IsFinite(height) || height < 0d) throw new ArgumentOutOfRangeException(nameof(height));
        Width = width;
        Height = height;
    }

    /// <summary>Gets intrinsic width.</summary>
    public double Width { get; }
    /// <summary>Gets intrinsic height.</summary>
    public double Height { get; }
}

/// <summary>An axis-aligned rectangle in host-neutral logical layout units.</summary>
public readonly record struct GuiLayoutRectangle(double X, double Y, double Width, double Height);

/// <summary>Describes the result of laying out one semantic node and its descendants.</summary>
public sealed class GuiLayoutPlanNode
{
    internal GuiLayoutPlanNode(string nodeId, GuiLayoutRectangle bounds, GuiLayoutOverflow overflow,
        double contentWidth, double contentHeight, IReadOnlyList<GuiLayoutPlanNode> children)
    {
        NodeId = nodeId;
        Bounds = bounds;
        Overflow = overflow;
        ContentWidth = contentWidth;
        ContentHeight = contentHeight;
        Children = new ReadOnlyCollection<GuiLayoutPlanNode>(children.ToArray());
    }

    /// <summary>Gets the source node identity.</summary>
    public string NodeId { get; }
    /// <summary>Gets the assigned logical bounds.</summary>
    public GuiLayoutRectangle Bounds { get; }
    /// <summary>Gets the declared overflow policy.</summary>
    public GuiLayoutOverflow Overflow { get; }
    /// <summary>Gets the total laid-out content width.</summary>
    public double ContentWidth { get; }
    /// <summary>Gets the total laid-out content height.</summary>
    public double ContentHeight { get; }
    /// <summary>Gets child plans in source order.</summary>
    public IReadOnlyList<GuiLayoutPlanNode> Children { get; }
    /// <summary>Gets whether content extends beyond the assigned bounds.</summary>
    public bool HasOverflow => ContentWidth > Bounds.Width || ContentHeight > Bounds.Height;
}

/// <summary>A deterministic layout result for one measured viewport.</summary>
public sealed record GuiLayoutPlan(string ViewportId, string ObserverId, GuiLayoutPlanNode Root);

/// <summary>
/// Produces renderer-neutral nested rectangles from semantic nodes, typed layout intent,
/// host-measured viewport dimensions, and optional adapter-supplied intrinsic measurements.
/// </summary>
/// <remarks>
/// This planner does not observe resize events, measure text, create native controls, scroll,
/// or clip pixels. A host reruns it with fresh metrics; adapters enact or diagnose overflow.
/// </remarks>
public static class GuiLayoutPlanner
{
    /// <summary>Creates a layout plan for the complete tree within the measured viewport.</summary>
    public static GuiLayoutPlan Create(
        GuiNode root,
        GuiViewportMetrics viewport,
        IReadOnlyDictionary<string, GuiIntrinsicSize>? intrinsicSizes = null)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(viewport);
        var bounds = new GuiLayoutRectangle(0, 0, viewport.Width, viewport.Height);
        var plan = Build(root, bounds, intrinsicSizes);
        return new GuiLayoutPlan(viewport.ViewportId, viewport.ObserverId, plan);
    }

    private static GuiLayoutPlanNode Build(GuiNode node, GuiLayoutRectangle bounds,
        IReadOnlyDictionary<string, GuiIntrinsicSize>? intrinsicSizes)
    {
        var intent = node.Layout ?? new GuiLayoutIntent();
        var children = node.Children;
        if (children.Count == 0)
            return new GuiLayoutPlanNode(node.Id, bounds, intent.Overflow,
                Intrinsic(node, intrinsicSizes).Width, Intrinsic(node, intrinsicSizes).Height,
                Array.Empty<GuiLayoutPlanNode>());

        var horizontal = intent.Direction == GuiLayoutDirection.Horizontal;
        var mainAvailable = horizontal ? bounds.Width : bounds.Height;
        var crossAvailable = horizontal ? bounds.Height : bounds.Width;
        var gapTotal = intent.Spacing * Math.Max(0, children.Count - 1);
        var usableMain = Math.Max(0, mainAvailable - gapTotal);
        var bases = new double[children.Count];
        var minimums = new double[children.Count];
        var maximums = new double[children.Count];
        var weights = new double[children.Count];
        var total = 0d;

        for (var i = 0; i < children.Count; i++)
        {
            var childIntent = children[i].Layout ?? new GuiLayoutIntent();
            var axis = horizontal ? childIntent.Width : childIntent.Height;
            var measured = Intrinsic(children[i], intrinsicSizes);
            var intrinsic = horizontal ? measured.Width : measured.Height;
            minimums[i] = axis.Minimum ?? 0d;
            maximums[i] = axis.Maximum ?? double.MaxValue;
            bases[i] = Math.Clamp(axis.Preferred ?? intrinsic, minimums[i], maximums[i]);
            weights[i] = axis.Grow;
            total += bases[i];
        }

        if (total < usableMain)
            Distribute(bases, maximums, weights, usableMain - total, grow: true, children, horizontal);
        else if (total > usableMain)
            Distribute(bases, minimums, children.Select(c => (horizontal ? c.Layout?.Width : c.Layout?.Height)?.Shrink ?? 1d).ToArray(),
                total - usableMain, grow: false, children, horizontal);

        var plans = new List<GuiLayoutPlanNode>(children.Count);
        var cursor = horizontal ? bounds.X : bounds.Y;
        var maxCross = 0d;
        var contentMain = gapTotal;
        for (var i = 0; i < children.Count; i++)
        {
            var child = children[i];
            var childIntent = child.Layout ?? new GuiLayoutIntent();
            var measured = Intrinsic(child, intrinsicSizes);
            var crossAxis = horizontal ? childIntent.Height : childIntent.Width;
            var intrinsicCross = horizontal ? measured.Height : measured.Width;
            var cross = crossAxis.Resolve(crossAvailable, intrinsicCross);
            if (intent.Alignment == GuiLayoutAlignment.Stretch)
                cross = crossAxis.Resolve(crossAvailable, crossAvailable);
            cross = Math.Min(cross, Math.Max(crossAvailable, crossAxis.Minimum ?? 0d));
            var offset = intent.Alignment switch
            {
                GuiLayoutAlignment.Center => (crossAvailable - cross) / 2d,
                GuiLayoutAlignment.End => crossAvailable - cross,
                _ => 0d
            };
            var main = bases[i];
            var childBounds = horizontal
                ? new GuiLayoutRectangle(cursor, bounds.Y + offset, main, cross)
                : new GuiLayoutRectangle(bounds.X + offset, cursor, cross, main);
            plans.Add(Build(child, childBounds, intrinsicSizes));
            cursor += main + intent.Spacing;
            contentMain += main;
            maxCross = Math.Max(maxCross, cross);
        }

        var contentWidth = horizontal ? contentMain : maxCross;
        var contentHeight = horizontal ? maxCross : contentMain;
        return new GuiLayoutPlanNode(node.Id, bounds, intent.Overflow,
            Math.Max(bounds.Width, contentWidth), Math.Max(bounds.Height, contentHeight), plans);
    }

    private static GuiIntrinsicSize Intrinsic(GuiNode node, IReadOnlyDictionary<string, GuiIntrinsicSize>? sizes) =>
        sizes is not null && sizes.TryGetValue(node.Id, out var size) ? size : new GuiIntrinsicSize(0, 0);

    private static void Distribute(double[] sizes, double[] limits, double[] weights, double amount,
        bool grow, IReadOnlyList<GuiNode> nodes, bool horizontal)
    {
        var remaining = amount;
        for (var pass = 0; pass < sizes.Length && remaining > 0.000001d; pass++)
        {
            var weightTotal = 0d;
            for (var i = 0; i < sizes.Length; i++)
                if (weights[i] > 0d && (grow ? sizes[i] < limits[i] : sizes[i] > limits[i]))
                    weightTotal += weights[i];
            if (weightTotal == 0d) break;

            var consumed = 0d;
            for (var i = 0; i < sizes.Length; i++)
            {
                if (weights[i] <= 0d || (grow ? sizes[i] >= limits[i] : sizes[i] <= limits[i])) continue;
                var share = remaining * weights[i] / weightTotal;
                var delta = grow ? Math.Min(share, limits[i] - sizes[i]) : Math.Min(share, sizes[i] - limits[i]);
                sizes[i] += grow ? delta : -delta;
                consumed += delta;
            }
            if (consumed <= 0.000001d) break;
            remaining -= consumed;
        }
    }
}
