using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components.Web;
using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>
/// Translates host-resolved Blazor pointer events into semantic GUI interaction intents.
/// </summary>
/// <remarks>
/// This adapter deliberately does not perform hit testing, capture/release browser pointers,
/// choose a world coordinate convention, or apply domain mutations. The host supplies target
/// and position resolvers and remains responsible for browser pointer capture and authorization.
/// A resolver must return positions in the declared coordinate space; the adapter rejects
/// missing positions for move/transform lifecycles and validates event ordering before dispatch.
/// Scope the adapter and its sequence validator to one bounded viewport interaction session.
/// </remarks>
public sealed class BlazorViewportPointerAdapter
{
    private sealed record ActivePointer(
        string InteractionId,
        string TargetId,
        GuiInteractionKind Kind,
        long Sequence);

    private readonly string _interactionIdPrefix;
    private readonly string _coordinateSpaceId;
    private readonly Func<PointerEventArgs, string?> _targetResolver;
    private readonly Func<PointerEventArgs, GuiSpatialPoint?> _positionResolver;
    private readonly Action<GuiInteractionIntent> _dispatcher;
    private readonly GuiInteractionSequenceValidator _sequenceValidator;
    private readonly Dictionary<long, ActivePointer> _activePointers = new();
    private long _nextInteractionNumber;

    /// <summary>Creates a pointer adapter with explicit host-owned hit-test and coordinate resolvers.</summary>
    public BlazorViewportPointerAdapter(
        string interactionIdPrefix,
        string coordinateSpaceId,
        Func<PointerEventArgs, string?> targetResolver,
        Func<PointerEventArgs, GuiSpatialPoint?> positionResolver,
        Action<GuiInteractionIntent> dispatcher,
        GuiInteractionSequenceValidator? sequenceValidator = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(interactionIdPrefix);
        ArgumentException.ThrowIfNullOrWhiteSpace(coordinateSpaceId);
        ArgumentNullException.ThrowIfNull(targetResolver);
        ArgumentNullException.ThrowIfNull(positionResolver);
        ArgumentNullException.ThrowIfNull(dispatcher);

        _interactionIdPrefix = interactionIdPrefix;
        _coordinateSpaceId = coordinateSpaceId;
        _targetResolver = targetResolver;
        _positionResolver = positionResolver;
        _dispatcher = dispatcher;
        _sequenceValidator = sequenceValidator ?? new GuiInteractionSequenceValidator();
    }

    /// <summary>Gets the coordinate space expected from the host's position resolver.</summary>
    public string CoordinateSpaceId => _coordinateSpaceId;

    /// <summary>Gets the number of pointer interactions currently active in this adapter.</summary>
    public int ActivePointerCount => _activePointers.Count;

    /// <summary>Begins an interaction after the host resolves a stable target.</summary>
    public bool TryBegin(
        PointerEventArgs pointer,
        GuiInteractionKind kind,
        out GuiInteractionIntent? intent)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        intent = null;

        if (_activePointers.ContainsKey(pointer.PointerId))
            return false;

        var targetId = _targetResolver(pointer);
        if (string.IsNullOrWhiteSpace(targetId))
            return false;

        var position = ResolvePosition(pointer);
        if (RequiresPosition(kind) && position is null)
            return false;

        var interactionNumber = checked(++_nextInteractionNumber);
        var interactionId = $"{_interactionIdPrefix}:{pointer.PointerId}:{interactionNumber}";
        var candidate = new GuiInteractionIntent(
            interactionId, targetId, kind, GuiInteractionPhase.Begin, 0, position);

        if (!_sequenceValidator.TryAccept(candidate, out _))
            return false;

        _activePointers.Add(pointer.PointerId,
            new ActivePointer(interactionId, targetId, kind, Sequence: 0));
        intent = candidate;
        _dispatcher(candidate);
        return true;
    }

    /// <summary>Dispatches an intermediate pointer update for an active interaction.</summary>
    public bool TryUpdate(PointerEventArgs pointer, out GuiInteractionIntent? intent)
        => TryContinue(pointer, GuiInteractionPhase.Update, out intent);

    /// <summary>Commits an active interaction and releases its adapter-side pointer state.</summary>
    public bool TryCommit(PointerEventArgs pointer, out GuiInteractionIntent? intent)
        => TryFinish(pointer, GuiInteractionPhase.Commit, out intent);

    /// <summary>Cancels an active interaction without requiring a final semantic position.</summary>
    public bool TryCancel(PointerEventArgs pointer, out GuiInteractionIntent? intent)
        => TryFinish(pointer, GuiInteractionPhase.Cancel, out intent);

    /// <summary>
    /// Cancels every interaction still active in this adapter, for example when its viewport
    /// is being disposed. The host must separately release any browser pointer captures.
    /// </summary>
    /// <returns>The number of cancellation intents accepted and dispatched.</returns>
    public int CancelAll()
    {
        var pointerIds = new List<long>(_activePointers.Keys);
        var cancelled = 0;

        foreach (var pointerId in pointerIds)
        {
            if (TryCancel(new PointerEventArgs { PointerId = pointerId }, out _))
                cancelled++;
        }

        return cancelled;
    }

    private bool TryContinue(
        PointerEventArgs pointer,
        GuiInteractionPhase phase,
        out GuiInteractionIntent? intent)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        intent = null;
        if (!_activePointers.TryGetValue(pointer.PointerId, out var active))
            return false;

        var position = ResolvePosition(pointer);
        if (RequiresPosition(active.Kind) && position is null)
            return false;

        var candidate = new GuiInteractionIntent(
            active.InteractionId, active.TargetId, active.Kind, phase,
            checked(active.Sequence + 1), position);

        if (!_sequenceValidator.TryAccept(candidate, out _))
            return false;

        _activePointers[pointer.PointerId] = active with { Sequence = candidate.Sequence };
        intent = candidate;
        _dispatcher(candidate);
        return true;
    }

    private bool TryFinish(
        PointerEventArgs pointer,
        GuiInteractionPhase phase,
        out GuiInteractionIntent? intent)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        intent = null;
        if (!_activePointers.TryGetValue(pointer.PointerId, out var active))
            return false;

        var position = phase == GuiInteractionPhase.Cancel ? null : ResolvePosition(pointer);
        if (phase != GuiInteractionPhase.Cancel && RequiresPosition(active.Kind) && position is null)
            return false;

        var candidate = new GuiInteractionIntent(
            active.InteractionId, active.TargetId, active.Kind, phase,
            checked(active.Sequence + 1), position);

        if (!_sequenceValidator.TryAccept(candidate, out _))
            return false;

        _activePointers.Remove(pointer.PointerId);
        intent = candidate;
        _dispatcher(candidate);
        return true;
    }

    private GuiSpatialPoint? ResolvePosition(PointerEventArgs pointer)
    {
        var position = _positionResolver(pointer);
        if (position is GuiSpatialPoint point
            && (!point.IsValid || !string.Equals(
                point.CoordinateSpaceId, _coordinateSpaceId, StringComparison.Ordinal)))
            throw new ArgumentException(
                $"The position resolver must return a valid point in coordinate space '{_coordinateSpaceId}'.",
                nameof(pointer));
        return position;
    }

    private static bool RequiresPosition(GuiInteractionKind kind)
        => kind is GuiInteractionKind.Move or GuiInteractionKind.Transform;
}
