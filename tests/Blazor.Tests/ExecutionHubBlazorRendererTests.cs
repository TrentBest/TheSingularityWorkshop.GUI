using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Components.Web;
using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Blazor.Tests;

public sealed class ExecutionHubBlazorRendererTests
{
    [Fact]
    public void Workbench_renders_native_progress_and_dispatches_only_declared_host_intents()
    {
        string? dispatched = null;
        var snapshot = new ExecutionHubSnapshot(
            "run-42",
            "Experience build",
            "Foundry",
            ExecutionHubRunStatus.Running,
            completedUnits: 2,
            totalUnits: 5,
            actions: new[]
            {
                new ExecutionHubAction("workflow.cancel", "Cancel"),
                new ExecutionHubAction("workflow.inspect", "Inspect", isEnabled: false)
            });
        var tree = ExecutionHubGuiBuilder.Build(snapshot);
        var builder = new RenderTreeBuilder();

        BlazorGuiRenderer.Render(tree, commandId => dispatched = commandId)(builder);

        var frames = builder.GetFrames().Array;
        Assert.Contains(frames, frame =>
            frame.FrameType == RenderTreeFrameType.Element && frame.ElementName == "progress");
        Assert.Equal("2", FindAttribute(frames, "value"));
        Assert.Equal("5", FindAttribute(frames, "max"));

        var clickFrame = frames.Single(frame =>
            frame.FrameType == RenderTreeFrameType.Attribute && frame.AttributeName == "onclick");
        var callback = Assert.IsType<Action<MouseEventArgs>>(clickFrame.AttributeValue);
        callback(new MouseEventArgs());

        Assert.Equal("workflow.cancel", dispatched);
        Assert.DoesNotContain(frames, frame =>
            frame.FrameType == RenderTreeFrameType.Attribute &&
            frame.AttributeName == "onClickCommand");
    }

    [Fact]
    public void Workbench_without_host_dispatcher_does_not_expose_click_handlers()
    {
        var snapshot = new ExecutionHubSnapshot(
            "run",
            "Experience build",
            "Foundry",
            ExecutionHubRunStatus.Accepted,
            actions: new[] { new ExecutionHubAction("workflow.start", "Start") });
        var builder = new RenderTreeBuilder();

        BlazorGuiRenderer.Render(ExecutionHubGuiBuilder.Build(snapshot))(builder);

        Assert.DoesNotContain(builder.GetFrames().Array, frame =>
            frame.FrameType == RenderTreeFrameType.Attribute && frame.AttributeName == "onclick");
    }

    private static string? FindAttribute(RenderTreeFrame[] frames, string name)
    {
        foreach (var frame in frames)
        {
            if (frame.FrameType == RenderTreeFrameType.Attribute && frame.AttributeName == name)
                return frame.AttributeValue?.ToString();
        }

        return null;
    }
}
