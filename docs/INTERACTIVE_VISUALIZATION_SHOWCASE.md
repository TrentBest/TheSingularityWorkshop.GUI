# Interactive Visualization Showcase

> Status: staged implementation. The Visualize scene and typed GUI observer bridge exist; a dedicated DOM-owning host now demonstrates same-origin runner readiness, viewport resize observation, browser pointer capture, and semantic pointer lifecycle telemetry. The complete camera/hit-testing experience and physical-device evidence remain unimplemented.

## The ambition

The showcase should compete for attention with the character demonstrations people associate with modern real-time engines. Unity's HDRP demonstrations are a useful visual bar: a subject with a readable silhouette, convincing materials, intentional lighting, camera movement, motion, depth, and enough fidelity that visitors want to inspect it.

Our proof should go further than a video. A visitor should be able to take control of the observation:

- orbit, pan, zoom, and reset the camera;
- select a subject and inspect its stable identity;
- manipulate supported scene properties and see the result;
- switch between overview, close-up, and diagnostic views;
- inspect the input that was received, the target that was hit, and the state that changed;
- compare visual quality and measured performance without fabricated numbers.

The showcase is an interactive experiment, not a prerecorded claim.

## Ownership boundaries

The showcase crosses several repositories and must preserve their responsibilities.

| Responsibility | Owner |
|---|---|
| Semantic GUI tree, interaction intent, view/viewport semantics, host-facing presentation slots, adapter contracts | GUI |
| General visual-scene model, scene geometry, renderer backends, GPU-oriented rendering | Visualize |
| Subject/domain state, commands, authorization, simulation policy | Consuming application / host |
| Runtime transitions and deterministic state progression | Domain runtime (for example, FSM_API where the consumer chooses it) |
| Browser/native input translation and platform lifecycle | GUI adapter / host |

GUI must not grow a second general-purpose scene engine merely to make a compelling demonstration. GUI describes the interface and its interaction boundary; Visualize supplies the general scene representation and rendering mechanism. A host joins them explicitly.

The existing Blazor `Viewport` delegation is a useful seam: the host supplies a presentation surface. It is not proof that GUI already owns camera, scene, hit-testing, or GPU behavior.

## Existing proving asset to build on

Visualize already contains [Soldier Field — Event Horizon Scaling Lab](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/SoldierField/WebGpuRunner): a procedural 3D exoskeleton rendered through browser WebGPU, instanced across populations, driven by a Renderer-generated horizon policy, and accompanied by per-part engineering data and an interactive research/damage tablet. This is a real starting point, not a blank canvas.

The current soldier geometry is explicitly a silhouette blockout, not a finished character asset or a demonstrated HDRP-equivalent material/lighting pipeline.

### Integration inspection — 2026-11-30

The Visualize Pages workflow assembles `samples/**` into its Pages artifact, including the Soldier Field runner and its local assets. The runner is a self-contained HTML entry point with local ES-module dependencies for soldier geometry, cut sheets, and the research simulation; it also loads the generated Renderer policy manifest and soldier part records. GUI should consume this existing scene rather than vendor or rewrite those files.

The runner already exposes meaningful application controls: population scaling, observer-distance policy, minimum representation, all-horizon stress mode, stable part selection, cut-sheet download, and the research/damage tablet. These are real controls, but they are not camera controls.

The camera is currently fixed in the WGSL vertex shader. The inspected runner does not expose a host-controlled observer API or implement orbit, pan, and zoom. The dedicated [Soldier Field Host sample](../samples/SoldierFieldHost/README.md) now mounts the actual runner in a same-origin iframe and connects the host-owned canvas pointer lifecycle to GUI.Blazor's semantic adapter. It measures the canvas with ResizeObserver and records viewport-local pointer intents. This is a hosted semantic-input proof, but not a scene-object hit test or camera-control implementation.

A cross-repository dependency has been recorded in [Visualize issue #52 — expose a host-controlled observer contract](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/52). The requested seam keeps camera application and projection in Visualize, semantic observer/input state in GUI, and authorization in the consuming host. GUI will integrate against a documented, versioned contract; it will not reach into private shader variables or duplicate the renderer.

## Experience progression

### 1. Host the existing 3D scene

The first proving slice should embed the real Visualize WebGPU scene in a GUI-owned viewport/panel composition. Preserve the independent Visualize runner as a runnable reference. The host must not replace it with a screenshot, SVG approximation, or fake canvas.

The mount must use the actual runner and its required local assets. Do not describe an external link or a passive iframe as semantic input integration. The host contract in [Visualize issue #52](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/52) is the dependency for camera and observer control.

### 2. Add an interactive observer surface

Add real orbit, pan, zoom, reset, camera presets, and stable subject selection. Dragging must preserve pointer continuity. Camera movement must not mutate subject identity. Provide keyboard alternatives and reduced-motion behavior.

Camera controls must update the Visualize-owned observer state through its public host contract; GUI must not reproduce the renderer's camera math.

### 3. Character / subject showcase

Introduce a recognizable animated subject. The goal is not to imitate a particular Unity character asset. It is to demonstrate the capabilities that make a real-time scene compelling:

- readable silhouette and pose;
- material response and lighting presets;
- camera orbit and framing;
- animation or pose selection;
- selectable detail levels;
- close inspection without losing subject identity.

Use the actual Visualize rendering path when it supports the required scene. If a temporary SVG, CSS, or canvas fallback is used, label it as a fallback and do not imply HDRP or GPU parity.

### 4. Multiple observers

One subject should be observed simultaneously through distinct views:

- an overview camera;
- a close-up camera;
- a diagnostic view that exposes geometry, bounds, axes, or other truthful metadata.

Changing a camera must not change the identity of the subject. Selection synchronization should be explicit and tested rather than an accidental consequence of shared component state.

### 5. Interaction instrumentation

Expose the system's own observable state:

- input source and semantic intent;
- pointer or gesture coordinates in the relevant coordinate space;
- hit-test result and interaction target;
- selected subject identity;
- camera parameters;
- active visual preset and LOD choice;
- frame/update timing only when measured by the running host.

This instrumentation makes the showcase an engineering proof rather than a polished black box. Unknown or unavailable values must be shown as unavailable, not guessed.

### 6. 3D and fidelity progression

Progressively introduce depth, transforms, projection, visibility/occlusion, materials, lighting, and LOD. Capture repeatable scenes and record the renderer, device/runtime, resolution, settings, and measurement method before comparing performance.

Do not use polygon count or a single FPS number as a proxy for quality. Compare subject readability, silhouette, material response, lighting, camera behavior, motion, interaction latency, frame-time distribution, and memory/allocation behavior where those measurements are available.

## Semantic and runtime flow

```text
physical input
    -> platform adapter
    -> semantic interaction intent
    -> host hit-test / target resolution
    -> authorized domain command or view operation
    -> updated domain / observer state
    -> Visualize scene representation and renderer
    -> GUI host presents the surface and its controls
```

The exact order of rendering and GUI composition may vary by host, but authority must not move into a renderer. The renderer presents supplied state; the host decides what state changes are permitted.

## Contract requirements

The first typed Core contracts now exist in [Semantic Interaction Intents](SEMANTIC_INTERACTION_INTENTS.md) and [Semantic Observers and Views](SEMANTIC_OBSERVERS.md). They establish immutable interaction lifecycle requests, explicit coordinate-space identity, and independent observer snapshots. GUI.Blazor now also contains a tested [Viewport Pointer Adapter](BLAZOR_VIEWPORT_POINTER_ADAPTER.md) that translates host-resolved browser pointer events into those intents and enforces a stable target and increasing lifecycle sequence. It deliberately does not perform hit testing, browser pointer capture, camera control, or host authorization; those remain integration responsibilities.

Before claiming a complete portable spatial interaction experience, tests and documentation must settle:

1. stable subject identity independent of position and representation;
2. coordinate spaces and transform direction/composition;
3. camera/view state independent of a panel or viewport;
4. hit testing and overlap ordering;
5. pointer capture and drag continuity;
6. selection, hover, and input focus as distinct states;
7. multi-view synchronization policy;
8. unsupported-capability reporting and fallback behavior;
9. keyboard and reduced-motion alternatives;
10. deterministic test fixtures for state-to-visual output.

Keep platform types out of GUI.Core. Browser pointer events, DOM elements, CSS, WPF controls, Unity objects, and graphics API resources belong in adapters or hosts.

## Evidence labels

Every showcase capability must be classified honestly:

- **Implemented** — source and tests establish the behavior.
- **Hosted** — an application connects existing contracts at runtime.
- **Simulated** — a controlled demonstration substitutes for a live external system.
- **Proposed** — design direction without implementation evidence.
- **External** — owned by another repository or platform.

A committed SVG animation proves that a compatible viewer can play that SVG. It does not prove a live simulation, a GUI-owned animation clock, or GPU rendering.

## First Visualize consumer bridge

The Visualize Soldier Field observer v1 contract has now passed its exact-head build/test/package workflow. GUI.Blazor contains the first typed consumer bridge in [Soldier Field Blazor Observer Adapter](SOLDIER_FIELD_OBSERVER_ADAPTER.md):

- Maps GUI observer pose and viewport measurements to the exact Visualize scene and coordinate-space identities.
- Converts GUI field-of-view degrees to the renderer's radians contract and rejects values outside Visualize's actual v1 range.
- Rejects orthographic projection rather than silently substituting perspective.
- Uses same-origin JavaScript interop for readiness, capability inspection, observer updates, and observer selection.
- Reports observer-pose and perspective capabilities as Supported only after the embedded renderer reports ready. Host-owned pointer capture, hit testing, resize observation, and simultaneous multi-view remain Unknown.

This is an implemented adapter seam, not yet a complete hosted experience. The dedicated host/sample now supplies the same-origin iframe, readiness gate, host-measured canvas dimensions, browser pointer capture/release, and GUI semantic pointer lifecycle. It forwards resize changes by preserving the renderer-owned observer pose/projection and replacing only the measured viewport dimensions through Visualize's explicit `viewportResize` capability. Its pointer coordinates are explicitly `soldier-field.viewport` logical pixels; they are not world coordinates and are not submitted as observer pose. Hit testing, screen-to-world projection, orbit/pan/zoom, observer-pose manipulation, and physical-device/browser acceptance remain open. The sample intentionally leaves Visualize's default camera untouched.

## First proving slice

The next implementation slice should extend the actual Visualize Soldier Field WebGPU host and demonstrate:

- the live scene, not a static capture;
- an independent GUI inspector for stable subject identity and observer state;
- working orbit, pan, zoom, reset, and at least one camera preset;
- selection that remains stable as the camera moves;
- keyboard-accessible equivalents and reduced-motion handling;
- explicit reporting when WebGPU or another capability is unavailable;
- tests for semantic selection, observer changes, and interaction routing.

The first typed consumer adapter targets Visualize issue #52's validated observer contract, and the dedicated host now exercises the same-origin runner with live viewport measurements and captured semantic pointer input. The next blocker for camera gestures is the explicit world-frame/quaternion/projection convention requested on Visualize issue #52; GUI will not infer those semantics. A second independently controlled view remains a later step; the current runner retains and selects observer identities one at a time.

## Related implementation

- [Issue #94 — interactive visualization proving ground](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/94)
- [Visualize issue #52 — Soldier Field host-controlled observer contract](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/52)
- [Issue #92 — living ADP ecosystem and machine-course visualization](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/92)
- [Semantic observers and views](SEMANTIC_OBSERVERS.md)
- [Semantic interaction intents](SEMANTIC_INTERACTION_INTENTS.md)
- [Spatial GUI contracts](GUI_SPATIAL_CONTRACTS.md)
- [GUI expressiveness](GUI_EXPRESSIVENESS.md)
- [GUI architecture](ARCHITECTURE.md)
- [Soldier Field Host sample](../samples/SoldierFieldHost/README.md)
- [Bot Studio hosted viewport example](../samples/BotStudioWebApp/Components/Pages/Home.razor)
- [Animated SVG recipe and its evidence limits](../samples/demonstrations/recipes/04-animated-scene.md)
