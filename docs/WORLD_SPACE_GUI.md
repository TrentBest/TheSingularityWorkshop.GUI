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

This proves membership in one supplied semantic tree snapshot. The binding's `CreateIntent` helper can then construct a `GuiInteractionIntent` with its validated `TargetId` and corresponding `SurfaceId`, preventing callers from accidentally pairing a target from one binding with a different surface identity. It carries the remaining interaction lifecycle fields supplied by the host, including kind, phase, sequence, and optional qualified position.

This does **not** prove that a physical ray/pointer actually hit that surface or target, that the surface is attached to a live scene object, that the actor may interact, or that a command is authorized. Those remain host responsibilities. Hosts should discard and recreate bindings when the manifested tree is replaced; the binding is not a durable tree revision or capability token, and `CreateIntent` does not extend its lifetime or grant authority.

The focused contract tests are in `tests/Core.Tests/GuiWorldSurfaceTargetBindingTests.cs`. They cover matching and mismatching content roots, missing and duplicate target identities, independent surfaces presenting the same tree, and invalid arguments.

## Interaction path

The intended interaction flow keeps device details outside Core:

1. A source/platform adapter observes a capability-specific event (keyboard, pointer, touch, controller, gaze, accessibility switch, voice, or software source). FSM_UserIO does not poll those devices or own their adapters.
2. The adapter translates the observation/expression into FSM_UserIO's source-neutral `SemanticInteraction` envelope. In current `development`, that envelope carries an application-owned `SemanticIntent`, `InteractionContext`, and optional `SemanticObservation`, `SemanticExpression`, and opaque `SemanticPayload`. The published NuGet Alpha 1 package remains `SemanticIntent`-only; the expanded envelope is development-source functionality until separately authorized and published.
3. The consuming host interprets the UserIO value and resolves it against the active observer, viewport, live scene surface, and current semantic GUI tree. GUI does not infer that a source label or target ID is trusted.
4. The host performs spatial hit testing, validates the exact surface/content-root/target relationship (the Core `GuiWorldSurfaceTargetBinding` helper can verify semantic tree membership after the host hit test), and checks interaction policy and authorization.
5. The host maps the accepted request into a `GuiInteractionIntent` with stable target identity, operation, lifecycle phase, producer sequence, and an explicitly space-qualified position where required. When the request came from a world-space panel, it also carries that panel's `SurfaceId` separately from `TargetId`; this preserves presentation provenance without conflating the surface with the semantic control. `SurfaceId` is correlation data, not proof of a hit or an authorization grant. This is a separate GUI semantic contract; FSM_UserIO's envelope is not a GUI interaction or command dispatcher.
6. The consuming experience validates and applies the requested domain operation. It returns an application-owned acknowledgement/result and authoritative updated state.
7. The host rebuilds the semantic GUI presentation from that authoritative state and asks the selected renderer/adapter to manifest it. Focus, capture, cancellation, observer changes, and teardown remain host lifecycle responsibilities.

A `GuiWorldSurface` is not a hit-test result, permission grant, or command. A stable target ID is not trusted merely because it came from a GUI tree. The existing `GuiInteractionSequenceValidator` can reject malformed lifecycle sequences, but it is not authentication or authorization.

## Current FSM_UserIO integration boundary

The current `FSM_UserIO` `development` source defines `SemanticInteraction` as a value envelope, not an event listener, input queue, GUI event, dispatcher, authorization decision, or command. Its `SemanticIntent`, `InteractionContext`, optional observation/expression, and opaque payload provide a source-neutral handoff. The development repository also contains a compile-verified first-person host sample showing keyboard/touch movement and pointer-look mapped to application-owned intents; its navigation payload schema and observer snapshot are sample/host contracts, not GUI Core types.

There is deliberately no direct type equivalence between `SemanticInteraction` and `GuiInteractionIntent`. The host adapter must define and test the mapping, preserve correlation and target provenance, validate any payload schema and bounds, and retain authority over hit testing, focus/capture, policy, authorization, and domain execution. Do not add a GUI dependency on FSM_UserIO merely to make the two vocabularies appear identical. The current published FSM_UserIO Alpha 1 package exposes only `SemanticIntent`; expanded envelope types are development-source functionality.

References: [FSM_UserIO SemanticInteraction source](https://github.com/TrentBest/FSM_UserIO/blob/development/SemanticInteraction.cs), [API contract](https://github.com/TrentBest/FSM_UserIO/blob/development/docs/API_CONTRACTS.md), and [first-person host sample](https://github.com/TrentBest/FSM_UserIO/tree/development/samples/FirstPersonInteractionHostSample).

## Semantic controls and command identity

Core also has a first typed value-control vocabulary:

- `TextInputDefinition` carries the current text value, optional placeholder/validation message, read-only state, multiline intent, and a stable `ChangeCommandId`.
- `SelectDefinition` carries an ordered set of unique stable option IDs, the selected option ID, optional validation text, read-only state, and a stable `ChangeCommandId`.
- `ToggleDefinition` carries the current boolean value, optional validation text, read-only state, and a stable `ChangeCommandId`.
- `GuiBuilder.WithOnClick` declares a stable host-command identity for activation.

These definitions are semantic presentation snapshots and command references. They do not mutate their own values, dispatch commands, establish permission, or imply that a host has bound the command. A consuming host must resolve the node/control identity against its own current domain model, validate the command and submitted value, authorize the actor, apply the operation, and publish a refreshed GUI tree. The stable command ID is a routing key, not a capability token.

For the first world-space workstation, prefer a narrow, explicit control such as an arm/activate action or a specimen-selection control. The host should map the selected GUI node to the Laboratories-owned experiment command, reject stale or unauthorized requests, and rebuild the semantic display from authoritative experiment state. GUI must not own the shrink-ray experiment, specimen identity, outcome probabilities, or incident record.

## Browser-host candidate: WebPage

The current browser-host candidate for the first consumer integration is [WebPage](https://github.com/TrentBest/WebPage), coordinated through its existing [FSM_UserIO host-boundary issue #125](https://github.com/TrentBest/WebPage/issues/125). This is a consumer selection, not an implementation or browser acceptance claim.

The current WebPage `development` source provides a useful starting seam:

- its .NET 10 Blazor WebAssembly host consumes `TheSingularityWorkshop.GUI.Blazor` (NuGet mode) and can consume the GUI sibling source in repository-source mode;
- repository-source mode also references the Renderer and Visualize siblings;
- its host instructions assign browser events, viewport/client sizing, browser presentation, and orchestration to WebPage, while reusable domain/runtime behavior remains in the owning Workshop packages;
- WebPage #125 already tracks browser-event translation to FSM_UserIO semantic values and host policy, and records the CiAi dependency gate that must pass before adding an FSM_UserIO package reference.

The GUI-side [hosted viewport contract](integrations/VISUALIZE_HOSTED_VIEWPORT.md) delegates a semantic `Viewport` node to a host-supplied Blazor fragment. GUI's [world-surface binding](#semantic-target-to-surface-binding) can then preserve the surface and target identities after the host performs a real hit test against its current scene/tree.

**Still unimplemented:** the inspected WebPage source and its existing work items do not establish a live world-space semantic monitor, surface attachment, pointer/ray hit testing against GUI targets, focus/capture/cancel behavior for that surface, or an authorized domain action that refreshes the display. The current Visualize browser preview remains a separate file-fed frame proof. Do not describe the WebPage candidate as the completed workstation.

Reuse the existing cross-repository work rather than opening duplicate issues:

- [WebPage #125](https://github.com/TrentBest/WebPage/issues/125) — browser input adapter and host policy;
- [WebPage #137](https://github.com/TrentBest/WebPage/issues/137) — consuming Laboratories and City without moving their domain ownership;
- [WebPage #128](https://github.com/TrentBest/WebPage/issues/128) — reuse Physics spatial contracts and keep coordinate frames explicit;
- [Visualize #62](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/62) and [#30](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/30) — provider-owned browser scene/frame and panel presentation seams;
- [GUI #110](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/110) — end-to-end world-space workstation acceptance.

The first implementation should trace one existing WebPage-hosted scene and one real user-visible action before selecting the adapter API. WebPage owns scene attachment, hit testing, observer/focus/capture/cancellation, policy, authorization, and lifecycle. GUI owns semantic content and its manifestation contract. Visualize/Renderer own scene execution and representation. The consuming domain owns the authoritative command and resulting state. FSM_UserIO remains a source-neutral input-value boundary, not an authorization or execution service.


### WebPage scene audit — 20 December 2026

A source-level trace of the selected host narrows the first integration seam. The current development tree has two relevant but separate browser experiences:

- `TheSingularityWorkshop/Pages/Explore.razor` is the existing viewport-first Workshop exploration experience. The inspected `development` source constructs an `ExploreExperienceMicroBundle`, keeps its room landmarks in a static `SpatialRoom` list, and manifests `SpatialWorldGuiBuilder.Build(...)` through `BuildGui().Build()`. The page owns keyboard movement, camera-follow navigation, approach/exit transitions, and room callbacks. This is a useful host-owned 2D navigation experience, but it is not a 3D scene graph or a world-space monitor host.
- TheSingularityWorkshop/Pages/Explore3D.razor (routes /rendering-lab and /explore3d) owns a separate canvas with id voxel-substrate-canvas. It imports wwwroot/Workshop/voxel-substrate-lab.js, starts/stops that module, sends specimen/tool/camera intents, and polls render metrics. Its visible controls are ordinary Blazor buttons and a range input. This is a real interactive 3D browser canvas, but the inspected component does not consume the GUI semantic tree, GuiWorldSurface, or GuiInteractionIntent; it is not yet a GUI monitor host.
- TheSingularityWorkshop/Gui/SpatialWorldGuiBuilder.cs manifests spatial scene elements as GUI elements with percentage positioning and click callbacks. Its empty-space click target converts the callback into a world-coordinate destination. That is useful 2D scene navigation, not a spatial raycast or a surface-bound semantic interaction.

This audit changes the implementation choice: do not retrofit the voxel lab's scrape controls as the first GUI monitor merely because it is already 3D. First prove the host seam on the Explore scene (or deliberately create a separately scoped Visualize-backed panel in the voxel lab) and preserve the distinction between a browser DOM/Blazor click and a world-space hit. The host must provide an explicit surface attachment and hit result before it calls GuiWorldSurfaceTargetBinding.TryCreate / CreateIntent.

Evidence boundary: the source audit establishes the current component/module ownership and existing callback paths. It does not establish a working 3D monitor, GPU-backed GUI texture, raycast, focus/capture lifecycle, or domain-authorized action. The FSM_UserIO dependency gate in CiAi #21 remains closed until its exact-candidate decision is recorded; no package reference should be added before then.

## SVG manifestation of actionable controls

`SvgGuiRenderer` now gives semantic `Button` nodes a visible SVG control treatment while preserving each node's stable SVG ID. It marks whether a host command is declared without serializing the command identity into the SVG. A button without a declared command is marked non-actionable.

This closes a GUI-owned visual vocabulary gap only. SVG is still a static manifestation: it does not provide a physical ray hit, coordinate-to-target mapping, input capture, authorization, or command dispatch. A consuming host must resolve its hit against the same immutable semantic tree revision and use the Core revision binding before routing an action.

## Revision-bound actionable targets

Core also provides `GuiWorldSurfaceRevisionBinding` and `GuiWorldSurfaceInteractionSession` for a bounded host interaction against one immutable semantic-tree revision.

The host supplies an opaque, nonblank `ContentRevisionId` identifying the exact tree snapshot it manifested and spatially hit-tested. `TryCreate` then requires the surface root to match, the target ID to occur exactly once, and the target to declare a stable action identity. The action identity is taken from a typed control's `ChangeCommandId` or a button's `onClickCommand` property. The binding exposes the surface, content-root, revision, target, and action identities together.

Before creating or accepting an interaction, the host supplies its currently manifested revision. A mismatch fails closed. The interaction session also requires the bound surface and target identities and delegates Begin → Update → Commit/Cancel ordering and sequence checks to `GuiInteractionSequenceValidator`. Commit and Cancel are terminal for that session.

The revision is deliberately host-owned: GUI does not hash or persist trees, prove that a physical hit occurred, perform coordinate mapping, authorize the command, or dispatch domain state changes. The host must create a fresh binding/session when it replaces the manifested tree, validate its own hit result and command allow-list, authorize the actor, and refresh the semantic presentation from authoritative state after acknowledgement.

**Evidence:** `src/Core/GuiWorldSurfaceRevisionBinding.cs` and `tests/Core.Tests/GuiWorldSurfaceRevisionBindingTests.cs` cover action identity extraction, root/target uniqueness, stale revision rejection, surface/target mismatch, and accepted/terminal interaction lifecycles. This is a Core protocol proof, not a browser/headset world-space workstation.

## What remains outside this increment

| Capability | Owner / next proof |
|---|---|
| Scene geometry, spatial hierarchy, locomotion | Visualize / consuming experience |
| Renderer-specific surface material, texture, depth, LOD | Renderer |
| Keyboard, mouse, controller, gaze, voice, accessibility and software-source observations | Source/platform adapters observe; FSM_UserIO carries source-neutral semantic interaction values; host resolves and applies policy |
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
