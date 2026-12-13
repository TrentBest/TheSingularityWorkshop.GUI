using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Core.Tests;

public sealed class GuiSpatialTransformTests
{
    [Fact]
    public void Identity_transform_preserves_point_and_space()
    {
        var transform = Identity("world");
        var point = new GuiSpatialPoint("world", 2, -3, 4);

        Assert.Equal(point, transform.TransformPoint(point));
    }

    [Fact]
    public void Transform_applies_uniform_scale_then_rotation_then_destination_translation()
    {
        var halfTurn = new GuiOrientation(0, 0, 1, 0);
        var transform = new GuiSpatialTransform(
            "local", "world",
            new GuiSpatialPoint("world", 10, 20, 30),
            halfTurn,
            scale: 2);

        var result = transform.TransformPoint(new GuiSpatialPoint("local", 1, 2, 3));

        AssertPoint(result, "world", 8, 16, 36);
    }

    [Fact]
    public void Inverse_round_trips_a_point_between_named_spaces()
    {
        var transform = new GuiSpatialTransform(
            "local", "world",
            new GuiSpatialPoint("world", 7, -2, 5),
            new GuiOrientation(0, 0, Math.Sqrt(0.5), Math.Sqrt(0.5)),
            scale: 1.75);
        var original = new GuiSpatialPoint("local", -3.5, 8, 1.25);

        var restored = transform.Inverse().TransformPoint(transform.TransformPoint(original));

        AssertPoint(restored, "local", original.X, original.Y, original.Z);
    }

    [Fact]
    public void Then_composes_in_documented_first_this_then_next_order()
    {
        var localToWorld = new GuiSpatialTransform(
            "local", "world",
            new GuiSpatialPoint("world", 10, 0, 0),
            GuiOrientation.Identity,
            scale: 2);
        var worldToScreen = new GuiSpatialTransform(
            "world", "screen",
            new GuiSpatialPoint("screen", 0, 5, 0),
            new GuiOrientation(0, 0, 0, 1),
            scale: 0.5);
        var point = new GuiSpatialPoint("local", 3, 4, 0);

        var composed = localToWorld.Then(worldToScreen);

        AssertPoint(composed.TransformPoint(point), "screen", 8, 9, 0);
        Assert.Equal(
            worldToScreen.TransformPoint(localToWorld.TransformPoint(point)),
            composed.TransformPoint(point));
    }

    [Fact]
    public void Composition_multiplies_rotations_in_first_then_next_order()
    {
        var quarterTurn = new GuiOrientation(0, 0, Math.Sqrt(0.5), Math.Sqrt(0.5));
        var localToWorld = new GuiSpatialTransform(
            "local", "world",
            new GuiSpatialPoint("world", 0, 0, 0),
            quarterTurn);
        var worldToScreen = new GuiSpatialTransform(
            "world", "screen",
            new GuiSpatialPoint("screen", 0, 0, 0),
            quarterTurn);

        var result = localToWorld.Then(worldToScreen)
            .TransformPoint(new GuiSpatialPoint("local", 1, 0, 0));

        AssertPoint(result, "screen", -1, 0, 0);
    }

    [Fact]
    public void Transform_rejects_non_finite_result_from_numeric_overflow()
    {
        var transform = new GuiSpatialTransform(
            "local", "world",
            new GuiSpatialPoint("world", 0, 0, 0),
            GuiOrientation.Identity,
            scale: 2);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            transform.TransformPoint(new GuiSpatialPoint("local", double.MaxValue, 0, 0)));
    }

    [Fact]
    public void Composition_requires_matching_coordinate_spaces()
    {
        var first = Identity("local");
        var disconnected = Identity("screen");

        Assert.Throws<ArgumentException>(() => first.Then(disconnected));
    }

    [Fact]
    public void Transform_rejects_points_from_an_unrelated_coordinate_space()
    {
        var transform = new GuiSpatialTransform(
            "local", "world",
            new GuiSpatialPoint("world", 0, 0, 0),
            GuiOrientation.Identity);

        Assert.Throws<ArgumentException>(() =>
            transform.TransformPoint(new GuiSpatialPoint("screen", 1, 2, 3)));
    }

    [Fact]
    public void Constructor_rejects_invalid_spaces_translation_rotation_and_scale()
    {
        Assert.Throws<ArgumentException>(() => new GuiSpatialTransform(
            " ", "world", new GuiSpatialPoint("world", 0, 0), GuiOrientation.Identity));
        Assert.Throws<ArgumentException>(() => new GuiSpatialTransform(
            "local", "world", new GuiSpatialPoint("local", 0, 0), GuiOrientation.Identity));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiSpatialTransform(
            "local", "world", new GuiSpatialPoint("world", 0, 0), GuiOrientation.Identity, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiSpatialTransform(
            "local", "world", new GuiSpatialPoint("world", 0, 0), GuiOrientation.Identity, double.NaN));
    }

    private static GuiSpatialTransform Identity(string space) =>
        new(space, space, new GuiSpatialPoint(space, 0, 0, 0), GuiOrientation.Identity);

    private static void AssertPoint(
        GuiSpatialPoint actual,
        string space,
        double x,
        double y,
        double z)
    {
        Assert.Equal(space, actual.CoordinateSpaceId);
        Assert.Equal(x, actual.X, precision: 10);
        Assert.Equal(y, actual.Y, precision: 10);
        Assert.Equal(z, actual.Z, precision: 10);
    }
}
