![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)


# Spatial GUI Contracts

This document is the engineering companion to the ideal spatial model. It identifies the semantic questions that must eventually have precise, testable answers before spatial representation becomes a durable Core contract.

Status terms:
- Implemented — present in source and/or tests.
- Specified — vocabulary and intended behavior are documented.
- Proposed — design direction requires a precise contract.
- Unresolved — an architectural question must remain visible rather than being hidden in implementation.

## 1. Spatial vocabulary

The model should distinguish surface, region, element, container, subject, representation, view, viewport, camera, transform, layer, and interaction target.

A panel is a presentation surface. A view is an observation. A viewport is the region through which the observation is presented. A camera is the semantic state describing controlled observation.

Status: Specified.

## 2. Identity must survive movement

Spatial position must never become semantic identity.

A subject can move. A panel can move. A camera can move. A representation can be replaced.

Required tests:
- moving an element does not change its identity;
- replacing a panel does not change its subject;
- replacing a representation does not change the represented subject;
- multiple views can reference one subject without merging their identities.

Status: Proposed.

## 3. Coordinate spaces and transforms

The semantic model should distinguish, where needed:

    semantic/world space
        -> subject/local space
        -> view space
        -> viewport space
        -> surface space
        -> platform manifestation space

A transform maps one space to another without changing semantic identity. Core now provides `GuiSpatialTransform`, an immutable mapping with explicit source/destination space IDs, destination-space translation, normalized quaternion rotation, and positive finite **uniform** scale. Its point operation applies scale, then rotation, then translation. `Then` composes mappings in explicit first-this-then-next order, and `Inverse` produces the reverse mapping. Both operations preserve the named-space boundary and reject disconnected inputs.

The first implementation deliberately uses uniform scale: it is closed under composition with rotation and translation without silently introducing shear. It does not define physical units, axis-up conventions, a coordinate-space registry, non-uniform scale, shear, a transform graph, or platform projection. Quaternion rotation follows right-handed algebra; callers still own agreement about the meaning of their named spaces.

**Evidence:** `src/Core/GuiSpatialTransform.cs` and `tests/Core.Tests/GuiSpatialTransformTests.cs` cover identity, scale/rotation/translation order, inverse round-tripping, composition order, mismatched spaces, and invalid inputs.

Status: Named-space point/orientation primitives and uniform-scale TRS mapping implemented/tested; general affine and transform-graph contracts proposed.

## 4. The 2D domain

2D is a complete spatial domain, not merely a reduced form of 3D.

It must be capable of describing documents, dashboards, maps, floor plans, schematics, diagrams, image editors, timelines, node graphs, and dense diagnostic surfaces.

A viewport may observe a finite or effectively unbounded semantic space while appearing inside a finite presentation surface.

Status: Specified.

## 5. Views and viewports

A view is not a panel.

One subject may have several observations:

    subject
       -> view A -> viewport A -> panel A
       -> view B -> viewport B -> panel B
       -> view C -> viewport C -> panel C

A panel may also contain multiple viewports.

Status: Specified. Implementation evidence: Core provides a labelled `GuiBuilders.Viewport` factory, and Blazor can delegate nested viewport nodes to a host-owned presentation fragment. This proves a presentation slot, not the full view/viewport, camera, transform, or lifecycle contract.

## 6. Camera semantics

A camera is a semantic observer, not a graphics-engine type.

For 2D it may include center, zoom, crop, rotation, and focus.

For 3D it may additionally include position, orientation, projection, field of view, and clipping parameters.

**Implemented Core slice:** `GuiObserverState` is an immutable semantic observer snapshot. It carries stable observer and scene identities, a coordinate-space-qualified position, normalized orientation, perspective or orthographic projection, and validated near/far clipping parameters. Perspective requires a finite vertical field of view in the open interval (0, 180); orthographic projection requires a positive finite vertical extent. The focused contract tests are in `tests/Core.Tests/GuiObserverStateTests.cs`.

This is observer state, not a camera controller or renderer camera. It does not define camera movement/input, viewport-to-projection mapping, projection matrices, lens distortion, view synchronization, or host lifecycle. The host and rendering pipeline remain responsible for applying the semantic snapshot.

Status: Observer identity, pose, projection choice, and clip-range snapshot implemented/tested; camera control, projection mapping, and lifecycle remain proposed.

## 7. Projection

Projection maps an observed spatial domain into a presentation space.

The model should eventually distinguish orthographic, perspective, and 2D affine observation, along with projection parameters, clipping behavior, and viewport mapping.

Tests should compare semantic projection intent rather than native renderer classes.

Status: Proposed.

## 8. Visibility, depth, and occlusion

The model must eventually define semantic visibility relationships:

- 2D layer order;
- 3D depth order;
- clipping;
- occlusion;
- hidden versus collapsed versus present-but-not-visible;
- transparency intent where meaningful.

The goal is not to reproduce a GPU depth buffer. It is to define what an adapter must preserve.

Status: Proposed.

## 9. Hit testing and interaction routing

Spatial interaction should follow a semantic path:

    physical input
        -> platform coordinates
        -> semantic coordinate space
        -> hit test
        -> interaction target
        -> semantic action

The contract must address overlapping targets, ordering, non-interactive regions, pointer capture, drag continuity, keyboard focus, gaze, controller input, and voice equivalents.

**Implemented / tested Core foundation:** `GuiWorldSurfaceTargetBinding` proves that a reported target ID occurs exactly once in the declared immutable GUI tree and belongs to the surface's declared content root. `GuiWorldSurfaceRevisionBinding` adds the host-owned content revision and declared action identity; `GuiWorldSurfaceInteractionSession` rejects mismatched surface, target, or current content revision and applies the interaction lifecycle sequence validator. These are semantic membership and stale-snapshot guards only. They do not perform the physical input translation, surface-plane intersection, layout hit test, focus/capture policy, authorization, dispatch, or domain acknowledgement.

**Remaining host acceptance path:** the host must resolve pointer/ray input against the exact presented scene/frame, map the surface-local hit through the active GUI layout to one semantic target, preserve both scene/frame and GUI-content provenance, then submit the intent through host policy. The domain must acknowledge the command and publish refreshed GUI content. No competing scene graph or raycaster belongs in GUI Core.

**Evidence:** `src/Core/GuiWorldSurfaceTargetBinding.cs`, `src/Core/GuiWorldSurfaceRevisionBinding.cs`, `src/Core/GuiInteractionSequenceValidator.cs`, and `tests/Core.Tests/GuiWorldSurfaceRevisionBindingTests.cs`.

Status: Semantic target membership and revision/lifecycle guards implemented/tested; physical hit testing and end-to-end host routing remain unimplemented/unverified.

## 10. Selection and multi-view synchronization

Selection is semantic state, not merely a highlight.

The model should distinguish subject selection, view focus, input focus, hover/pointing state, active interaction target, and camera focus.

Multiple views may observe the same subject, different subjects, or intentionally remain independent. Synchronization must be explicit.

Examples include synchronized time, selection propagation, linked cameras, and one view controlling another.

Status: Proposed.

## 11. Rendering intent

The semantic model may need to express meaning such as emphasis, selection, focus, annotation, schematic mode, preferred projection, visual priority, and level-of-detail intent.

It should not become a bag of renderer-specific properties.

Principle: meaning belongs in Core; mechanisms belong in adapters.

Status: Proposed.

## 12. Time and animation

Spatial interfaces are temporal.

The subject may move, the camera may move, data may change, or a presentation transition may run.

The model should distinguish semantic state change from platform-specific interpolation so that animation does not become part of domain identity.

Status: Proposed.

## 13. Accessibility and alternate presentation

Spatial content must remain meaningful when pixels are not the only presentation.

Maps may need landmarks and ordered regions. 3D scenes may need object descriptions and nonvisual summaries.

The same spatial semantics should be usable by visual rendering, accessibility, automation, testing, and other observers.

Status: Proposed.

## 14. Localization and spatial layout

Localization changes geometry.

Text expansion, writing systems, directionality, fonts, and locale-sensitive presentation can change layout.

Semantic position must therefore remain distinct from localized content and platform typography. Coordinates must never secretly encode the expected width of an English label.

Status: Specified.

## 15. Performance and level of detail

A semantic spatial model can describe a large reality without requiring every adapter to materialize everything at full fidelity.

Future platform-neutral hints may include visibility-based loading, level of detail, culling, progressive representation, virtualization, and update frequency.

These are adapter concerns, but the semantic contract may need a stable vocabulary for requesting them.

Status: Proposed.

## 16. Persistence and deterministic reconstruction

If GUI is a semantic artifact, spatial state should eventually be serializable.

Questions include coordinate-space versioning, stable IDs, transform precision, camera persistence, viewport persistence, selection persistence, compatibility, and deterministic reconstruction.

Status: Proposed.

## 17. 2D-to-3D continuity

The intended path is:

    2D semantic space
        -> 3D semantic space
        -> controlled observation
        -> projection
        -> 2D viewport
        -> presentation surface

A richer subject does not require a second GUI theory. Depth enriches the subject; observation and presentation remain recognizable.

Status: Specified.

## 18. Platform capability boundaries

A platform may not support every semantic capability.

Adapters should manifest, negotiate, degrade predictably, or reject with a diagnostic. Silently changing meaning is the failure mode to avoid.

Status: Proposed.

## 19. Spatial conformance test

A future adapter-conformance suite should exercise the same semantic scenarios:

1. place subjects in 2D;
2. transform a subject into nested spaces;
3. create multiple views of one subject;
4. change a camera without changing subject identity;
5. select a subject in one view;
6. route interaction through a viewport;
7. extend the subject into 3D;
8. project it into a 2D viewport;
9. exercise unsupported capabilities;
10. serialize and reconstruct the semantic artifact.

The test compares semantic outcomes, not native control classes.

Status: Proposed.

## 20. Boundary

This work does not put a full graphics engine, GPU, physics engine, or renderer inside Core.

It defines the semantic questions that need a stable home before those implementation concerns cross the boundary.

The desired end state is:

    digital reality
        -> semantic observation
        -> semantic GUI representation
        -> platform adapter
        -> native manifestation

The adapter may be sophisticated. Core should remain semantically precise.

## 21. Adaptive layout, viewport fit, and intentional overflow

Core now defines immutable typed layout intent in `src/Core/GuiLayoutIntent.cs`:

- `GuiLayoutAxis` validates optional minimum, preferred, and maximum logical dimensions plus non-negative grow/shrink intent. Its axis resolver preserves declared bounds and never silently clips content when the minimum exceeds available space.
- `GuiLayoutIntent` combines width and height constraints with container direction, cross-axis alignment, wrapping, overflow policy, and spacing.
- Enumerations distinguish visible, scroll, clip, and collapse overflow, and distinguish no-wrap from wrap.

**Evidence:** `tests/Core.Tests/GuiLayoutIntentTests.cs` covers constraint ordering and validation, preferred/intrinsic sizing, grow/shrink behavior, minimum preservation, and container intent.

`GuiNode` now carries this intent as an optional typed property, and `GuiBuilder.WithLayout(...)` snapshots it into immutable trees. Re-composition through `Child(GuiNode)` preserves the intent; legacy nodes and builders remain valid with no layout declaration. The string-valued `Properties` bag remains separate and is not used to encode layout constraints. Tests cover builder snapshot behavior and child-node composition.

This is an executable Core allocation foundation, not a complete adaptive layout engine. `GuiLayoutAxis.Resolve` resolves one axis in isolation; `GuiLayoutPlanner` performs deterministic recursive vertical/horizontal stack planning, including sibling grow/shrink allocation, min/max bounds, spacing, cross-axis alignment, adapter-supplied intrinsic dimensions, and overflow reporting. It does not measure text, calculate line breaks, implement wrapping, select device breakpoints, or enact scroll/clip/collapse behavior. Hosts still provide usable viewport measurements (including safe-area/system-chrome deductions) and own resize observation. Adapters must map or explicitly report unsupported intent; no device-pixel breakpoints belong in Core.

Status: Typed intent, immutable node integration, and nested stack allocation implemented/tested; intrinsic text measurement remains adapter-supplied, while wrapping, breakpoint selection, native overflow behavior, and adapter manifestation/conformance remain outstanding.


### 21.1 Deterministic nested layout planning

\`GuiLayoutPlanner\` now consumes a \`GuiNode\` tree, a host-measured \`GuiViewportMetrics\` snapshot, and optional adapter-supplied \`GuiIntrinsicSize\` measurements. It produces an immutable renderer-neutral tree of logical rectangles in source-child order. Vertical and horizontal stacks allocate preferred/intrinsic main-axis sizes, distribute available space according to grow weights, shrink toward declared minimums, apply cross-axis alignment, and retain spacing. Nested containers are planned recursively.

The planner deliberately does not estimate text metrics or line breaks. An adapter supplies measured intrinsic dimensions for content whose geometry depends on typography or platform rendering. The planner reports content extents and \`HasOverflow\`; it does not enact scrolling, clipping, collapse, or native layout. Hosts remain responsible for safe-area deductions and rerunning the planner after viewport changes. \`GuiLayoutWrap.Wrap\` currently fails explicitly with \`NotSupportedException\` rather than pretending that line breaking is implemented.

**Evidence:** \`src/Core/GuiLayoutPlanner.cs\` and \`tests/Core.Tests/GuiLayoutPlannerTests.cs\` cover nested vertical placement, adapter-provided intrinsic dimensions, minimum-size overflow reporting, weighted horizontal growth and shrinkage, and cross-axis centering. The planner is a deterministic Core allocation pass, not yet an adapter-conformance claim.

Status: Deterministic nested stack planning implemented/tested for vertical and horizontal layouts; line wrapping and platform manifestation remain outstanding.

## Relationship to the documentation

Ideal GUI defines the destination.
GUI Spatial Domain introduces the vocabulary.
Spatial Representation explains the theory.
Architecture defines the engineering boundary.
Platform Adapters define manifestation responsibilities.
Roadmap tracks implementation work.

This document is the bridge between the ideal model and future executable contracts.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI" aria-label="Visit The Singularity Workshop GUI repository">
    <img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" />
  </a><br />
  <strong>The Singularity Workshop · GUI</strong><br />
  <em>Making software meaning visible to people.</em><br />
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI">Repository</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/START_HERE.md">Explore GUI</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/GALLERY.md">Visual Gallery</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues">Issues and ideas</a>
</p>
