using System.Threading;
using System.Windows;
using System.Windows.Controls;
using TheSingularityWorkshop.Workshop.Gui;
using TheSingularityWorkshop.GUI.WPF;

namespace TheSingularityWorkshop.GUI.WPF.Tests;

public sealed class WpfGuiLayoutRendererTests
{
    [Fact]
    public void Renderer_preserves_plan_geometry_identity_and_child_order()
    {
        RunOnSta(() =>
        {
            var root = GuiBuilder.Create("Panel", "root")
                .WithLayout(new GuiLayoutIntent(
                    direction: GuiLayoutDirection.Horizontal,
                    alignment: GuiLayoutAlignment.Start,
                    spacing: 8))
                .Child("Button", "first", child => child
                    .Text("First")
                    .WithLayout(new GuiLayoutIntent(
                        width: new GuiLayoutAxis(preferred: 40),
                        height: new GuiLayoutAxis(preferred: 20))))
                .Child("Text", "second", child => child
                    .Text("Second")
                    .WithLayout(new GuiLayoutIntent(
                        width: new GuiLayoutAxis(preferred: 30),
                        height: new GuiLayoutAxis(preferred: 16))))
                .Build();
            var plan = GuiLayoutPlanner.Create(root,
                new GuiViewportMetrics("main", "observer", 120, 60));

            var rendered = Assert.IsType<Canvas>(WpfGuiLayoutRenderer.Render(root, plan));
            Assert.Equal(3, rendered.Children.Count);
            var first = Assert.IsType<Canvas>(rendered.Children[1]);
            var second = Assert.IsType<Canvas>(rendered.Children[2]);
            Assert.Equal("first", WpfGuiIdentity.GetNodeId(Assert.IsType<Button>(first.Children[0])));
            Assert.Equal("second", WpfGuiIdentity.GetNodeId(Assert.IsType<TextBlock>(second.Children[0])));
            Assert.Equal(0, Canvas.GetLeft(first));
            Assert.Equal(48, Canvas.GetLeft(second));
            Assert.Equal(40, first.Width);
            Assert.Equal(30, second.Width);
        });
    }

    [Fact]
    public void Renderer_uses_scroll_viewer_for_scroll_overflow()
    {
        RunOnSta(() =>
        {
            var root = GuiBuilder.Create("Panel", "root")
                .WithLayout(new GuiLayoutIntent(
                    direction: GuiLayoutDirection.Horizontal,
                    alignment: GuiLayoutAlignment.Start,
                    overflow: GuiLayoutOverflow.Scroll))
                .Child("Panel", "wide", child => child.WithLayout(new GuiLayoutIntent(
                    width: new GuiLayoutAxis(minimum: 120, preferred: 120),
                    height: new GuiLayoutAxis(preferred: 20))))
                .Build();
            var plan = GuiLayoutPlanner.Create(root,
                new GuiViewportMetrics("narrow", "observer", 80, 40));

            var rendered = Assert.IsType<ScrollViewer>(WpfGuiLayoutRenderer.Render(root, plan));
            var content = Assert.IsType<Canvas>(rendered.Content);
            Assert.Equal(120, content.Width);
            Assert.Equal(80, rendered.Width);
            Assert.Equal(ScrollBarVisibility.Auto, rendered.HorizontalScrollBarVisibility);
        });
    }

    [Fact]
    public void Renderer_includes_nested_visible_overflow_in_ancestor_scroll_extent()
    {
        RunOnSta(() =>
        {
            var root = GuiBuilder.Create("Panel", "root")
                .WithLayout(new GuiLayoutIntent(
                    direction: GuiLayoutDirection.Horizontal,
                    alignment: GuiLayoutAlignment.Start,
                    overflow: GuiLayoutOverflow.Scroll))
                .Child("Panel", "nested", child => child
                    .WithLayout(new GuiLayoutIntent(
                        width: new GuiLayoutAxis(minimum: 60, preferred: 60),
                        height: new GuiLayoutAxis(preferred: 20),
                        direction: GuiLayoutDirection.Horizontal,
                        alignment: GuiLayoutAlignment.Start,
                        overflow: GuiLayoutOverflow.Visible))
                    .Child("Text", "wide-content", text => text
                        .Text("Wide")
                        .WithLayout(new GuiLayoutIntent(
                            width: new GuiLayoutAxis(minimum: 120, preferred: 120),
                            height: new GuiLayoutAxis(preferred: 16)))))
                .Build();
            var plan = GuiLayoutPlanner.Create(root,
                new GuiViewportMetrics("narrow", "observer", 80, 40));

            var rendered = Assert.IsType<ScrollViewer>(WpfGuiLayoutRenderer.Render(root, plan));
            var content = Assert.IsType<Canvas>(rendered.Content);
            Assert.Equal(120, content.Width);
        });
    }

    [Fact]
    public void Renderer_clips_only_when_clip_overflow_is_declared()
    {
        RunOnSta(() =>
        {
            var root = GuiBuilder.Create("Panel", "root")
                .WithLayout(new GuiLayoutIntent(overflow: GuiLayoutOverflow.Clip))
                .Child("Text", "content", child => child.Text("Content"))
                .Build();
            var plan = GuiLayoutPlanner.Create(root,
                new GuiViewportMetrics("viewport", "observer", 100, 50));

            var rendered = Assert.IsType<Canvas>(WpfGuiLayoutRenderer.Render(root, plan));
            Assert.True(rendered.ClipToBounds);
        });
    }

    [Fact]
    public void Renderer_rejects_collapse_without_an_explicit_nonessential_content_contract()
    {
        RunOnSta(() =>
        {
            var root = GuiBuilder.Create("Panel", "root")
                .WithLayout(new GuiLayoutIntent(overflow: GuiLayoutOverflow.Collapse))
                .Build();
            var plan = GuiLayoutPlanner.Create(root,
                new GuiViewportMetrics("viewport", "observer", 100, 50));

            Assert.Throws<NotSupportedException>(() => WpfGuiLayoutRenderer.Render(root, plan));
        });
    }

    [Fact]
    public void Renderer_rejects_a_plan_for_a_different_semantic_tree()
    {
        RunOnSta(() =>
        {
            var planned = new GuiNode("Panel", "planned");
            var different = new GuiNode("Panel", "different");
            var plan = GuiLayoutPlanner.Create(planned,
                new GuiViewportMetrics("viewport", "observer", 100, 50));

            Assert.Throws<ArgumentException>(() => WpfGuiLayoutRenderer.Render(different, plan));
        });
    }

    [Fact]
    public void Renderer_preserves_host_command_and_typed_value_dispatch_after_layout_manifestation()
    {
        RunOnSta(() =>
        {
            string? activationCommand = null;
            string? changedCommand = null;
            string? changedValue = null;
            var root = GuiBuilder.Create("Panel", "root")
                .WithLayout(new GuiLayoutIntent(
                    direction: GuiLayoutDirection.Vertical,
                    alignment: GuiLayoutAlignment.Start,
                    spacing: 8))
                .Child("Button", "publish", child => child
                    .Text("Publish")
                    .WithOnClick("story.publish")
                    .WithLayout(new GuiLayoutIntent(
                        width: new GuiLayoutAxis(preferred: 100),
                        height: new GuiLayoutAxis(preferred: 32))))
                .Child("TextInput", "title", child => child
                    .WithControl(new TextInputDefinition("Untitled", "story.title.changed"))
                    .WithLayout(new GuiLayoutIntent(
                        width: new GuiLayoutAxis(preferred: 160),
                        height: new GuiLayoutAxis(preferred: 28))))
                .Build();
            var plan = GuiLayoutPlanner.Create(root,
                new GuiViewportMetrics("authoring", "observer", 240, 100));

            var rendered = Assert.IsType<Canvas>(WpfGuiLayoutRenderer.Render(
                root,
                plan,
                command => activationCommand = command,
                (command, value) =>
                {
                    changedCommand = command;
                    changedValue = value;
                }));
            var publishHost = Assert.IsType<Canvas>(rendered.Children[1]);
            var titleHost = Assert.IsType<Canvas>(rendered.Children[2]);
            var publish = Assert.IsType<Button>(publishHost.Children[0]);
            var title = Assert.IsType<TextBox>(titleHost.Children[0]);

            title.Text = "The First Chapter";
            publish.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

            Assert.Equal("story.title.changed", changedCommand);
            Assert.Equal("The First Chapter", changedValue);
            Assert.Equal("story.publish", activationCommand);
        });
    }

    [Fact]
    public void Renderer_propagates_visible_overflow_through_multiple_nested_levels()
    {
        RunOnSta(() =>
        {
            var root = GuiBuilder.Create("Panel", "root")
                .WithLayout(new GuiLayoutIntent(
                    direction: GuiLayoutDirection.Horizontal,
                    alignment: GuiLayoutAlignment.Start,
                    overflow: GuiLayoutOverflow.Scroll))
                .Child("Panel", "first-level", child => child
                    .WithLayout(new GuiLayoutIntent(
                        width: new GuiLayoutAxis(minimum: 60, preferred: 60),
                        height: new GuiLayoutAxis(preferred: 20),
                        direction: GuiLayoutDirection.Horizontal,
                        alignment: GuiLayoutAlignment.Start,
                        overflow: GuiLayoutOverflow.Visible))
                    .Child("Panel", "second-level", nested => nested
                        .WithLayout(new GuiLayoutIntent(
                            width: new GuiLayoutAxis(minimum: 40, preferred: 40),
                            height: new GuiLayoutAxis(preferred: 16),
                            direction: GuiLayoutDirection.Horizontal,
                            alignment: GuiLayoutAlignment.Start,
                            overflow: GuiLayoutOverflow.Visible))
                        .Child("Text", "deep-content", text => text
                            .Text("Deep content")
                            .WithLayout(new GuiLayoutIntent(
                                width: new GuiLayoutAxis(minimum: 180, preferred: 180),
                                height: new GuiLayoutAxis(preferred: 12))))))
                .Build();
            var plan = GuiLayoutPlanner.Create(root,
                new GuiViewportMetrics("narrow", "observer", 80, 40));

            var rendered = Assert.IsType<ScrollViewer>(WpfGuiLayoutRenderer.Render(root, plan));
            var content = Assert.IsType<Canvas>(rendered.Content);
            Assert.Equal(180, content.Width);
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

        if (failure is not null)
            throw new Xunit.Sdk.XunitException($"STA test action failed: {failure}");
    }
}
