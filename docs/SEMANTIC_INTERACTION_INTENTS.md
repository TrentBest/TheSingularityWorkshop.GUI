<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Semantic Interaction Intents

> Status: first platform-neutral interaction request contract implemented. This is not a complete input-device, hit-testing, gesture-recognition, or domain-command system.

## Why the intent is separate from the event

A mouse move, touch sample, controller ray, or gaze dwell is a physical/platform event. A GUI interaction intent describes what the user is asking to happen to a stable semantic target.

The adapter translates device events into semantic interaction requests. The host resolves the target and coordinate context, checks policy, and decides whether to apply the requested operation. The GUI model and renderer do not become the authoritative world document.

```text
mouse / touch / keyboard / controller / gaze
                 |
          platform adapter
                 |
       semantic interaction intent
                 |
       host target + policy checks
                 |
        accepted domain operation
                 |
        updated authoritative state
                 |
       rebuilt semantic presentation
```

## Implemented contracts

### `GuiSpatialPoint`

A point contains finite X/Y/Z coordinates and a required coordinate-space identity. It deliberately does not define units, axis orientation, origin, projection, or transform conventions. The producer and host must agree on those semantics explicitly.

### `GuiInteractionIntent`

An immutable request contains:

- `InteractionId` — stable across one interaction lifecycle;
- `TargetId` — stable semantic control/target identity (or containing target for placement);\n- optional `SurfaceId` — identity of the world-space presentation surface through which the interaction was resolved; it is distinct from `TargetId` and remains stable across one interaction lifecycle;
- `Kind` — Select, Move, Transform, Place, Remove, or Activate;
- `Phase` — Begin, Update, Commit, or Cancel;
- `Sequence` — non-negative producer sequence for stale/out-of-order detection;
- optional `Position` — a `GuiSpatialPoint` with explicit coordinate-space identity.

Move and Transform requests require a position except for cancellation. The contract validates identity, enum values, sequence sign, and finite coordinates.

## Example: move a stable subject

```csharp
var start = new GuiSpatialPoint("world", 10, 20, 0);
var next = new GuiSpatialPoint("world", 14, 25, 0);

var begin = new GuiInteractionIntent(
    "drag-17", "building-42",
    GuiInteractionKind.Move, GuiInteractionPhase.Begin, 0, start);

var update = new GuiInteractionIntent(
    "drag-17", "building-42",
    GuiInteractionKind.Move, GuiInteractionPhase.Update, 1, next);

var commit = new GuiInteractionIntent(
    "drag-17", "building-42",
    GuiInteractionKind.Move, GuiInteractionPhase.Commit, 2, next);
```

All phases retain the same interaction and target identity. When the request originates on a world-space surface, all phases also retain the same optional `SurfaceId`; `GuiInteractionSequenceValidator` rejects a surface change just as it rejects a target or operation change. The host—not the renderer—must reject a stale target, out-of-order sequence, invalid transform, unauthorized edit, or unsupported operation. A cancellation ends the interaction without requiring a final position.

## Optional lifecycle sequence guard

`GuiInteractionSequenceValidator` is a thread-safe, platform-neutral helper for hosts that want a deterministic first line of defense against malformed interaction streams. It accepts only a Begin for an unseen interaction ID, then requires strictly increasing sequence values while preserving target and operation identity. Commit and Cancel are terminal; their IDs remain as tombstones so replayed Begin events cannot reopen a completed interaction.

The validator is intentionally not an authorization boundary. Hosts must still validate the current target, permissions, coordinate context, and domain rules. Scope an instance to a bounded interaction session because terminal IDs are retained for replay protection; start a new validator when that host session ends.

```csharp
var validator = new GuiInteractionSequenceValidator();

if (!validator.TryAccept(begin, out var rejection))
{
    // Reject and record the reason; do not apply the requested operation.
}
```

## Deliberate non-goals

This first contract does not yet define:

- physical pointer IDs, buttons, touch contacts, controller poses, or gaze sensors;\n- a hit-test result or trusted binding between a surface and a target (the host must resolve and validate that relationship);
- hit-test algorithms, overlap ordering, pointer capture, or drag routing;
- coordinate transforms or a universal unit system;
- authorization, domain mutation, persistence, or undo/redo;
- camera/view state or renderer-specific callbacks.

Those concerns need separate contracts and tests. In particular, the contract does not make an arbitrary string target ID trusted or authorize a command.

## Verification

`tests/Core.Tests/GuiInteractionIntentTests.cs` verifies the request contract. `tests/Core.Tests/GuiInteractionSequenceValidatorTests.cs` verifies accepted lifecycle order, strict sequence monotonicity, target/operation consistency, duplicate/replayed begins, and terminal-state rejection.

Related work:
- [Issue #75 — semantic editor interactions](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/75)
- [Issue #6 — observer/camera views and LOD](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/6)
- [Issue #94 — interactive visualization proving ground](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/94)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI" aria-label="Visit The Singularity Workshop GUI repository">
    <img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" />
  </a><br />
  <strong>The Singularity Workshop · GUI</strong><br />
  <em>Making software meaning visible to people.</em><br />
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI">Repository</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/START_HERE.md">Explore GUI</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues">Issues and ideas</a>
</p>
