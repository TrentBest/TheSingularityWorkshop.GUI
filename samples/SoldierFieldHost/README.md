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
- Uses the explicit coordinate-space identity `soldier-field.viewport` for host-local logical pixel coordinates. These are not world coordinates and are not sent to Visualize as observer pose.

## Observer diagnostics

The host reports the runner's registered observer count, currently active observer identity, and the explicit `multipleObserverIdentities` capability value when present. These are separate facts: more than one registered identity, or the ability to select an identity, does not prove that multiple views are rendered simultaneously. The host does not claim simultaneous multi-view support from registration count alone.

## Deliberate limits

The current host does not hit-test scene entities, unproject pointer coordinates into world space, submit guessed observer poses, or implement orbit/pan/zoom. Visualize has not yet documented the world units, handedness, axis directions, quaternion component/application convention, or pointer-origin convention needed to implement those behaviors correctly.

The embedded scene's default camera remains Visualize-owned. Viewport synchronization reads the current renderer-owned observer snapshot and changes only the viewport dimensions; it does not change the camera position, orientation, or projection. Physical-device WebGPU evidence and end-to-end camera manipulation are separate future acceptance items.

## Ownership

- GUI: platform-neutral interaction/observer contracts and Blazor pointer adapter.
- Host: DOM lifecycle, same-origin iframe, pointer capture/release, viewport measurement, and application authorization boundary.
- Visualize: scene, camera application/projection, and WebGPU execution.
- Renderer: rendering primitives and render-work contracts.
