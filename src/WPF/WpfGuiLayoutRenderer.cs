using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.WPF;

/// <summary>Manifests a renderer-neutral layout plan as positioned native WPF controls.</summary>
/// <remarks>
/// The host supplies viewport metrics and optional intrinsic measurements to
/// <see cref="GuiLayoutPlanner"/>. This adapter applies the resulting logical rectangles;
/// it does not measure text, observe window resizing, or authorize domain commands.
/// </remarks>
public static class WpfGuiLayoutRenderer
{
    private const int MaximumTreeDepth = 256;

    /// <summary>Renders a semantic tree using its matching layout plan.</summary>
    public static FrameworkElement Render(GuiNode root, GuiLayoutPlan plan) =>
        RenderCore(root, plan, commandDispatcher: null, controlDispatcher: null);

    /// <summary>Renders a planned tree and routes declared activation commands to the host.</summary>
    public static FrameworkElement Render(
        GuiNode root,
        GuiLayoutPlan plan,
        Action<string> commandDispatcher)
    {
        ArgumentNullException.ThrowIfNull(commandDispatcher);
        return RenderCore(root, plan, commandDispatcher, controlDispatcher: null);
    }

    /// <summary>Renders a planned tree and routes typed value changes to the host.</summary>
    public static FrameworkElement RenderWithValueDispatcher(
        GuiNode root,
        GuiLayoutPlan plan,
        Action<string, string?> controlDispatcher)
    {
        ArgumentNullException.ThrowIfNull(controlDispatcher);
        return RenderCore(root, plan, commandDispatcher: null, controlDispatcher);
    }

    /// <summary>Renders a planned tree with both host-owned command and value dispatch.</summary>
    public static FrameworkElement Render(
        GuiNode root,
        GuiLayoutPlan plan,
        Action<string> commandDispatcher,
        Action<string, string?> controlDispatcher)
    {
        ArgumentNullException.ThrowIfNull(commandDispatcher);
        ArgumentNullException.ThrowIfNull(controlDispatcher);
        return RenderCore(root, plan, commandDispatcher, controlDispatcher);
    }

    private static FrameworkElement RenderCore(
        GuiNode root,
        GuiLayoutPlan plan,
        Action<string>? commandDispatcher,
        Action<string, string?>? controlDispatcher)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(plan);
        ValidateTreeAndPlan(root, plan.Root);
        var contentExtents = CalculateContentExtents(plan.Root);

        return BuildNode(root, plan.Root, commandDispatcher, controlDispatcher, contentExtents);
    }

    private static FrameworkElement BuildNode(
        GuiNode node,
        GuiLayoutPlanNode plan,
        Action<string>? commandDispatcher,
        Action<string, string?>? controlDispatcher,
        IReadOnlyDictionary<GuiLayoutPlanNode, (double Width, double Height)> contentExtents)
    {
        var shallowNode = new GuiNode(
            node.Kind, node.Id, node.Text, node.Source, node.Properties,
            Array.Empty<GuiNode>(), node.Control, node.Layout);

        var visual = commandDispatcher is not null && controlDispatcher is not null
            ? WpfGuiRenderer.Render(shallowNode, commandDispatcher, controlDispatcher)
            : commandDispatcher is not null
                ? WpfGuiRenderer.Render(shallowNode, commandDispatcher)
                : controlDispatcher is not null
                    ? WpfGuiRenderer.RenderWithValueDispatcher(shallowNode, controlDispatcher)
                    : WpfGuiRenderer.Render(shallowNode);

        var bounds = plan.Bounds;
        visual.Width = bounds.Width;
        visual.Height = bounds.Height;

        var extent = contentExtents[plan];

        var content = new Canvas
        {
            Width = plan.Overflow == GuiLayoutOverflow.Scroll ? extent.Width : bounds.Width,
            Height = plan.Overflow == GuiLayoutOverflow.Scroll ? extent.Height : bounds.Height,
            ClipToBounds = plan.Overflow == GuiLayoutOverflow.Clip
        };

        Canvas.SetLeft(visual, 0);
        Canvas.SetTop(visual, 0);
        content.Children.Add(visual);

        for (var i = 0; i < plan.Children.Count; i++)
        {
            var childPlan = plan.Children[i];
            var renderedChild = BuildNode(node.Children[i], childPlan, commandDispatcher, controlDispatcher, contentExtents);
            Canvas.SetLeft(renderedChild, childPlan.Bounds.X - bounds.X);
            Canvas.SetTop(renderedChild, childPlan.Bounds.Y - bounds.Y);
            content.Children.Add(renderedChild);
        }

        return plan.Overflow switch
        {
            GuiLayoutOverflow.Visible or GuiLayoutOverflow.Clip => content,
            GuiLayoutOverflow.Scroll => new ScrollViewer
            {
                Width = bounds.Width,
                Height = bounds.Height,
                Content = content,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                CanContentScroll = false
            },
            GuiLayoutOverflow.Collapse => throw new NotSupportedException(
                $"WPF cannot safely collapse semantic GUI content in node '{node.Id}' without an explicit non-essential-content contract."),
            _ => throw new ArgumentOutOfRangeException(nameof(plan), "Unknown GUI layout overflow policy.")
        };
    }

    private static IReadOnlyDictionary<GuiLayoutPlanNode, (double Width, double Height)> CalculateContentExtents(
        GuiLayoutPlanNode root)
    {
        var extents = new Dictionary<GuiLayoutPlanNode, (double Width, double Height)>();
        var pending = new Stack<(GuiLayoutPlanNode Node, bool Expanded)>();
        pending.Push((root, false));

        while (pending.Count > 0)
        {
            var (node, expanded) = pending.Pop();
            if (!expanded)
            {
                pending.Push((node, true));
                for (var i = node.Children.Count - 1; i >= 0; i--)
                    pending.Push((node.Children[i], false));
                continue;
            }

            var width = Math.Max(node.Bounds.Width, node.ContentWidth);
            var height = Math.Max(node.Bounds.Height, node.ContentHeight);
            foreach (var child in node.Children)
            {
                // Visible descendants contribute their full recursively manifested extent.
                // Scroll and clip children contain overflow within their assigned bounds.
                var childExtent = child.Overflow == GuiLayoutOverflow.Visible
                    ? extents[child]
                    : (child.Bounds.Width, child.Bounds.Height);
                var childX = child.Bounds.X - node.Bounds.X;
                var childY = child.Bounds.Y - node.Bounds.Y;
                width = Math.Max(width, childX + childExtent.Width);
                height = Math.Max(height, childY + childExtent.Height);
            }

            extents.Add(node, (width, height));
        }

        return extents;
    }

    private static void ValidateTreeAndPlan(GuiNode root, GuiLayoutPlanNode plan)
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);
        ValidateNode(root, plan, ids, depth: 0);
    }

    private static void ValidateNode(
        GuiNode node,
        GuiLayoutPlanNode plan,
        HashSet<string> ids,
        int depth)
    {
        if (depth > MaximumTreeDepth)
            throw new InvalidOperationException(
                $"GUI tree exceeds the WPF layout renderer's maximum depth ({MaximumTreeDepth}).");
        if (!ids.Add(node.Id))
            throw new ArgumentException(
                $"GUI node id '{node.Id}' is duplicated. Node ids must be unique within a rendered tree.",
                nameof(node));
        if (!string.Equals(node.Id, plan.NodeId, StringComparison.Ordinal))
            throw new ArgumentException(
                $"Layout plan node '{plan.NodeId}' does not match GUI node '{node.Id}'.", nameof(plan));
        if (node.Children.Count != plan.Children.Count)
            throw new ArgumentException(
                $"Layout plan child count does not match GUI node '{node.Id}'.", nameof(plan));

        for (var i = 0; i < node.Children.Count; i++)
            ValidateNode(node.Children[i], plan.Children[i], ids, depth + 1);
    }
}
