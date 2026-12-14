namespace TheSingularityWorkshop.GUI.SVG;

/// <summary>
/// Evidence state supplied by the course owner. The renderer never derives one state from another.
/// </summary>
public enum SvgMachineStageStatus
{
    Unknown,
    Stale,
    Pending,
    Skipped,
    NotApplicable,
    BuildFailed,
    RuntimeError,
    Testing,
    Gauntlet,
    Passed
}

/// <summary>Presentation-level progress supplied independently from evidence.</summary>
public enum SvgMachineCourseProgress
{
    Unknown,
    Active,
    Halted,
    Complete
}

/// <summary>
/// A renderer-neutral snapshot of a multi-lane machine course. Repository, ADP membership,
/// ordering, evidence provenance, and progression are supplied by the consumer.
/// </summary>
public sealed record SvgMachineCourseSnapshot(
    string Id,
    string Title,
    IReadOnlyList<SvgMachineCourseLane> Lanes,
    IReadOnlyList<SvgMachineCourseTransition> Transitions,
    SvgMachineCourseProgress Progress = SvgMachineCourseProgress.Unknown,
    string? KnightStageId = null,
    string? EvidenceCommit = null);

/// <summary>A named lane; stage order within the lane is explicit and significant.</summary>
public sealed record SvgMachineCourseLane(
    string Id,
    string Title,
    IReadOnlyList<SvgMachineCourseStage> Stages);

/// <summary>
/// A stage visual. Archetype is an explicit consumer-provided key, never inferred from a repository name.
/// </summary>
public sealed record SvgMachineCourseStage(
    string Id,
    string Repository,
    string Machine,
    string Archetype,
    SvgMachineStageStatus Status,
    string? Detail = null,
    bool Required = true);

/// <summary>An explicit connection between stages, including transitions between lanes.</summary>
public sealed record SvgMachineCourseTransition(
    string FromStageId,
    string ToStageId,
    string? Label = null);
