<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Semantic Observers and Views

> Status: immutable observer-state, viewport-metrics, and named-space uniform-scale transform contracts implemented. This is not a complete camera controller, transform graph, renderer adapter, or multi-view synchronization runtime.

## An observer is not a panel

A panel is a place where content is presented. A viewport is a region through which content is observed. An observer describes the view state used to inspect a scene.

One scene may have several observers at once:

```text
                    stable scene identity
                            |
             +--------------+--------------+
             |              |              |
        overview view   close-up view  diagnostic view
        observer A      observer B     observer C
             |              |              |
        viewport A     viewport B     viewport C
             |              |              |
         GUI panel      GUI panel      GUI panel
```

The observers share the scene identity but retain independent camera poses and projection settings. Moving one camera must not move the scene or change subject identity.

## Implemented contracts

### `GuiSpatialPoint`

A finite 3D point with an explicit coordinate-space identity. The type does not impose units, axis orientation, origin, or transform conventions.

### `GuiOrientation`

A finite, unit-length quaternion. The constructor rejects non-finite and non-normalized values instead of silently changing caller input.

### `GuiObserverState`

An immutable observer snapshot with:

- stable `ObserverId`;
- stable `SceneId`;
- camera `Position` in a declared coordinate space;
- normalized quaternion `Orientation`;
- `Projection` — Perspective or Orthographic;
- positive `NearClip` and `FarClip` values;
- perspective vertical field of view or orthographic vertical extent, as appropriate.

Projection parameters are mutually exclusive and validated. The observer does not contain a native camera, viewport handle, graphics resource, or rendering callback.

### `GuiSpatialTransform`

An immutable mapping between explicitly named coordinate spaces. It applies positive finite uniform scale, normalized quaternion rotation, then destination-space translation. `TransformPoint` rejects points that do not belong to the declared source space. `Then` composes mappings in first-this-then-next order; `Inverse` maps back to the source space. Uniform scale keeps composition representable without introducing shear.

This is a first executable transform contract, not a complete spatial algebra. It does not define units, axis-up conventions, non-uniform scale, shear, a registry/graph of spaces, or 2D viewport projection. Named-space conventions remain an agreement between the producer and host.

### `GuiViewportMetrics`

An immutable size snapshot that connects a stable viewport identity to an observer:

- `ViewportId` identifies the presentation region;
- `ObserverId` identifies the observer presented there;
- `Width` and `Height` are positive, finite host-measured logical layout units;
- `AspectRatio` is derived from width divided by height.

A host publishes a new snapshot when layout dimensions change. The dimensions must use the same logical unit. Browser device-pixel ratio, backing-buffer dimensions, GPU surface allocation, and projection-matrix application remain adapter/renderer responsibilities. This keeps resize measurement in the host and camera projection in Visualize.

## Example: two observers and their viewports

```csharp
var overview = new GuiObserverState(
    "overview", "soldier-field",
    new GuiSpatialPoint("world", 0, 2, 8),
    GuiOrientation.Identity,
    GuiProjectionKind.Perspective,
    nearClip: 0.1,
    farClip: 1000,
    verticalFieldOfViewDegrees: 60);

var closeup = new GuiObserverState(
    "closeup", "soldier-field",
    new GuiSpatialPoint("world", 0.5, 1.8, 2),
    GuiOrientation.Identity,
    GuiProjectionKind.Perspective,
    nearClip: 0.05,
    farClip: 100,
    verticalFieldOfViewDegrees: 35);

var overviewViewport = new GuiViewportMetrics(
    "overview-panel", overview.ObserverId, width: 1280, height: 720);

var closeupViewport = new GuiViewportMetrics(
    "closeup-panel", closeup.ObserverId, width: 640, height: 800);
```

Each viewport has its own measured aspect ratio. A host may also present the same observer in more than one viewport; viewport identity and observer identity are deliberately separate.

A named-space transform can now be used to convert points between host-defined spaces before a semantic intent is created. It does not itself route pointer events, perform hit testing, or authorize the resulting request.

### `GuiViewportCapabilities`

A host or adapter can publish an immutable capability snapshot scoped to an adapter ID and viewport ID. The report separates explicitly supported capabilities from explicitly unsupported ones; anything omitted from both sets remains **Unknown**. Unknown is deliberately not treated as unsupported, and a capability is never inferred from the presence of a control or a renderer.

The current capability vocabulary covers pointer capture, hit testing, coordinate projection, observer pose updates, perspective and orthographic projection, multiple observers, resize observation, and keyboard interaction. Reports are descriptive runtime evidence, not authorization grants or performance claims. The host should refresh the snapshot when its actual capabilities change.

Example:

```csharp
var capabilities = new GuiViewportCapabilities(
    adapterId: "blazor-webgpu-host",
    viewportId: "soldier-field",
    supported:
    [
        GuiViewportCapability.ResizeObservation,
        GuiViewportCapability.KeyboardInteraction
    ],
    unsupported:
    [
        GuiViewportCapability.PointerCapture
    ]);

var cameraControl = capabilities.GetStatus(
    GuiViewportCapability.ObserverPoseUpdates); // Unknown until explicitly reported
```

## Ownership and next steps

The host owns observer state transitions, viewport measurement, and decisions about which changes are accepted. A Blazor, WPF, or future spatial adapter translates native input and reports logical layout dimensions. Visualize consumes scene, observer, and viewport metrics for rendering. GUI.Core does not calculate GPU projection matrices or own a graphics API camera.

Still required before a complete interactive camera experience:

1. explicit transform composition and coordinate-space conversion;
2. semantic camera operations (orbit, pan, dolly/zoom, frame subject, reset);
3. hit testing and stable subject selection;
4. pointer capture and drag continuity in the Blazor host;
5. multi-view synchronization policy and stale-update handling;
6. adapter capability reporting and deterministic interaction tests.

The current types define state, layout measurements, and an explicit capability-reporting vocabulary, not the operations that produce camera movement. Do not claim orbit/pan/zoom works until a host implements and tests those operations.

## Verification

- `tests/Core.Tests/GuiObserverStateTests.cs` verifies perspective and orthographic parameter validation, finite unit orientation, and multiple independent observers sharing one scene identity.
- `tests/Core.Tests/GuiViewportMetricsTests.cs` verifies identity, aspect-ratio derivation, independent viewport sizing, and invalid-dimension rejection.

Related work:
- [Issue #6 — semantic observer/camera views and LOD](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/6)
- [Issue #94 — interactive visualization proving ground](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/94)
- [Hosted visual surfaces: Visualize and Renderer](../README.md#hosted-visual-surfaces-visualize-and-renderer)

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
