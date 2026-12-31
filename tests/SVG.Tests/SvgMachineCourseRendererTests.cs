using Xunit;
using TheSingularityWorkshop.GUI.SVG;

namespace TheSingularityWorkshop.GUI.SVG.Tests;

public sealed class SvgMachineCourseRendererTests
{
    [Fact]
    public void Render_ProducesDeterministicMultiLaneCourseWithExplicitProgress()
    {
        var snapshot = new SvgMachineCourseSnapshot(
            "adp-main", "GUI ADP",
            [
                new SvgMachineCourseLane("build", "Build and test",
                [
                    new SvgMachineCourseStage("gui", "GUI", "Renderer", "rendering", SvgMachineStageStatus.Passed),
                    new SvgMachineCourseStage("ciai", "CiAi", "Observer", "coordinator", SvgMachineStageStatus.Gauntlet)
                ]),
                new SvgMachineCourseLane("validation", "Validation",
                [
                    new SvgMachineCourseStage("physics", "Physics", "Simulation", "compute", SvgMachineStageStatus.Pending)
                ])
            ],
            [new SvgMachineCourseTransition("ciai", "physics", "handoff")],
            SvgMachineCourseProgress.Active,
            "ciai",
            "0123456789abcdef");

        var renderer = new SvgMachineCourseRenderer();
        var first = renderer.Render(snapshot);

        Assert.Equal(first, renderer.Render(snapshot));
        Assert.Contains("GUI ADP", first);
        Assert.Contains("Build and test", first);
        Assert.Contains("Validation", first);
        Assert.Contains("handoff", first);
        Assert.Contains("GAUNTLET", first);
        Assert.Contains("Evidence SHA: 0123456789abcdef", first);
        Assert.Contains("Knight progression marker", first);
    }

    [Fact]
    public void Render_RejectsCompleteCourseWhenRequiredGateHasNotPassed()
    {
        var snapshot = new SvgMachineCourseSnapshot(
            "adp", "Course",
            [new SvgMachineCourseLane("lane", "Lane",
            [new SvgMachineCourseStage("stage", "Repo", "Machine", "executor", SvgMachineStageStatus.Pending)])],
            [],
            SvgMachineCourseProgress.Complete);

        Assert.Throws<ArgumentException>(() => new SvgMachineCourseRenderer().Render(snapshot));
    }

    [Fact]
    public void Render_RejectsTransitionToUnknownStage()
    {
        var snapshot = new SvgMachineCourseSnapshot(
            "adp", "Course",
            [new SvgMachineCourseLane("lane", "Lane",
            [new SvgMachineCourseStage("stage", "Repo", "Machine", "executor", SvgMachineStageStatus.Unknown)])],
            [new SvgMachineCourseTransition("stage", "missing")]);

        Assert.Throws<ArgumentException>(() => new SvgMachineCourseRenderer().Render(snapshot));
    }

    [Fact]
    public void Render_RequiresExplicitArchetype()
    {
        var snapshot = new SvgMachineCourseSnapshot(
            "adp", "Course",
            [new SvgMachineCourseLane("lane", "Lane",
            [new SvgMachineCourseStage("stage", "Repo", "Machine", " ", SvgMachineStageStatus.Unknown)])],
            []);

        Assert.Throws<ArgumentException>(() => new SvgMachineCourseRenderer().Render(snapshot));
    }

    [Fact]
    public void Render_RejectsUndefinedCourseProgressAndStageStatus()
    {
        var undefinedProgress = Snapshot() with { Progress = (SvgMachineCourseProgress)999 };
        var undefinedStatus = Snapshot() with
        {
            Lanes = [new SvgMachineCourseLane("lane", "Lane",
                [new SvgMachineCourseStage("stage", "Repo", "Machine", "executor", (SvgMachineStageStatus)999)])]
        };

        Assert.Throws<ArgumentOutOfRangeException>(() => new SvgMachineCourseRenderer().Render(undefinedProgress));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SvgMachineCourseRenderer().Render(undefinedStatus));
    }

    [Fact]
    public void Render_RejectsDuplicateLaneIdsAndNullTransitionEntries()
    {
        var duplicateLaneIds = Snapshot() with
        {
            Lanes =
            [
                new SvgMachineCourseLane("lane", "First", [new SvgMachineCourseStage("first", "Repo", "Machine", "executor", SvgMachineStageStatus.Unknown)]),
                new SvgMachineCourseLane("lane", "Second", [new SvgMachineCourseStage("second", "Repo", "Machine", "executor", SvgMachineStageStatus.Unknown)])
            ]
        };
        var nullTransition = Snapshot() with { Transitions = [null!] };

        Assert.Throws<ArgumentException>(() => new SvgMachineCourseRenderer().Render(duplicateLaneIds));
        Assert.Throws<ArgumentException>(() => new SvgMachineCourseRenderer().Render(nullTransition));
    }

    private static SvgMachineCourseSnapshot Snapshot() =>
        new("adp", "Course",
            [new SvgMachineCourseLane("lane", "Lane",
                [new SvgMachineCourseStage("stage", "Repo", "Machine", "executor", SvgMachineStageStatus.Unknown)])],
            []);
}
