using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Core.Tests;

public sealed class GuiWorldSurfaceRevisionBindingTests
{
    private static GuiWorldSurface CreateSurface(string rootId = "lab-console") =>
        new(
            "shrink-ray-display",
            rootId,
            new GuiSpatialPoint("laboratory-world", 1, 2, 3),
            GuiOrientation.Identity,
            1.6,
            0.9);

    private static GuiNode CreateActionTree() =>
        GuiBuilder.Create("Panel", "lab-console")
            .Child("Button", "arm-experiment", button =>
                button.WithOnClick("laboratories.experiment.arm"))
            .Build();

    private static GuiWorldSurfaceRevisionBinding CreateBinding(
        string revision = "tree-revision-17")
    {
        Assert.True(GuiWorldSurfaceRevisionBinding.TryCreate(
            CreateSurface(),
            CreateActionTree(),
            revision,
            "arm-experiment",
            out var binding,
            out var rejection));
        Assert.Equal(GuiWorldSurfaceRevisionBindingRejection.None, rejection);
        return binding!;
    }

    [Fact]
    public void Binding_exposes_surface_tree_revision_target_and_declared_action()
    {
        var binding = CreateBinding();

        Assert.Equal("shrink-ray-display", binding.SurfaceId);
        Assert.Equal("lab-console", binding.ContentRootId);
        Assert.Equal("tree-revision-17", binding.ContentRevisionId);
        Assert.Equal("arm-experiment", binding.TargetId);
        Assert.Equal("laboratories.experiment.arm", binding.ActionId);
    }

    [Fact]
    public void Binding_uses_typed_control_change_command_as_action_identity()
    {
        var root = new GuiNode(
            "Panel",
            "lab-console",
            children:
            [
                new GuiNode(
                    "Toggle",
                    "safety-interlock",
                    control: new ToggleDefinition(false, "laboratories.interlock.set"))
            ]);

        Assert.True(GuiWorldSurfaceRevisionBinding.TryCreate(
            CreateSurface(), root, "tree-revision-18", "safety-interlock",
            out var binding, out var rejection));

        Assert.Equal(GuiWorldSurfaceRevisionBindingRejection.None, rejection);
        Assert.Equal("laboratories.interlock.set", binding!.ActionId);
    }

    [Fact]
    public void Binding_rejects_a_target_without_a_declared_action()
    {
        var root = GuiBuilder.Create("Panel", "lab-console")
            .Child("Button", "decorative-button")
            .Build();

        Assert.False(GuiWorldSurfaceRevisionBinding.TryCreate(
            CreateSurface(), root, "tree-revision-19", "decorative-button",
            out var binding, out var rejection));

        Assert.Null(binding);
        Assert.Equal(GuiWorldSurfaceRevisionBindingRejection.ActionNotDeclared, rejection);
    }

    [Fact]
    public void Binding_rejects_root_mismatch_missing_target_and_duplicate_target()
    {
        var surface = CreateSurface();
        var otherRoot = GuiBuilder.Create("Panel", "other-root")
            .Child("Button", "arm-experiment", button => button.WithOnClick("lab.arm"))
            .Build();
        var missing = GuiBuilder.Create("Panel", "lab-console")
            .Child("Button", "other-action", button => button.WithOnClick("lab.other"))
            .Build();
        var duplicate = GuiBuilder.Create("Panel", "lab-console")
            .Child("Button", "arm-experiment", button => button.WithOnClick("lab.arm"))
            .Child("Button", "arm-experiment", button => button.WithOnClick("lab.arm"))
            .Build();

        Assert.False(GuiWorldSurfaceRevisionBinding.TryCreate(
            surface, otherRoot, "rev", "arm-experiment", out _, out var rootRejection));
        Assert.Equal(GuiWorldSurfaceRevisionBindingRejection.ContentRootMismatch, rootRejection);

        Assert.False(GuiWorldSurfaceRevisionBinding.TryCreate(
            surface, missing, "rev", "arm-experiment", out _, out var missingRejection));
        Assert.Equal(GuiWorldSurfaceRevisionBindingRejection.TargetNotFound, missingRejection);

        Assert.False(GuiWorldSurfaceRevisionBinding.TryCreate(
            surface, duplicate, "rev", "arm-experiment", out _, out var duplicateRejection));
        Assert.Equal(GuiWorldSurfaceRevisionBindingRejection.AmbiguousTargetIdentity, duplicateRejection);
    }

    [Fact]
    public void Intent_creation_fails_closed_when_the_manifested_revision_is_stale()
    {
        var binding = CreateBinding();

        var accepted = binding.TryCreateIntent(
            "tree-revision-18",
            "interaction-1",
            GuiInteractionKind.Activate,
            GuiInteractionPhase.Begin,
            0,
            out var intent,
            out var rejection);

        Assert.False(accepted);
        Assert.Null(intent);
        Assert.Equal(GuiWorldSurfaceInteractionRejection.ContentRevisionMismatch, rejection);
    }

    [Fact]
    public void Session_accepts_begin_update_commit_and_rejects_events_after_commit()
    {
        var binding = CreateBinding();
        var session = new GuiWorldSurfaceInteractionSession(binding);

        foreach (var (phase, sequence) in new[]
        {
            (GuiInteractionPhase.Begin, 0L),
            (GuiInteractionPhase.Update, 1L),
            (GuiInteractionPhase.Commit, 2L)
        })
        {
            Assert.True(binding.TryCreateIntent(
                binding.ContentRevisionId, "interaction-commit",
                GuiInteractionKind.Activate, phase, sequence,
                out var intent, out var createRejection));
            Assert.Equal(GuiWorldSurfaceInteractionRejection.None, createRejection);
            Assert.True(session.TryAccept(
                intent!, binding.ContentRevisionId, out var sequenceRejection, out var rejection));
            Assert.Equal(GuiInteractionSequenceRejection.None, sequenceRejection);
            Assert.Equal(GuiWorldSurfaceInteractionRejection.None, rejection);
        }

        Assert.True(binding.TryCreateIntent(
            binding.ContentRevisionId, "interaction-commit",
            GuiInteractionKind.Activate, GuiInteractionPhase.Cancel, 3,
            out var terminalIntent, out _));
        Assert.False(session.TryAccept(
            terminalIntent!, binding.ContentRevisionId, out var terminalSequenceRejection, out var terminalRejection));
        Assert.Equal(GuiInteractionSequenceRejection.InteractionAlreadyTerminal, terminalSequenceRejection);
        Assert.Equal(GuiWorldSurfaceInteractionRejection.SequenceRejected, terminalRejection);
    }

    [Fact]
    public void Session_accepts_begin_update_cancel_as_a_terminal_lifecycle()
    {
        var binding = CreateBinding();
        var session = new GuiWorldSurfaceInteractionSession(binding);

        foreach (var (phase, sequence) in new[]
        {
            (GuiInteractionPhase.Begin, 0L),
            (GuiInteractionPhase.Update, 1L),
            (GuiInteractionPhase.Cancel, 2L)
        })
        {
            Assert.True(binding.TryCreateIntent(
                binding.ContentRevisionId, "interaction-cancel",
                GuiInteractionKind.Activate, phase, sequence,
                out var intent, out _));
            Assert.True(session.TryAccept(
                intent!, binding.ContentRevisionId, out _, out var rejection));
            Assert.Equal(GuiWorldSurfaceInteractionRejection.None, rejection);
        }
    }

    [Fact]
    public void Session_rejects_revision_surface_and_target_changes()
    {
        var binding = CreateBinding();
        var session = new GuiWorldSurfaceInteractionSession(binding);
        Assert.True(binding.TryCreateIntent(
            binding.ContentRevisionId, "interaction-1",
            GuiInteractionKind.Activate, GuiInteractionPhase.Begin, 0,
            out var begin, out _));
        Assert.True(session.TryAccept(begin!, binding.ContentRevisionId, out _, out _));

        Assert.True(binding.TryCreateIntent(
            binding.ContentRevisionId, "interaction-1",
            GuiInteractionKind.Activate, GuiInteractionPhase.Update, 1,
            out var update, out _));
        Assert.False(session.TryAccept(
            update!, "tree-revision-18", out _, out var staleRejection));
        Assert.Equal(GuiWorldSurfaceInteractionRejection.ContentRevisionMismatch, staleRejection);

        var wrongSurface = new GuiInteractionIntent(
            "interaction-1", binding.TargetId, GuiInteractionKind.Activate,
            GuiInteractionPhase.Update, 1, surfaceId: "other-display");
        Assert.False(session.TryAccept(
            wrongSurface, binding.ContentRevisionId, out _, out var surfaceRejection));
        Assert.Equal(GuiWorldSurfaceInteractionRejection.SurfaceMismatch, surfaceRejection);

        var wrongTarget = new GuiInteractionIntent(
            "interaction-1", "other-target", GuiInteractionKind.Activate,
            GuiInteractionPhase.Update, 1, surfaceId: binding.SurfaceId);
        Assert.False(session.TryAccept(
            wrongTarget, binding.ContentRevisionId, out _, out var targetRejection));
        Assert.Equal(GuiWorldSurfaceInteractionRejection.TargetMismatch, targetRejection);
    }
}
