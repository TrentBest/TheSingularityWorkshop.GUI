using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Core.Tests;

public sealed class GuiWorldSurfaceTests
{
    [Fact]
    public void World_surface_keeps_surface_content_and_coordinate_identity_distinct()
    {
        var position = new GuiSpatialPoint("workshop-world", 2, 1.5, -4);
        var surface = new GuiWorldSurface(
            "west-wall-console", "maintenance-console", position,
            GuiOrientation.Identity, width: 2.4, height: 1.2);

        Assert.Equal("west-wall-console", surface.SurfaceId);
        Assert.Equal("maintenance-console", surface.ContentRootId);
        Assert.Equal("workshop-world", surface.CoordinateSpaceId);
        Assert.Equal(position, surface.Position);
        Assert.Equal(GuiOrientation.Identity, surface.Orientation);
        Assert.Equal(2.4, surface.Width);
        Assert.Equal(1.2, surface.Height);
        Assert.Equal(2, surface.AspectRatio);
    }

    [Fact]
    public void Multiple_surfaces_can_manifest_the_same_semantic_content()
    {
        var first = new GuiWorldSurface(
            "wall-console", "shared-status-panel",
            new GuiSpatialPoint("workshop-world", 0, 2, 0),
            GuiOrientation.Identity, 2, 1);
        var second = new GuiWorldSurface(
            "desk-console", "shared-status-panel",
            new GuiSpatialPoint("workshop-world", 4, 1, 2),
            GuiOrientation.Identity, 1.5, 1);

        Assert.NotEqual(first.SurfaceId, second.SurfaceId);
        Assert.Equal(first.ContentRootId, second.ContentRootId);
        Assert.NotEqual(first.Position, second.Position);
    }

    [Fact]
    public void Surface_rejects_missing_identity_invalid_pose_and_non_positive_extent()
    {
        var position = new GuiSpatialPoint("world", 0, 0, 0);

        Assert.Throws<ArgumentException>(() => new GuiWorldSurface(
            " ", "content", position, GuiOrientation.Identity, 1, 1));
        Assert.Throws<ArgumentException>(() => new GuiWorldSurface(
            "surface", " ", position, GuiOrientation.Identity, 1, 1));
        Assert.Throws<ArgumentException>(() => new GuiWorldSurface(
            "surface", "content", default, GuiOrientation.Identity, 1, 1));
        Assert.Throws<ArgumentException>(() => new GuiWorldSurface(
            "surface", "content", position, default, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiWorldSurface(
            "surface", "content", position, GuiOrientation.Identity, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiWorldSurface(
            "surface", "content", position, GuiOrientation.Identity, 1, double.NaN));
    }

    [Fact]
    public void Surface_geometry_does_not_infer_units_or_interaction_behavior()
    {
        var meters = new GuiWorldSurface(
            "meter-panel", "panel", new GuiSpatialPoint("building-meters", 0, 1, 0),
            GuiOrientation.Identity, 1.2, 0.6);
        var feet = new GuiWorldSurface(
            "foot-panel", "panel", new GuiSpatialPoint("building-feet", 0, 3, 0),
            GuiOrientation.Identity, 4, 2);

        Assert.NotEqual(meters.CoordinateSpaceId, feet.CoordinateSpaceId);
        Assert.Equal(2, meters.AspectRatio);
        Assert.Equal(2, feet.AspectRatio);
    }
}
