using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Core.Tests;

public sealed class ExecutionHubGuiBuilderTests
{
    [Fact]
    public void Build_projects_execution_observation_without_mutating_it()
    {
        var snapshot = new ExecutionHubSnapshot(
            runId: "run-42",
            title: "Workshop: Build experience",
            executionOwner: "Foundry.WorkflowExecutionCoordinator",
            status: ExecutionHubRunStatus.Running,
            summary: "Building the selected experience.",
            phase: "Compile",
            completedUnits: 3,
            totalUnits: 8,
            actions: new[]
            {
                new ExecutionHubAction("workflow.cancel", "Cancel"),
                new ExecutionHubAction("workflow.inspect", "Inspect", isEnabled: false)
            });

        var tree = ExecutionHubGuiBuilder.Build(snapshot);

        Assert.Equal("run-42", tree.Properties["data-run-id"]);
        Assert.Equal("Running", tree.Find("execution-status").Text);
        Assert.Equal("Execution owner: Foundry.WorkflowExecutionCoordinator", tree.Find("execution-owner").Text);
        Assert.Equal("Phase: Compile", tree.Find("execution-phase").Text);
        Assert.Equal("3", tree.Find("execution-progress").Properties["value"]);
        Assert.Equal("8", tree.Find("execution-progress").Properties["max"]);
        Assert.Equal("workflow.cancel", tree.Find("action-workflow.cancel").Properties["onClickCommand"]);
        Assert.False(tree.Find("action-workflow.inspect").Properties.ContainsKey("onClickCommand"));
        Assert.Equal("true", tree.Find("action-workflow.inspect").Properties["disabled"]);
        Assert.Equal(ExecutionHubRunStatus.Running, snapshot.Status);
    }

    [Fact]
    public void Build_projects_failure_as_an_accessible_alert()
    {
        var snapshot = new ExecutionHubSnapshot(
            "run-failed",
            "Experience build",
            "Foundry",
            ExecutionHubRunStatus.Failed,
            failure: "A required dependency was not available.");

        var tree = ExecutionHubGuiBuilder.Build(snapshot);
        var failure = tree.Find("execution-failure");

        Assert.Equal("Failure: A required dependency was not available.", failure.Text);
        Assert.Equal("alert", failure.Properties["role"]);
    }

    [Fact]
    public void Snapshot_rejects_failed_status_without_failure_detail()
    {
        Assert.Throws<ArgumentException>(() => new ExecutionHubSnapshot(
            "run-failed", "Build", "Foundry", ExecutionHubRunStatus.Failed));
    }

    [Fact]
    public void Snapshot_rejects_inconsistent_progress()
    {
        Assert.Throws<ArgumentException>(() => new ExecutionHubSnapshot(
            "run", "Build", "Foundry", ExecutionHubRunStatus.Running,
            completedUnits: 2));

        Assert.Throws<ArgumentException>(() => new ExecutionHubSnapshot(
            "run", "Build", "Foundry", ExecutionHubRunStatus.Running,
            completedUnits: 4, totalUnits: 3));
    }

    [Fact]
    public void Snapshot_rejects_duplicate_action_command_ids()
    {
        Assert.Throws<ArgumentException>(() => new ExecutionHubSnapshot(
            "run",
            "Build",
            "Foundry",
            ExecutionHubRunStatus.Accepted,
            actions: new[]
            {
                new ExecutionHubAction("workflow.start", "Start"),
                new ExecutionHubAction("workflow.start", "Start again")
            }));
    }

    [Fact]
    public void Build_rejects_null_snapshot()
    {
        Assert.Throws<ArgumentNullException>(() => ExecutionHubGuiBuilder.Build(null!));
    }
    [Fact]
    public void Build_preserves_execution_timeout_as_a_distinct_terminal_status()
    {
        var snapshot = new ExecutionHubSnapshot(
            "run-timeout", "Experience build", "Foundry", ExecutionHubRunStatus.TimedOut,
            summary: "The execution owner reported a timeout.");

        var tree = ExecutionHubGuiBuilder.Build(snapshot);

        Assert.Equal("TimedOut", tree.Find("execution-status").Text);
        Assert.Equal("timedout", tree.Find("execution-status").Properties["data-status"]);
    }
    [Fact]
    public void Build_projects_execution_owner_timestamps_without_inventing_missing_values()
    {
        var submitted = new DateTimeOffset(2026, 11, 29, 20, 0, 0, TimeSpan.Zero);
        var started = submitted.AddMinutes(1);
        var snapshot = new ExecutionHubSnapshot(
            "run-timestamps",
            "Experience build",
            "Foundry",
            ExecutionHubRunStatus.Running,
            submittedAt: submitted,
            startedAt: started);

        var tree = ExecutionHubGuiBuilder.Build(snapshot);

        Assert.Equal($"Submitted: {submitted:O}", tree.Find("execution-submitted-at").Text);
        Assert.Equal($"Started: {started:O}", tree.Find("execution-started-at").Text);
        Assert.False(tree.TryFind("execution-completed-at", out _));
    }
}
