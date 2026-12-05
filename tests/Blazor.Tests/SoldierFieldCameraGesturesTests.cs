using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Blazor.Tests;

public sealed class SoldierFieldCameraGesturesTests
{
    private static GuiObserverState CreateObserver()
        => new("overview", SoldierFieldObserverStateMapper.SceneId,
            new GuiSpatialPoint(SoldierFieldObserverStateMapper.CoordinateSpaceId, 0, 0.95, -8),
            GuiOrientation.Identity, GuiProjectionKind.Perspective, 0.1, 1000,
            verticalFieldOfViewDegrees: 60);

    private static GuiSpatialPoint Focus()
        => new(SoldierFieldObserverStateMapper.CoordinateSpaceId, 0, 0.95, 0);

    [Fact]
    public void Orbit_preserves_focus_distance_and_projection_while_rotating_pose()
    {
        var initial = CreateObserver();
        var result = SoldierFieldCameraGestures.Orbit(initial, Focus(), 120, -30);
        var distance = Math.Sqrt(
            Math.Pow(result.Position.X - Focus().X, 2) +
            Math.Pow(result.Position.Y - Focus().Y, 2) +
            Math.Pow(result.Position.Z - Focus().Z, 2));

        Assert.Equal(8d, distance, precision: 10);
        Assert.NotEqual(initial.Position, result.Position);
        Assert.NotEqual(initial.Orientation, result.Orientation);
        Assert.Equal(initial.ObserverId, result.ObserverId);
        Assert.Equal(initial.SceneId, result.SceneId);
        Assert.Equal(initial.VerticalFieldOfViewDegrees, result.VerticalFieldOfViewDegrees);
        Assert.Equal(initial.NearClip, result.NearClip);
        Assert.Equal(initial.FarClip, result.FarClip);
    }

    [Fact]
    public void Pan_uses_perspective_viewport_scale_and_preserves_orientation()
    {
        var initial = CreateObserver();
        var result = SoldierFieldCameraGestures.Pan(initial, Focus(), 100, 50, 900);

        Assert.NotEqual(initial.Position, result.Position);
        Assert.Equal(initial.Orientation, result.Orientation);
        Assert.Equal(initial.Position.CoordinateSpaceId, result.Position.CoordinateSpaceId);
        Assert.Equal(initial.Position.X - (2d * 8d * Math.Tan(Math.PI / 6d) / 900d) * 100d, result.Position.X, precision: 10);
        Assert.Equal(initial.Position.Y + (2d * 8d * Math.Tan(Math.PI / 6d) / 900d) * 50d, result.Position.Y, precision: 10);
    }

    [Fact]
    public void Dolly_clamps_distance_and_preserves_orientation()
    {
        var initial = CreateObserver();
        var result = SoldierFieldCameraGestures.Dolly(initial, Focus(), 0.01);
        var distance = Math.Sqrt(
            Math.Pow(result.Position.X - Focus().X, 2) +
            Math.Pow(result.Position.Y - Focus().Y, 2) +
            Math.Pow(result.Position.Z - Focus().Z, 2));

        Assert.Equal(0.25d, distance, precision: 10);
        Assert.Equal(initial.Orientation, result.Orientation);
    }

    [Fact]
    public void Gestures_reject_mismatched_focus_space_and_invalid_viewport()
    {
        var initial = CreateObserver();
        var wrongFocus = new GuiSpatialPoint("other.world", 0, 0, 0);

        Assert.Throws<ArgumentException>(() => SoldierFieldCameraGestures.Orbit(initial, wrongFocus, 1, 1));
        Assert.Throws<ArgumentException>(() => SoldierFieldCameraGestures.Dolly(initial, wrongFocus, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => SoldierFieldCameraGestures.Pan(initial, Focus(), 1, 1, 0));
    }
}
