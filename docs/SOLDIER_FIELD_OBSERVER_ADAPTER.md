# Soldier Field Blazor observer adapter

This adapter is the first GUI-owned consumer of Visualize's same-origin Soldier Field observer API. It maps existing GUI semantic observer and viewport contracts to the renderer's versioned v1 snapshot without moving camera application or projection into GUI. GUI's tested pose transforms and the host's explicit gesture mapping produce observer snapshots; Visualize applies them.

## Ownership

- **GUI.Core** supplies platform-neutral `GuiObserverState`, `GuiSpatialPoint`, and `GuiViewportMetrics`.
- **GUI.Blazor** supplies `SoldierFieldObserverStateMapper` and `SoldierFieldObserverClient`, plus a small JavaScript interop module.
- **Visualize** owns the Soldier Field scene, observer API, perspective projection, and GPU camera-uniform application. GUI supplies deterministic semantic pose transforms; the host reads and submits observer snapshots through the versioned API.
- **The application host** owns the iframe lifecycle, same-origin hosting decision, viewport measurement, browser pointer capture/release, gesture-to-transform mapping, explicit orbit pivot, keyboard alternatives, authorization, and domain-state changes. Hit testing and pointer-to-world projection remain unsupported.

The client is not a scene renderer and does not reach into shader or renderer internals. The host-side `SoldierFieldCameraGestures` helper now provides deterministic orbit, pan, and dolly pose transforms against the documented Visualize frame. It requires an explicit focus point; it does not infer a target from pointer coordinates.

## Host usage

Reference `TheSingularityWorkshop.GUI.Blazor`, create a `SoldierFieldObserverClient` with the host's `IJSRuntime`, and initialize it from a rendered component after the iframe element exists:

```razor
@implements IAsyncDisposable
@inject IJSRuntime JS

<!-- Set this iframe's source to a host-configured, same-origin runner URL. -->
<iframe @ref="_runner" title="Soldier Field WebGPU scene"></iframe>

@code {
    private ElementReference _runner;
    private SoldierFieldObserverClient? _observerClient;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;

        _observerClient = new SoldierFieldObserverClient(JS);
        await _observerClient.InitializeAsync(_runner);
        var readiness = await _observerClient.WaitUntilReadyAsync(TimeSpan.FromSeconds(20));

        // Keep controls disabled unless readiness.Status is "ready".
    }

    public async ValueTask DisposeAsync()
    {
        if (_observerClient is not null)
            await _observerClient.DisposeAsync();
    }
}
```

The iframe and Blazor host must share an origin. Visualize v1 does not expose a cross-origin postMessage transport. The host must serve the actual runner and its sibling assets; pointing the iframe at a different origin produces an unavailable capability result rather than a bypass.

## Mapping rules

`SoldierFieldObserverStateMapper.TryMap` accepts only:

- Scene ID: `soldier-field.exoskeleton`.
- Coordinate-space ID: `soldier-field.world`; GUI does not invent a transform.
- Perspective projection; orthographic is rejected as unsupported by Visualize v1.
- A viewport whose observer ID matches the observer being mapped.
- A vertical field of view converted from GUI degrees to Visualize radians and within Visualize's actual v1 range.
- The observer's normalized quaternion and host-measured logical viewport dimensions.

Near/far clipping values and the pose are passed through after GUI.Core validation. Visualize remains responsible for converting this state to its GPU camera uniform.

## Capability honesty

`SoldierFieldObserverCapabilities.ToGuiViewportCapabilities` reports only what the renderer currently proves:

| Capability | Before renderer ready | After renderer ready |
|---|---|---|
| Observer pose updates | Unknown | Supported |
| Perspective projection | Unknown | Supported |
| Orthographic projection | Unknown | Unsupported |
| Pointer capture | Unknown | Unknown |
| Hit testing | Unknown | Unknown |
| Coordinate projection from pointer input | Unknown | Unknown |
| Renderer viewport resize acceptance | Unknown | Supported only when the explicit `viewportResize` feature is reported |
| Host canvas resize observation | Unknown until the host measures the canvas | Supported in the dedicated Soldier Field host after `ResizeObserver` fires |
| Simultaneous multiple observer views | Unknown | Unknown |

The API can retain independent observer identities and select one at a time within a runner instance. That is not proof of simultaneous multi-canvas rendering. A host must not promote that capability based on identity registration alone.

## What is and is not implemented

**Implemented in this slice**

- Typed mapping from GUI observer/viewport values to Visualize v1.
- Explicit scene and coordinate-space checks.
- Degrees-to-radians conversion and renderer-specific FOV validation.
- Same-origin JavaScript interop for readiness, capabilities, validated observer snapshot reads, observer updates, and observer selection.
- Readiness-gated capability reporting.
- Deterministic mapper tests for supported and rejected states.
- A dedicated runnable Interactive Server host at `samples/SoldierFieldHost` that embeds the real runner, verifies exact API v1 scene/coordinate identity, measures `canvas#view` with `ResizeObserver`, owns browser pointer capture/release, and routes viewport-local pointer events through `BlazorViewportPointerAdapter`.
- Terminal semantic cancellation when the runner canvas is replaced or the host is disposed. These pointer positions are explicitly in `soldier-field.viewport`, not world space.
- Host camera controls: left drag orbits; right/middle drag pans; wheel input dollies. All three operate around the explicit world-space pivot `(0, 0.95, 0)`; panning translates the pivot with the camera. Wheel deltas are normalized to logical pixels before entering the host.
- Fail-closed observer snapshot reads: only a ready Visualize v1 runner with the expected scene and coordinate-space identities can supply the current pose for a gesture.
- Renderer viewport synchronization: the host reads the active observer snapshot from Visualize and changes only its logical viewport width/height when the explicit `viewportResize` capability is supported. The existing camera position, orientation, and projection are preserved; the renderer applies its own aspect handling.

Run the host with:

```powershell
dotnet run --project samples/SoldierFieldHost/SoldierFieldHost.csproj
```

Copy the Visualize runner and its relative assets into the host's `wwwroot/visualization-lab/` first; see [the host README](../samples/SoldierFieldHost/README.md) for the exact procedure.

**Still outstanding**

- End-to-end browser verification of the dedicated DOM-owning host in `samples/SoldierFieldHost`.
- Scene-entity hit testing.
- World-coordinate projection for pointer input.
- Wiring pointer drag and wheel input to the tested orbit, pan, and dolly transforms in the dedicated host.
- Reset, keyboard alternatives, and camera presets.
- Browser/device validation of left/right/middle drag and wheel behavior, including touch and trackpad ergonomics.
- Pointer-to-world unprojection, screen rays, and scene hit testing; these remain unsupported by the current Visualize observer API.
- End-to-end browser validation and physical-device WebGPU capture.
- Concurrent multi-view rendering; the current runner selects one observer at a time.

Do not advertise a complete interactive viewport until the host implements and tests those remaining behaviors.
