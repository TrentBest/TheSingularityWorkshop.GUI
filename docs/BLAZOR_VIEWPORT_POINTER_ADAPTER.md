# Blazor Viewport Pointer Adapter

> Status: implemented and covered by Blazor adapter and renderer tests. The dedicated Soldier Field host now owns same-origin canvas pointer capture/release and routes captured pointer lifecycles through this adapter. Scene hit testing, world projection, camera math, and gesture-to-observer mapping remain unimplemented.

## Purpose

`BlazorViewportPointerAdapter` translates Blazor `PointerEventArgs` into the platform-neutral `GuiInteractionIntent` lifecycle already defined in GUI.Core. It is the narrow bridge between browser input and semantic interaction—not a scene engine or an authorization boundary.

The adapter deliberately requires the host to supply:

- a target resolver (normally backed by the host's hit-test implementation);
- a position resolver that returns points in one declared coordinate space;
- a dispatcher that routes accepted intents into host policy and application logic.

This keeps DOM/browser types inside GUI.Blazor and leaves the meaning of coordinates, hit testing, and permitted domain operations outside GUI.

The Blazor renderer also exposes a hosted-surface overload that binds the four pointer lifecycle events to callbacks on the host component:

```csharp
var fragment = BlazorGuiRenderer.RenderWithHostedSurface(
    viewportNode,
    renderVisualizeSurface,
    eventReceiver: this,
    pointerDown: HandlePointerDown,
    pointerMove: HandlePointerMove,
    pointerUp: HandlePointerUp,
    pointerCancel: HandlePointerCancel);
```

The callbacks are Blazor `EventCallback<PointerEventArgs>` registrations on the viewport section. This wires browser events into the host's lifecycle; it does **not** itself capture the pointer or guarantee delivery after the pointer leaves the element. The [Soldier Field Host sample](../samples/SoldierFieldHost/README.md) demonstrates this JS interop boundary, including capture/release and disposal cleanup.

## Lifecycle

For each pointer ID, the adapter creates a distinct interaction ID and emits:

```text
PointerDown -> Begin(sequence 0)
PointerMove -> Update(sequence 1..n)
PointerUp   -> Commit(sequence n+1)
PointerCancel / host cancellation -> Cancel(sequence n+1)
```

The target and interaction kind are fixed at Begin. The adapter rejects an unresolved target, a second Begin for an already active pointer ID, missing positions for Move/Transform, and positions that are invalid or belong to a different coordinate space. The Core `GuiInteractionSequenceValidator` enforces strictly increasing sequence values and terminal Commit/Cancel behavior.

A cancellation does not require a final position. This matters when the browser loses capture, the pointer leaves the surface, the host tears down a viewport, or the interaction must be abandoned. `CancelAll()` emits terminal cancellation intents for every interaction still active in the adapter and clears its pointer state; call it during host teardown before releasing any browser pointer captures. The adapter does not perform that browser capture release itself.

## Example

```csharp
var pointerAdapter = new BlazorViewportPointerAdapter(
    interactionIdPrefix: "soldier-field-main",
    coordinateSpaceId: "soldier-field-world",
    targetResolver: pointer => hitTester.FindTarget(pointer),
    positionResolver: pointer => projector.TryProject(pointer, out var point)
        ? new GuiSpatialPoint("soldier-field-world", point.X, point.Y, point.Z)
        : null,
    dispatcher: intent => interactionHost.Receive(intent));

// Bind the adapter methods to the host component's pointer event lifecycle.
// The host must also capture/release the browser pointer and authorize every resulting action.
```

The sample names are illustrative host interfaces, not APIs shipped by GUI. The position resolver must return coordinates in the declared semantic space; GUI does not assume whether the scene uses Y-up, Z-up, left-handed, or right-handed coordinates.

## Ownership and non-goals

| Concern | Owner |
|---|---|
| Browser pointer event binding and translation | GUI.Blazor renderer + pointer adapter |
| Stable interaction identity and lifecycle ordering | GUI.Core contracts / sequence validator |
| Pointer capture and release | Browser host component |
| Hit testing and target resolution | Host / scene implementation |
| Screen-to-world projection and coordinate convention | Host / scene implementation |
| Authorization and domain mutation | Application host |
| Camera orbit, pan, zoom, and rendering | Visualize scene host / renderer |

The adapter does not call JavaScript, capture pointers, infer a hit target, change camera state, mutate scene state, or authorize commands. A successful adapter call means only that an intent passed the adapter's structural checks and was dispatched.

## Verification

`tests/Blazor.Tests/BlazorViewportPointerAdapterTests.cs` covers stable lifecycle identity and sequence progression, unresolved targets, missing movement positions, cancellation without a final position, bulk teardown cancellation across multiple active pointers, coordinate-space mismatch, and duplicate active pointer IDs.

## Current host integration and remaining work

The [Soldier Field Host sample](../samples/SoldierFieldHost/README.md) mounts the existing same-origin Visualize runner, measures `canvas#view` with `ResizeObserver`, captures/releases browser pointers, and sends `Begin → Update → Commit/Cancel` through this adapter. The adapter receives logical pixels in the explicit `soldier-field.viewport` coordinate space and targets the viewport surface itself. This is pointer lifecycle telemetry—not scene-object hit testing, a world-space point, or a camera command.

The remaining work is host hit testing and screen-to-world projection, followed by orbit/pan/zoom and observer updates once Visualize documents its coordinate frame, quaternion convention, and projection origin. Until those contracts are explicit and tested, camera gestures remain disabled.

Related: [Interactive Visualization Showcase](INTERACTIVE_VISUALIZATION_SHOWCASE.md), [Semantic Interaction Intents](SEMANTIC_INTERACTION_INTENTS.md), [Semantic Observers and Views](SEMANTIC_OBSERVERS.md), [Issue #94](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/94).
