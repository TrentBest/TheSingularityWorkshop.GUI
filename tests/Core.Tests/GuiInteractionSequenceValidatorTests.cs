using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Core.Tests;

public sealed class GuiInteractionSequenceValidatorTests
{
    [Fact]
    public void Validator_accepts_begin_updates_and_commit_in_strict_sequence()
    {
        var validator = new GuiInteractionSequenceValidator();

        AssertAccepted(validator, Intent(GuiInteractionPhase.Begin, 4));
        AssertAccepted(validator, Intent(GuiInteractionPhase.Update, 5));
        AssertAccepted(validator, Intent(GuiInteractionPhase.Update, 9));
        AssertAccepted(validator, Intent(GuiInteractionPhase.Commit, 10));
    }

    [Theory]
    [InlineData(GuiInteractionPhase.Update)]
    [InlineData(GuiInteractionPhase.Commit)]
    [InlineData(GuiInteractionPhase.Cancel)]
    public void Validator_rejects_non_begin_event_without_active_interaction(
        GuiInteractionPhase phase)
    {
        var validator = new GuiInteractionSequenceValidator();

        AssertRejected(validator, Intent(phase, 0),
            GuiInteractionSequenceRejection.UnknownInteraction);
    }

    [Fact]
    public void Validator_rejects_duplicate_begin_and_replayed_begin_after_terminal_phase()
    {
        var validator = new GuiInteractionSequenceValidator();
        AssertAccepted(validator, Intent(GuiInteractionPhase.Begin, 0));

        AssertRejected(validator, Intent(GuiInteractionPhase.Begin, 1),
            GuiInteractionSequenceRejection.DuplicateBegin);

        AssertAccepted(validator, Intent(GuiInteractionPhase.Cancel, 1));
        AssertRejected(validator, Intent(GuiInteractionPhase.Begin, 2),
            GuiInteractionSequenceRejection.InteractionAlreadyTerminal);
    }

    [Fact]
    public void Validator_rejects_stale_duplicate_and_out_of_order_sequences_without_advancing()
    {
        var validator = new GuiInteractionSequenceValidator();
        AssertAccepted(validator, Intent(GuiInteractionPhase.Begin, 10));

        AssertRejected(validator, Intent(GuiInteractionPhase.Update, 10),
            GuiInteractionSequenceRejection.SequenceNotIncreasing);
        AssertRejected(validator, Intent(GuiInteractionPhase.Update, 8),
            GuiInteractionSequenceRejection.SequenceNotIncreasing);

        AssertAccepted(validator, Intent(GuiInteractionPhase.Update, 11));
    }

    [Fact]
    public void Validator_rejects_target_or_operation_changes_within_lifecycle()
    {
        var validator = new GuiInteractionSequenceValidator();
        AssertAccepted(validator, Intent(GuiInteractionPhase.Begin, 0));

        AssertRejected(validator, Intent(GuiInteractionPhase.Update, 1, targetId: "other"),
            GuiInteractionSequenceRejection.TargetMismatch);
        AssertRejected(validator, Intent(GuiInteractionPhase.Update, 1, kind: GuiInteractionKind.Select),
            GuiInteractionSequenceRejection.KindMismatch);
        AssertRejected(validator, Intent(GuiInteractionPhase.Update, 1, surfaceId: "other-surface"),
            GuiInteractionSequenceRejection.SurfaceMismatch);

        AssertAccepted(validator, Intent(GuiInteractionPhase.Update, 1));
    }

    [Fact]
    public void Validator_rejects_every_event_after_commit_or_cancel()
    {
        foreach (var terminalPhase in new[] { GuiInteractionPhase.Commit, GuiInteractionPhase.Cancel })
        {
            var validator = new GuiInteractionSequenceValidator();
            AssertAccepted(validator, Intent(GuiInteractionPhase.Begin, 0));
            AssertAccepted(validator, Intent(terminalPhase, 1));

            AssertRejected(validator, Intent(GuiInteractionPhase.Update, 2),
                GuiInteractionSequenceRejection.InteractionAlreadyTerminal);
            AssertRejected(validator, Intent(terminalPhase, 3),
                GuiInteractionSequenceRejection.InteractionAlreadyTerminal);
        }
    }

    [Fact]
    public void Validator_reset_session_releases_active_interactions_and_replay_tombstones()
    {
        var validator = new GuiInteractionSequenceValidator();
        AssertAccepted(validator, Intent(GuiInteractionPhase.Begin, 0));
        AssertAccepted(validator, Intent(GuiInteractionPhase.Commit, 1));

        validator.ResetSession();

        // A new session uses a fresh ID so delayed events from the previous session
        // cannot be mistaken for the beginning of a new interaction.
        AssertRejected(validator, Intent(GuiInteractionPhase.Update, 2, interactionId: "drag-2"),
            GuiInteractionSequenceRejection.UnknownInteraction);
        AssertAccepted(validator, Intent(GuiInteractionPhase.Begin, 0, interactionId: "drag-2"));
        AssertAccepted(validator, Intent(GuiInteractionPhase.Update, 1, interactionId: "drag-2"));
    }

    [Fact]
    public void Validator_reset_session_discards_active_interaction_state()
    {
        var validator = new GuiInteractionSequenceValidator();
        AssertAccepted(validator, Intent(GuiInteractionPhase.Begin, 0));

        validator.ResetSession();

        AssertRejected(validator, Intent(GuiInteractionPhase.Update, 1, interactionId: "drag-2"),
            GuiInteractionSequenceRejection.UnknownInteraction);
        AssertAccepted(validator, Intent(GuiInteractionPhase.Begin, 0, interactionId: "drag-2"));
    }

    [Fact]
    public void Validator_rejects_null_intent()
    {
        var validator = new GuiInteractionSequenceValidator();

        Assert.Throws<ArgumentNullException>(() =>
            validator.TryAccept(null!, out _));
    }

    private static GuiInteractionIntent Intent(
        GuiInteractionPhase phase,
        long sequence,
        string targetId = "target",
        GuiInteractionKind kind = GuiInteractionKind.Move,
        string interactionId = "drag-1",
        string? surfaceId = "surface-1") =>
        new(interactionId, targetId, kind, phase, sequence,
            kind == GuiInteractionKind.Move
                ? new GuiSpatialPoint("scene-world", sequence, 0, 0)
                : null,
            surfaceId);

    private static void AssertAccepted(
        GuiInteractionSequenceValidator validator,
        GuiInteractionIntent intent)
    {
        Assert.True(validator.TryAccept(intent, out var rejection));
        Assert.Equal(GuiInteractionSequenceRejection.None, rejection);
    }

    private static void AssertRejected(
        GuiInteractionSequenceValidator validator,
        GuiInteractionIntent intent,
        GuiInteractionSequenceRejection expected)
    {
        Assert.False(validator.TryAccept(intent, out var rejection));
        Assert.Equal(expected, rejection);
    }
}