using Microsoft.AspNetCore.Components.Web;
using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Blazor.Tests;

public sealed class BlazorViewportPointerAdapterTests
{
    [Fact]
    public void Pointer_lifecycle_dispatches_stable_target_and_increasing_sequence()
    {
        var dispatched = new List<GuiInteractionIntent>();
        var adapter = new BlazorViewportPointerAdapter(
            "viewport-a", "scene-world",
            _ => "soldier-17",
            args => new GuiSpatialPoint("scene-world", args.OffsetX, args.OffsetY),
            dispatched.Add);

        Assert.True(adapter.TryBegin(Pointer(4, 10, 20), GuiInteractionKind.Move, out var begin));
        Assert.True(adapter.TryUpdate(Pointer(4, 12, 22), out var update));
        Assert.True(adapter.TryCommit(Pointer(4, 14, 24), out var commit));

        Assert.Equal(0, begin!.Sequence);
        Assert.Equal(1, update!.Sequence);
        Assert.Equal(2, commit!.Sequence);
        Assert.Equal(GuiInteractionPhase.Begin, begin.Phase);
        Assert.Equal(GuiInteractionPhase.Update, update.Phase);
        Assert.Equal(GuiInteractionPhase.Commit, commit.Phase);
        Assert.Equal(begin.InteractionId, update.InteractionId);
        Assert.Equal(begin.InteractionId, commit.InteractionId);
        Assert.All(dispatched, intent => Assert.Equal("soldier-17", intent.TargetId));
        Assert.Equal(0, adapter.ActivePointerCount);
    }

    [Fact]
    public void Pointer_begin_rejects_unresolved_target_and_missing_move_position()
    {
        var dispatched = new List<GuiInteractionIntent>();
        var noTarget = new BlazorViewportPointerAdapter(
            "viewport", "scene-world", _ => null,
            _ => new GuiSpatialPoint("scene-world", 1, 2), dispatched.Add);
        var noPosition = new BlazorViewportPointerAdapter(
            "viewport", "scene-world", _ => "target",
            _ => null, dispatched.Add);

        Assert.False(noTarget.TryBegin(Pointer(1), GuiInteractionKind.Select, out _));
        Assert.False(noPosition.TryBegin(Pointer(2), GuiInteractionKind.Move, out _));
        Assert.Empty(dispatched);
    }

    [Fact]
    public void Pointer_cancel_does_not_require_final_position_and_tombstones_interaction()
    {
        var dispatched = new List<GuiInteractionIntent>();
        var hasPosition = true;
        var adapter = new BlazorViewportPointerAdapter(
            "viewport", "scene-world", _ => "target",
            _ => hasPosition ? new GuiSpatialPoint("scene-world", 1, 2) : null,
            dispatched.Add);

        Assert.True(adapter.TryBegin(Pointer(9), GuiInteractionKind.Move, out var begin));
        hasPosition = false;
        Assert.True(adapter.TryCancel(Pointer(9), out var cancel));
        Assert.Null(cancel!.Position);
        Assert.Equal(begin!.InteractionId, cancel.InteractionId);
        Assert.False(adapter.TryUpdate(Pointer(9), out _));
        Assert.Equal(0, adapter.ActivePointerCount);
    }

    [Fact]
    public void Cancel_all_dispatches_terminal_cancellation_for_every_active_pointer()
    {
        var dispatched = new List<GuiInteractionIntent>();
        var adapter = new BlazorViewportPointerAdapter(
            "viewport", "scene-world", _ => "target",
            args => new GuiSpatialPoint("scene-world", args.OffsetX, args.OffsetY),
            dispatched.Add);

        Assert.True(adapter.TryBegin(Pointer(11), GuiInteractionKind.Move, out var first));
        Assert.True(adapter.TryBegin(Pointer(12), GuiInteractionKind.Select, out var second));

        Assert.Equal(2, adapter.CancelAll());

        var cancellations = dispatched.Where(intent => intent.Phase == GuiInteractionPhase.Cancel).ToArray();
        Assert.Equal(2, cancellations.Length);
        Assert.Contains(cancellations, intent => intent.InteractionId == first!.InteractionId);
        Assert.Contains(cancellations, intent => intent.InteractionId == second!.InteractionId);
        Assert.All(cancellations, intent => Assert.Null(intent.Position));
        Assert.Equal(0, adapter.ActivePointerCount);
        Assert.Equal(0, adapter.CancelAll());
        Assert.False(adapter.TryUpdate(Pointer(11), out _));
        Assert.False(adapter.TryUpdate(Pointer(12), out _));
    }

    [Fact]
    public void Pointer_adapter_rejects_position_from_another_coordinate_space()
    {
        var adapter = new BlazorViewportPointerAdapter(
            "viewport", "scene-world", _ => "target",
            _ => new GuiSpatialPoint("screen-pixels", 1, 2), _ => { });

        Assert.Throws<ArgumentException>(() =>
            adapter.TryBegin(Pointer(3), GuiInteractionKind.Select, out _));
    }

    [Fact]
    public void Pointer_adapter_rejects_duplicate_active_pointer_id()
    {
        var adapter = new BlazorViewportPointerAdapter(
            "viewport", "scene-world", _ => "target",
            _ => new GuiSpatialPoint("scene-world", 1, 2), _ => { });

        Assert.True(adapter.TryBegin(Pointer(5), GuiInteractionKind.Select, out _));
        Assert.False(adapter.TryBegin(Pointer(5), GuiInteractionKind.Select, out _));
        Assert.Equal(1, adapter.ActivePointerCount);
    }

    private static PointerEventArgs Pointer(long pointerId, double x = 0, double y = 0)
        => new()
        {
            PointerId = pointerId,
            OffsetX = x,
            OffsetY = y
        };
}
