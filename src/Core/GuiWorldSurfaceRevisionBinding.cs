using System;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>Explains why an actionable world-space target could not be bound to a tree revision.</summary>
public enum GuiWorldSurfaceRevisionBindingRejection
{
    /// <summary>The actionable target was bound successfully.</summary>
    None,
    /// <summary>The supplied tree root does not match the surface content root.</summary>
    ContentRootMismatch,
    /// <summary>The target identity does not occur in the supplied tree.</summary>
    TargetNotFound,
    /// <summary>The target identity occurs more than once in the supplied tree.</summary>
    AmbiguousTargetIdentity,
    /// <summary>The target does not declare a host command identity.</summary>
    ActionNotDeclared
}

/// <summary>Explains why a revision-bound interaction was rejected by its host session guard.</summary>
public enum GuiWorldSurfaceInteractionRejection
{
    /// <summary>The interaction was accepted by the revision and lifecycle guards.</summary>
    None,
    /// <summary>The host's current tree revision differs from the revision that was hit.</summary>
    ContentRevisionMismatch,
    /// <summary>The interaction surface differs from the bound surface.</summary>
    SurfaceMismatch,
    /// <summary>The interaction target differs from the bound target.</summary>
    TargetMismatch,
    /// <summary>The underlying interaction lifecycle validator rejected the event.</summary>
    SequenceRejected
}

/// <summary>
/// Binds one actionable semantic target to an exact immutable tree revision and world-space surface.
/// </summary>
/// <remarks>
/// The revision is an opaque, host-owned identity for the immutable tree snapshot that was
/// manifested and hit-tested. GUI does not generate revisions or prove that a physical hit occurred.
/// The host must compare the hit's revision with its current manifested revision, perform spatial
/// hit testing, authorize <see cref="ActionId"/>, and apply the resulting domain command.
/// </remarks>
public sealed class GuiWorldSurfaceRevisionBinding
{
    private GuiWorldSurfaceRevisionBinding(
        string surfaceId,
        string contentRootId,
        string contentRevisionId,
        string targetId,
        string actionId)
    {
        SurfaceId = surfaceId;
        ContentRootId = contentRootId;
        ContentRevisionId = contentRevisionId;
        TargetId = targetId;
        ActionId = actionId;
    }

    /// <summary>Gets the world-space surface identity.</summary>
    public string SurfaceId { get; }

    /// <summary>Gets the semantic tree root identity.</summary>
    public string ContentRootId { get; }

    /// <summary>Gets the host-owned immutable tree revision identity.</summary>
    public string ContentRevisionId { get; }

    /// <summary>Gets the stable semantic target identity.</summary>
    public string TargetId { get; }

    /// <summary>Gets the declared host command identity; this is not authorization.</summary>
    public string ActionId { get; }

    /// <summary>
    /// Attempts to bind a unique actionable target to the exact tree snapshot and revision supplied
    /// by the host after its spatial hit test.
    /// </summary>
    public static bool TryCreate(
        GuiWorldSurface surface,
        GuiNode contentRoot,
        string contentRevisionId,
        string targetId,
        out GuiWorldSurfaceRevisionBinding? binding,
        out GuiWorldSurfaceRevisionBindingRejection rejection)
    {
        ArgumentNullException.ThrowIfNull(surface);
        ArgumentNullException.ThrowIfNull(contentRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRevisionId);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetId);

        binding = null;
        if (!GuiWorldSurfaceTargetBinding.TryCreate(
            surface, contentRoot, targetId, out _, out var targetRejection))
        {
            rejection = targetRejection switch
            {
                GuiWorldSurfaceTargetBindingRejection.ContentRootMismatch =>
                    GuiWorldSurfaceRevisionBindingRejection.ContentRootMismatch,
                GuiWorldSurfaceTargetBindingRejection.TargetNotFound =>
                    GuiWorldSurfaceRevisionBindingRejection.TargetNotFound,
                GuiWorldSurfaceTargetBindingRejection.AmbiguousTargetIdentity =>
                    GuiWorldSurfaceRevisionBindingRejection.AmbiguousTargetIdentity,
                _ => throw new ArgumentOutOfRangeException(nameof(targetRejection))
            };
            return false;
        }

        var target = contentRoot.Find(targetId);
        var actionId = target.Control?.ChangeCommandId;
        if (string.IsNullOrWhiteSpace(actionId)
            && target.Properties.TryGetValue("onClickCommand", out var declaredCommand))
            actionId = declaredCommand;

        if (string.IsNullOrWhiteSpace(actionId))
        {
            rejection = GuiWorldSurfaceRevisionBindingRejection.ActionNotDeclared;
            return false;
        }

        binding = new GuiWorldSurfaceRevisionBinding(
            surface.SurfaceId, contentRoot.Id, contentRevisionId, targetId, actionId);
        rejection = GuiWorldSurfaceRevisionBindingRejection.None;
        return true;
    }

    /// <summary>Creates a semantic intent only while this exact tree revision remains current.</summary>
    public bool TryCreateIntent(
        string currentContentRevisionId,
        string interactionId,
        GuiInteractionKind kind,
        GuiInteractionPhase phase,
        long sequence,
        out GuiInteractionIntent? intent,
        out GuiWorldSurfaceInteractionRejection rejection,
        GuiSpatialPoint? position = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currentContentRevisionId);
        intent = null;
        if (!string.Equals(ContentRevisionId, currentContentRevisionId, StringComparison.Ordinal))
        {
            rejection = GuiWorldSurfaceInteractionRejection.ContentRevisionMismatch;
            return false;
        }

        intent = new GuiInteractionIntent(
            interactionId, TargetId, kind, phase, sequence, position, SurfaceId);
        rejection = GuiWorldSurfaceInteractionRejection.None;
        return true;
    }
}

/// <summary>
/// Applies revision, surface, target, and lifecycle checks to interactions from one bound display target.
/// </summary>
/// <remarks>
/// Create a session for one interaction lifecycle. The host must supply the currently manifested
/// revision on every event; a replacement tree invalidates this session. This helper does not perform
/// hit testing, authorization, command dispatch, or domain mutation.
/// </remarks>
public sealed class GuiWorldSurfaceInteractionSession
{
    private readonly GuiWorldSurfaceRevisionBinding _binding;
    private readonly GuiInteractionSequenceValidator _sequenceValidator = new();

    /// <summary>Creates a session scoped to one exact surface, tree revision, and actionable target.</summary>
    public GuiWorldSurfaceInteractionSession(GuiWorldSurfaceRevisionBinding binding)
    {
        ArgumentNullException.ThrowIfNull(binding);
        _binding = binding;
    }

    /// <summary>Gets the host command identity associated with the bound target.</summary>
    public string ActionId => _binding.ActionId;

    /// <summary>
    /// Attempts to accept an interaction only while its surface, target, tree revision, and
    /// Begin/Update/Commit-or-Cancel lifecycle remain consistent.
    /// </summary>
    public bool TryAccept(
        GuiInteractionIntent intent,
        string currentContentRevisionId,
        out GuiInteractionSequenceRejection sequenceRejection,
        out GuiWorldSurfaceInteractionRejection rejection)
    {
        ArgumentNullException.ThrowIfNull(intent);
        ArgumentException.ThrowIfNullOrWhiteSpace(currentContentRevisionId);

        sequenceRejection = GuiInteractionSequenceRejection.None;
        if (!string.Equals(_binding.ContentRevisionId, currentContentRevisionId, StringComparison.Ordinal))
        {
            rejection = GuiWorldSurfaceInteractionRejection.ContentRevisionMismatch;
            return false;
        }

        if (!string.Equals(_binding.SurfaceId, intent.SurfaceId, StringComparison.Ordinal))
        {
            rejection = GuiWorldSurfaceInteractionRejection.SurfaceMismatch;
            return false;
        }

        if (!string.Equals(_binding.TargetId, intent.TargetId, StringComparison.Ordinal))
        {
            rejection = GuiWorldSurfaceInteractionRejection.TargetMismatch;
            return false;
        }

        if (!_sequenceValidator.TryAccept(intent, out sequenceRejection))
        {
            rejection = GuiWorldSurfaceInteractionRejection.SequenceRejected;
            return false;
        }

        rejection = GuiWorldSurfaceInteractionRejection.None;
        return true;
    }
}
