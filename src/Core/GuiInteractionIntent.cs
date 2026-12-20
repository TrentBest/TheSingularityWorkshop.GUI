using System;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>Describes the semantic operation requested by a user or another interaction source.</summary>
public enum GuiInteractionKind
{
    /// <summary>Request selection of the identified target.</summary>
    Select,
    /// <summary>Request movement of the identified target.</summary>
    Move,
    /// <summary>Request a transform operation on the identified target.</summary>
    Transform,
    /// <summary>Request placement relative to the identified target, such as a containing surface.</summary>
    Place,
    /// <summary>Request removal of the identified target.</summary>
    Remove,
    /// <summary>Request activation of the identified target.</summary>
    Activate
}

/// <summary>Identifies a stage in one semantic interaction lifecycle.</summary>
public enum GuiInteractionPhase
{
    /// <summary>Begins an interaction.</summary>
    Begin,
    /// <summary>Reports an intermediate update.</summary>
    Update,
    /// <summary>Requests that the host commit the interaction.</summary>
    Commit,
    /// <summary>Requests that the host cancel the interaction.</summary>
    Cancel
}

/// <summary>
/// An immutable, platform-neutral request to perform or continue an interaction with a stable target.
/// </summary>
/// <remarks>
/// This is an intent, not an instruction to mutate domain state. The receiving host must validate
/// the target, sequence, coordinate context, permissions, and domain rules before applying it.
/// Interaction IDs correlate lifecycle events; sequence values are supplied by the producer so the
/// host can reject stale or out-of-order updates. Physical device events and platform callbacks do
/// not belong in this contract.
/// </remarks>
public sealed record GuiInteractionIntent
{
    /// <summary>Creates a semantic interaction intent.</summary>
    /// <param name="interactionId">Stable identity shared by all phases of one interaction.</param>
    /// <param name="targetId">Stable identity of the target or containing target for a placement request.</param>
    /// <param name="kind">Semantic operation requested.</param>
    /// <param name="phase">Lifecycle phase of this request.</param>
    /// <param name="sequence">Non-negative producer sequence used for stale-update detection.</param>
    /// <param name="position">Optional point in an explicitly named semantic coordinate space.</param>
    /// <param name="surfaceId">Optional identity of the world-space GUI surface that produced the interaction.</param>
    public GuiInteractionIntent(
        string interactionId,
        string targetId,
        GuiInteractionKind kind,
        GuiInteractionPhase phase,
        long sequence,
        GuiSpatialPoint? position = null,
        string? surfaceId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(interactionId);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetId);

        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind), "Interaction kind is not defined.");
        if (!Enum.IsDefined(phase))
            throw new ArgumentOutOfRangeException(nameof(phase), "Interaction phase is not defined.");
        if (sequence < 0)
            throw new ArgumentOutOfRangeException(nameof(sequence), "Interaction sequence cannot be negative.");
        if (surfaceId is not null)
            ArgumentException.ThrowIfNullOrWhiteSpace(surfaceId);
        if (position is GuiSpatialPoint point && !point.IsValid)
            throw new ArgumentException("The supplied spatial point is not valid.", nameof(position));
        if (kind is GuiInteractionKind.Move or GuiInteractionKind.Transform
            && phase is not GuiInteractionPhase.Cancel
            && position is null)
            throw new ArgumentException("Move and transform intents require an explicit semantic position.", nameof(position));

        InteractionId = interactionId;
        TargetId = targetId;
        Kind = kind;
        Phase = phase;
        Sequence = sequence;
        Position = position;
        SurfaceId = surfaceId;
    }

    /// <summary>Gets the stable identity shared by the phases of one interaction.</summary>
    public string InteractionId { get; }

    /// <summary>Gets the stable identity of the target or containing target.</summary>
    public string TargetId { get; }

    /// <summary>Gets the semantic operation requested.</summary>
    public GuiInteractionKind Kind { get; }

    /// <summary>Gets the lifecycle phase of this request.</summary>
    public GuiInteractionPhase Phase { get; }

    /// <summary>Gets the producer-supplied sequence for stale or out-of-order update detection.</summary>
    public long Sequence { get; }

    /// <summary>Gets the optional point in an explicitly identified semantic coordinate space.</summary>
    public GuiSpatialPoint? Position { get; }

    /// <summary>
    /// Gets the optional world-space presentation surface that produced this interaction.
    /// This is correlation/provenance, not proof of a spatial hit or permission to mutate state.
    /// </summary>
    public string? SurfaceId { get; }
}