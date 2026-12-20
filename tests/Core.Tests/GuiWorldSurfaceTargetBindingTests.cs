using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Core.Tests;

public sealed class GuiWorldSurfaceTargetBindingTests
{
    [Fact]
    public void Binding_requires_the_surface_declared_content_root_and_unique_target()
    {
        var surface = new GuiWorldSurface(
            "wall-console", "maintenance-panel",
            new GuiSpatialPoint("workshop-world", 0, 2, 0),
            GuiOrientation.Identity, 2, 1);
        var root = GuiBuilder.Create("Panel", "maintenance-panel")
            .Child("Button", "activate")
            .Child("Label", "status")
            .Build();

        var accepted = GuiWorldSurfaceTargetBinding.TryCreate(
            surface, root, "activate", out var binding, out var rejection);

        Assert.True(accepted);
        Assert.Equal(GuiWorldSurfaceTargetBindingRejection.None, rejection);
        Assert.NotNull(binding);
        Assert.Equal("wall-console", binding.SurfaceId);
        Assert.Equal("maintenance-panel", binding.ContentRootId);
        Assert.Equal("activate", binding.TargetId);
    }

    [Fact]
    public void Binding_creates_an_intent_with_its_surface_and_target_identities()
    {
        var surface = new GuiWorldSurface(
            "wall-console", "maintenance-panel",
            new GuiSpatialPoint("workshop-world", 0, 2, 0),
            GuiOrientation.Identity, 2, 1);
        var root = GuiBuilder.Create("Panel", "maintenance-panel")
            .Child("Button", "activate")
            .Build();

        Assert.True(GuiWorldSurfaceTargetBinding.TryCreate(
            surface, root, "activate", out var binding, out _));

        var intent = binding!.CreateIntent(
            "activate-12", GuiInteractionKind.Activate,
            GuiInteractionPhase.Commit, 7);

        Assert.Equal("wall-console", intent.SurfaceId);
        Assert.Equal("activate", intent.TargetId);
        Assert.Equal("activate-12", intent.InteractionId);
        Assert.Equal(GuiInteractionKind.Activate, intent.Kind);
        Assert.Equal(GuiInteractionPhase.Commit, intent.Phase);
        Assert.Equal(7, intent.Sequence);
    }

    [Fact]
    public void Binding_rejects_a_tree_that_is_not_the_surface_content_root()
    {
        var surface = new GuiWorldSurface(
            "wall-console", "maintenance-panel",
            new GuiSpatialPoint("workshop-world", 0, 2, 0),
            GuiOrientation.Identity, 2, 1);
        var otherRoot = GuiBuilder.Create("Panel", "other-panel")
            .Child("Button", "activate")
            .Build();

        var accepted = GuiWorldSurfaceTargetBinding.TryCreate(
            surface, otherRoot, "activate", out var binding, out var rejection);

        Assert.False(accepted);
        Assert.Null(binding);
        Assert.Equal(GuiWorldSurfaceTargetBindingRejection.ContentRootMismatch, rejection);
    }

    [Fact]
    public void Binding_rejects_missing_and_ambiguous_target_identities()
    {
        var surface = new GuiWorldSurface(
            "wall-console", "maintenance-panel",
            new GuiSpatialPoint("workshop-world", 0, 2, 0),
            GuiOrientation.Identity, 2, 1);
        var missingRoot = GuiBuilder.Create("Panel", "maintenance-panel")
            .Child("Button", "activate")
            .Build();
        var ambiguousRoot = GuiBuilder.Create("Panel", "maintenance-panel")
            .Child("Button", "activate")
            .Child("Button", "activate")
            .Build();

        Assert.False(GuiWorldSurfaceTargetBinding.TryCreate(
            surface, missingRoot, "missing", out var missing, out var missingRejection));
        Assert.Null(missing);
        Assert.Equal(GuiWorldSurfaceTargetBindingRejection.TargetNotFound, missingRejection);

        Assert.False(GuiWorldSurfaceTargetBinding.TryCreate(
            surface, ambiguousRoot, "activate", out var ambiguous, out var ambiguousRejection));
        Assert.Null(ambiguous);
        Assert.Equal(GuiWorldSurfaceTargetBindingRejection.AmbiguousTargetIdentity, ambiguousRejection);
    }

    [Fact]
    public void Binding_is_scoped_to_the_surface_and_content_identity_pair()
    {
        var firstSurface = new GuiWorldSurface(
            "wall-console", "shared-panel",
            new GuiSpatialPoint("workshop-world", 0, 2, 0),
            GuiOrientation.Identity, 2, 1);
        var secondSurface = new GuiWorldSurface(
            "desk-console", "shared-panel",
            new GuiSpatialPoint("workshop-world", 2, 1, 0),
            GuiOrientation.Identity, 1, 1);
        var root = GuiBuilder.Create("Panel", "shared-panel")
            .Child("Button", "activate")
            .Build();

        Assert.True(GuiWorldSurfaceTargetBinding.TryCreate(
            firstSurface, root, "activate", out var first, out _));
        Assert.True(GuiWorldSurfaceTargetBinding.TryCreate(
            secondSurface, root, "activate", out var second, out _));

        Assert.NotEqual(first!.SurfaceId, second!.SurfaceId);
        Assert.Equal(first.ContentRootId, second.ContentRootId);
        Assert.Equal(first.TargetId, second.TargetId);
    }

    [Fact]
    public void Binding_rejects_missing_arguments()
    {
        var surface = new GuiWorldSurface(
            "wall-console", "maintenance-panel",
            new GuiSpatialPoint("workshop-world", 0, 2, 0),
            GuiOrientation.Identity, 2, 1);
        var root = GuiBuilder.Create("Panel", "maintenance-panel").Build();

        Assert.Throws<ArgumentNullException>(() => GuiWorldSurfaceTargetBinding.TryCreate(
            null!, root, "activate", out _, out _));
        Assert.Throws<ArgumentNullException>(() => GuiWorldSurfaceTargetBinding.TryCreate(
            surface, null!, "activate", out _, out _));
        Assert.Throws<ArgumentException>(() => GuiWorldSurfaceTargetBinding.TryCreate(
            surface, root, " ", out _, out _));
    }
}
