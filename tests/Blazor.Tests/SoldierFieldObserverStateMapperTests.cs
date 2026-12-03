using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Blazor.Tests;

public sealed class SoldierFieldObserverStateMapperTests
{
    [Fact]
    public void Maps_gui_perspective_state_to_visualize_v1_units_and_identities()
    {
        var observer = new GuiObserverState(
            "overview",
            SoldierFieldObserverStateMapper.SceneId,
            new GuiSpatialPoint(SoldierFieldObserverStateMapper.CoordinateSpaceId, 1, 2, 3),
            new GuiOrientation(0, 0.5, 0, Math.Sqrt(0.75)),
            GuiProjectionKind.Perspective,
            0.1,
            1000,
            verticalFieldOfViewDegrees: 60);
        var viewport = new GuiViewportMetrics("main", "overview", 1600, 900);

        Assert.True(SoldierFieldObserverStateMapper.TryMap(observer, viewport, out var snapshot, out var error));
        Assert.Null(error);
        Assert.NotNull(snapshot);
        Assert.Equal(1, snapshot.SchemaVersion);
        Assert.Equal("soldier-field.exoskeleton", snapshot.SceneId);
        Assert.Equal("soldier-field.world", snapshot.CoordinateSpaceId);
        Assert.Equal("overview", snapshot.ObserverId);
        Assert.Equal(new[] { 1d, 2d, 3d }, snapshot.Position);
        Assert.Equal(new[] { 0d, 0.5d, 0d, Math.Sqrt(0.75) }, snapshot.Orientation);
        Assert.Equal("perspective", snapshot.Projection.Kind);
        Assert.Equal(Math.PI / 3d, snapshot.Projection.VerticalFieldOfViewRadians, precision: 12);
        Assert.Equal(0.1, snapshot.Projection.Near);
        Assert.Equal(1000, snapshot.Projection.Far);
        Assert.Equal(1600, snapshot.Viewport.Width);
        Assert.Equal(900, snapshot.Viewport.Height);
    }

    [Fact]
    public void Rejects_a_scene_or_coordinate_space_that_requires_an_unprovided_transform()
    {
        var wrongScene = CreateObserver(sceneId: "another.scene");
        var wrongSpace = CreateObserver(coordinateSpaceId: "another.world");
        var viewport = new GuiViewportMetrics("main", "overview", 800, 600);

        Assert.False(SoldierFieldObserverStateMapper.TryMap(wrongScene, viewport, out var sceneSnapshot, out var sceneError));
        Assert.Null(sceneSnapshot);
        Assert.Contains("scene", sceneError, StringComparison.OrdinalIgnoreCase);

        Assert.False(SoldierFieldObserverStateMapper.TryMap(wrongSpace, viewport, out var spaceSnapshot, out var spaceError));
        Assert.Null(spaceSnapshot);
        Assert.Contains("coordinate", spaceError, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Rejects_orthographic_projection_until_visualize_supports_it()
    {
        var observer = new GuiObserverState(
            "overview",
            SoldierFieldObserverStateMapper.SceneId,
            new GuiSpatialPoint(SoldierFieldObserverStateMapper.CoordinateSpaceId, 0, 1, -8),
            GuiOrientation.Identity,
            GuiProjectionKind.Orthographic,
            0.1,
            1000,
            orthographicHeight: 10);
        var viewport = new GuiViewportMetrics("main", "overview", 800, 600);

        Assert.False(SoldierFieldObserverStateMapper.TryMap(observer, viewport, out var snapshot, out var error));
        Assert.Null(snapshot);
        Assert.Contains("perspective", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Rejects_mismatched_viewport_observer_identity()
    {
        var observer = CreateObserver();
        var viewport = new GuiViewportMetrics("main", "close-up", 800, 600);

        Assert.False(SoldierFieldObserverStateMapper.TryMap(observer, viewport, out var snapshot, out var error));
        Assert.Null(snapshot);
        Assert.Contains("observer", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Rejects_visualize_specific_fov_limits_after_degree_to_radian_conversion()
    {
        var observer = CreateObserver(fieldOfViewDegrees: 5);
        var viewport = new GuiViewportMetrics("main", "overview", 800, 600);

        Assert.False(SoldierFieldObserverStateMapper.TryMap(observer, viewport, out var snapshot, out var error));
        Assert.Null(snapshot);
        Assert.Contains("field of view", error, StringComparison.OrdinalIgnoreCase);
    }

    private static GuiObserverState CreateObserver(
        string sceneId = SoldierFieldObserverStateMapper.SceneId,
        string coordinateSpaceId = SoldierFieldObserverStateMapper.CoordinateSpaceId,
        double fieldOfViewDegrees = 60)
        => new(
            "overview",
            sceneId,
            new GuiSpatialPoint(coordinateSpaceId, 0, 0.95, -8),
            GuiOrientation.Identity,
            GuiProjectionKind.Perspective,
            0.1,
            1000,
            verticalFieldOfViewDegrees: fieldOfViewDegrees);
    [Fact]
    public void Capability_report_waits_for_ready_and_does_not_overstate_host_features()
    {
        var notReady = new SoldierFieldObserverCapabilities(
            1,
            SoldierFieldObserverStateMapper.SceneId,
            SoldierFieldObserverStateMapper.CoordinateSpaceId,
            "not-ready",
            new Dictionary<string, string>(),
            null,
            0,
            "WebGPU is initializing.");
        var pending = notReady.ToGuiViewportCapabilities("blazor-soldier-field", "main");

        Assert.Equal(GuiCapabilityStatus.Unknown, pending.GetStatus(GuiViewportCapability.ObserverPoseUpdates));
        Assert.Equal(GuiCapabilityStatus.Unknown, pending.GetStatus(GuiViewportCapability.PerspectiveProjection));
        Assert.Equal(GuiCapabilityStatus.Unknown, pending.GetStatus(GuiViewportCapability.OrthographicProjection));

        var ready = notReady with
        {
            Status = "ready",
            Error = null,
            Capabilities = new Dictionary<string, string>
            {
                ["observerPoseUpdate"] = "supported",
                ["perspectiveProjection"] = "supported",
                ["orthographicProjection"] = "unsupported"
            }
        };
        var report = ready.ToGuiViewportCapabilities("blazor-soldier-field", "main");

        Assert.Equal(GuiCapabilityStatus.Supported, report.GetStatus(GuiViewportCapability.ObserverPoseUpdates));
        Assert.Equal(GuiCapabilityStatus.Supported, report.GetStatus(GuiViewportCapability.PerspectiveProjection));
        Assert.Equal(GuiCapabilityStatus.Unsupported, report.GetStatus(GuiViewportCapability.OrthographicProjection));
        Assert.Equal(GuiCapabilityStatus.Unknown, report.GetStatus(GuiViewportCapability.PointerCapture));
        Assert.Equal(GuiCapabilityStatus.Unknown, report.GetStatus(GuiViewportCapability.HitTesting));
        Assert.Equal(GuiCapabilityStatus.Unknown, report.GetStatus(GuiViewportCapability.ResizeObservation));
        Assert.Equal(GuiCapabilityStatus.Unknown, report.GetStatus(GuiViewportCapability.MultipleObservers));
    }

    [Fact]
    public void Rejects_observer_ids_outside_visualize_identifier_contract()
    {
        var observer = new GuiObserverState(
            "overview/close-up",
            SoldierFieldObserverStateMapper.SceneId,
            new GuiSpatialPoint(SoldierFieldObserverStateMapper.CoordinateSpaceId, 0, 1, -8),
            GuiOrientation.Identity,
            GuiProjectionKind.Perspective,
            0.1,
            1000,
            verticalFieldOfViewDegrees: 60);
        var viewport = new GuiViewportMetrics("main", "overview/close-up", 800, 600);

        Assert.False(SoldierFieldObserverStateMapper.TryMap(observer, viewport, out var snapshot, out var error));
        Assert.Null(snapshot);
        Assert.Contains("identifier", error, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(2, "soldier-field.exoskeleton", "soldier-field.world")]
    [InlineData(1, "another.scene", "soldier-field.world")]
    [InlineData(1, "soldier-field.exoskeleton", "another.world")]
    public void Capability_report_fails_closed_on_unexpected_api_version_or_identity(
        int schemaVersion,
        string sceneId,
        string coordinateSpaceId)
    {
        var capabilities = new SoldierFieldObserverCapabilities(
            schemaVersion,
            sceneId,
            coordinateSpaceId,
            "ready",
            new Dictionary<string, string>(),
            "overview",
            1,
            null);

        var report = capabilities.ToGuiViewportCapabilities("blazor-soldier-field", "main");

        Assert.Equal(GuiCapabilityStatus.Unknown, report.GetStatus(GuiViewportCapability.ObserverPoseUpdates));
        Assert.Equal(GuiCapabilityStatus.Unknown, report.GetStatus(GuiViewportCapability.PerspectiveProjection));
    }

    [Fact]
    public void Capability_report_uses_explicit_renderer_feature_values()
    {
        var reportWithMissingFeatures = new SoldierFieldObserverCapabilities(
            1,
            SoldierFieldObserverStateMapper.SceneId,
            SoldierFieldObserverStateMapper.CoordinateSpaceId,
            "ready",
            new Dictionary<string, string>
            {
                ["observerPoseUpdate"] = "supported",
                ["perspectiveProjection"] = "unknown",
                ["orthographicProjection"] = "unsupported"
            },
            "overview",
            1,
            null).ToGuiViewportCapabilities("blazor-soldier-field", "main");

        Assert.Equal(GuiCapabilityStatus.Supported, reportWithMissingFeatures.GetStatus(GuiViewportCapability.ObserverPoseUpdates));
        Assert.Equal(GuiCapabilityStatus.Unknown, reportWithMissingFeatures.GetStatus(GuiViewportCapability.PerspectiveProjection));
        Assert.Equal(GuiCapabilityStatus.Unsupported, reportWithMissingFeatures.GetStatus(GuiViewportCapability.OrthographicProjection));
    }

}
