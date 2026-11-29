using System;
using System.Collections.Generic;
using System.Globalization;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>Builds a renderer-neutral GUI workbench from an execution-owned observation.</summary>
/// <remarks>
/// This builder only projects a snapshot. It does not start, advance, cancel, schedule, or
/// otherwise mutate execution. Command identifiers are inert until a platform host supplies
/// an explicit dispatcher to its renderer and authorizes each command.
/// </remarks>
public static class ExecutionHubGuiBuilder
{
    /// <summary>Creates a semantic workbench for the supplied immutable execution snapshot.</summary>
    public static GuiNode Build(ExecutionHubSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        var root = GuiBuilder.Create("Panel", "execution-hub")
            .Text(snapshot.Title)
            .Property("role", "region")
            .Property("aria-label", "Execution workbench")
            .Property("data-run-id", snapshot.RunId);

        root.Child("Text", "execution-status", node => node
            .Text(snapshot.Status.ToString())
            .Property("data-status", snapshot.Status.ToString().ToLowerInvariant()));

        root.Child("Text", "execution-owner", node => node
            .Text($"Execution owner: {snapshot.ExecutionOwner}"));

        if (snapshot.SubmittedAt.HasValue)
            root.Child("Text", "execution-submitted-at", node => node
                .Text($"Submitted: {snapshot.SubmittedAt.Value.ToString("O", CultureInfo.InvariantCulture)}"));

        if (snapshot.StartedAt.HasValue)
            root.Child("Text", "execution-started-at", node => node
                .Text($"Started: {snapshot.StartedAt.Value.ToString("O", CultureInfo.InvariantCulture)}"));

        if (snapshot.CompletedAt.HasValue)
            root.Child("Text", "execution-completed-at", node => node
                .Text($"Completed: {snapshot.CompletedAt.Value.ToString("O", CultureInfo.InvariantCulture)}"));

        if (!string.IsNullOrWhiteSpace(snapshot.Summary))
            root.Child("Text", "execution-summary", node => node.Text(snapshot.Summary));

        if (!string.IsNullOrWhiteSpace(snapshot.Phase))
            root.Child("Text", "execution-phase", node => node
                .Text($"Phase: {snapshot.Phase}"));

        if (snapshot.CompletedUnits.HasValue && snapshot.TotalUnits.HasValue)
        {
            root.Child("Progress", "execution-progress", node => node
                .Property("value", snapshot.CompletedUnits.Value.ToString(CultureInfo.InvariantCulture))
                .Property("max", snapshot.TotalUnits.Value.ToString(CultureInfo.InvariantCulture))
                .Property("aria-label", "Execution progress"));
        }

        if (!string.IsNullOrWhiteSpace(snapshot.Result))
            root.Child("Text", "execution-result", node => node.Text($"Result: {snapshot.Result}"));

        if (!string.IsNullOrWhiteSpace(snapshot.Failure))
            root.Child("Text", "execution-failure", node => node
                .Text($"Failure: {snapshot.Failure}")
                .Property("role", "alert"));

        if (snapshot.Actions.Count > 0)
        {
            root.Child("Panel", "execution-actions", actions =>
            {
                actions.Text("Available actions");
                foreach (var action in snapshot.Actions)
                {
                    actions.Child("Button", $"action-{action.CommandId}", button =>
                    {
                        button.Text(action.Label);
                        button.Property("data-command-id", action.CommandId);
                        if (action.IsEnabled)
                            button.WithOnClick(action.CommandId);
                        else
                            button.Property("disabled", "true");
                    });
                }
            });
        }

        return root.Build();
    }
}
