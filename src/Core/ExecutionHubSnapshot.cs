using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>Lifecycle states reported by an execution owner to a GUI host.</summary>
public enum ExecutionHubRunStatus
{
    Accepted,
    Running,
    Succeeded,
    Failed,
    Cancelled,
    TimedOut,
    Invalid
}

/// <summary>A user intent exposed by the execution owner and routed by the host.</summary>
public sealed class ExecutionHubAction
{
    public ExecutionHubAction(string commandId, string label, bool isEnabled = true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(commandId);
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        CommandId = commandId;
        Label = label;
        IsEnabled = isEnabled;
    }

    public string CommandId { get; }
    public string Label { get; }
    public bool IsEnabled { get; }
}

/// <summary>
/// Immutable, presentation-oriented observation of one execution. It contains no runner,
/// scheduler, mutable workflow handle, or authority to change execution state.
/// </summary>
public sealed class ExecutionHubSnapshot
{
    private readonly ReadOnlyCollection<ExecutionHubAction> _actions;

    public ExecutionHubSnapshot(
        string runId,
        string title,
        string executionOwner,
        ExecutionHubRunStatus status,
        string? summary = null,
        string? phase = null,
        long? completedUnits = null,
        long? totalUnits = null,
        string? result = null,
        string? failure = null,
        IEnumerable<ExecutionHubAction>? actions = null,
        DateTimeOffset? submittedAt = null,
        DateTimeOffset? startedAt = null,
        DateTimeOffset? completedAt = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(runId);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(executionOwner);
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));
        if (completedUnits is < 0 || totalUnits is < 0)
            throw new ArgumentOutOfRangeException(nameof(completedUnits), "Progress values cannot be negative.");
        if (completedUnits.HasValue != totalUnits.HasValue)
            throw new ArgumentException("Completed and total progress values must be supplied together.");
        if (completedUnits.HasValue && completedUnits.Value > totalUnits!.Value)
            throw new ArgumentException("Completed progress cannot exceed total progress.");
        if (status == ExecutionHubRunStatus.Failed && string.IsNullOrWhiteSpace(failure))
            throw new ArgumentException("A failed execution snapshot must include failure detail.", nameof(failure));

        var actionSnapshot = (actions ?? Enumerable.Empty<ExecutionHubAction>()).ToArray();
        if (actionSnapshot.Any(action => action is null))
            throw new ArgumentException("Actions cannot contain null entries.", nameof(actions));
        if (actionSnapshot.Select(action => action.CommandId).Distinct(StringComparer.Ordinal).Count() != actionSnapshot.Length)
            throw new ArgumentException("Action command identifiers must be unique.", nameof(actions));

        RunId = runId;
        Title = title;
        ExecutionOwner = executionOwner;
        Status = status;
        Summary = summary;
        Phase = phase;
        CompletedUnits = completedUnits;
        TotalUnits = totalUnits;
        Result = result;
        Failure = failure;
        SubmittedAt = submittedAt;
        StartedAt = startedAt;
        CompletedAt = completedAt;
        _actions = Array.AsReadOnly(actionSnapshot);
    }

    public string RunId { get; }
    public string Title { get; }
    public string ExecutionOwner { get; }
    public ExecutionHubRunStatus Status { get; }
    public string? Summary { get; }
    public string? Phase { get; }
    public long? CompletedUnits { get; }
    public long? TotalUnits { get; }
    public string? Result { get; }
    public string? Failure { get; }
    public DateTimeOffset? SubmittedAt { get; }
    public DateTimeOffset? StartedAt { get; }
    public DateTimeOffset? CompletedAt { get; }
    public IReadOnlyList<ExecutionHubAction> Actions => _actions;
}
