using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>Manifests a renderer-neutral layout plan as positioned Blazor elements.</summary>
/// <remarks>
/// This adapter applies an already-created plan as CSS-pixel geometry. It does not itself
/// observe resize, measure text, or infer safe-area insets. Use <see cref="GuiAdaptiveLayoutView"/>
/// when the Blazor host should own the ResizeObserver-to-Core-planner lifecycle.
/// </remarks>
public static class BlazorGuiLayoutRenderer
{
    /// <summary>Renders a semantic tree using the supplied plan, preserving node identity and child order.</summary>
    public static RenderFragment Render(GuiNode root, GuiLayoutPlan plan)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(plan);
        return BlazorGuiRenderer.Render(CreateProjectedTree(root, plan));
    }

    /// <summary>Renders a planned tree while delegating semantic Viewport nodes to a host-owned surface.</summary>
    public static RenderFragment Render(
        GuiNode root,
        GuiLayoutPlan plan,
        Func<GuiNode, RenderFragment?> hostedSurfaceRenderer)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(hostedSurfaceRenderer);
        return BlazorGuiRenderer.RenderWithHostedSurface(
            CreateProjectedTree(root, plan), hostedSurfaceRenderer);
    }

    private static GuiNode CreateProjectedTree(GuiNode root, GuiLayoutPlan plan)
    {
        ValidatePlan(root, plan.Root);
        return Apply(root, plan.Root, parentX: 0d, parentY: 0d, isRoot: true);
    }

    private static void ValidatePlan(GuiNode node, GuiLayoutPlanNode plan)
    {
        if (!string.Equals(node.Id, plan.NodeId, StringComparison.Ordinal))
            throw new ArgumentException(
                $"Layout plan node '{plan.NodeId}' does not match GUI node '{node.Id}'.", nameof(plan));
        if (node.Children.Count != plan.Children.Count)
            throw new ArgumentException(
                $"Layout plan child count does not match GUI node '{node.Id}'.", nameof(plan));

        for (var i = 0; i < node.Children.Count; i++)
            ValidatePlan(node.Children[i], plan.Children[i]);
    }

    private static GuiNode Apply(
        GuiNode node,
        GuiLayoutPlanNode plan,
        double parentX,
        double parentY,
        bool isRoot)
    {
        var overflow = plan.Overflow switch
        {
            GuiLayoutOverflow.Visible => "visible",
            GuiLayoutOverflow.Scroll => "auto",
            GuiLayoutOverflow.Clip => "hidden",
            GuiLayoutOverflow.Collapse => throw new NotSupportedException(
                $"Blazor cannot safely collapse semantic GUI content in node '{node.Id}' without an explicit non-essential-content contract."),
            _ => throw new ArgumentOutOfRangeException(nameof(plan), "Unknown GUI layout overflow policy.")
        };

        var bounds = plan.Bounds;
        var x = isRoot ? 0d : bounds.X - parentX;
        var y = isRoot ? 0d : bounds.Y - parentY;
        var generatedStyle = isRoot
            ? $"position:relative;width:{Css(bounds.Width)}px;height:{Css(bounds.Height)}px;box-sizing:border-box;overflow:{overflow};"
            : $"position:absolute;left:{Css(x)}px;top:{Css(y)}px;width:{Css(bounds.Width)}px;height:{Css(bounds.Height)}px;box-sizing:border-box;overflow:{overflow};";

        var properties = new Dictionary<string, string>(StringComparer.Ordinal);
        string? existingStyle = null;
        foreach (var property in node.Properties)
        {
            if (string.Equals(property.Key, "style", StringComparison.OrdinalIgnoreCase))
            {
                existingStyle = property.Value;
                continue;
            }
            properties[property.Key] = property.Value;
        }

        properties["style"] = string.IsNullOrWhiteSpace(existingStyle)
            ? generatedStyle
            : existingStyle.TrimEnd(';') + ";" + generatedStyle;

        var children = new List<GuiNode>(node.Children.Count);
        for (var i = 0; i < node.Children.Count; i++)
            children.Add(Apply(node.Children[i], plan.Children[i], bounds.X, bounds.Y, isRoot: false));

        return new GuiNode(node.Kind, node.Id, node.Text, node.Source, properties,
            children, node.Control, node.Layout);
    }

    private static string Css(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);
}
