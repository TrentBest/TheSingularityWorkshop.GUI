# GUI Engineering Roadmap

The roadmap follows the Land of Idealism: define the semantic boundary first, prove it with tests and a real application, then add platform manifestations and runtime composition.

## Spatial contract implementation checkpoint — 2026-12-17

- [x] Define initial viewport capability terminology and explicit Supported / Unsupported / Unknown reporting in Core (`GuiViewportCapabilities`); repository-wide capability negotiation remains open.
- [x] Define the initial platform-neutral interaction-intent and lifecycle-validation contract (`GuiInteractionIntent`, `GuiInteractionSequenceValidator`); physical input acquisition, target resolution, authorization, and dispatch remain host-owned/open.
- [x] Define immutable world-space GUI surface placement (`GuiWorldSurface`); scene attachment, rendering, hit testing, and device acceptance remain open.
- [x] Define initial observer/camera identity, pose, and validated perspective/orthographic projection parameters (`GuiObserverState`); camera lifecycle and adapter projection application remain open.
- [x] Define initial viewport/observer snapshots (`GuiViewportMetrics`, `GuiObserverState`) and the host-owned Blazor viewport presentation slot; full viewport mapping, synchronization, and immersive host lifecycle remain open.
- [x] Implement typed adaptive layout intent, recursive nested stack planning, deterministic row/column wrapping, and overflow reporting in Core; Blazor and WPF host manifestations have exact-head acceptance for their documented lifecycle and overflow cases.
- [x] Document the GUI-to-Renderer-to-Visualize adaptive-fidelity ownership and hosted-viewport handoff; this is a specified integration boundary, not proof of an end-to-end pipeline.
- [ ] Prove one host-owned adaptive-fidelity specimen with authoritative source/observer revisions, a GUI viewport, Renderer-selected representation, Visualize-produced output, and revision-fenced promotion/fallback.
- [ ] Define a versioned GUI-facing micro-bundle configuration/inspection contract: immutable bundle revision, instance-scoped overrides, typed units/ranges, derived facts, validation, and provenance.
- [ ] Prove one creator override against an owning domain model (for example, a scaled organism) and display coupled authoritative consequences without embedding domain equations in GUI Core.
- [ ] Demonstrate a finite near-field detail working set with an inspectable focus/eviction/promotion explanation; Renderer owns policy and Visualize owns assembly.
- [ ] Define the broader semantic input vocabulary, routing, target resolution, and host authorization boundary.
- [ ] Complete coordinate-transform graph semantics, general affine/non-uniform transforms, and adapter mapping.
- [ ] Complete projection mapping/application and real renderer/host observer lifecycle.
- [x] Carry optional world-surface identity independently from semantic target identity in `GuiInteractionIntent`; enforce surface/target/operation stability across a lifecycle with Core tests.\n- [ ] Prove world-space GUI interaction through a real host-owned scene with an FSM_UserIO-backed path and browser/headset evidence.
- [ ] Complete intrinsic text measurement, typographic line breaking, localization/text scaling, advanced accessibility/focus behavior, and broad cross-adapter layout conformance.

These checkboxes describe the current partial contracts, not completion of the spatial GUI domain. The full evidence boundary is maintained in [Full GUI Domain Coverage](docs/FULL_GUI_DOMAIN_COVERAGE.md) and [Spatial GUI Contracts](docs/GUI_SPATIAL_CONTRACTS.md).

## Phase 0 — define the ideal

- [x] Define GUI as an extrinsic interface layer
- [x] Define manifest boundary
- [x] Distinguish GUI purpose from GUI platform
- [x] Define diagnostic GUI
- [x] Define operational GUI
- [x] Define informational GUI
- [x] Define spatial GUI
- [x] Define immersive GUI
- [x] Define expressive visualization
- [x] Define GUI/FSM_API relationship
- [x] Define the ephemeral GUI lifecycle
- [ ] Survey existing GUI systems and extract recurring semantic primitives
- [ ] Define the digital-shadow coverage principle
- [ ] Convert these principles into executable contracts
- [x] Define the 2D GUI spatial domain
- [x] Define the 3D extension and camera vocabulary
- [x] Define an immutable world-anchored GUI surface placement descriptor
- [ ] Render world-space GUI surfaces through a real host-owned scene adapter
- [ ] Route FSM_UserIO observations through host hit testing into semantic GUI interactions
- [ ] Prove approach, focus, activate, cancel, and leave lifecycle in an interactive 3D host
- [x] Identify the spatial contract surface
- [x] Define GUI as the outer execution boundary
- [x] Define the execution-host / manifestation distinction

## Phase 1 — establish the neutral model

- [x] Recursive GuiNode
- [x] Recursive GuiBuilder
- [x] Coordinate primitives
- [x] Core unit-test project
- [x] Architecture documentation
- [x] Adapter boundary documentation
- [ ] Remove or isolate remaining platform-shaped concepts from Core
- [ ] Define typed semantic property contracts
- [ ] Define stable identity rules
- [ ] Define capability terminology
- [ ] Define representation/media contracts
- [ ] Define semantic input/interaction contracts
- [x] Initial typed text/select/toggle value-control contracts with host-dispatched values
- [x] Initial ordered semantic badge composition with explicit asset and destination references
- [ ] Define localization/internationalization contracts
- [x] Define the initial typed accessibility/alternate-presentation contract (`GuiAccessibilitySemantics`) with Blazor, WPF, and SVG manifestations; exact-head validation and broader platform acceptance remain pending.
- [ ] Define lifecycle contracts

## Phase 2 — expressiveness before platform breadth

- [ ] Define a platform-neutral data-card/diagram contract (namespace/type/member hierarchy, header/body, stable identity, expansion state, and semantic edit actions); see [UML-Inspired Data Cards](docs/DATA_CARDS_AND_UML.md)
- [ ] Define diagram-family semantics separately from renderer layout: class/type, sequence, collaboration/communication, and use-case diagrams first; see [UML-Inspired Data Cards](docs/DATA_CARDS_AND_UML.md)
- [ ] Build a sequence-diagram fixture with participants, ordered messages, response, and a guarded interaction; render the same fixture to SVG and assert it in tests
- [ ] Define validated diagram edit commands and provenance so rendered positions never become the source of truth
- [ ] Prove one deterministic, limited model-to-code generator with explicit required fields, unsupported-model diagnostics, traceability, and compile/test evidence
- [ ] Project a C# AST into ordered using-directive cards and a true namespace/type/member containment tree; test visibility-group ordering, expansion defaults, property details, and stable identity after visibility edits
- [ ] Implement recursive declaration cards: namespace → types → member groups → members → signature/detail cards, including atomic modifier/type/name pills
- [ ] Define and test the exact public-property, public-method, public-field, static-public, protected, private presentation order without losing source modifiers or signature facts
- [ ] Build searchable type chooser with built-ins first and available user-defined/referenced types alphabetically; derive choices from the current project context
- [ ] Route modifier/type/name edits through validated AST commands, then regenerate the projection and preserve identity/scroll the edited member into view
- [x] Specify and test model-derived `Collapsed (n)` summaries and the Core insertion-affordance hint, including empty-region behavior
- [ ] Render collapsed summaries and mode-gated add affordances in the living SVG/WPF/Blazor manifestations; verify view/inspect modes never expose mutation controls
- [ ] Keep code-definition/AST semantics in the code/creation domain rather than GUI Core
- [ ] Establish UML data-card visibility defaults and view/inspect/edit-mode affordances
- [ ] Generate an SVG living data-card diagram from a fixture shared with automated tests
- [ ] Define the per-type documentation inventory and required page contract (purpose, source identity, embedded source-grounded SVG UML class diagram, behavior/constraints, tests, and related types)
- [ ] Build deterministic source/model-to-SVG class-diagram generation and CI checks for missing type pages, missing diagrams, invalid SVG, and stale generated output; document explicit exceptions
- [ ] Define the ecosystem class-diagram layout: focal type center, primitive conduits left, package/repository conduits right, direct users above, and dependencies used below
- [ ] Centralize the brilliant high-contrast GUI.SVG palette and fixed primitive-type color mapping; recover/confirm each primitive's stable token before migrating diagrams
- [ ] Update existing per-type SVG diagrams to the ecosystem layout without inventing unverified source relationships
- [ ] Add source-backed relationship inventory for direct users, direct dependencies, and package/assembly provenance
- [ ] Verify that diagram edits cross an explicit domain command/validation boundary

The model must first prove that it can describe more than conventional widgets.

- [ ] Text and typography
- [ ] Images and media
- [ ] Geometry and 2D drawing
- [ ] Spatial layout
- [ ] Animation and transition intent
- [ ] Data/diagnostic presentation
- [ ] Operational interaction
- [ ] Viewport / scene intent
- [ ] 2D view/viewport contract
- [ ] Coordinate-space and transform contract
- [ ] Camera/observation contract
- [ ] Projection contract
- [ ] Visibility/depth/occlusion contract
- [ ] Hit-testing and interaction-routing contract
- [ ] Selection/focus semantics across views
- [ ] Multi-view synchronization
- [ ] 3D representation intent
- [ ] Deliberately unstructured visual representation
- [ ] Input abstraction independent of physical devices
- [ ] Accessibility intent
- [ ] Localization, Unicode, bidirectional text, and locale-aware presentation
- [ ] State/data observation and binding
- [ ] Spatial accessibility and alternate presentation
- [ ] Spatial performance/LOD hints
- [ ] Semantic geometry primitives and representation contracts
- [ ] Scene/subject hierarchy semantics without renderer ownership
- [ ] View/camera lifecycle and observation state transitions
- [ ] Cross-view identity, selection, focus, and synchronization invariants

## Phase 3 — adapter conformance and measurement

- [x] Blazor contract tests
- [x] Initial WPF renderer contract tests (Windows-native coverage for nested tree order, text, supported dimensions/spacing/colors/typography/alignment, null root, unknown-kind fallback, duplicate-ID rejection, the 256-edge depth guard, and exact semantic-ID preservation through a WPF attached property when `FrameworkElement.Name` cannot represent the ID; broader semantic coverage remains open)
- [x] Initial shared adapter conformance cases (identity, nested hierarchy, child order, and text; broader semantic coverage remains open)
- [x] Build a second materially different adapter (SVG)
- [x] Build the opt-in Markdown document-presentation adapter with target-relative asset resolution
- [ ] Unity UI Toolkit adapter
- [ ] Establish GUI benchmark methodology
- [ ] Establish executable GUI benchmark project and baseline — tracked by [GUI issue #2](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/2)
- [ ] Capability negotiation
- [ ] Adapter-specific manifestation tests

Candidate platforms are implementation targets, not semantic definitions:

- Web / Blazor
- WPF
- WinUI
- Unity UI Toolkit
- Avalonia
- .NET MAUI

## Phase 4 — deterministic GUI artifacts

- [ ] Serialization format
- [ ] Stable GUI manifests/artifacts
- [ ] Versioned GUI contracts
- [ ] Diagnostics for unsupported capabilities
- [ ] Golden-tree tests
- [ ] Deterministic reconstruction tests

## Phase 5 — runtime composition

- [ ] GUI micro-bundle contract
- [ ] Runnable experience contract
- [ ] Execution context contract
- [ ] GUI.Execute(...) execution contract
- [ ] GUI configuration contract
- [ ] Runtime observer model
- [ ] Execution lifecycle ownership
- [ ] External boundary adapter contract
- [ ] Multiple observers of one experience
- [ ] Hot replacement / reconfiguration
- [ ] Headless operation
- [ ] FSM_API integration boundary
- [ ] Input routing boundary
- [ ] Capability negotiation and degradation policy
- [ ] Semantic input contract
- [ ] Telemetry boundary and diagnostic stream

The intended order is deliberately conservative:

1. exercise the semantic model in the WebPage;
2. audit Core and adapters against the theory;
3. establish benchmark baselines;
4. make stable spatial contracts executable;
5. define the minimal execution contract;
6. add capability negotiation and semantic input.

See [Next Contract Surface](docs/NEXT_CONTRACT_SURFACE.md).

## Phase 6 — integration

The WebPage is the intended first practical proving ground for the architecture.

The original migration issue [WebPage #52](https://github.com/TrentBest/WebPage/issues/52) was closed on 2026-09-29. The current WebPage development project references the published GUI.Blazor package by default and can opt into the GUI repository project in repository-source mode. Issue closure and dependency references are not substitutes for end-to-end build/test evidence; keep the remaining integration checklist below unchecked until each criterion is demonstrated.

- [ ] Refactor the WebPage's reusable GUI construction onto TheSingularityWorkshop.GUI
- [ ] Keep WebPage domain semantics outside the GUI repository
- [ ] Demonstrate the Blazor adapter through the WebPage rather than through isolated GUI-only examples
- [ ] Use the WebPage as the ten-minute evaluation path from the GUI documentation
- [ ] Capture representative GUI reference artifacts from the working WebPage
- [ ] Keep the live WebPage manifestation explicitly separate from the semantic GUI contract
- [ ] Publish stable platform packages
- [ ] Document package/version compatibility
- [ ] Establish compatibility policy for GUI artifacts and micro-bundles
