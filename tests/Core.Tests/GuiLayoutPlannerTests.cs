using System.Collections.Generic;
using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Core.Tests;

public sealed class GuiLayoutPlannerTests
{
    [Fact]
    public void Planner_places_nested_children_in_measured_logical_viewport()
    {
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Vertical, spacing: 8))
            .Child("Panel", "first", child => child
                .WithLayout(new GuiLayoutIntent(height: new GuiLayoutAxis(preferred: 20))))
            .Child("Panel", "second", child => child
                .WithLayout(new GuiLayoutIntent(height: new GuiLayoutAxis(preferred: 30))))
            .Build();

        var viewport = new GuiViewportMetrics("main", "observer", 320, 180);
        var plan = GuiLayoutPlanner.Create(root, viewport);

        Assert.Equal("main", plan.ViewportId);
        Assert.Equal(new GuiLayoutRectangle(0, 0, 320, 180), plan.Root.Bounds);
        Assert.Equal(new GuiLayoutRectangle(0, 0, 320, 20), plan.Root.Children[0].Bounds);
        Assert.Equal(new GuiLayoutRectangle(0, 28, 320, 30), plan.Root.Children[1].Bounds);
    }

    [Fact]
    public void Planner_uses_adapter_intrinsic_measurements_without_measuring_text_in_core()
    {
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Horizontal, alignment: GuiLayoutAlignment.Start))
            .Child("Text", "label")
            .Build();

        var measurements = new Dictionary<string, GuiIntrinsicSize>
        {
            ["label"] = new GuiIntrinsicSize(84, 22)
        };

        var plan = GuiLayoutPlanner.Create(root,
            new GuiViewportMetrics("viewport", "reader", 240, 100), measurements);

        Assert.Equal(new GuiLayoutRectangle(0, 0, 84, 22), plan.Root.Children[0].Bounds);
    }

    [Fact]
    public void Planner_preserves_minimum_and_reports_content_overflow_instead_of_clipping()
    {
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Horizontal,
                alignment: GuiLayoutAlignment.Start, overflow: GuiLayoutOverflow.Scroll))
            .Child("Panel", "minimum", child => child
                .WithLayout(new GuiLayoutIntent(width: new GuiLayoutAxis(minimum: 140, preferred: 140))))
            .Build();

        var plan = GuiLayoutPlanner.Create(root,
            new GuiViewportMetrics("narrow", "observer", 100, 80));

        Assert.Equal(140, plan.Root.Children[0].Bounds.Width);
        Assert.True(plan.Root.HasOverflow);
        Assert.Equal(GuiLayoutOverflow.Scroll, plan.Root.Overflow);
    }

    [Fact]
    public void Horizontal_wrap_moves_children_to_a_new_row_when_width_is_exhausted()
    {
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Horizontal,
                alignment: GuiLayoutAlignment.Start, wrap: GuiLayoutWrap.Wrap, spacing: 4))
            .Child("Panel", "one", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 20))))
            .Child("Panel", "two", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 20))))
            .Child("Panel", "three", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 20))))
            .Build();

        var plan = GuiLayoutPlanner.Create(root, new GuiViewportMetrics("narrow", "observer", 130, 30));

        Assert.Equal(new GuiLayoutRectangle(0, 0, 60, 20), plan.Root.Children[0].Bounds);
        Assert.Equal(new GuiLayoutRectangle(64, 0, 60, 20), plan.Root.Children[1].Bounds);
        Assert.Equal(new GuiLayoutRectangle(0, 24, 60, 20), plan.Root.Children[2].Bounds);
        Assert.Equal(44, plan.Root.ContentHeight);
        Assert.True(plan.Root.HasOverflow);
    }

    [Fact]
    public void Horizontal_wrap_keeps_children_on_one_row_when_wide_enough()
    {
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Horizontal,
                alignment: GuiLayoutAlignment.Start, wrap: GuiLayoutWrap.Wrap, spacing: 4))
            .Child("Panel", "one", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 20))))
            .Child("Panel", "two", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 20))))
            .Build();

        var plan = GuiLayoutPlanner.Create(root, new GuiViewportMetrics("wide", "observer", 200, 100));

        Assert.Equal(2, plan.Root.Children.Count);
        Assert.Equal(new GuiLayoutRectangle(64, 0, 60, 20), plan.Root.Children[1].Bounds);
        Assert.False(plan.Root.HasOverflow);
    }

    [Fact]
    public void Vertical_wrap_moves_children_to_a_new_column_when_height_is_exhausted()
    {
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Vertical,
                alignment: GuiLayoutAlignment.Start, wrap: GuiLayoutWrap.Wrap, spacing: 4))
            .Child("Panel", "one", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 30), height: new GuiLayoutAxis(preferred: 40))))
            .Child("Panel", "two", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 30), height: new GuiLayoutAxis(preferred: 40))))
            .Child("Panel", "three", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 30), height: new GuiLayoutAxis(preferred: 40))))
            .Build();

        var plan = GuiLayoutPlanner.Create(root, new GuiViewportMetrics("short", "observer", 30, 90));

        Assert.Equal(new GuiLayoutRectangle(0, 0, 30, 40), plan.Root.Children[0].Bounds);
        Assert.Equal(new GuiLayoutRectangle(0, 44, 30, 40), plan.Root.Children[1].Bounds);
        Assert.Equal(new GuiLayoutRectangle(34, 0, 30, 40), plan.Root.Children[2].Bounds);
        Assert.Equal(64, plan.Root.ContentWidth);
        Assert.True(plan.Root.HasOverflow);
    }

    [Fact]
    public void Horizontal_wrap_stretches_children_to_their_track_not_the_full_viewport()
    {
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Horizontal,
                wrap: GuiLayoutWrap.Wrap, spacing: 4))
            .Child("Panel", "one", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 20))))
            .Child("Panel", "two", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 20))))
            .Child("Panel", "three", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 20, grow: 1))))
            .Build();

        var plan = GuiLayoutPlanner.Create(root, new GuiViewportMetrics("portrait", "observer", 130, 50));

        Assert.Equal(20, plan.Root.Children[0].Bounds.Height);
        Assert.Equal(20, plan.Root.Children[2].Bounds.Height);
        Assert.Equal(24, plan.Root.Children[2].Bounds.Y);
        Assert.Equal(44, plan.Root.ContentHeight);
    }

    [Fact]
    public void Vertical_wrap_stretches_children_to_their_track_not_the_full_viewport()
    {
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Vertical,
                wrap: GuiLayoutWrap.Wrap, spacing: 4))
            .Child("Panel", "one", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 30), height: new GuiLayoutAxis(preferred: 40))))
            .Child("Panel", "two", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 30), height: new GuiLayoutAxis(preferred: 40))))
            .Child("Panel", "three", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 30, grow: 1), height: new GuiLayoutAxis(preferred: 40))))
            .Build();

        var plan = GuiLayoutPlanner.Create(root, new GuiViewportMetrics("wide", "observer", 70, 90));

        Assert.Equal(30, plan.Root.Children[0].Bounds.Width);
        Assert.Equal(30, plan.Root.Children[2].Bounds.Width);
        Assert.Equal(34, plan.Root.Children[2].Bounds.X);
        Assert.Equal(64, plan.Root.ContentWidth);
    }

    [Fact]
    public void Horizontal_planner_distributes_growth_by_sibling_weights()
    {
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Horizontal, alignment: GuiLayoutAlignment.Start))
            .Child("Panel", "one", child => child
                .WithLayout(new GuiLayoutIntent(width: new GuiLayoutAxis(preferred: 40, grow: 1))))
            .Child("Panel", "two", child => child
                .WithLayout(new GuiLayoutIntent(width: new GuiLayoutAxis(preferred: 60, grow: 3))))
            .Build();

        var plan = GuiLayoutPlanner.Create(root,
            new GuiViewportMetrics("wide", "observer", 200, 80));

        Assert.Equal(65, plan.Root.Children[0].Bounds.Width);
        Assert.Equal(135, plan.Root.Children[1].Bounds.Width);
        Assert.Equal(65, plan.Root.Children[1].Bounds.X);
    }

    [Fact]
    public void Horizontal_planner_shrinks_siblings_toward_their_minimums()
    {
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Horizontal, alignment: GuiLayoutAlignment.Start))
            .Child("Panel", "one", child => child
                .WithLayout(new GuiLayoutIntent(width: new GuiLayoutAxis(minimum: 50, preferred: 100))))
            .Child("Panel", "two", child => child
                .WithLayout(new GuiLayoutIntent(width: new GuiLayoutAxis(minimum: 60, preferred: 100))))
            .Build();

        var plan = GuiLayoutPlanner.Create(root,
            new GuiViewportMetrics("compact", "observer", 150, 80));

        Assert.Equal(75, plan.Root.Children[0].Bounds.Width);
        Assert.Equal(75, plan.Root.Children[1].Bounds.Width);
        Assert.Equal(75, plan.Root.Children[1].Bounds.X);
    }

    [Fact]
    public void Horizontal_planner_applies_center_cross_axis_alignment()
    {
        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Horizontal, alignment: GuiLayoutAlignment.Center))
            .Child("Panel", "content", child => child
                .WithLayout(new GuiLayoutIntent(
                    width: new GuiLayoutAxis(preferred: 40),
                    height: new GuiLayoutAxis(preferred: 20))))
            .Build();

        var plan = GuiLayoutPlanner.Create(root,
            new GuiViewportMetrics("landscape", "observer", 200, 100));

        Assert.Equal(new GuiLayoutRectangle(0, 40, 40, 20), plan.Root.Children[0].Bounds);
    }

    [Fact]
    public void Nested_horizontal_wrap_preserves_source_order_and_exact_fit_before_starting_next_row()
    {
        var wrapped = GuiBuilder.Create("Panel", "wrapped")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Horizontal,
                alignment: GuiLayoutAlignment.Start, wrap: GuiLayoutWrap.Wrap, spacing: 4))
            .Child("Panel", "one", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 10))))
            .Child("Panel", "two", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 10))))
            .Child("Panel", "three", child => child.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 60), height: new GuiLayoutAxis(preferred: 10))));

        var root = GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(direction: GuiLayoutDirection.Vertical))
            .Child(wrapped.WithLayout(new GuiLayoutIntent(
                width: new GuiLayoutAxis(preferred: 124),
                height: new GuiLayoutAxis(preferred: 40))))
            .Build();

        var plan = GuiLayoutPlanner.Create(root, new GuiViewportMetrics("nested", "observer", 124, 60));
        var nested = plan.Root.Children[0];

        Assert.Equal(new GuiLayoutRectangle(0, 0, 124, 40), nested.Bounds);
        Assert.Equal(new GuiLayoutRectangle(0, 0, 60, 10), nested.Children[0].Bounds);
        Assert.Equal(new GuiLayoutRectangle(64, 0, 60, 10), nested.Children[1].Bounds);
        Assert.Equal(new GuiLayoutRectangle(0, 14, 60, 10), nested.Children[2].Bounds);
        Assert.Equal(24, nested.ContentHeight);
        Assert.False(nested.HasOverflow);
    }
}
