using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Core.Tests;

public sealed class GuiObserverStateTests
{
    [Fact]
    public void Perspective_observer_preserves_semantic_scene_and_pose()
    {
        var position = new GuiSpatialPoint("world", 0, 2, 8);
        var observer = new GuiObserverState(
            "overview", "soldier-field", position, GuiOrientation.Identity,
            GuiProjectionKind.Perspective, 0.1, 1000, verticalFieldOfViewDegrees: 60);

        Assert.Equal("overview", observer.ObserverId);
        Assert.Equal("soldier-field", observer.SceneId);
        Assert.Equal(position, observer.Position);
        Assert.Equal(GuiProjectionKind.Perspective, observer.Projection);
        Assert.Equal(60, observer.VerticalFieldOfViewDegrees);
        Assert.Null(observer.OrthographicHeight);
    }

    [Fact]
    public void Multiple_observers_can_share_a_scene_without_sharing_camera_state()
    {
        var overview = new GuiObserverState(
            "overview", "soldier-field",
            new GuiSpatialPoint("world", 0, 2, 8), GuiOrientation.Identity,
            GuiProjectionKind.Perspective, 0.1, 1000, verticalFieldOfViewDegrees: 60);
        var closeup = new GuiObserverState(
            "closeup", "soldier-field",
            new GuiSpatialPoint("world", 0.5, 1.8, 2), GuiOrientation.Identity,
            GuiProjectionKind.Perspective, 0.05, 100, verticalFieldOfViewDegrees: 35);

        Assert.Equal(overview.SceneId, closeup.SceneId);
        Assert.NotEqual(overview.ObserverId, closeup.ObserverId);
        Assert.NotEqual(overview.Position, closeup.Position);
        Assert.NotEqual(overview.VerticalFieldOfViewDegrees, closeup.VerticalFieldOfViewDegrees);
    }

    [Fact]
    public void Orthographic_observer_requires_orthographic_height()
    {
        var observer = new GuiObserverState(
            "diagnostic", "soldier-field",
            new GuiSpatialPoint("world", 0, 0, 10), GuiOrientation.Identity,
            GuiProjectionKind.Orthographic, 0.1, 100, orthographicHeight: 12);

        Assert.Equal(12, observer.OrthographicHeight);
        Assert.Null(observer.VerticalFieldOfViewDegrees);
    }

    [Fact]
    public void Observer_rejects_invalid_projection_parameters()
    {
        var position = new GuiSpatialPoint("world", 0, 0, 10);

        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiObserverState(
            "camera", "scene", position, GuiOrientation.Identity,
            GuiProjectionKind.Perspective, 0.1, 100, verticalFieldOfViewDegrees: 180));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiObserverState(
            "camera", "scene", position, GuiOrientation.Identity,
            GuiProjectionKind.Perspective, 0.1, 100));
        Assert.Throws<ArgumentException>(() => new GuiObserverState(
            "camera", "scene", position, GuiOrientation.Identity,
            GuiProjectionKind.Perspective, 0.1, 100,
            verticalFieldOfViewDegrees: 60, orthographicHeight: 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiObserverState(
            "camera", "scene", position, GuiOrientation.Identity,
            GuiProjectionKind.Orthographic, 0.1, 100));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiObserverState(
            "camera", "scene", position, GuiOrientation.Identity,
            GuiProjectionKind.Perspective, 0, 100, verticalFieldOfViewDegrees: 60));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiObserverState(
            "camera", "scene", position, GuiOrientation.Identity,
            GuiProjectionKind.Perspective, 0.1, 0.1, verticalFieldOfViewDegrees: 60));
    }

    [Fact]
    public void Orientation_requires_a_finite_unit_quaternion()
    {
        Assert.Throws<ArgumentException>(() => new GuiObserverState(
            "camera", "scene", default, GuiOrientation.Identity,
            GuiProjectionKind.Perspective, 0.1, 100, verticalFieldOfViewDegrees: 60));
        Assert.Throws<ArgumentException>(() => new GuiObserverState(
            "camera", "scene", new GuiSpatialPoint("world", 0, 0, 1), default,
            GuiProjectionKind.Perspective, 0.1, 100, verticalFieldOfViewDegrees: 60));
        Assert.Equal(new GuiOrientation(0, 0, 0, 1), GuiOrientation.Identity);
        Assert.Throws<ArgumentException>(() => new GuiOrientation(0, 0, 0, 0));
        Assert.Throws<ArgumentException>(() => new GuiOrientation(0, 0, 0, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiOrientation(double.NaN, 0, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiOrientation(0, double.NaN, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiOrientation(0, 0, double.NaN, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiOrientation(0, 0, 0, double.NaN));
        Assert.False(default(GuiOrientation).IsValid);
    }
}
