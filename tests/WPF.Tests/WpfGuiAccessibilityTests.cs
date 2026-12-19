using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using TheSingularityWorkshop.Workshop.Gui;
using TheSingularityWorkshop.GUI.WPF;

namespace TheSingularityWorkshop.GUI.WPF.Tests;

public sealed class WpfGuiAccessibilityTests
{
    [Fact]
    public void Renderer_maps_accessibility_name_description_role_and_tab_order()
    {
        RunOnSta(() =>
        {
            var node = GuiBuilder.Create("Button", "save")
                .Text("Save")
                .WithAccessibility(new GuiAccessibilitySemantics(
                    "Save project", "Writes the current project", "button", isFocusable: true, tabIndex: 4))
                .Build();
            var button = Assert.IsType<Button>(WpfGuiRenderer.Render(node));

            Assert.Equal("Save project", AutomationProperties.GetName(button));
            Assert.Equal("Writes the current project", AutomationProperties.GetHelpText(button));
            Assert.Equal("button", AutomationProperties.GetLocalizedControlType(button));
            Assert.True(button.Focusable);
            Assert.True(button.IsTabStop);
            Assert.Equal(4, KeyboardNavigation.GetTabIndex(button));
        });
    }

    [Fact]
    public void Renderer_collapses_hidden_nodes_and_removes_them_from_focus()
    {
        RunOnSta(() =>
        {
            var button = Assert.IsType<Button>(WpfGuiRenderer.Render(new GuiNode(
                "Button", "hidden", "Hidden",
                accessibility: new GuiAccessibilitySemantics(isHidden: true, isFocusable: false))));
            Assert.Equal(Visibility.Collapsed, button.Visibility);
            Assert.False(button.Focusable);
            Assert.False(button.IsTabStop);
        });
    }

    private static void RunOnSta(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception exception) { failure = exception; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null) throw failure;
    }
}
