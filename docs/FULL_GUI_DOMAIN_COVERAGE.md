## World-space workstation vertical slice — active priority

[GUI issue #110](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/110) now defines the primary follow-on: a live, interactive workstation/display manifested on a host-owned 3D scene object, not a screenshot or static texture. The intended first exhibit has one semantic GUI tree, one actionable control, a host-authorized domain acknowledgement, a refreshed display, approach/leave and cancellation lifecycle, resize/aspect handling, and an accessible 2D fallback.

**Implemented candidate prerequisite:** `GuiInteractionIntent` now carries optional `SurfaceId` separately from semantic `TargetId`; `GuiInteractionSequenceValidator` rejects surface changes during one lifecycle. Core tests cover optional/invalid surface identity and target/surface consistency. This is a provenance and sequence contract only; it does not prove a trusted hit-test binding or world interaction.

**Exact candidate evidence:** PR #109 head [`09d3f4392142b39daaf103094369f208bf9d5ca8`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/09d3f4392142b39daaf103094369f208bf9d5ca8) passed all eight PR workflows: Package GUI #2237, Core layout #316, Documentation quality #636, Solution-derived UML #1294, Source-derived diagrams #1431, Physics Contact Impulse SVG #309, CiAi Commit Evidence #785, and Interface Observatory Pages build #850. The Pages artifact was uploaded and the deploy job was skipped for the PR event. Push Core layout passed; Sith Policy failed closed because the branch inventory is still 15.

**Existing upstream foundations:** FSM_UserIO development has a compile-verified first-person semantic interaction sample; Visualize development has a versioned observer API and same-origin host example for Soldier Field. These are useful inputs, not a generic world-display runtime. See [World-Space GUI Surfaces](WORLD_SPACE_GUI.md).

**Still open:** host-owned scene attachment; generic Visualize world-scene/panel submission; actual GUI manifestation on 3D geometry; browser/device source acquisition and ray/pointer hit testing; target/surface binding validation; focus/capture/cancel and approach/leave lifecycle; authorization and domain acknowledgement; resize/occlusion/depth/legibility; 2D fallback acceptance; and browser/headset evidence. StoryBuilder owns canonical destination/place/route/scene/revision/beat identities; the GUI-local "Interface Observatory" name is not canon. Coordination is recorded in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21) and hidden-lab consumer requirements in [StoryBuilder #44](https://github.com/TrentBest/StoryBuilder/issues/44). No StoryBuilder-authored response or canonical assignments have been observed.

## Typed accessibility implementation slice — exact-head tests passed

PR #109 adds immutable `GuiAccessibilitySemantics` to `GuiNode` and the fluent builder, with initial Blazor ARIA/hidden/tabindex mapping, WPF AutomationProperties/focus mapping, SVG semantic-group output, and Core/adapter tests. The adapter test suite passed on exact code head [`09d3f439`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/09d3f4392142b39daaf103094369f208bf9d5ca8). This is an initial semantic contract, not complete accessibility parity. WPF's native UI Automation control type is derived from its native element; the platform-neutral role hint is not currently translated there. Relationships, full role validation, dynamic focus management, keyboard routing, localization/bidi/scaling, assistive-technology acceptance, and non-visual spatial interaction remain open. See [Accessibility and Alternate Presentation](ACCESSIBILITY_AND_ALTERNATE_PRESENTATION.md).

<!-- Exact-head checkpoint 8938e131e31befaaee93c0f5f0b9dc4e0220e83c -->
## Current candidate and evidence checkpoint — 2026-12-18 — 8938e13

The active candidate is [PR #109](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/109), open/draft against `development`, exact head `8938e131e31befaaee93c0f5f0b9dc4e0220e83c`. All eight PR workflows passed on the immediately preceding source head `486fa06ec29b219b6605e67516e54cf65c46b7b1`; the current head adds documentation-only evidence and governance checkpoint updates, and its own eight exact-head workflows are queued. Do not project the previous green result onto this documentation head until its workflows finish.

Previous exact-head Pages run [#838](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/50421287554) successfully assembled and validated the Interface Observatory artifact, generated the GUI.SVG gallery from the actual adapter, verified the pinned Visualize Renderer policy, included runnable browser demonstrations, stamped Jazz Hands, validated exact-source evidence and local resources, and uploaded the artifact. Deploy was skipped for the PR event; no public deployment is claimed.

The push-triggered Core layout validation #282 passed. Sith Policy #1038 failed closed because the live inventory remains 15 branches (13 feature branches plus `development` and `master`). The exactly-two-branch rule remains intact; no branch was deleted and no PR closed.

**Domain status remains OPEN.** Current implementation includes the immutable renderer-neutral semantic tree, typed text/select/toggle controls with host-dispatched values, initial viewport/observer/world-surface/interaction contracts, deterministic adaptive layout planning, and tested Blazor/WPF plan manifestations and host resize lifecycles. These do not establish full domain coverage. Open gates include intrinsic text measurement/typographic line breaking; localization, Unicode/bidirectional layout and text scaling; advanced accessibility semantics, dynamic focus and reachable actions (the initial typed name/description/role/hidden/focus contract is implemented on the candidate but awaits exact-head validation); safe-area/usable viewport inputs; semantic input routing, target resolution and host authorization; general transforms/projection; world-space host interaction; broad adapter conformance; and end-to-end owner-backed adaptive-fidelity and creator micro-bundle specimens.

StoryBuilder issue [#21](https://github.com/TrentBest/StoryBuilder/issues/21) contains the Interface Observatory handoff. No StoryBuilder-authored response or canonical destination/route/place/scene/revision/beat assignments have been observed. GUI does not mint shared narrative IDs.

No merge, release, NuGet publication, public Pages deployment, privileged workflow dispatch, branch deletion, or `master` mutation occurred.

---

<!-- Last fully verified source checkpoint dfcb16e94269a9917904ac2f26c58fcd9733ef4c; later documentation alignment is pending exact-head verification -->
## Last fully verified implementation checkpoint — 2026-12-17 — dfcb16e

The eight workflow results below are tied to the exact source head `dfcb16e94269a9917904ac2f26c58fcd9733ef4c` on draft PR #109 against `development`. Subsequent documentation-only commits add the hyper-detailed visualization handoff, align the README and hosted-viewport contract, and classify the integration in this coverage map and roadmap. Those later changes must pass their own exact-head workflow run before they are described as verified.

All eight pull-request workflows completed successfully on this exact head:

- [Package GUI #2208](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/50222664955)
- [Core layout validation #256](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/50222664802)
- [Documentation quality #612](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/50222664855)
- [Solution-derived UML #1271](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/50222664759)
- [Source-derived diagrams #1408](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/50222664760)
- [Physics Contact Impulse SVG #286](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/50222664767)
- [CiAi Commit Evidence #759](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/50222664758)
- [Interface Observatory Pages build #827](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/50222665250)

Pages #827 assembled the site, validated the artifact and uploaded it successfully. The deploy job was skipped for the pull-request event. This is exact-head artifact evidence, **not** a public Pages deployment. StoryBuilder issue [#21](https://github.com/TrentBest/StoryBuilder/issues/21) has been updated with the green evidence and a request for canonical destination/route/place/scene/revision/beat identities, atlas placement, and visitor passage. Those identities remain StoryBuilder-owned and pending; GUI will not invent substitutes.

The GUI domain-definition gate remains **OPEN**. In particular, intrinsic text measurement and typographic line breaking, localization/text scaling, accessibility/focus and reachable primary actions, safe-area/usable-viewport inputs, broader cross-adapter capability conformance, and owner acceptance remain open. A green pipeline validates the candidate evidence; it does not imply that these domain decisions are complete.

No merge, public deployment, NuGet release/publication, workflow dispatch, branch deletion, or `master` mutation occurred.

---

<!-- Exact-head checkpoint 025aaa46805618b27f59712449977bf70f9a598f -->
## Exact-head checkpoint — 2026-12-17 — 025aaa4

The active candidate is [PR #109](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/109), open/draft against `development`. All eight pull-request workflows completed successfully against this exact source head:

- [Package GUI #2200](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120892): Core 172, Blazor 26, Markdown 7, SVG 95, adapter conformance 9, and **WPF 77** tests passed. The new STA WPF host test proves nested ScrollViewer extent/scrollbar behavior and nested Canvas clipping after measurement. Real Chromium Blazor-host acceptance, package metadata, clean-consumer verification, and WPF archive-only consumer verification passed. NuGet publication was skipped.
- [Documentation quality #604](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120910), [Core layout validation #232](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120863), [Solution-derived UML #1263](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120843), [Source-derived diagrams #1400](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120882), and [Physics Contact Impulse SVG #278](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120874) passed.
- [CiAi Commit Evidence #751](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120831) passed and uploaded exact-source observation/provenance artifact [17082003684](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120831/artifacts/17082003684), SHA-256 `3821dbc2cc441a0b4fb1a761b2a3d669c5d8ebd9e3318e482e8a94ae6c3708c6`.
- [Interface Observatory Pages build #819](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979121554) passed. It assembled the full site, verified the Visualize Renderer-policy input, generated the GUI.SVG gallery, stamped Jazz Hands across all 10 HTML pages, validated all local resources, and uploaded artifact [17081139601](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979121554/artifacts/17081139601), 3,683,015 bytes, SHA-256 `06c06215ae6f8d7d4e7168a88108110d3eb31f87434a06a7e6356f69bafeef0f`. The deploy job was skipped; this is not a public deployment.

The push-triggered [Sith Policy #1004](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979115225) correctly failed closed: the live inventory is 15 branches (13 feature branches plus `development` and `master`). No branch was deleted, no PR closed, and the policy was not weakened.

Remaining domain work includes text measurement/typographic line breaking, localization/text scaling, accessibility/focus and reachable primary actions, safe-area/usable-viewport inputs, broader cross-adapter capability conformance, and owner acceptance of the domain definition. The GUI domain-definition gate remains OPEN. StoryBuilder owns shared destination/route/place/scene/revision/beat identities and visitor passage; Interface Observatory remains a GUI-local exhibit name pending StoryBuilder canon. No merge, release, NuGet publication, Pages deployment, workflow dispatch, branch deletion, or `master` mutation occurred.

---

<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Full GUI Domain Coverage Map

**Purpose:** maintain one evidence-oriented map from the Workshop's expansive GUI domain to implemented contracts, adapter manifestations, tests, and documentation. This is an engineering control document, not a claim that every domain capability is shipped.

**Current target:** `development`. This document began as a draft on `docs/full-gui-domain-coverage-2026-10-23` and has been reconciled as a starting inventory, not yet accepted as a complete domain definition.  
**Release status:** BLOCKED. The previously recorded 80% readiness estimate from 2026-10-22 is stale and is not a current release decision. See [Release Readiness](RELEASE_READINESS.md) for the explicit domain-definition gate.

## World-space GUI surface placement

**Implemented in Core:** `GuiWorldSurface` describes a stable presentation-surface identity, semantic GUI content-root identity, explicitly space-qualified position, normalized orientation, and positive finite width/height. The same semantic content may be manifested on multiple distinct world surfaces. See [World-Space GUI Surfaces](WORLD_SPACE_GUI.md) and `tests/Core.Tests/GuiWorldSurfaceTests.cs`.

**Not yet demonstrated:** scene attachment, mesh/material generation, rendering, spatial hit testing, pointer/gaze/controller targeting, FSM_UserIO integration, focus/capture lifecycle, accessibility fallback, or browser/headset execution. The interaction intent now carries an optional surface identity independently of the semantic target, and the lifecycle validator enforces that the pair remains stable; this is identity/protocol groundwork, not a trusted hit-test or host integration. The descriptor is not an interactive panel implementation. The next proof is a host-owned 3D terminal with one FSM_UserIO-backed interaction path and exact browser/device evidence.

## Hyper-detailed visualization handoff

**Specified integration boundary; end-to-end GUI-hosted pipeline not yet demonstrated.** GUI provides the semantic viewport/panel identity, presentation layout, accessibility/alternate views, interaction intent, and host-facing lifecycle seam. Renderer owns observer-relative Event Horizon and bucket policy, representation/cadence/invalidation decisions, and renderer-neutral frame provenance. Visualize owns scene realization and incremental bucketed image assembly, including retained output. The experience/host owns authoritative source state, observer/source revisions, authorization, and the publication boundary.

The intended fidelity model is multidimensional rather than a binary near/far switch: spatial, temporal, behavioral, interaction, semantic, and composition detail may receive different budgets. A lower-cost representation must preserve required identity and meaning. Promotion to richer output must be revision-valid and cover the current observer view before replacing the existing presentation.

GUI does not own Event Horizon thresholds, bucket scheduling, image bytes, GPU handles, Visualize resource lifetime, or authoritative simulation. Existing GUI viewport/observer/world-surface contracts are integration inputs; they do not prove automatic binding across GUI, Renderer, Visualize, and a live host. The next evidence is a small host-owned specimen with one authoritative source, one observer, one GUI viewport, one Renderer-selected representation, one Visualize-produced output, and a revision-fenced promotion/fallback path.

See [Hyper-Detailed Visualization Handoff](integrations/HYPER_DETAILED_VISUALIZATION_HANDOFF.md), [Renderer presentation handoff](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/blob/development/docs/PRESENTATION_HANDOFF.md), and [Visualize bucketed image assembly](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/BUCKETED_IMAGE_ASSEMBLY.md).

### Creator micro-bundle configuration and coupled domain consequences

**Proposed GUI contract; not implemented as a runtime capability.** The [creator micro-bundle inspection contract](integrations/CREATOR_MICROBUNDLE_INSPECTION.md) describes a semantic configuration/inspection surface for pinned bundle artifacts and instance-scoped overrides. It requires typed parameters with units/ranges, explicit validation, domain-derived facts, model/configuration provenance, and a visible distinction between creator inputs, derived values, measured runtime values, and illustrative estimates.

The giant-mosquito scenario is a domain-boundary test: changing scale must not be treated as a geometry-only transform. Organism and physics owners must determine the coupled consequences for dimensions, mass/inertia, feeding, metabolism, waste, wing kinematics, flight forces and air interaction. GUI may present those values and semantic controls; it must not implement the equations or become a second micro-bundle registry. Artifact installation/composition, organism behavior, physics, Renderer policy, Visualize assembly, host lifecycle/authorization, and StoryBuilder canon remain separately owned.

The near-field showcase target includes extreme close inspection of rock cracks/grains, fuzzy moss, tiny insects and dust while a finite observer-relative detail working set keeps unrelated regions economical. Renderer owns allocation/eviction/cadence; Visualize owns realization and retained-image composition. GUI's proposed contribution is the semantic inspector and diagnostic presentation. No live biological simulation, flight/fluid solver, production GPU path, or automatic end-to-end integration is claimed.

## Governing boundary

The GUI is the extrinsic observation and interaction boundary around an experience. It does not own the experience manifest, domain state, or FSM lifecycle. A manifest describes the experience's MicroBundles/configuration; runtime composition belongs to FSM_COS; GUI observes, accepts semantic input, and manifests a view through an adapter.

The shared Workshop standard is [FSM_COS Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md), supplemented by [FSM_COS Living UML and Data-Card Visual Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/docs/UML_VISUAL_STYLE.md) and this repository's [UML-Inspired Data Cards](DATA_CARDS_AND_UML.md). Each implementation claim must point to source and executable evidence. A concept being specified is not the same as a supported API.

## Domain-definition gate — OPEN

This map is an inventory and evidence ledger; its existence does **not** mean the GUI domain is fully defined. No release candidate or package version/channel may be selected until the owner accepts the domain definition and its documentation. The goal is a complete, testable statement of what GUI means and owns—not an assertion that every future capability must be implemented before release.

The domain definition must make these boundaries explicit:

1. **Semantic intent:** the platform-neutral GUI tree, declaration vocabulary, identity, containment/order, properties, styles, and extension points.
2. **Observation and input:** what it means to observe domain/runtime state, what semantic input/actions are represented, and where commands cross into the authoritative domain. The GUI is not the source of truth for the experience.
3. **Lifecycle and composition:** creation, update, replacement, multiple observers, suspension/disposal, and the boundary with FSM_API/FSM_COS and experience manifests. GUI must not duplicate the composition/runtime owner.
4. **Representation space:** conventional controls and information, 2D/spatial views, 3D/immersive intent, expressive media, charts, animation, and future extensions. For each, distinguish a semantic concept from a shipped API.
5. **Manifestation/adapter contract:** Core owns neutral semantics; Blazor/WPF/SVG each declare supported, unsupported, partial, and unverified behavior. GUI.SVG owns semantic GUI-tree-to-SVG interoperability; general visual-scene SVG ownership belongs to Visualize. Renderer owns observer-facing representation/visibility decisions, not GUI serialization or domain composition.
6. **Host and safety boundaries:** accessibility, keyboard/focus, event routing, native/browser/Markdown limitations, external references/resources, and what serialization does not guarantee. Host behavior must not be inferred from a static artifact.
7. **Evidence and learning path:** each capability has an owner, non-goals, status, public types/source, tests, a runnable example or consumer where applicable, failure/alternative cases, limitations, and next evidence needed. Theory chapters trace intuition → concepts → reasoning → implementation → evidence/limits → counterexample/open question → practice/further reading.
8. **Documentation conformance:** every Markdown page has one Workshop moniker at the top and the standard Workshop footer at the end, with no duplicate moniker; links and badges resolve; authored and generated pages retain accurate evidence boundaries; the README keeps the canonical five-section entry path.

Every capability must be classified as **implemented/tested**, **implemented/partial evidence**, **specified**, **proposed**, **unverified**, or **owned elsewhere/not in this package**. These categories are not interchangeable. A concept can be in the domain without being implemented; a generated type inventory does not infer user intent; a green build does not close a conceptual boundary; and a visual does not prove runtime behavior.

## Open domain decisions that block acceptance

- **UML member grouping and static semantics:** [UML Views and Data-Card Standard](UML_VIEWS_AND_DATA_CARD_STANDARD.md) now records a reconciled presentation proposal: Public instance → Static (all access levels, exact accessibility retained) → Protected instance → Internal instance → Private instance → Other/unrecognized; within each bucket Properties → Methods → Fields → other supported kinds. Static is a presentation bucket, not a language accessibility level, and each declaration appears once. This resolves the documentation-level ambiguity while preserving exact source modifiers. The semantic model, renderers, fixtures, tests, and examples still need alignment and owner acceptance; the domain gate remains OPEN.
- **Charting contract:** a first vertical slice is implemented: Core exposes `BarChartDefinition`, `BarChartCategory`, and `BarChartSeries` with identity, ordered categories/series, finite-or-missing observations, axis labels, units, and accessibility description; GUI.SVG's `BarChartSvgRenderer` renders single-series categorical vertical bars with positive/negative values, missing/empty states, visible labels, and accessible text. Grouped/stacked/multiple-series rendering is deliberately rejected or unsupported; line/time-series, area, pie/donut, scatter, histogram, range/band, gauge, interactive behavior, and Blazor/WPF chart manifestation remain unimplemented or unverified. See [Charting](CHARTING.md), [Core chart contract](../src/Core/BarChartDefinition.cs), [SVG capability declaration](../src/SVG/SvgChartCapability.cs), and [BarChartGallery](../samples/BarChartGallery/Program.cs). The broad chart taxonomy and cross-adapter capability negotiation remain open.
- **Cross-adapter parity:** define capability-by-capability behavior rather than promising pixel parity. Blazor candidate-version/WebPage integration and the Windows archive-only WPF consumer remain separate evidence gates.

**Documentation conformance is not yet complete repo-wide.** A targeted identity check confirms that `docs/TESTING.md`, `docs/CLASS_DOCUMENTATION_STANDARD.md`, `docs/GUI_TAXONOMY.md`, and `docs/THEORY_GUIDE.md` now have one moniker and the standard footer. This pass also applied the same identity treatment to `docs/CHARTING.md`, this experience brief, and `src/Markdown/README.md`, which were missing it. The repository currently contains 238 Markdown files; the complete inventory still needs automated checks for exactly one top moniker, canonical footer, valid local links/assets, and correct generated/authored ownership. The theory guide also needs editorial review against the full textbook checklist. Do not claim repo-wide conformance until that full inventory passes.

The review path is tracked by [issue #63](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/63). The existing [GUI domain-map draft PR #40](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/40) supplied the initial matrix, but its branch statuses and evidence references must be reconciled against current source/tests. Owner acceptance is required to close this gate.

## Candidate SVG capabilities awaiting integration

The following capabilities are being developed in review branches and must not be counted as part of the current `development` implementation until their pull requests are reconciled, validated, and accepted:

- **Directed graph renderer — [PR #91](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/91), candidate for issue #90.** The proposed renderer-neutral graph snapshot and deterministic SVG projection cover directed edges, node/edge labels, style legends, clusters, accessible metadata, HTTPS links, validation, and bounded deterministic layout. The consumer owns graph meaning, topology, evidence, and readiness; GUI.SVG owns presentation and safe serialization. This is a generic rendering capability, not a CiAi dependency model.
- **Machine-course SVG renderer — [PR #93](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/93), candidate for issue #92.** The proposed course model renders supplied lanes, stages, transitions, statuses, and progression without inferring machine archetypes or pipeline state. The consumer supplies authoritative topology, evidence, and progression; GUI.SVG renders the supplied snapshot. A knight marker or goal is not proof of live ADP progress unless its input is evidence-backed.

These PRs remain review candidates. Do not describe either renderer as shipped on `development`, and do not use a Pages illustration as a substitute for source/tests and merge evidence.

## Status vocabulary

- **Implemented / tested** — the contract exists in source and the named behavior has executable coverage.
- **Implemented / partial evidence** — code exists, but scope or hostile/boundary behavior is not fully verified.
- **Specified** — the intended semantic distinction is documented; implementation is not implied.
- **Proposed** — contract, API, or runtime behavior still needs a decision and tests.
- **Unverified** — source or integration must be inspected before a reliable status can be assigned.
- **Not in this package** — the responsibility belongs to a host, FSM_COS, a domain adapter, or another package.

## Domain-to-evidence matrix

| Domain | Intended responsibility | Current evidence/status | Required closure evidence |
|---|---|---|---|
| Neutral recursive model | Represent GUI intent without binding Core to a platform | Core `GuiNode` / builders exist; Core test project and generated type inventory exist. Full platform-neutral dependency/API audit remains open. | Public API inventory, dependency audit, invariants and invalid-input tests, consumer example from packed Core package. |
| Composition and identity | Parent/child containment, stable node identity, sibling order | Recursive immutable `GuiNode` snapshots and iterative `GuiBuilder.Build()` exist; cycles and repeated mutable builder instances in multiple locations are rejected. Duplicate IDs remain permitted by the direct node contract and lookup returns the first depth-first, left-to-right match. | Cross-adapter tree/order/identity matrix; generated-ID collision policy; explicit identity scope and invalid-node policy. |
| Properties and styling | Typed or documented semantic properties, text, color, size, layout | Current string/property vocabulary is represented in adapters; no claim of universal typed property parity. | Source-derived property inventory; supported/unsupported/unverified mapping by adapter; valid, malformed, missing, and out-of-range tests. |
| Adaptive layout and viewport fit | Fit semantic composition to measured usable space, reflow content, and make overflow intentional | **Implemented / tested:** Core typed `GuiLayoutIntent`, immutable node integration, deterministic nested vertical/horizontal stack allocation, adapter-supplied intrinsic sizes, explicit child wrapping into rows/columns, and overflow reporting. **Blazor manifestation and host lifecycle:** `BlazorGuiLayoutRenderer` validates a matching plan/tree and maps logical rectangles to CSS positioning; `Visible`/`Scroll`/`Clip` are mapped and `Collapse` is rejected. `GuiAdaptiveLayoutView` observes its own CSS-pixel content box through a packaged ResizeObserver module, ignores hidden/zero/unchanged measurements, replans on positive size and parameter changes, refreshes the render tree, and disconnects on async disposal. Real consuming-host Playwright/Chromium acceptance passes hidden-to-visible measurement, hidden resize/replan, visible resize with DOM/CSS geometry assertions, and observer disconnection on unmount. **WPF manifestation and host lifecycle:** `WpfGuiLayoutRenderer` validates matching node identity/child order, maps parent-local logical rectangles to nested Canvas geometry, uses `ScrollViewer` for `Scroll`, clips for `Clip`, permits `Visible`, and rejects `Collapse`. Optional `WpfGuiAdaptiveLayoutView` observes `Loaded` and `SizeChanged`, waits for positive host dimensions, reruns the Core planner, and replaces its manifestation. The exact-head Windows suite passes 77 tests, including STA window-host collapsed-to-visible/resize lifecycle and nested ScrollViewer extent/scrollbar plus nested Canvas clip acceptance. WPF package archive-only consumer verification passes. Both hosts rely on supplied intrinsic measurements; neither measures typographic text. No SVG adaptive widgets or full cross-adapter parity is claimed. | Additional nested scroll/clip combinations, intrinsic text measurement and localization/text scaling, accessibility/focus behavior, reachable primary actions, SVG adaptive-widget decision, and cross-adapter capability tests. |
| Input intent and interaction | Activate, select, cancel, navigate, point, drag, zoom, rotate, text input, gesture, gaze, voice | **Implemented / tested Core foundation:** immutable `GuiInteractionIntent` carries stable interaction/target identity, operation, lifecycle phase, producer sequence, and optional explicit-space position; `GuiInteractionSequenceValidator` rejects invalid ordering, target/kind changes, replay, and stale sequence values. `ResetSession()` atomically clears active entries and terminal replay tombstones after the host has quiesced that session's producers; replay protection is scoped to that validator session. This is a request contract, not physical-device translation, hit testing, authorization, or domain dispatch. | Add adapter/host mapping, target-resolution and policy-denial tests, pointer/keyboard alternatives, and host-backed session lifecycle evidence. |
| State observation | Show domain/runtime state without making the renderer authoritative | Extrinsic observation boundary is documented in [Ideal GUI](IDEAL_GUI.md) and [GUI Lifecycle](GUI_LIFECYCLE.md). | Host-backed example with a real source of state; prove update propagation and that GUI state does not become domain state. |
| Semantic execution observation | Present execution-owner facts without taking over execution | **Implemented / tested Core projection:** `ExecutionHubSnapshot` is an immutable observation of one execution, including owner, lifecycle status, optional phase/progress/result/failure, timestamps, and inert host-dispatched action identifiers. `ExecutionHubGuiBuilder` projects it into a renderer-neutral `GuiNode`; Core tests cover progress validation, failure detail, distinct timeout status, timestamps, and command inertness. See [Execution Hub Workbench](EXECUTION_HUB_WORKBENCH.md), [snapshot](../src/Core/ExecutionHubSnapshot.cs), [builder](../src/Core/ExecutionHubGuiBuilder.cs), and [tests](../tests/Core.Tests/ExecutionHubGuiBuilderTests.cs). | Add real host query/update subscription, multi-execution/repository composition, freshness and stale/unavailable presentation, authenticated host dispatch, and consumer integration. This is a single-execution presentation primitive—not an ADP orchestrator, scheduler, authorization service, or live multi-repository control plane. |
| Semantic badge composition | Describe ordered badge meaning independently of its visual/document target | **Implemented / tested Core contract:** `BadgeDefinition` and `BadgeSet` model role, stable identity, accessible label/alt text, repository or HTTPS asset references, and optional repository/HTTPS destinations. Markdown renders target-relative badge compositions and diagnostics. See [badge contract](../src/Core/BadgeDefinition.cs), [AD badge presentation](AUTONOMOUS_DESIGN_BADGE.md), and [Markdown badge renderer](../src/Markdown/MarkdownBadgeRenderer.cs). | Complete cross-adapter presentation and consumer tests; agree lifecycle/evidence payload and freshness with FSM_Execution/CiAi before any live ADP projection. Visual assets and fixtures are not a runtime status schema. |
| 2D spatial representation | Surface, region, element, viewport, transforms, layers, focus and selection | Domain is specified in [GUI Spatial Domain](GUI_SPATIAL_DOMAIN.md). Core provides a labelled `GuiBuilders.Viewport` factory, explicit-space `GuiSpatialPoint`, composable `GuiSpatialTransform` (uniform scale, quaternion rotation, destination translation, inverse, and named-space composition), `GuiObserverState`, and `GuiViewportMetrics`; Blazor can delegate nested viewport nodes to a host-owned surface. General affine/non-uniform transforms, transform graphs, hit testing, and cross-view selection/focus synchronization remain unimplemented. | Extend only with a concrete consumer: general affine/non-uniform transforms and transform-graph semantics; prove deterministic adapter mappings and a real host-backed Visualize viewport with resize/input/disposal evidence. |
| 3D and immersive representation | Volume, camera, projection, depth, occlusion, world-space controls | `GuiObserverState` defines renderer-neutral observer identity, scene identity, pose, and perspective/orthographic projection parameters; `GuiOrientation` validates unit quaternions; `GuiSpatialTransform` maps named spaces using uniform-scale TRS composition and inversion. `GuiViewportCapabilities` reports supported/unsupported/unknown host or renderer capabilities. These are semantic contracts, not a shipped 3D renderer, camera controller, projection engine, or GPU pipeline. | Prove observer snapshot application through a real renderer/host; define transform, visibility/depth/occlusion, and multi-observer synchronization contracts; add adapter-specific capability evidence. |
| Expressive media | Images, geometry, paths, symbols, charts, animation, video, audio-linked visualization, particles, noise/static and empty space | [GUI Expressiveness](GUI_EXPRESSIVENESS.md) defines the open representation space. SVG has explicit serialization vocabulary and generated gallery; SVG is not a general media engine. | For each media family, record Core representation, adapter support, output limitations, resource policy, test fixture, and runnable recipe. |
| Data visualization and charting | Express quantitative data without embedding renderer-specific drawing instructions in the data contract | **Implemented / tested first slice:** Core `BarChartDefinition` + `BarChartCategory` + `BarChartSeries`; SVG `BarChartSvgRenderer` supports single-series categorical vertical bars, signed values, missing/empty states, labels, and accessible summary. Multiple series are accepted by Core but rejected by the current SVG renderer; grouped/stacked semantics are not defined. Blazor/WPF chart rendering is not claimed. | Expand the chart-kind taxonomy only when needed; define multi-series/grouping, numeric/time axes, range/band and interaction semantics; add adapter-specific capability declarations and shared fixtures before advertising more than the current SVG slice. |
| SVG manifestation | Portable vector output for supported nodes/scenes | SVG adapter, generated gallery and vocabulary-to-test map exist. Host/viewer behavior and destination authorization are not proven by XML serialization tests. | Candidate archive-only consumer; malformed/hostile input regression tests; clear external-reference policy; deterministic generated-gallery check. |
| Blazor manifestation | Render semantic model in a browser-hosted .NET component | Adapter/component tests and real consuming-host Playwright/Chromium acceptance pass for adaptive layout lifecycle and DOM geometry. This does not establish general widget parity or candidate-version WebPage integration. | Expand real-host acceptance to representative typed controls, keyboard/focus/accessibility, and a consuming package/WebPage integration. |
| WPF manifestation | Translate supported semantic model into Windows-native controls | Windows tests cover nested identity/order, Row/Column composition and orientation, dimensions/spacing/colors, host-owned `resource:` theme keys, `isEnabled`, command/value dispatch, planned geometry/overflow, and the optional adaptive host's collapsed-to-visible/resize lifecycle. The exact-head Windows suite and clean archive-only consumer pass. This remains a capability-specific surface, not full adapter parity. | Expand native acceptance across additional nested scroll/clip combinations, accessibility/keyboard/focus, image/resource failures, and native-only behavior. |
| Shared adapter conformance | Identify shared invariants without forcing pixel parity | Initial shared conformance project exists; broader matrix remains open in [Surface Coverage Audit](GUI_SURFACE_COVERAGE_AUDIT.md). | Every contract row names shared test, adapter-specific result, and explicit N/A/unsupported/unverified status. |
| Data cards and source-derived UML | Explain source structure and relationships with recursive, accessible cards | Compiler-backed inventory and SVGs exist for 69 types. Authored purpose/use-case documentation remains incomplete; static SVGs are not interactive. | Per-type companion, focused `[TypeName]UML.md`, source-grounded use cases, accessible text fallback, stale/missing-output CI failure fixtures. |
| Interactive diagram editing | Edit an authoritative domain/AST through validated commands, not by mutating an SVG projection | Specified in [Data Cards and UML](DATA_CARDS_AND_UML.md); not a completed interactive AST editor. | Authoritative model, command authorization/validation, failure diagnostics, stable selection, regeneration and round-trip tests. |
| Execution host and lifecycle | Resolve/execute an experience, route input/data, suspend/resume/dispose | [GUI Execution Model](GUI_EXECUTION_MODEL.md) is explicitly proposed. This is not currently a GUI package runtime contract. | Define ownership across WebApp/AnyApp/FSM_COS; do not duplicate FSM_COS lifecycle; prove with an actual host integration before claiming implementation. |
| Manifest integration | Keep experience composition/configuration separate from GUI implementation | Boundary is specified in [Manifest Boundary](MANIFEST_BOUNDARY.md); manifest loading is not implied by a GUI renderer package. | End-to-end fixture from manifest to FSM_COS composition to observable GUI output, with invalid manifest/dependency failure tests in the host integration repo. |
| Package/consumer integrity | Ensure each package works without repository-only source and includes accurate docs | Core, Blazor, SVG and WPF are in release scope; recorded package workflow evidence exists, but exact candidate/version decision is open. | Select versions/channel, inspect all candidate archives, run clean archive-only consumers and candidate WebPage integration, retain exact commit/run evidence. |

## Required implementation order

This sequence is designed to make progress without confusing architectural ambition with shipped support.

1. **Close the package contract.** Complete the per-adapter behavior matrix and source/API audit. Fix correctness and hostile-input gaps that affect the currently advertised API.
2. **Close consumer documentation.** Finish authored per-type contracts and companion UML/use cases; keep generated source structure distinct from human-authored use cases and runtime evidence.
3. **Prove the package boundary.** Test the actual packed archives in clean consumers; prove Blazor in a real host and WPF on Windows. Keep NuGet publication gated.
4. **Turn specified semantics into small executable contracts.** Prioritize identity, coordinate transforms, semantic input, accessibility/focus, and lifecycle only when a clear owner and consumer exist.
5. **Expand manifestations by capability, not by label.** SVG, Blazor, WPF, and any future GPU/WebGPU/Vulkan adapter each get a support matrix and representative runnable proof. A new adapter must not silently promise parity.
6. **Integrate with FSM_COS/WebApp.** FSM_COS owns experience composition; WebApp owns web hosting/inputs; GUI owns semantic visualization/interaction representation. Verify the end-to-end route in those repositories without creating a second runtime meaning inside GUI.

## Documentation acceptance contract

For each maintained production type, the Workshop standard requires:

- A companion Markdown page identifying the user moniker, purpose, source, responsibility/non-goals, relevant contract and failure behavior.
- A focused `docs/uml/[TypeName]UML.md` neighborhood diagram page with a **Use cases** section, grounded consumers above, target centered, dependencies below, and verified package references to the right.
- A source-derived UML SVG with provenance and accessible title/description, plus text explanation. Generated output is regenerated, not hand-edited.
- Tests and usage links that support the claims; unknown behavior is explicitly marked rather than inferred.
- CI coverage inventory and deliberate negative tests proving missing documentation/diagrams fail.

Use the exact shared palette and nested data-card rules in the FSM_COS standard. Keep source structure, use-case intent, and captured runtime behavior as separate evidence classes.

## Release evidence rule

The readiness percentage changes only when implementation or documentation work is backed by evidence on a named commit. The old 80% estimate is stale; do not use it as a release decision. This map itself does not close the domain-definition gate. Update [Release Readiness](RELEASE_READINESS.md), [Next-Release Work Queue](NEXT_RELEASE_WORK_QUEUE.md), and [Surface Coverage Audit](GUI_SURFACE_COVERAGE_AUDIT.md) when a gate actually closes, and include exact workflow links. Publication, merge, deployment, and branch deletion remain separate authorized actions.


## Charting and quantitative visualization: proposed contract

Charts are a first-class GUI domain, not merely a collection of renderer-specific widgets. The shared model should describe **what the data means and how it should be interpreted**; each renderer decides how to manifest that meaning within its documented capabilities.

### Initial chart families

- **Categorical comparison:** vertical/horizontal bar and grouped/stacked bar charts.
- **Trends:** line and area charts, including time-series axes and missing samples.
- **Proportions:** pie and donut charts, with explicit rules for negative values, zero totals, and categories too small to label.
- **Relationships and distributions:** scatter plots, histograms, and related point/bin representations.
- **Ranges and status:** range/band charts and gauges only after their semantics are specified.

This taxonomy is the broader domain vocabulary, not a claim of complete chart-family support. The current implemented vertical slice is narrower: Core defines `BarChartDefinition`, `BarChartCategory`, and `BarChartSeries`; GUI.SVG renders a single-series categorical vertical bar chart, including positive and negative values, labels, and explicit empty/missing states. Grouped/stacked and multi-series rendering, horizontal bars, line/time-series, area, pie/donut, scatter, histogram, range/band, gauge, and interactive chart behavior remain future work until their contracts, adapters, tests, and runnable examples exist. Extend the model and adapters one evidence-backed family at a time; do not imply parity from the shared vocabulary alone.

### Architectural recommendation

1. **Core semantic contract first.** Model chart kind, series, data points, category/time/numeric axes, labels, units, legends, value formatting, missing values, and accessibility descriptions. Validate malformed data and unsupported combinations deterministically. Keep Core independent of WPF, Blazor, SVG, JavaScript chart libraries, and graphics APIs.
2. **Separate data from appearance.** Keep values and series identity distinct from colors, typography, gridlines, labels, and layout hints. Define defaults and precedence; avoid turning arbitrary renderer property strings into the only chart contract.
3. **Adapter capability is explicit.** An adapter can support a chart natively, translate a limited subset, or report it unsupported. Do not silently flatten semantic distinctions or claim parity because the same model compiles.
4. **Package split follows dependency evidence.** Do not create `Core.Charts` or `WPF.Charts` solely because the names sound tidy. First determine whether the chart model is a coherent extension of Core or a separately versioned optional package. If a WPF-specific implementation adds value, keep it in a WPF adapter package and reuse the neutral model. SVG and Blazor should consume the same contract where feasible.
5. **One vertical slice proves the architecture.** Add a representative bar chart with deterministic data; test valid and invalid inputs, labels/units, empty data, missing values, ordering, and accessible textual summary. Render it through at least one existing adapter, then add SVG/Blazor/WPF support based on actual adapter boundaries.
6. **Avoid accidental data semantics.** Specify aggregation, sorting, normalization, stacking, and time-zone treatment only when the chart contract requires them. A renderer should not invent domain calculations or mutate the source data.

### Charting acceptance evidence

A chart capability is considered implemented only when its source contract, tests, adapter mapping, and runnable example agree. Each chart family should record: supported data shapes; axis and value rules; empty/invalid behavior; accessibility fallback; interactive behavior (hover, selection, zoom, keyboard navigation) if implemented; renderer limitations; and package/consumer evidence. Static gallery imagery alone is not sufficient.

## Cross-repository integration as a CiAi opportunity

The same contract-first approach can make repository integration more systematic. A future CiAi integration workflow could consume explicit, versioned capability metadata from each repository: package identity and version, public contract, dependency direction, supported adapters, compatibility constraints, sample/consumer entry points, test evidence, and known limitations. It could then propose an integration plan and generate a verification matrix across repositories.

This should be an **evidence-producing assistant, not an authority that guesses compatibility**. It must distinguish declared capability from observed test results, link claims to source/CI evidence, flag version conflicts, and ask for human approval before changing dependencies, merging, publishing, or deploying. Begin with a small machine-readable capability manifest and a CI check that verifies its package names and links against the repository; do not make every repository depend on a new central service to get started.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
