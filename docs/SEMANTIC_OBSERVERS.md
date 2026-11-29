# Semantic Observers and Views

> Status: first immutable observer-state contract implemented. This is not a complete camera controller, transform graph, renderer adapter, or multi-view synchronization runtime.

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

## Example: two observers of one scene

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
```

Both views refer to the same scene. Their observer identities and camera states are independent.

## Ownership and next steps

The host owns observer state transitions and decides which changes are accepted. A Blazor, WPF, or future spatial adapter translates native input and manifests the supplied state. Visualize consumes scene and view data for rendering. GUI.Core does not calculate GPU projection matrices or own a graphics API camera.

Still required before a complete interactive camera experience:

1. explicit transform composition and coordinate-space conversion;
2. semantic camera operations (orbit, pan, dolly/zoom, frame subject, reset);
3. hit testing and stable subject selection;
4. pointer capture and drag continuity in the Blazor host;
5. multi-view synchronization policy and stale-update handling;
6. adapter capability reporting and deterministic interaction tests.

The current types define state, not the operations that produce it. Do not claim orbit/pan/zoom works until a host implements and tests those operations.

## Verification

`tests/Core.Tests/GuiObserverStateTests.cs` verifies perspective and orthographic parameter validation, finite unit orientation, and multiple independent observers sharing one scene identity.

Related work:
- [Issue #6 — semantic observer/camera views and LOD](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/6)
- [Issue #94 — interactive visualization proving ground](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/94)
- [Interactive Visualization Showcase](INTERACTIVE_VISUALIZATION_SHOWCASE.md)
