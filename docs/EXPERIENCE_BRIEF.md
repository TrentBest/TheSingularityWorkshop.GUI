<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# GUI Experience Brief — Semantic Observatory

**Owner:** TheSingularityWorkshop.GUI  
**Experience identity:** **The Semantic Observatory / Interaction Gallery**  
**Coordination authority:** StoryBuilder owns shared Workshop narrative continuity, visitor passage, and the destination register.  
**Local implementation authority:** GUI owns semantic presentation, interaction representation, adapters, local demonstrations, tests, and technical evidence.

This brief is the GUI-owned technical handoff for StoryBuilder. It describes the experience that exists, the visitor instrument we intend to build on it, and the boundaries that must remain visible. It does not create or edit a StoryBuilder destination record.

## One-sentence repository role

GUI is the Workshop's semantic presentation boundary: it represents interface intent independently of a particular host, then manifests that intent through adapters while leaving domain state, runtime behavior, rendering backends, and publication authority with their owners.

## Visitor promise

Enter an observatory where one semantic interface can be inspected through different manifestations. The visitor should be able to move from the neutral model to concrete adapter output, operate an actual hosted demonstration where one exists, and inspect the source/tests/evidence behind each claim.

The central question is:

> How can the same human-facing intent be represented without making the domain depend on the platform that presents it?

The experience must not imply that every adapter has parity, that a static SVG is an executing application, or that GUI owns general-purpose 3D rendering.

## What exists today

### Semantic model and contracts

- GUI.Core contains a recursive `GuiNode` model with kind, identity, optional text/source, string properties, and ordered children.
- Fluent builders construct semantic trees; the model is a snapshot and does not execute platform callbacks or own a rendering lifecycle.
- Core also defines immutable `GuiInteractionIntent` requests (`Select`, `Move`, `Transform`, `Place`, `Remove`, `Activate`) with explicit lifecycle phases, stable interaction/target identity, producer sequence, and optional named-space position. `GuiInteractionSequenceValidator` provides a thread-safe ordering/identity guard with terminal tombstones. `GuiObserverState` provides immutable observer/scene identity, validated pose, coordinate-space identity, and perspective/orthographic projection parameters. These are semantic contracts—not device translation, target resolution, authorization, transform composition, hit testing, camera control, scene execution, or rendering.
- The repository includes semantic concepts for typed value controls, coordinate systems, data cards, execution-hub snapshots, categorical charts, and UML/documentation models. Each contract has its own implementation and test scope; their presence does not imply every adapter supports every concept. In particular, Core's `BarChartDefinition` accepts ordered categories and one or more series with finite or missing observations, while GUI.SVG currently renders only a single-series categorical vertical-bar subset through `BarChartSvgRenderer`; grouped/stacked and other chart families are not claimed.
- The intended GUI purpose taxonomy distinguishes diagnostic, operational, informational, spatial, immersive, generative/expressive, and composite interfaces. These are semantic purposes, not platform names.

### Adapter surfaces

| Surface | Current responsibility | Important boundary |
|---|---|---|
| GUI.Blazor | Blazor-facing manifestation and browser-host interaction | A hosted sample is not proof that every consuming application or package version is integrated |
| GUI.SVG | Manifest a semantic GUI tree as portable SVG; includes chart/data-card and UML/documentation renderers | Not a GPU renderer, GUI-owned animation clock, or general scene engine; external resource authorization remains a consumer/host responsibility |
| GUI.WPF | Windows-native manifestation | Platform-specific behavior and parity must be tested on Windows; not a cross-platform renderer |
| GUI.Markdown | Target-relative document badge composition and diagnostics | Not a general Markdown GUI renderer or a full document editor |

The adapter list is deliberately not a parity claim. Support, partial support, unsupported behavior, and unverified behavior must be described per contract and adapter.

### Concrete demonstrations

- `site/index.html` is a fixed-stage, no-scroll Observatory entry with five selectable stations: The Model, Manifestations, Enter the Scene, Inspect the Proof, and Join the Build.
- `site/capability-atlas.html` is a detailed interactive capability atlas. It is a deeper reference, not the intended first-viewport replacement for the Observatory.
- `samples/SvgGallery` generates the committed SVG gallery from the actual GUI.SVG adapter; the Pages workflow compares generated bytes with the committed artifact.
- `samples/BarChartGallery` produces a real SVG from the renderer-neutral chart model and `BarChartSvgRenderer`; it demonstrates a missing observation as a gap rather than a zero. The chart's current adapter limits are documented in `docs/CHARTING.md`.
- `samples/demonstrations` contains progressive SVG examples and recipes with explicit evidence boundaries.
- `samples/BotStudioWebApp` is a standalone Blazor sample application; its presence does not imply an LLM dependency or a hosted production bot service.
- `docs/uml/source-files` contains generated source-derived type documentation and UML artifacts.

The Visualize Soldier Field browser lab is a neighboring domain-owned demonstration, not a GUI-owned renderer or scene. The Pages workflow checks out Visualize at immutable source SHA `e6a5111fc8630b1de51da97f1303f2d7e21849ab` and verifies the checked-out revision before assembling the lab. GUI does not own the scene or its rendering policy.

## Shared Workshop visitor passage

The proposed shared passage follows StoryBuilder's shared grammar:

1. **Arrival — enter the Observatory.** Establish the Workshop frame and GUI's identity without presenting a generic product trailer.
2. **Purpose — make intent legible.** Introduce the semantic boundary: intent is not a WPF control, DOM node, SVG element, or domain object.
3. **Composition — compare manifestations.** Trace one carefully chosen semantic example into the adapters that actually support it. Show differences rather than promising pixel-identical output.
4. **Proof — inspect the instrument.** Let visitors inspect generated SVG, the Blazor sample, tests, source-derived UML, and exact workflow evidence. Label browser simulations and static artifacts accurately.
5. **Handoff — enter the wider Workshop.** Follow the relevant route to FSM_API for behavior lifecycle, Visualize/Renderer for scene and rendering behavior, Learning for guided use, and CiAi for governed build/publication evidence; provide a clear return to StoryBuilder.

This is aligned to the **proposed** StoryBuilder Cinematic Pages Experience Contract, not a claim that StoryBuilder has finalized or approved this local scene. The five selectable stations already present on the GUI landing page are navigation stations, not the shared five-beat cinematic.

## Ownership boundaries

- **GUI:** semantic interface composition, neutral model, interaction intent representation, adapter contracts, presentation of supplied evidence.
- **FSM_API / FSM_COS / consuming domains:** authoritative behavior, lifecycle, composition, and domain state.
- **Visualize / Renderer:** scene representation, rendering backends, observer-relative representation and draw decisions.
- **CiAi and repository workflows:** authoritative build, test, Gauntlet, policy, artifact, and deployment evidence.
- **StoryBuilder:** shared narrative canon, visitor passage, roster, destination register, and cross-repository continuity.

A link, iframe, visual projection, or navigation path does not establish a package dependency or runtime integration.

## Evidence and publication snapshot

The following is a dated source observation, not a live status feed:

- GUI development source observed: `598c73e481855c8e2f7385766c439d3873d8ac27`.
- Exact-head Pages workflow [#47957223678](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47957223678) completed successfully for that source. Its build job checked out GUI and the immutable Visualize input, generated the SVG gallery from GUI.SVG, verified the Renderer policy consumed by the Visualize browser lab, assembled the site, stamped Jazz Hands, wrote and validated `build-evidence.json`, and uploaded the `github-pages` artifact. The deploy job was **skipped**.
- Uploaded artifact: `github-pages`, artifact ID `16122131003`, SHA-256 `c213351a418585dacfb8d8d4a6eccad39e2467342263da64274f5a19c559492b`. This is a build artifact, not a published site. Artifact retention is time-limited.
- The manifest identifies the exact GUI source SHA/ref/event, workflow/run/attempt/URL, and immutable Visualize input SHA. The Observatory displays the two source checkpoints and links to the producing workflow. Missing or malformed evidence is shown as unavailable.
- Exact-head supporting workflows also passed: Package GUI [#47957223405](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47957223405), CiAi Commit Evidence [#47957223161](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47957223161), source-derived diagrams [#47957223125](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47957223125), and solution-derived UML [#47957223159](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47957223159).
- Sith Policy [#47957223143](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47957223143) failed because four feature branches remain in addition to `development` and `master`. The extra branches require owner-led preservation review; none were deleted.
- GUI issue [#97](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/97) tracks the evidence projection. StoryBuilder's destination handoff is recorded in [StoryBuilder issue #26](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7501148245); StoryBuilder has been asked to review and, when its criteria are met, add the destination to its roster/register with `canonicalRoute: null` and partial/unverified readiness.
- No live status feed, runtime observation, browser/device acceptance, public-route health, or post-snapshot publication is claimed. Artifact success is not deployment; skipped deployment is neither success nor failure.

## Open implementation work

1. Extend the domain map from inventory to owner-accepted, testable contract; reconcile charting, interaction/lifecycle, cross-adapter differences, spatial/immersive intent, resource safety, and Core platform neutrality against source and executable tests.
2. Close identity and cross-adapter semantics: decide duplicate-ID scope, generated-ID collision policy, and invalid-node behavior; then test shared identity/order and unsupported-property reporting across Blazor, SVG, and WPF without imposing false parity.
3. Close the documentation-conformance inventory and ensure examples name their actual packages and tested behaviors.
4. Add a visitor-facing semantic comparison generated from actual adapter outputs and label unsupported/unverified manifestations rather than inventing parity.
5. Obtain StoryBuilder's scene/destination review; StoryBuilder alone updates the shared roster and destination register.

## Validation required before readiness changes

- Exact-head .NET build/test and adapter-specific test results.
- Clean-consumer/package checks for the relevant adapter packages before any release decision.
- Pages artifact validation with local-link and evidence-provenance checks.
- Exact source pin for every cross-repository build input.
- Browser/device acceptance for the actual interactive host; source or artifact validation is not a substitute.
- Separate human authorization and observation for any Pages publication.

**Current readiness:** implementation and evidence are partial; the shared destination remains unregistered/unverified until StoryBuilder review and separately verified publication. No deployment, package publication, release, merge, or branch deletion is authorized by this brief.

## Evidence and domain update — 2026-12-08

This is a second dated checkpoint, not a live status feed. The current `development` head when this brief was refreshed is `41773591925d84ff92ec4edb323e620745663fe9`. It is a generated UML/documentation follow-up whose parent is implementation/documentation checkpoint `cb4d742c6d1b18ceaafeb83b4bbb6880b54211a9`.

### Semantic interaction and observer contracts

The implementation increment was introduced at [`8930bf5`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/8930bf5d2d2a4ce62618549aa373e664ce9b2630), with XML/API documentation refreshed at [`cb4d742`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/cb4d742c6d1b18ceaafeb83b4bbb6880b54211a9). It adds:

- An immutable semantic interaction request with operation kind, lifecycle phase, stable interaction and target IDs, monotonic producer sequence, and optional explicitly-space-qualified position.
- A thread-safe lifecycle validator that rejects unknown continuations, duplicate/replayed begin, target or operation changes, non-increasing sequence values, and events after commit/cancel. Terminal IDs remain as tombstones for the lifetime of the validator instance.
- An immutable observer snapshot with observer/scene identity, coordinate-space-qualified position, validated unit orientation, clipping range, and mutually exclusive perspective or orthographic projection parameters.

These contracts deliberately stop before physical-device translation, hit testing, target resolution, coordinate transforms, permissions, domain mutation, camera control, GPU execution, and rendering. The validator is an optional bounded-session protocol guard, not an authentication or authorization mechanism.

### Exact source evidence

For implementation/documentation checkpoint `cb4d742c6d1b18ceaafeb83b4bbb6880b54211a9`:

- [Package GUI #47971732801](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47971732801) — passed.
- [Pages build #47971733579](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47971733579) — build, site assembly, Jazz Hands stamping, provenance validation, and artifact upload passed; deploy job skipped.
- Uploaded `github-pages` artifact ID `16127977446`, SHA-256 `68edfc2e86aa07c8c01d1b24ff21bbe1345ca2b1e988e9122862636ee3a7696d`. This is an expiring build artifact, not a published site.
- [CiAi Commit Evidence #47971732754](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47971732754), [source-derived diagrams #47971732689](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47971732689), [solution-derived UML #47971732717](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47971732717), and [source-UML promotion #47971732736](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47971732736) passed.
- [Physics Contact Impulse SVG #47971732719](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47971732719) passed; this is a generated cross-repository visual artifact, not a GUI physics implementation.
- [Sith Policy #47971732779](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47971732779) failed closed because four noncanonical feature branches remain: `feature/gui-90-deterministic-svg-graph`, `feature/gui-92-adp-course-visualization`, `feature/gui-interactive-visualization`, and `feature/gui-pages-visualize-source-pin`. No branch was deleted.
- The current `4177359` head is the generated UML/documentation follow-up; the exact package and Pages evidence above is tied to its parent implementation checkpoint `cb4d742`, not represented as a fresh run on `4177359`.

### StoryBuilder coordination state

The owner brief is ready for review, but StoryBuilder's current destination register still has no GUI/Semantic Observatory destination entry. The roster references GUI's shared mine markers, but that is not an active GUI destination record. StoryBuilder retains sole ownership of its roster and register. The requested destination remains **GUI — Semantic Observatory / Interaction Gallery**, with candidate/partial readiness and `canonicalRoute: null` until its own review, an authorized deployment, and independent live-route observation.

### Revised open work

- Close identity scope, generated-ID collision, invalid-node, and cross-adapter semantic behavior decisions with shared and adapter-specific tests.
- Build the visitor-facing manifestation comparison from actual adapter output and conformance results; do not imply parity.
- Complete the repository-wide authored/generated documentation conformance audit and owner-accepted domain definition.
- Obtain StoryBuilder's destination review and register entry; do not edit its canon from GUI.

No deployment, live-route/browser/device acceptance, package publication, release, merge, or branch deletion is claimed or authorized by this checkpoint.

## World-space GUI direction — 2026-12-09

The next local showcase increment moves the Observatory from a primarily screen-space gallery toward an explorable 3D instrument bay. GUI owns the semantic surfaces and content trees that appear in-world; Visualize owns scene execution; Renderer owns representation/rendering policy; FSM_UserIO owns device-input adaptation; the host resolves spatial targets, authorizes actions, and manages focus/lifecycle. StoryBuilder retains shared narrative and destination authority.

The first new Core primitive is `GuiWorldSurface`, an immutable placement descriptor that keeps surface identity separate from the semantic content-root identity and records a coordinate-space-qualified origin, orientation, and finite extents. It deliberately does not create geometry, render pixels, perform hit testing, or consume device events. Its tests prove the value contract only.

The proposed visitor sequence is: enter the instrument bay; approach an anchored console; focus/point at a control; activate it through an FSM_UserIO-backed host path; observe the semantic action reflected in the interface; then leave and verify focus/input cleanup. This sequence is a target, not a current capability claim. The next engineering slice must implement and test host attachment, hit testing, interaction routing, focus/capture cleanup, resize/suspend/disposal, and an accessible non-spatial alternative before the Pages scene presents it as operational.

The 3D Pages scene should be a GUI showcase, not a GUI-owned game engine. Use an actual host-owned scene surface and visible in-world interface artifacts; label any static preview or simulated interaction honestly. No public deployment or device acceptance is implied by the Core descriptor.


## Cinematic Pages readiness update — 2026-12-19

This is the current owner-authored response to StoryBuilder's shared cinematic Pages readiness wave ([StoryBuilder #62](https://github.com/TrentBest/StoryBuilder/issues/62)). StoryBuilder's shared visitor contract calls for a normally 20–45 second repository-specific cinematic, followed by visitor-controlled exploration. The cinematic is authored narrative, not technical evidence.

### Purpose and visitor promise

The GUI Observatory demonstrates how one platform-neutral semantic interface becomes different human-facing manifestations without transferring domain authority to the presentation layer. Visitors should be able to inspect the semantic origin, compare actual Blazor/SVG/WPF evidence, operate a real hosted demonstration where available, and trace each claim to its source and tests.

### Proposed 30-second cinematic

1. **Threshold (0–5s):** enter a quiet instrument bay; a semantic node appears as a meaningful intent, not yet a browser element, native widget, or SVG primitive.
2. **Reveal (5–11s):** the semantic tree unfolds into its ordered hierarchy; identity and containment remain visible as the camera moves from the whole interface to one target.
3. **Proof (11–19s):** the same supported semantic specimen manifests through the actual adapter outputs. Show real SVG output and the real Blazor/WPF manifestation evidence; visibly distinguish unsupported or unverified behavior instead of implying parity.
4. **Purpose (19–25s):** pull back to show the boundary: GUI owns semantic presentation; the consuming host owns authorization and domain action; Visualize/Renderer own scene representation and rendering policy; StoryBuilder owns shared narrative continuity.
5. **Invitation (25–30s):** hand control to the visitor to inspect an exhibit, open its source/test evidence, and follow a contextual Workshop handoff.

The beat timing is an authoring proposal, not an implemented or StoryBuilder-approved canonical sequence. StoryBuilder alone assigns destination, place, route, scene/revision, and beat identities and authors the shared passage.

### Current presentation and interaction truth

- The current Pages front door is the GUI-owned Observatory with five selectable stations; the capability atlas and generated SVG gallery provide deeper inspection. The site also assembles the Visualize Soldier Field WebGPU browser lab from immutable Visualize source SHA `e6a5111fc8630b1de51da97f1303f2d7e21849ab`.
- The current site is a browser-based presentation with a neighboring Visualize scene. It is **not yet** a GUI-owned, Workshop-native 3D instrument bay with live semantic GUI panels attached to scene geometry. The Visualize Soldier Field lab is not generic GUI scene/panel submission.
- The target interaction mode is a restrained first-person instrument-bay walk-up: approach a workstation, inspect a semantic display, focus a control, activate it, observe an authoritative host acknowledgement, and leave with focus/input cleanup. Use FSM_UserIO's semantic interaction surface; GUI must not clone it. Do not add Three.js or another parallel renderer.
- GUI Core now has world-surface placement and semantic target-to-surface membership contracts. The latter verifies the declared content root and unique target identity in one immutable tree snapshot. It does not perform spatial hit testing, scene attachment, device input, authorization, or command execution.
- FSM_UserIO's first-person semantic host sample is a .NET console proving ground, not browser ray/pointer hit testing. Visualize's published observer API is currently tied to Soldier Field and does not provide generic GUI panel submission or screen-to-world target resolution.
- GUI #110 remains the vertical-slice tracker: host-owned scene/display geometry, live semantic manifestation, FSM_UserIO-backed browser/device source, hit-test and surface/target validation, focus/capture/cancel and approach/leave lifecycle, authorization, authoritative acknowledgement, refreshed display, and accessible 2D fallback.

### Accessibility and visitor control

The cinematic must provide Skip / Explore now and Replay, a visible caption or equivalent text track, a silent path that conveys the full meaning, reduced-motion behavior, keyboard reachability, and responsive/touch behavior where supported. No audio autoplay. The presence of a control or a reduced-motion branch is not end-to-end acceptance: browser, keyboard, touch, assistive-technology, and headset/device journeys remain separate evidence requirements. The actual 3D workstation must retain a reachable non-spatial alternative.

### Pages source, artifact, and deployment state

- The Pages workflow pins Visualize source SHA `e6a5111fc8630b1de51da97f1303f2d7e21849ab`, generates the SVG gallery from GUI.SVG, assembles the browser lab and documentation, stamps Jazz Hands, and validates an exact-source evidence manifest.
- PR #109's exact candidate head `657b83c0b622672ced72f891aa354da994eb1a94` passed all eight PR workflows. Its Pages artifact [17299257608](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/50462117071/artifacts/17299257608) is a validated preview artifact; deployment was skipped for the PR event. This evidence belongs to the PR head, not the separate `development` head.
- **Current development publication — 2026-12-19:** owner direction now explicitly authorizes clearly labelled, frequent development Pages previews so the owner can inspect work in progress; this does not imply final acceptance, NuGet publication, or `master` promotion.
- GUI `development` head [`8f725c2c769c232df5d805dea705a9fdd4ff9686`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/8f725c2c769c232df5d805dea705a9fdd4ff9686) completed Pages workflow [run #867](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/50546549546) from a push event. The build job assembled and validated the site/evidence manifest and uploaded the Pages artifact; the delegated CiAi deploy job also completed successfully. This is verified deployment evidence for that exact source revision.
- A public-route health check, browser interaction acceptance, headset/device acceptance, and live semantic world-space GUI workstation are **not** established by the deploy result. The deployed site remains a development preview; inspect the exact workflow and source revision before treating any exhibit as operational.
- The workflow's current `development` push path performs the approved preview build/deploy. Pull-request builds do not deploy. Keep the preview clearly identified as development work; NuGet remains frozen and `master` remains untouched.
- The current Sith inventory remains 15 branches; the required pair is exactly `development` and `master`. Preserve distinct feature work until owner-directed adoption/discard decisions are made.

### Contextual Workshop handoffs

- **FSM_UserIO:** semantic device/source interaction and lifecycle envelope.
- **Visualize / Renderer:** observer-relative scene representation and rendering policy.
- **FSM_API / FSM_COS:** authoritative behavior lifecycle and composition.
- **CiAi:** governed build, exact-source evidence, and deployment workflow.
- **StoryBuilder:** canonical destination/route/scene/beat identities and visitor continuity.

These are contextual routes to domain owners, not claims that GUI owns or has integrated every runtime.

### Readiness decision

The local experience remains **partial**. The cinematic beats are proposed, the browser Observatory and Visualize lab are existing evidence surfaces, and the native 3D semantic workstation is not yet implemented end to end. The shared destination remains subject to StoryBuilder's review and canonical registration. No deployment, merge, release, package publication, branch deletion, or `master` mutation is authorized by this update.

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
