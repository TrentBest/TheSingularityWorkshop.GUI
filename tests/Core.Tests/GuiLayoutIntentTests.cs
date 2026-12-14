using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Core.Tests;

public sealed class GuiLayoutIntentTests
{
    [Fact]
    public void Axis_resolves_preferred_size_and_respects_available_space()
    {
        var axis = new GuiLayoutAxis(minimum: 80, preferred: 160, maximum: 240);

        Assert.Equal(160, axis.Resolve(400, 120));
        Assert.Equal(100, axis.Resolve(100, 120));
    }

    [Fact]
    public void Axis_grows_only_when_growth_is_requested()
    {
        var fixedAxis = new GuiLayoutAxis(preferred: 100);
        var flexibleAxis = new GuiLayoutAxis(preferred: 100, maximum: 240, grow: 1);

        Assert.Equal(100, fixedAxis.Resolve(200, 80));
        Assert.Equal(200, flexibleAxis.Resolve(200, 80));
        Assert.Equal(240, flexibleAxis.Resolve(400, 80));
    }

    [Fact]
    public void Axis_shrinks_under_pressure_without_crossing_minimum()
    {
        var axis = new GuiLayoutAxis(minimum: 80, preferred: 160, shrink: 1);

        Assert.Equal(120, axis.Resolve(120, 200));
        Assert.Equal(80, axis.Resolve(40, 200));

        var weighted = new GuiLayoutAxis(minimum: 40, preferred: 160, shrink: 0.5);
        Assert.Equal(140, weighted.Resolve(120, 200));
    }

    [Fact]
    public void Axis_can_preserve_intrinsic_size_when_shrink_is_disabled()
    {
        var axis = new GuiLayoutAxis(minimum: 40, shrink: 0);

        Assert.Equal(150, axis.Resolve(80, 150));
    }

    [Fact]
    public void Axis_rejects_invalid_dimensions_weights_and_ordering()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiLayoutAxis(minimum: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiLayoutAxis(preferred: double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiLayoutAxis(grow: double.PositiveInfinity));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiLayoutAxis(shrink: -0.1));
        Assert.Throws<ArgumentException>(() => new GuiLayoutAxis(minimum: 20, maximum: 10));
        Assert.Throws<ArgumentException>(() => new GuiLayoutAxis(minimum: 20, preferred: 10));
        Assert.Throws<ArgumentException>(() => new GuiLayoutAxis(preferred: 20, maximum: 10));
    }

    [Fact]
    public void Intent_preserves_container_and_overflow_semantics()
    {
        var intent = new GuiLayoutIntent(
            width: new GuiLayoutAxis(minimum: 280, preferred: 640, maximum: 1200, grow: 1),
            height: new GuiLayoutAxis(minimum: 180, shrink: 0.5),
            direction: GuiLayoutDirection.Horizontal,
            alignment: GuiLayoutAlignment.Start,
            wrap: GuiLayoutWrap.Wrap,
            overflow: GuiLayoutOverflow.Scroll,
            spacing: 12);

        Assert.Equal(280, intent.Width.Minimum);
        Assert.Equal(640, intent.Width.Preferred);
        Assert.Equal(GuiLayoutDirection.Horizontal, intent.Direction);
        Assert.Equal(GuiLayoutAlignment.Start, intent.Alignment);
        Assert.Equal(GuiLayoutWrap.Wrap, intent.Wrap);
        Assert.Equal(GuiLayoutOverflow.Scroll, intent.Overflow);
        Assert.Equal(12, intent.Spacing);
    }

    [Fact]
    public void Intent_rejects_invalid_enum_values_and_spacing()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiLayoutIntent(spacing: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiLayoutIntent(spacing: double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiLayoutIntent(direction: (GuiLayoutDirection)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiLayoutIntent(overflow: (GuiLayoutOverflow)99));
    }

    [Fact]
    public void Axis_resolution_rejects_non_finite_or_negative_available_and_intrinsic_sizes()
    {
        var axis = new GuiLayoutAxis();
        Assert.Throws<ArgumentOutOfRangeException>(() => axis.Resolve(-1, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => axis.Resolve(10, double.NaN));
    }
}
