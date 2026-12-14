using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.RenderTree;
using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Blazor.Tests;

public sealed class BlazorGuiLayoutRendererTests
{
    [Fact]
    public void Renderer_applies_planned_bounds_and_preserves_semantic_identity()
    {
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Horizontal,
                alignment: GuiLayoutAlignment.Start, wrap: GuiLayoutWrap.Wrap, spacing: 4))
            .Child("Panel", "first", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 20))))
            .Child("Panel", "second", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 20))))
            .Child("Panel", "third", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 20))))
            .Build();
        var plan = GuiLayoutPlanner.Create(root, new GuiViewportMetrics("narrow", "reader", 130, 30));
        var builder = new RenderTreeBuilder();

        BlazorGuiLayoutRenderer.Render(root, plan)(builder);

        var frames = builder.GetFrames().Array;
        Assert.Contains(frames, frame => frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "id" && Equals(frame.AttributeValue, "root"));
        Assert.Contains(frames, frame => frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "id" && Equals(frame.AttributeValue, "third"));
        Assert.Contains(frames, frame => frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "style"
            && frame.AttributeValue?.ToString()?.Contains("position:relative;width:130px;height:30px", StringComparison.Ordinal) == true);
        Assert.Contains(frames, frame => frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "style"
            && frame.AttributeValue?.ToString()?.Contains("left:0px;top:24px;width:60px;height:20px", StringComparison.Ordinal) == true);
    }

    [Fact]
    public void Renderer_uses_parent_local_coordinates_for_nested_plans()
    {
        var child = GuiBuilder.Create("Panel", "child")
            .WithLayout(new GuiLayoutIntent(height: new GuiLayoutAxis(preferred: 100),
                direction: GuiLayoutDirection.Vertical, alignment: GuiLayoutAlignment.Stretch))
            .Child("Text", "label", item => item.WithLayout(new GuiLayoutIntent(
                height: new GuiLayoutAxis(preferred: 12))))
            .Build();
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Vertical,
                alignment: GuiLayoutAlignment.Stretch))
            .Child(child)
            .Build();
        var plan = GuiLayoutPlanner.Create(root, new GuiViewportMetrics("viewport", "reader", 200, 100));
        var builder = new RenderTreeBuilder();

        BlazorGuiLayoutRenderer.Render(root, plan)(builder);

        Assert.Contains(builder.GetFrames().Array, frame => frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "style"
            && frame.AttributeValue?.ToString()?.Contains("left:0px;top:0px;width:200px;height:12px", StringComparison.Ordinal) == true);
    }

    [Fact]
    public void Renderer_applies_planned_geometry_to_typed_controls()
    {
        var field = new GuiNode("TextInput", "search", text: "Search",
            control: new TextInputDefinition("", "search.change"),
            layout: new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 120),
                height: new GuiLayoutAxis(preferred: 24)));
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Vertical,
                alignment: GuiLayoutAlignment.Stretch))
            .Child(field)
            .Build();
        var plan = GuiLayoutPlanner.Create(root, new GuiViewportMetrics("form", "reader", 200, 100));
        var builder = new RenderTreeBuilder();

        BlazorGuiLayoutRenderer.Render(root, plan)(builder);

        var frames = builder.GetFrames().Array;
        Assert.Contains(frames, frame => frame.FrameType == RenderTreeFrameType.Element
            && frame.ElementName == "input");
        Assert.Contains(frames, frame => frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "style"
            && frame.AttributeValue?.ToString()?.Contains("left:0px;top:0px;width:200px;height:24px", StringComparison.Ordinal) == true);
    }

    [Fact]
    public void Renderer_maps_scroll_and_clip_but_rejects_implicit_collapse()
    {
        var scroll = GuiBuilder.Create("Panel", "scroll")
            .WithLayout(new GuiLayoutIntent(overflow: GuiLayoutOverflow.Scroll))
            .Build();
        var scrollPlan = GuiLayoutPlanner.Create(scroll, new GuiViewportMetrics("scroll", "reader", 100, 80));
        var scrollBuilder = new RenderTreeBuilder();

        BlazorGuiLayoutRenderer.Render(scroll, scrollPlan)(scrollBuilder);

        Assert.Contains(scrollBuilder.GetFrames().Array, frame => frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "style"
            && frame.AttributeValue?.ToString()?.Contains("overflow:auto", StringComparison.Ordinal) == true);

        var collapse = GuiBuilder.Create("Panel", "collapse")
            .WithLayout(new GuiLayoutIntent(overflow: GuiLayoutOverflow.Collapse))
            .Build();
        var collapsePlan = GuiLayoutPlanner.Create(collapse, new GuiViewportMetrics("collapse", "reader", 100, 80));
        Assert.Throws<NotSupportedException>(() => BlazorGuiLayoutRenderer.Render(collapse, collapsePlan));
    }

    [Fact]
    public void Renderer_keeps_host_owned_viewport_delegation_inside_the_layout_plan()
    {
        var viewport = new GuiNode("Viewport", "scene", text: "Live scene");
        var plan = GuiLayoutPlanner.Create(viewport,
            new GuiViewportMetrics("scene-viewport", "observer", 320, 180));
        var builder = new RenderTreeBuilder();
        GuiNode? delegated = null;

        BlazorGuiLayoutRenderer.Render(viewport, plan, node =>
        {
            delegated = node;
            return surface => surface.AddContent(0, "host-owned scene");
        })(builder);

        var frames = builder.GetFrames().Array;
        Assert.Equal("scene", delegated?.Id);
        Assert.Contains(frames, frame => frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "data-gui-viewport"
            && Equals(frame.AttributeValue, "true"));
        Assert.Contains(frames, frame => frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "style"
            && frame.AttributeValue?.ToString()?.Contains("width:320px;height:180px", StringComparison.Ordinal) == true);
        Assert.Contains(frames, frame => frame.FrameType == RenderTreeFrameType.Text
            && frame.TextContent == "host-owned scene");
    }

    [Fact]
    public void Renderer_rejects_a_plan_from_a_different_tree()
    {
        var first = GuiBuilder.Create("Panel", "first").Build();
        var second = GuiBuilder.Create("Panel", "second").Build();
        var plan = GuiLayoutPlanner.Create(first, new GuiViewportMetrics("viewport", "reader", 100, 80));

        Assert.Throws<ArgumentException>(() => BlazorGuiLayoutRenderer.Render(second, plan));
    }
}
