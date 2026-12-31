using System.Security;

namespace TheSingularityWorkshop.GUI.SVG;

/// <summary>
/// Produces a deterministic, static SVG course plate from an evidence/progression snapshot.
/// Animation is intentionally a later presentation layer; this renderer never creates evidence.
/// </summary>
public sealed class SvgMachineCourseRenderer
{
    private const double CardWidth = 232;
    private const double CardHeight = 126;
    private const double HorizontalStep = 274;
    private const double LaneHeight = 194;
    private const double Left = 36;
    private const double Top = 76;

    public string Render(SvgMachineCourseSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        Validate(snapshot);

        var stages = snapshot.Lanes.SelectMany((lane, laneIndex) =>
            lane.Stages.Select((stage, stageIndex) => new PositionedStage(
                stage, lane, laneIndex, stageIndex,
                Left + stageIndex * HorizontalStep,
                Top + laneIndex * LaneHeight))).ToArray();
        var byId = stages.ToDictionary(x => x.Stage.Id, StringComparer.Ordinal);
        var width = Math.Max(520, Left * 2 + stages.Max(x => x.X + CardWidth - Left) + 100);
        var height = Math.Max(230, Top + (snapshot.Lanes.Count - 1) * LaneHeight + CardHeight + 58);
        var output = new System.Text.StringBuilder();

        output.Append($"""<svg xmlns="http://www.w3.org/2000/svg" role="img" aria-labelledby="course-title course-desc" viewBox="0 0 {width:0} {height:0}" width="{width:0}" height="{height:0}">""");
        output.Append("<title id=\"course-title\">").Append(E(snapshot.Title)).Append("</title>");
        output.Append("<desc id=\"course-desc\">A deterministic machine course. Stage status and knight progress are supplied by the consumer.</desc>");
        output.Append("<defs><marker id=\"course-arrow\" markerWidth=\"8\" markerHeight=\"8\" refX=\"7\" refY=\"4\" orient=\"auto\"><path d=\"M0 0 L8 4 L0 8 Z\" fill=\"#64748b\"/></marker></defs>");
        output.Append("<rect width=\"100%\" height=\"100%\" fill=\"#0b1220\"/>");
        output.Append("<text x=\"36\" y=\"36\" fill=\"#f8fafc\" font-size=\"20\" font-family=\"sans-serif\" font-weight=\"700\">").Append(E(snapshot.Title)).Append("</text>");
        if (!string.IsNullOrWhiteSpace(snapshot.EvidenceCommit))
            output.Append("<text x=\"36\" y=\"56\" fill=\"#94a3b8\" font-size=\"10\" font-family=\"monospace\">Evidence SHA: ").Append(E(snapshot.EvidenceCommit)).Append("</text>");

        foreach (var lane in snapshot.Lanes.Select((value, index) => (value, index)))
        {
            var y = Top + lane.index * LaneHeight - 26;
            output.Append("<text x=\"36\" y=\"").Append(y).Append("\" fill=\"#cbd5e1\" font-size=\"12\" font-family=\"sans-serif\" font-weight=\"700\">").Append(E(lane.value.Title)).Append("</text>");
            for (var i = 0; i < lane.value.Stages.Count - 1; i++)
                AppendEdge(output, byId[lane.value.Stages[i].Id], byId[lane.value.Stages[i + 1].Id], null);
        }

        foreach (var transition in snapshot.Transitions)
            AppendEdge(output, byId[transition.FromStageId], byId[transition.ToStageId], transition.Label);

        foreach (var item in stages)
            AppendCard(output, item, string.Equals(snapshot.KnightStageId, item.Stage.Id, StringComparison.Ordinal));

        if (snapshot.Progress == SvgMachineCourseProgress.Complete)
        {
            var last = stages.OrderBy(x => x.X).ThenBy(x => x.Y).Last();
            var gx = last.X + CardWidth + 34;
            output.Append("<g aria-label=\"Course goal reached\"><path d=\"M").Append(gx).Append(" ").Append(last.Y + 18).Append(" v78\" stroke=\"#fbbf24\" stroke-width=\"4\"/><path d=\"M").Append(gx + 2).Append(" ").Append(last.Y + 20).Append(" h48 l-12 14 h-36 Z\" fill=\"#fbbf24\"/><text x=\"").Append(gx).Append("\" y=\"").Append(last.Y + 116).Append("\" fill=\"#fbbf24\" font-size=\"11\">GOAL</text></g>");
        }
        output.Append("</svg>");
        return output.ToString();
    }

    private static void Validate(SvgMachineCourseSnapshot snapshot)
    {
        if (string.IsNullOrWhiteSpace(snapshot.Id) || string.IsNullOrWhiteSpace(snapshot.Title))
            throw new ArgumentException("Course id and title are required.", nameof(snapshot));
        if (!Enum.IsDefined(snapshot.Progress))
            throw new ArgumentOutOfRangeException(nameof(snapshot), "Course progress must be a defined value.");
        if (snapshot.Lanes is null || snapshot.Lanes.Count == 0)
            throw new ArgumentException("At least one course lane is required.", nameof(snapshot));

        var laneIds = new HashSet<string>(StringComparer.Ordinal);
        var stageIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var lane in snapshot.Lanes)
        {
            if (lane is null)
                throw new ArgumentException("Course lanes cannot contain null entries.", nameof(snapshot));
            if (string.IsNullOrWhiteSpace(lane.Id) || !laneIds.Add(lane.Id) ||
                string.IsNullOrWhiteSpace(lane.Title) || lane.Stages is null || lane.Stages.Count == 0)
                throw new ArgumentException("Every lane requires a unique id, title, and at least one stage.", nameof(snapshot));
            foreach (var stage in lane.Stages)
            {
                if (stage is null)
                    throw new ArgumentException("Course stages cannot contain null entries.", nameof(snapshot));
                if (string.IsNullOrWhiteSpace(stage.Id) || !stageIds.Add(stage.Id))
                    throw new ArgumentException($"Stage ids must be non-empty and unique: '{stage.Id}'.", nameof(snapshot));
                if (string.IsNullOrWhiteSpace(stage.Repository) || string.IsNullOrWhiteSpace(stage.Machine) || string.IsNullOrWhiteSpace(stage.Archetype))
                    throw new ArgumentException($"Stage '{stage.Id}' requires repository, machine, and explicit archetype labels.", nameof(snapshot));
                if (!Enum.IsDefined(stage.Status))
                    throw new ArgumentOutOfRangeException(nameof(snapshot), $"Stage '{stage.Id}' has an undefined status value.");
            }
        }

        foreach (var transition in snapshot.Transitions ?? throw new ArgumentException("Transitions cannot be null.", nameof(snapshot)))
        {
            if (transition is null)
                throw new ArgumentException("Course transitions cannot contain null entries.", nameof(snapshot));
            if (!stageIds.Contains(transition.FromStageId) || !stageIds.Contains(transition.ToStageId) ||
                transition.FromStageId == transition.ToStageId)
                throw new ArgumentException("Transitions must connect two distinct stages in this course.", nameof(snapshot));
        }

        if (snapshot.Progress is SvgMachineCourseProgress.Active or SvgMachineCourseProgress.Halted)
        {
            if (snapshot.KnightStageId is null || !stageIds.Contains(snapshot.KnightStageId))
                throw new ArgumentException("Active or halted progress requires a valid knight stage id.", nameof(snapshot));
        }
        if (snapshot.Progress == SvgMachineCourseProgress.Complete &&
            snapshot.Lanes.SelectMany(x => x.Stages).Any(x => x.Required && x.Status != SvgMachineStageStatus.Passed))
            throw new ArgumentException("A course can be complete only when every required stage is explicitly Passed.", nameof(snapshot));
    }

    private static void AppendEdge(System.Text.StringBuilder output, PositionedStage from, PositionedStage to, string? label)
    {
        var x1 = from.X + CardWidth;
        var y1 = from.Y + CardHeight / 2;
        var x2 = to.X;
        var y2 = to.Y + CardHeight / 2;
        var mid = (x1 + x2) / 2;
        output.Append("<path d=\"M").Append(x1).Append(' ').Append(y1).Append(" C").Append(mid).Append(' ').Append(y1).Append(' ').Append(mid).Append(' ').Append(y2).Append(' ').Append(x2).Append(' ').Append(y2).Append("\" fill=\"none\" stroke=\"#64748b\" stroke-width=\"2\" marker-end=\"url(#course-arrow)\"/>");
        if (!string.IsNullOrWhiteSpace(label))
            output.Append("<text x=\"").Append(mid).Append("\" y=\"").Append((y1 + y2) / 2 - 7).Append("\" fill=\"#cbd5e1\" font-size=\"10\" text-anchor=\"middle\">").Append(E(label)).Append("</text>");
    }

    private static void AppendCard(System.Text.StringBuilder output, PositionedStage item, bool knightHere)
    {
        var (stroke, fill, state) = item.Stage.Status switch
        {
            SvgMachineStageStatus.BuildFailed => ("#ef4444", "#3b1118", "BUILD FAILED"),
            SvgMachineStageStatus.RuntimeError => ("#f97316", "#3b2112", "RUNTIME ERROR"),
            SvgMachineStageStatus.Testing => ("#38bdf8", "#102b3d", "TESTING"),
            SvgMachineStageStatus.Gauntlet => ("#c084fc", "#2b1742", "GAUNTLET"),
            SvgMachineStageStatus.Passed => ("#22c55e", "#102d22", "PASSED"),
            SvgMachineStageStatus.Stale => ("#f59e0b", "#332711", "STALE EVIDENCE"),
            SvgMachineStageStatus.Pending => ("#64748b", "#1e293b", "PENDING"),
            SvgMachineStageStatus.Skipped => ("#94a3b8", "#1e293b", "SKIPPED"),
            SvgMachineStageStatus.NotApplicable => ("#94a3b8", "#1e293b", "NOT APPLICABLE"),
            _ => ("#64748b", "#172033", "UNKNOWN")
        };
        var x = item.X;
        var y = item.Y;
        output.Append("<g>");
        output.Append("<rect x=\"").Append(x).Append("\" y=\"").Append(y).Append("\" width=\"").Append(CardWidth).Append("\" height=\"").Append(CardHeight).Append("\" rx=\"12\" fill=\"").Append(fill).Append("\" stroke=\"").Append(knightHere ? "#fbbf24" : stroke).Append("\" stroke-width=\"").Append(knightHere ? "4" : "2").Append("\"/>");
        output.Append("<text x=\"").Append(x + 14).Append("\" y=\"").Append(y + 22).Append("\" fill=\"#f8fafc\" font-size=\"13\" font-family=\"sans-serif\" font-weight=\"700\">").Append(E(item.Stage.Repository)).Append("</text>");
        output.Append("<text x=\"").Append(x + 14).Append("\" y=\"").Append(y + 43).Append("\" fill=\"#cbd5e1\" font-size=\"11\">").Append(E(item.Stage.Machine)).Append(" · ").Append(E(item.Stage.Archetype)).Append("</text>");
        output.Append("<rect x=\"").Append(x + 14).Append("\" y=\"").Append(y + 57).Append("\" width=\"").Append(CardWidth - 28).Append("\" height=\"22\" rx=\"6\" fill=\"").Append(stroke).Append("\" opacity=\"0.2\"/>");
        output.Append("<text x=\"").Append(x + 23).Append("\" y=\"").Append(y + 72).Append("\" fill=\"").Append(stroke).Append("\" font-size=\"10\" font-weight=\"700\">").Append(state).Append("</text>");
        if (!string.IsNullOrWhiteSpace(item.Stage.Detail))
            output.Append("<text x=\"").Append(x + 14).Append("\" y=\"").Append(y + 98).Append("\" fill=\"#cbd5e1\" font-size=\"10\">").Append(E(item.Stage.Detail)).Append("</text>");
        output.Append("<text x=\"").Append(x + CardWidth - 14).Append("\" y=\"").Append(y + CardHeight - 10).Append("\" fill=\"#94a3b8\" font-size=\"9\" text-anchor=\"end\">").Append(item.Stage.Required ? "REQUIRED GATE" : "OPTIONAL").Append("</text>");
        if (knightHere)
        {
            var kx = x + CardWidth - 22;
            output.Append("<g aria-label=\"Knight progression marker\"><circle cx=\"").Append(kx).Append("\" cy=\"").Append(y + 22).Append("\" r=\"9\" fill=\"#fbbf24\"/><path d=\"M").Append(kx - 4).Append(' ').Append(y + 22).Append(" l3 4 6 -8\" fill=\"none\" stroke=\"#422006\" stroke-width=\"2\"/></g>");
        }
        output.Append("</g>");
    }

    private static string E(string value) => SecurityElement.Escape(value) ?? string.Empty;

    private sealed record PositionedStage(SvgMachineCourseStage Stage, SvgMachineCourseLane Lane, int LaneIndex, int StageIndex, double X, double Y);
}
