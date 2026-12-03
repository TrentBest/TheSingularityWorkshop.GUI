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
}
