using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.RenderTree;
using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Blazor.Tests;

public sealed class BlazorGuiAccessibilityTests
{
    [Fact]
    public void Renderer_manifests_accessible_name_description_role_and_focus_order()
    {
        var node = GuiBuilder.Create("Button", "save")
            .Text("Save")
            .WithAccessibility(new GuiAccessibilitySemantics(
                "Save project", "Writes the current project to storage", "button", isFocusable: true, tabIndex: 3))
            .Build();
        var builder = new RenderTreeBuilder();
        BlazorGuiRenderer.Render(node)(builder);
        var attributes = builder.GetFrames().Array
            .Where(frame => frame.FrameType == RenderTreeFrameType.Attribute)
            .ToDictionary(frame => frame.AttributeName, frame => frame.AttributeValue?.ToString());

        Assert.Equal("Save project", attributes["aria-label"]);
        Assert.Equal("Writes the current project to storage", attributes["aria-description"]);
        Assert.Equal("button", attributes["role"]);
        Assert.Equal("3", attributes["tabindex"]);
    }

    [Fact]
    public void Renderer_hides_semantically_hidden_nodes_from_visual_and_accessibility_tree()
    {
        var node = new GuiNode("Panel", "hidden", accessibility:
            new GuiAccessibilitySemantics(isHidden: true, isFocusable: false));
        var builder = new RenderTreeBuilder();
        BlazorGuiRenderer.Render(node)(builder);
        var attributes = builder.GetFrames().Array
            .Where(frame => frame.FrameType == RenderTreeFrameType.Attribute)
            .ToArray();

        Assert.Contains(attributes, frame => frame.AttributeName == "aria-hidden" && Equals(frame.AttributeValue, "true"));
        Assert.Contains(attributes, frame => frame.AttributeName == "hidden" && Equals(frame.AttributeValue, true));
    }
}
