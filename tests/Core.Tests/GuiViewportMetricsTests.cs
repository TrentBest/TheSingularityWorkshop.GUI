using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Core.Tests;

public sealed class GuiViewportMetricsTests
{
    [Fact]
    public void Metrics_preserve_viewport_and_observer_identity_and_derive_aspect_ratio()
    {
        var metrics = new GuiViewportMetrics("main-view", "overview", 1600, 900);

        Assert.Equal("main-view", metrics.ViewportId);
        Assert.Equal("overview", metrics.ObserverId);
        Assert.Equal(1600, metrics.Width);
        Assert.Equal(900, metrics.Height);
        Assert.Equal(16d / 9d, metrics.AspectRatio, precision: 12);
    }

    [Fact]
    public void Multiple_viewports_can_present_the_same_observer_at_different_sizes()
    {
        var overview = new GuiViewportMetrics("overview-panel", "overview", 1280, 720);
        var compact = new GuiViewportMetrics("compact-panel", "overview", 400, 400);

        Assert.Equal(overview.ObserverId, compact.ObserverId);
        Assert.NotEqual(overview.ViewportId, compact.ViewportId);
        Assert.NotEqual(overview.AspectRatio, compact.AspectRatio);
    }

    [Fact]
    public void Metrics_reject_missing_identity_and_non_positive_or_non_finite_dimensions()
    {
        Assert.Throws<ArgumentException>(() => new GuiViewportMetrics("", "observer", 100, 100));
        Assert.Throws<ArgumentException>(() => new GuiViewportMetrics("viewport", " ", 100, 100));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiViewportMetrics("viewport", "observer", 0, 100));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiViewportMetrics("viewport", "observer", 100, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiViewportMetrics("viewport", "observer", double.NaN, 100));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiViewportMetrics("viewport", "observer", 100, double.PositiveInfinity));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiViewportMetrics("viewport", "observer", double.MaxValue, double.Epsilon));
    }
}
