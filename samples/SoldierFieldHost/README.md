# Soldier Field Host

A dedicated DOM-owning Blazor host for the existing Visualize Soldier Field WebGPU runner. This is a local runnable proving ground; it is not a Pages deployment workflow and does not duplicate the scene or renderer.

## Run it

1. Copy the contents of Visualize's `samples/SoldierField/WebGpuRunner/` into this project's `wwwroot/visualization-lab/` directory. Preserve the runner's relative asset paths.
2. Run:

   ```powershell
   dotnet run --project samples/SoldierFieldHost/SoldierFieldHost.csproj
   ```

3. Open the local URL printed by ASP.NET Core.

The runner path defaults to `/visualization-lab/`. Override it with the `SoldierField:RunnerPath` configuration key when the same-origin host maps the runner at another root-relative path. The path must remain same-origin; cross-origin runner URLs are not supported by this host because the observer API and pointer listeners are accessed through the iframe document.

## What the host implements

- Loads the actual Visualize runner in a same-origin iframe.
- Waits for the Visualize observer API v1 to report `ready`, verifies the exact schema/scene/coordinate-space identity, and reads each explicit per-feature capability value.
- Measures the actual `canvas#view` logical dimensions with `ResizeObserver` and forwards changes through Visualize's explicit `viewportResize` capability. The host reads the current renderer-owned observer snapshot and changes only its viewport dimensions; it does not invent or alter pose/projection values.
- Owns browser pointer capture, release, cancellation, and teardown for the embedded canvas. If the runner canvas is replaced/reloaded, active semantic interactions are cancelled before the host rebinds.
- Routes the captured pointer lifecycle through GUI.Blazor's `BlazorViewportPointerAdapter` and records the accepted semantic intents.
- Reads the active Visualize observer snapshot and connects left drag to orbit, right/middle drag to pan, and wheel input to dolly. All gestures use the explicit world-space pivot `(0, 0.95, 0)`; panning translates the pivot with the camera. Wheel deltas are normalized to logical pixels.
- Captures the renderer's initial observer snapshot and exposes reset, overview, close-up, and profile camera presets. Presets submit complete observer snapshots through Visualize's v1 API; they do not replace renderer camera/projection logic.
- Provides keyboard alternatives while the camera-control surface is focused: arrow keys orbit, Shift+arrow keys pan, `+`/`-` dolly, and Home resets. Controls are immediate (no animated camera transitions), so reduced-motion preferences are not bypassed by scripted movement.
- Uses the explicit coordinate-space identity `soldier-field.viewport` for host-local logical pixel coordinates. These are not world coordinates and are not sent to Visualize as observer pose.

## Observer diagnostics

The host reports the runner's registered observer count, currently active observer identity, and the explicit `multipleObserverIdentities` capability value when present. These are separate facts: more than one registered identity, or the ability to select an identity, does not prove that multiple views are rendered simultaneously. The host does not claim simultaneous multi-view support from registration count alone.

## Deliberate limits

The host does not hit-test scene entities or unproject pointer coordinates into world space. Camera gestures transform the renderer-reported observer pose around a declared pivot; they do not infer a target from pointer position. The Visualize v1 frame is right-handed metres with +X right, +Y up, +Z forward, and a normalized camera-local-to-world `[x, y, z, w]` quaternion.

The embedded scene's default camera remains Visualize-owned. Viewport synchronization reads the current renderer-owned observer snapshot and changes only the viewport dimensions; it does not change the camera position, orientation, or projection. Physical-device WebGPU evidence and browser/device verification of pointer and keyboard camera controls remain future acceptance items.

## Ownership

- GUI: platform-neutral interaction/observer contracts and Blazor pointer adapter.
- Host: DOM lifecycle, same-origin iframe, pointer capture/release, viewport measurement, gesture-to-transform mapping, explicit orbit pivot, and application authorization boundary.
- Visualize: scene, camera application/projection, and WebGPU execution.
- Renderer: rendering primitives and render-work contracts.
