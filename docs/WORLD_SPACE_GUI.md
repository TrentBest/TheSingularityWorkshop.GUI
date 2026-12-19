# World-Space GUI Surfaces

**Status:** the first platform-neutral placement contract is implemented in Core. Rendering, device input, spatial hit testing, focus, and lifecycle integration remain host/adapter work.

## The idea

A GUI surface can live *in* an experience rather than only on the visitor's display. A wall console, floating hologram, cockpit instrument, workshop terminal, map table, or diegetic control panel is still a GUI: it presents a semantic interface and receives semantic interaction. Its placement is spatial; its meaning remains independent of the renderer and input device.

The intended relationship is:

```text
experience-owned world / scene
        |
        +---- scene identity and geometry (Visualize)
        |
        +---- world-anchored GUI surface (GUI.Core)
                    |
                    +---- semantic GUI tree
                    |
                    +---- observer / viewport
                    |
                    +---- host input boundary (FSM_UserIO adapter)
                                |
                                +---- semantic interaction intent
                                            |
                                            +---- host validates and routes
```

GUI does not own the scene, physics, locomotion, device polling, or domain actions. It describes the interface surface and the semantic content to present there. Visualize owns scene execution; Renderer owns rendering and representation policy; the host composes those systems. FSM_UserIO remains the physical/input boundary and should translate keyboard, mouse, controller, gaze, or other device observations into host-level semantic interaction without teaching GUI.Core about those devices.

## Implemented Core contract

`GuiWorldSurface` is an immutable descriptor with:

- `SurfaceId` — identity of this particular world-space presentation surface;
- `ContentRootId` — identity of the semantic GUI tree to manifest on it;
- `Position` — finite origin in an explicitly named coordinate space;
- `Orientation` — validated unit quaternion describing the surface plane;
- `Width` and `Height` — positive finite extents in caller-defined coordinate-space units;
- `CoordinateSpaceId` and `AspectRatio` — derived read-only values.

Surface identity is intentionally distinct from content identity. The same semantic panel can be manifested on several surfaces, and one surface can be replaced without changing the content tree's identity. The contract does not assume meters, feet, a handedness, axis direction, a world origin, or a graphics API.

Example:

```csharp
var console = new GuiWorldSurface(
    surfaceId: "engineering-bay-console",
    contentRootId: "engineering-bay-status",
    position: new GuiSpatialPoint("starship-interior", 1.2, 1.4, -3.0),
    orientation: GuiOrientation.Identity,
    width: 1.6,
    height: 0.9);
```

This is a semantic placement description. It does not itself create a mesh, draw a texture, attach a scene node, calculate a transform matrix, or make the surface interactive.

## Semantic target-to-surface binding

Core now provides `GuiWorldSurfaceTargetBinding.TryCreate` as a narrow validation step between a host hit-test result and a semantic interaction request. Given a surface, the exact immutable content-root snapshot manifested on it, and the target identity reported by the host, it:

- rejects a content tree whose root identity differs from `GuiWorldSurface.ContentRootId`;
- rejects a target identity that is absent from that tree;
- rejects a target identity that occurs more than once in that tree, because the result would be ambiguous;
- returns the distinct `SurfaceId`, `ContentRootId`, and `TargetId` tuple only when the semantic membership check succeeds.

This proves membership in one supplied semantic tree snapshot. It does **not** prove that a physical ray/pointer actually hit that surface or target, that the surface is attached to a live scene object, that the actor may interact, or that a command is authorized. Those remain host responsibilities. Hosts should discard and recreate bindings when the manifested tree is replaced; the binding is not a durable tree revision or capability token.

The focused contract tests are in `tests/Core.Tests/GuiWorldSurfaceTargetBindingTests.cs`. They cover matching and mismatching content roots, missing and duplicate target identities, independent surfaces presenting the same tree, and invalid arguments.

## Interaction path

The intended interaction flow keeps device details outside Core:

1. FSM_UserIO (or another input adapter) observes physical input and publishes a host-level observation.
2. The host resolves the observation against the active observer, viewport, and world-space surface.
3. The host performs spatial hit testing and verifies target identity, interaction policy, and authorization.
4. The host creates a `GuiInteractionIntent` with a stable target ID and an explicitly space-qualified position where required.
5. The consuming experience validates and applies the requested domain operation.
6. The host updates the semantic presentation; the renderer manifests the new state.

A `GuiWorldSurface` is not a hit-test result, permission grant, or command. A stable target ID is not trusted merely because it came from a GUI tree. The existing `GuiInteractionSequenceValidator` can reject malformed lifecycle sequences, but it is not authentication or authorization.

## Semantic controls and command identity

Core also has a first typed value-control vocabulary:

- `TextInputDefinition` carries the current text value, optional placeholder/validation message, read-only state, multiline intent, and a stable `ChangeCommandId`.
- `SelectDefinition` carries an ordered set of unique stable option IDs, the selected option ID, optional validation text, read-only state, and a stable `ChangeCommandId`.
- `ToggleDefinition` carries the current boolean value, optional validation text, read-only state, and a stable `ChangeCommandId`.
- `GuiBuilder.WithOnClick` declares a stable host-command identity for activation.

These definitions are semantic presentation snapshots and command references. They do not mutate their own values, dispatch commands, establish permission, or imply that a host has bound the command. A consuming host must resolve the node/control identity against its own current domain model, validate the command and submitted value, authorize the actor, apply the operation, and publish a refreshed GUI tree. The stable command ID is a routing key, not a capability token.

For the first world-space workstation, prefer a narrow, explicit control such as an arm/activate action or a specimen-selection control. The host should map the selected GUI node to the Laboratories-owned experiment command, reject stale or unauthorized requests, and rebuild the semantic display from authoritative experiment state. GUI must not own the shrink-ray experiment, specimen identity, outcome probabilities, or incident record.

## What remains outside this increment

| Capability | Owner / next proof |
|---|---|
| Scene geometry, spatial hierarchy, locomotion | Visualize / consuming experience |
| Renderer-specific surface material, texture, depth, LOD | Renderer |
| Keyboard, mouse, controller, gaze and voice observations | FSM_UserIO and host adapter |
| Ray/volume hit testing and target resolution | Host / spatial adapter |
| Pointer capture, drag continuity, focus and cancellation | Host / FSM_UserIO integration |
| Permission checks and domain mutation | Consuming experience |
| Surface rendering and lifecycle/disposal | Host + renderer integration |
| 2D fallback, accessibility and capability negotiation | GUI adapters + host conformance |

The next vertical slice should be a real host-owned in-world terminal: one scene-anchored GUI surface, one semantic GUI tree, one observer, and one FSM_UserIO-backed interaction path. The visitor should approach it, point/select an actionable control, see the semantic action acknowledged, and be able to leave without losing focus or input state. Every stage needs a test or explicit evidence label.

## Verification

`tests/Core.Tests/GuiWorldSurfaceTests.cs` verifies required identities, coordinate-space preservation, orientation and extent validation, independent surface/content identity, and multiple surfaces presenting the same content. These are Core contract tests; they do not prove a renderer, browser, headset, or FSM_UserIO integration.

Related contracts:
- [Spatial GUI domain](GUI_SPATIAL_DOMAIN.md)
- [Spatial GUI contracts](GUI_SPATIAL_CONTRACTS.md)
- [Semantic observers](SEMANTIC_OBSERVERS.md)
- [Semantic interaction intents](SEMANTIC_INTERACTION_INTENTS.md)
- [Hosted Visualize viewport boundary](integrations/VISUALIZE_HOSTED_VIEWPORT.md)
- [Full GUI domain coverage](FULL_GUI_DOMAIN_COVERAGE.md)
