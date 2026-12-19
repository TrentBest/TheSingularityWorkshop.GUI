using System;
using System.Collections.Generic;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>Explains why an interaction lifecycle event was rejected.</summary>
public enum GuiInteractionSequenceRejection
{
    /// <summary>The intent was accepted.</summary>
    None,
    /// <summary>The interaction has not begun in this validator's session.</summary>
    UnknownInteraction,
    /// <summary>An interaction identity was begun more than once.</summary>
    DuplicateBegin,
    /// <summary>The target changed during one interaction lifecycle.</summary>
    TargetMismatch,
    /// <summary>The semantic operation changed during one interaction lifecycle.</summary>
    KindMismatch,
    /// <summary>The world-space presentation surface changed during one interaction lifecycle.</summary>
    SurfaceMismatch,
    /// <summary>The producer sequence was not strictly increasing.</summary>
    SequenceNotIncreasing,
    /// <summary>The interaction had already committed or been cancelled.</summary>
    InteractionAlreadyTerminal
}

/// <summary>
/// Validates ordering and identity consistency for semantic interaction lifecycles.
/// </summary>
/// <remarks>
/// This helper is an optional, thread-safe protocol guard. It does not authenticate users,
/// resolve targets, validate permissions, interpret coordinate spaces, or mutate domain state.
/// Keep an instance scoped to a bounded host interaction session; completed interaction IDs
/// are retained as tombstones so replayed begin events cannot silently reopen them.
/// </remarks>
public sealed class GuiInteractionSequenceValidator
{
    private sealed record Entry(string TargetId, string? SurfaceId, GuiInteractionKind Kind, long Sequence, bool IsTerminal);

    private readonly object _sync = new();
    private readonly Dictionary<string, Entry> _entries = new(StringComparer.Ordinal);

    /// <summary>
    /// Ends the current validation session and releases active interaction state and replay tombstones.
    /// </summary>
    /// <remarks>
    /// Call only when the host has ended the session and will no longer accept events from its
    /// producers. Interaction IDs are protected against replay only within one validator session;
    /// producers should use fresh IDs when a new session begins.
    /// </remarks>
    public void ResetSession()
    {
        lock (_sync)
        {
            _entries.Clear();
        }
    }

    /// <summary>Attempts to accept the next event in an interaction lifecycle.</summary>
    public bool TryAccept(
        GuiInteractionIntent intent,
        out GuiInteractionSequenceRejection rejection)
    {
        ArgumentNullException.ThrowIfNull(intent);

        lock (_sync)
        {
            if (!_entries.TryGetValue(intent.InteractionId, out var current))
            {
                if (intent.Phase != GuiInteractionPhase.Begin)
                {
                    rejection = GuiInteractionSequenceRejection.UnknownInteraction;
                    return false;
                }

                _entries.Add(intent.InteractionId,
                    new Entry(intent.TargetId, intent.SurfaceId, intent.Kind, intent.Sequence, IsTerminal: false));
                rejection = GuiInteractionSequenceRejection.None;
                return true;
            }

            if (intent.Phase == GuiInteractionPhase.Begin)
            {
                rejection = current.IsTerminal
                    ? GuiInteractionSequenceRejection.InteractionAlreadyTerminal
                    : GuiInteractionSequenceRejection.DuplicateBegin;
                return false;
            }

            if (current.IsTerminal)
            {
                rejection = GuiInteractionSequenceRejection.InteractionAlreadyTerminal;
                return false;
            }

            if (!string.Equals(current.TargetId, intent.TargetId, StringComparison.Ordinal))
            {
                rejection = GuiInteractionSequenceRejection.TargetMismatch;
                return false;
            }

            if (!string.Equals(current.SurfaceId, intent.SurfaceId, StringComparison.Ordinal))
            {
                rejection = GuiInteractionSequenceRejection.SurfaceMismatch;
                return false;
            }

            if (current.Kind != intent.Kind)
            {
                rejection = GuiInteractionSequenceRejection.KindMismatch;
                return false;
            }

            if (intent.Sequence <= current.Sequence)
            {
                rejection = GuiInteractionSequenceRejection.SequenceNotIncreasing;
                return false;
            }

            var isTerminal = intent.Phase is GuiInteractionPhase.Commit or GuiInteractionPhase.Cancel;
            _entries[intent.InteractionId] = current with
            {
                Sequence = intent.Sequence,
                IsTerminal = isTerminal
            };

            rejection = GuiInteractionSequenceRejection.None;
            return true;
        }
    }
}