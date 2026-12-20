using System;
using System.Collections.Generic;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>Explains why a semantic target could not be bound to a world-space GUI surface.</summary>
public enum GuiWorldSurfaceTargetBindingRejection
{
    /// <summary>The target is bound to the surface's declared semantic content tree.</summary>
    None,
    /// <summary>The supplied tree root does not match the surface's declared content root.</summary>
    ContentRootMismatch,
    /// <summary>The requested target identity does not occur in the supplied tree.</summary>
    TargetNotFound,
    /// <summary>The requested target identity occurs more than once in the supplied tree.</summary>
    AmbiguousTargetIdentity
}

/// <summary>
/// Identifies a target proven to be a member of the semantic tree declared by a world-space surface.
/// </summary>
/// <remarks>
/// This binding is a semantic-tree membership proof for one immutable GUI snapshot. It is not a
/// spatial hit-test result, scene attachment, permission grant, or command capability. A host must
/// perform its own hit test, verify that the hit corresponds to this surface and target, authorize
/// the requested operation, and discard/rebuild bindings when the manifested tree is replaced.
/// </remarks>
public sealed record GuiWorldSurfaceTargetBinding
{
    private GuiWorldSurfaceTargetBinding(string surfaceId, string contentRootId, string targetId)
    {
        SurfaceId = surfaceId;
        ContentRootId = contentRootId;
        TargetId = targetId;
    }

    /// <summary>Gets the identity of the world-space presentation surface.</summary>
    public string SurfaceId { get; }

    /// <summary>Gets the identity of the semantic tree manifested on the surface.</summary>
    public string ContentRootId { get; }

    /// <summary>Gets the identity of the target within that semantic tree.</summary>
    public string TargetId { get; }

    /// <summary>
    /// Creates a semantic interaction intent carrying this binding's target and surface identities.
    /// </summary>
    /// <remarks>
    /// This convenience method preserves the identities validated by this binding. It does not
    /// establish that a later spatial hit occurred, that this binding still matches the host's
    /// current tree revision, or that the requested operation is authorized.
    /// </remarks>
    /// <param name="interactionId">Stable identity shared by all phases of one interaction.</param>
    /// <param name="kind">Semantic operation requested.</param>
    /// <param name="phase">Lifecycle phase of this request.</param>
    /// <param name="sequence">Non-negative producer sequence for stale-update detection.</param>
    /// <param name="position">Optional point in an explicitly named semantic coordinate space.</param>
    /// <returns>An intent with this binding's target and surface identities.</returns>
    public GuiInteractionIntent CreateIntent(
        string interactionId,
        GuiInteractionKind kind,
        GuiInteractionPhase phase,
        long sequence,
        GuiSpatialPoint? position = null)
        => new(
            interactionId,
            TargetId,
            kind,
            phase,
            sequence,
            position,
            SurfaceId);

    /// <summary>
    /// Attempts to bind a target identity to the exact semantic tree declared by a surface.
    /// </summary>
    /// <param name="surface">The world-space surface descriptor.</param>
    /// <param name="contentRoot">The immutable semantic tree snapshot manifested on the surface.</param>
    /// <param name="targetId">The target identity reported by the host's spatial hit-test path.</param>
    /// <param name="binding">The validated identity tuple when binding succeeds.</param>
    /// <param name="rejection">The reason the binding was rejected, or <see cref="GuiWorldSurfaceTargetBindingRejection.None"/>.</param>
    /// <returns><see langword="true"/> only when the root matches and the target identity is unique in that tree.</returns>
    public static bool TryCreate(
        GuiWorldSurface surface,
        GuiNode contentRoot,
        string targetId,
        out GuiWorldSurfaceTargetBinding? binding,
        out GuiWorldSurfaceTargetBindingRejection rejection)
    {
        ArgumentNullException.ThrowIfNull(surface);
        ArgumentNullException.ThrowIfNull(contentRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetId);

        binding = null;
        if (!string.Equals(surface.ContentRootId, contentRoot.Id, StringComparison.Ordinal))
        {
            rejection = GuiWorldSurfaceTargetBindingRejection.ContentRootMismatch;
            return false;
        }

        var matches = 0;
        var pending = new Stack<GuiNode>();
        pending.Push(contentRoot);

        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (string.Equals(current.Id, targetId, StringComparison.Ordinal))
            {
                matches++;
                if (matches > 1)
                {
                    rejection = GuiWorldSurfaceTargetBindingRejection.AmbiguousTargetIdentity;
                    return false;
                }
            }

            for (var i = current.Children.Count - 1; i >= 0; i--)
                pending.Push(current.Children[i]);
        }

        if (matches == 0)
        {
            rejection = GuiWorldSurfaceTargetBindingRejection.TargetNotFound;
            return false;
        }

        binding = new GuiWorldSurfaceTargetBinding(surface.SurfaceId, contentRoot.Id, targetId);
        rejection = GuiWorldSurfaceTargetBindingRejection.None;
        return true;
    }
}
