# Evidence-backed machine courses

`SvgMachineCourseRenderer` turns a consumer-supplied course snapshot into deterministic SVG. It is a presentation adapter, not an ADP engine.

## Ownership

The consumer supplies repository identity, lane membership, within-lane ordering, cross-lane transitions, machine names, explicit archetype keys, status, evidence SHA, and knight progression. GUI.SVG validates and renders those values; it does not inspect repositories, infer dependencies, run gates, or make policy decisions.

A stage's archetype is metadata. It must not be inferred from its repository name. A status is a supplied evidence projection. In particular, build success does not imply test, runtime, or Gauntlet success.

## First milestone

The initial renderer is deliberately static and deterministic:

- lanes preserve the supplied order;
- stages preserve their supplied order within each lane;
- cross-lane transitions are drawn only when explicitly supplied;
- status cards distinguish build failure, runtime error, testing, Gauntlet, passed, pending, skipped, not-applicable, stale, and unknown;
- the knight marker appears only at the supplied progression stage;
- the goal is shown only for an explicitly complete course whose required stages are all `Passed`.

Missing or inconsistent progression fails closed. An `Active` or `Halted` course must identify the knight's stage. A `Complete` course must have every required stage explicitly passed.

## Example

```csharp
var snapshot = new SvgMachineCourseSnapshot(
    "adp-main",
    "GUI ADP",
    [
        new SvgMachineCourseLane("build", "Build and test",
        [
            new SvgMachineCourseStage("gui-build", "GUI", "Build", "compiler", SvgMachineStageStatus.Passed),
            new SvgMachineCourseStage("gui-gauntlet", "GUI", "Gauntlet", "guardian", SvgMachineStageStatus.Gauntlet)
        ])
    ],
    [],
    SvgMachineCourseProgress.Active,
    "gui-gauntlet",
    evidenceCommit);

var svg = new SvgMachineCourseRenderer().Render(snapshot);
```

This first slice establishes the course data contract and static projection. Animated mechanisms, the knight's traversal, and the surrounding repository ecosystem map remain separate follow-up layers so animation cannot manufacture operational evidence.
