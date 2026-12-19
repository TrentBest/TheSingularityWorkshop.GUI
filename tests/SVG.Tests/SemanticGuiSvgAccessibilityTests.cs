using System.Xml.Linq;
using Xunit;
using TheSingularityWorkshop.Workshop.Gui;
using TheSingularityWorkshop.GUI.SVG;

namespace TheSingularityWorkshop.GUI.SVG.Tests;

public sealed class SemanticGuiSvgAccessibilityTests
{
    [Fact]
    public void Renderer_serializes_accessibility_name_description_role_and_tab_order()
    {
        var node = new GuiNode("Button", "save", "Save",
            accessibility: new GuiAccessibilitySemantics(
                "Save project", "Writes the current project", "button", isFocusable: true, tabIndex: 2));
        var document = XDocument.Parse(new SemanticGuiSvgRenderer().Render(node));
        XNamespace ns = "http://www.w3.org/2000/svg";
        var group = document.Descendants(ns + "g").First(element =>
            (string?)element.Attribute("aria-label") == "Save project");

        Assert.Equal("button", (string?)group.Attribute("role"));
        Assert.Equal("Writes the current project", (string?)group.Attribute("aria-description"));
        Assert.Equal("2", (string?)group.Attribute("tabindex"));
        Assert.Equal("true", (string?)group.Attribute("focusable"));
    }

    [Fact]
    public void Renderer_omits_semantically_hidden_nodes()
    {
        var root = new GuiNode("Panel", "root", children: new[]
        {
            new GuiNode("Text", "secret", "Secret", accessibility:
                new GuiAccessibilitySemantics(isHidden: true, isFocusable: false))
        });
        var svg = new SemanticGuiSvgRenderer().Render(root);
        Assert.DoesNotContain("Secret", svg);
    }
}
