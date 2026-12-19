using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Core.Tests;

public sealed class GuiAccessibilitySemanticsTests
{
    [Fact]
    public void Accessibility_semantics_validate_focus_and_hidden_state()
    {
        Assert.Throws<ArgumentException>(() => new GuiAccessibilitySemantics(isHidden: true, isFocusable: true));
        Assert.Throws<ArgumentException>(() => new GuiAccessibilitySemantics(tabIndex: 0));
        Assert.Throws<ArgumentException>(() => new GuiAccessibilitySemantics(accessibleName: " "));
        var semantics = new GuiAccessibilitySemantics("Save", "Saves the current project", "button", isFocusable: true, tabIndex: 2);
        Assert.Equal("Save", semantics.AccessibleName);
        Assert.Equal(2, semantics.TabIndex);
    }

    [Fact]
    public void Builder_preserves_typed_accessibility_semantics_in_immutable_tree_and_child_clone()
    {
        var semantics = new GuiAccessibilitySemantics("Run simulation", "Starts the selected simulation", "button", isFocusable: true);
        var child = GuiBuilder.Create("Button", "run").Text("Run").WithAccessibility(semantics).Build();
        var root = GuiBuilder.Create("Panel", "root").Child(child).Build();

        Assert.Same(semantics, root.Find("run").Accessibility);
        Assert.Same(semantics, GuiBuilder.Create("Panel", "copy").Child(root).Build().Find("run").Accessibility);
    }
}
