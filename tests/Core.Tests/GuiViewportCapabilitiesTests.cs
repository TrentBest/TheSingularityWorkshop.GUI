using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Core.Tests;

public sealed class GuiViewportCapabilitiesTests
{
    [Fact]
    public void Report_distinguishes_supported_unsupported_and_unknown()
    {
        var report = new GuiViewportCapabilities(
            "blazor-webgpu-host",
            "soldier-field",
            supported: [GuiViewportCapability.ResizeObservation, GuiViewportCapability.KeyboardInteraction],
            unsupported: [GuiViewportCapability.PointerCapture]);

        Assert.Equal(GuiCapabilityStatus.Supported, report.GetStatus(GuiViewportCapability.ResizeObservation));
        Assert.Equal(GuiCapabilityStatus.Unsupported, report.GetStatus(GuiViewportCapability.PointerCapture));
        Assert.Equal(GuiCapabilityStatus.Unknown, report.GetStatus(GuiViewportCapability.ObserverPoseUpdates));
    }

    [Fact]
    public void Report_is_scoped_to_adapter_and_viewport()
    {
        var report = new GuiViewportCapabilities("wpf", "diagnostic-view");

        Assert.Equal("wpf", report.AdapterId);
        Assert.Equal("diagnostic-view", report.ViewportId);
        Assert.Empty(report.Supported);
        Assert.Empty(report.Unsupported);
    }

    [Fact]
    public void Report_rejects_invalid_identity_and_undefined_capabilities()
    {
        Assert.Throws<ArgumentException>(() => new GuiViewportCapabilities("", "viewport"));
        Assert.Throws<ArgumentException>(() => new GuiViewportCapabilities("adapter", " "));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiViewportCapabilities(
            "adapter", "viewport", supported: [(GuiViewportCapability)999]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiViewportCapabilities(
            "adapter", "viewport").GetStatus((GuiViewportCapability)999));
    }

    [Fact]
    public void Report_rejects_a_capability_listed_as_both_supported_and_unsupported()
    {
        Assert.Throws<ArgumentException>(() => new GuiViewportCapabilities(
            "adapter",
            "viewport",
            supported: [GuiViewportCapability.HitTesting],
            unsupported: [GuiViewportCapability.HitTesting]));
    }

    [Fact]
    public void Report_deduplicates_values_and_exposes_read_only_snapshots()
    {
        var report = new GuiViewportCapabilities(
            "adapter",
            "viewport",
            supported: [GuiViewportCapability.ResizeObservation, GuiViewportCapability.ResizeObservation]);

        Assert.Single(report.Supported);
        Assert.Equal(GuiViewportCapability.ResizeObservation, report.Supported.Single());
        Assert.IsAssignableFrom<IReadOnlyCollection<GuiViewportCapability>>(report.Supported);
    }
}
