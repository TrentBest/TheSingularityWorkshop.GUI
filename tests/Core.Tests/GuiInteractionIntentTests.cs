using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Core.Tests;

public sealed class GuiInteractionIntentTests
{
    [Fact]
    public void Drag_lifecycle_keeps_interaction_and_target_identity_stable()
    {
        var start = new GuiSpatialPoint("world", 1.25, 2.5, 0);
        var update = new GuiSpatialPoint("world", 4.5, 6.75, 0);

        var begin = new GuiInteractionIntent(
            "drag-17", "building-42", GuiInteractionKind.Move,
            GuiInteractionPhase.Begin, 0, start);
        var move = new GuiInteractionIntent(
            "drag-17", "building-42", GuiInteractionKind.Move,
            GuiInteractionPhase.Update, 1, update);
        var commit = new GuiInteractionIntent(
            "drag-17", "building-42", GuiInteractionKind.Move,
            GuiInteractionPhase.Commit, 2, update);

        Assert.Equal(begin.InteractionId, move.InteractionId);
        Assert.Equal(begin.InteractionId, commit.InteractionId);
        Assert.Equal(begin.TargetId, move.TargetId);
        Assert.Equal(begin.TargetId, commit.TargetId);
        Assert.Equal(0, begin.Sequence);
        Assert.Equal(1, move.Sequence);
        Assert.Equal(2, commit.Sequence);
        Assert.Equal(update, commit.Position);
    }

    [Fact]
    public void World_surface_identity_is_optional_but_preserved_when_supplied()
    {
        var intent = new GuiInteractionIntent(
            "activate-1", "arm-control", GuiInteractionKind.Activate,
            GuiInteractionPhase.Begin, 0, surfaceId: "laboratory-console");

        Assert.Equal("arm-control", intent.TargetId);
        Assert.Equal("laboratory-console", intent.SurfaceId);
        Assert.Null(new GuiInteractionIntent(
            "activate-2", "arm-control", GuiInteractionKind.Activate,
            GuiInteractionPhase.Begin, 0).SurfaceId);
        Assert.Throws<ArgumentException>(() => new GuiInteractionIntent(
            "activate-3", "arm-control", GuiInteractionKind.Activate,
            GuiInteractionPhase.Begin, 0, surfaceId: " "));
    }

    [Fact]
    public void Cancelled_move_may_omit_a_final_position()
    {
        var intent = new GuiInteractionIntent(
            "drag-18", "building-42", GuiInteractionKind.Move,
            GuiInteractionPhase.Cancel, 3);

        Assert.Null(intent.Position);
        Assert.Equal(GuiInteractionPhase.Cancel, intent.Phase);
    }

    [Fact]
    public void Move_and_transform_require_explicit_coordinate_context()
    {
        Assert.Throws<ArgumentException>(() => new GuiInteractionIntent(
            "drag-1", "subject-1", GuiInteractionKind.Move,
            GuiInteractionPhase.Begin, 0));

        Assert.Throws<ArgumentException>(() => new GuiInteractionIntent(
            "transform-1", "subject-1", GuiInteractionKind.Transform,
            GuiInteractionPhase.Update, 1));
    }

    [Fact]
    public void Spatial_point_requires_a_coordinate_space_and_finite_values()
    {
        Assert.Throws<ArgumentException>(() => new GuiSpatialPoint(" ", 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiSpatialPoint("world", double.NaN, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiSpatialPoint("world", 0, double.PositiveInfinity));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiSpatialPoint("world", 0, 0, double.NegativeInfinity));
        Assert.False(default(GuiSpatialPoint).IsValid);
        Assert.Throws<ArgumentException>(() => new GuiInteractionIntent(
            "drag-19", "subject-1", GuiInteractionKind.Move,
            GuiInteractionPhase.Begin, 0, default(GuiSpatialPoint)));
    }

    [Fact]
    public void Interaction_rejects_missing_identity_invalid_enums_and_negative_sequence()
    {
        Assert.Throws<ArgumentException>(() => new GuiInteractionIntent(
            " ", "subject-1", GuiInteractionKind.Select, GuiInteractionPhase.Commit, 0));
        Assert.Throws<ArgumentException>(() => new GuiInteractionIntent(
            "select-1", " ", GuiInteractionKind.Select, GuiInteractionPhase.Commit, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiInteractionIntent(
            "select-1", "subject-1", (GuiInteractionKind)999, GuiInteractionPhase.Commit, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiInteractionIntent(
            "select-1", "subject-1", GuiInteractionKind.Select, (GuiInteractionPhase)999, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GuiInteractionIntent(
            "select-1", "subject-1", GuiInteractionKind.Select, GuiInteractionPhase.Commit, -1));
    }
}