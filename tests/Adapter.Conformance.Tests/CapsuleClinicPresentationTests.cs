using System.Linq;
using System.Xml.Linq;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.RenderTree;
using TheSingularityWorkshop.GUI.Tests.Shared;
using TheSingularityWorkshop.Workshop.Gui;
using TheSingularityWorkshop.Workshop.Gui.Svg;
using Xunit;

namespace TheSingularityWorkshop.GUI.Adapter.Conformance.Tests;

public sealed class CapsuleClinicPresentationTests
{
    [Fact]
    public void Snapshot_builds_a_complete_semantic_experience_projection()
    {
        var tree = CapsuleClinicPresentation.Build(new CapsuleClinicSnapshot(
            Score: 120,
            Level: 3,
            Progress: 45,
            Player: "Ada",
            Room: "Clinic 7",
            Connected: true,
            Paused: false));

        Assert.Equal("Capsule Clinic", tree.Find("experience.title").Text);
        Assert.Equal("Player: Ada", tree.Find("status.player").Text);
        Assert.Equal("Room: Clinic 7", tree.Find("status.room").Text);
        Assert.Equal("Connected", tree.Find("status.connection").Text);
        Assert.Equal("Score: 120", tree.Find("metrics.score").Text);
        Assert.Equal("Level: 3", tree.Find("metrics.level").Text);
        Assert.Equal("Progress: 45%", tree.Find("metrics.progress").Text);
        Assert.Equal("Red / Blue", tree.Find("preview.value").Text);
        Assert.Equal("Pause", tree.Find("control.pause").Text);
        Assert.Equal("capsule.pause", tree.Find("control.pause").Properties["onClickCommand"]);
        Assert.Equal("capsule.cell.select.0.0", tree.Find("board.cell.0.0").Properties["onClickCommand"]);
    }

    [Fact]
    public void Blazor_and_svg_manifest_the_same_fixture_with_stable_identity_and_content()
    {
        var tree = CapsuleClinicPresentation.Build(new CapsuleClinicSnapshot(
            Score: 120,
            Level: 3,
            Progress: 45,
            Player: "Ada",
            Room: "Clinic 7",
            Connected: true,
            Paused: false));

        var blazor = new RenderTreeBuilder();
        BlazorGuiRenderer.Render(tree, _ => { })(blazor);
        var frames = blazor.GetFrames().Array;
        var blazorIds = frames
            .Where(frame => frame.FrameType == RenderTreeFrameType.Attribute && frame.AttributeName == "id")
            .Select(frame => (string)frame.AttributeValue!)
            .ToArray();
        var blazorText = frames
            .Where(frame => frame.FrameType == RenderTreeFrameType.Text)
            .Select(frame => frame.TextContent)
            .ToArray();

        var svg = XDocument.Parse(new SvgGuiRenderer().Render(tree));
        XNamespace ns = "http://www.w3.org/2000/svg";
        var svgIds = svg.Root!.DescendantsAndSelf()
            .Select(element => (string?)element.Attribute("id"))
            .Where(id => id is not null)
            .Cast<string>()
            .ToArray();
        var svgText = svg.Descendants(ns + "title").Select(element => element.Value).ToArray();

        Assert.Contains("experience.capsule-clinic", blazorIds);
        Assert.Contains("board.cell.0.0", blazorIds);
        Assert.Contains("control.pause", blazorIds);
        Assert.Contains("Capsule Clinic", blazorText);
        Assert.Contains("Score: 120", blazorText);

        Assert.Contains("experience.capsule-clinic", svgIds);
        Assert.Contains("board.cell.0.0", svgIds);
        Assert.Contains("control.pause", svgIds);
        Assert.Contains("Capsule Clinic", svgText);
        Assert.Contains("Score: 120", svgText);
    }

    [Fact]
    public void Rebuilding_from_a_new_snapshot_updates_projection_without_mutating_previous_tree()
    {
        var initial = CapsuleClinicPresentation.Build(new CapsuleClinicSnapshot(
            Score: 120, Level: 3, Progress: 45, Player: "Ada",
            Room: "Clinic 7", Connected: true, Paused: false));
        var next = CapsuleClinicPresentation.Build(new CapsuleClinicSnapshot(
            Score: 180, Level: 4, Progress: 60, Player: "Ada",
            Room: "Clinic 7", Connected: false, Paused: true,
            Error: "Connection lost"));

        Assert.Equal("Score: 120", initial.Find("metrics.score").Text);
        Assert.Equal("Pause", initial.Find("control.pause").Text);
        Assert.Equal("capsule.pause", initial.Find("control.pause").Properties["onClickCommand"]);

        Assert.Equal("Score: 180", next.Find("metrics.score").Text);
        Assert.Equal("Progress: 60%", next.Find("metrics.progress").Text);
        Assert.Equal("Disconnected", next.Find("status.connection").Text);
        Assert.Equal("Resume", next.Find("control.pause").Text);
        Assert.Equal("capsule.resume", next.Find("control.pause").Properties["onClickCommand"]);
        Assert.Equal("Connection lost", next.Find("experience.error").Text);
    }
}
