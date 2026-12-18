![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# GUI handoff for hyper-detailed visualization

> GUI describes the observer-facing interface and interaction surface. Renderer decides what representation and computation an observer needs. Visualize assembles those representations into a coherent image.

**Status:** cross-repository responsibility and integration contract. This document records existing GUI-facing seams and the next integration requirements. It does not claim that a production, end-to-end, GPU-backed hyper-detailed visualization pipeline is already connected.

## The idea: detail is a budget, not a switch

A distant bird should remain a bird. It should continue to move through the world, preserve its identity and meaningful behavior, and remain part of the scene even when the observer cannot resolve individual feathers. When it approaches, the system can spend more work on articulated wings, feather motion, small irregularities, and observer-responsive behavior. If the observer startles it, the experience may produce a sharp turn and loose feathers—provided the authoritative experience/physics systems supply those events.

The transition must preserve continuity. A richer representation is prepared against the current source and observer revisions, then promoted only when it is ready and covers the current view. A stale or incomplete replacement must not flash into view merely because an entity crossed a distance threshold.

This is broader than conventional mesh Level of Detail. Fidelity may vary independently across:

- **Spatial detail:** geometry, materials, surface structure, particles, and volumetric features.
- **Temporal detail:** update cadence and how frequently a representation must be refreshed.
- **Behavioral detail:** which observable behaviors and reactions are represented at a given horizon.
- **Interaction detail:** whether an entity is merely observed, selectable, inspectable, or directly manipulable.
- **Semantic detail:** which identities, relationships, and facts remain available even when their visual manifestation is economical.
- **Composition detail:** how independently updated pieces are assembled with still-valid retained output.

The correct allocation depends on observer context and domain requirements, not distance alone. A distant object may deserve more work because it is selected, safety-critical, narratively important, or required by an agent. Conversely, microscopic surface detail may be wasteful even nearby when it contributes nothing to the current observation.

## The responsibility chain

```text
Authoritative experience / world state
        │  identity, behavior, source revisions, physical truth
        ▼
Observer context
        │  viewpoint, intent, visibility and perception requirements
        ▼
Renderer
        │  Event Horizons, named buckets, representation and cadence policy
        ▼
Renderer-neutral frame / provenance
        │  ordered commands, semantic entity/part IDs, source and observer revisions
        ▼
Visualize
        │  geometry/material/effect realization, retained output, image assembly
        ▼
GUI + host
        │  semantic viewport/panel, destination mapping, interaction and lifecycle
        ▼
Observer-facing presentation
```

Ownership is deliberately separated:

| Concern | Owner | GUI's relationship |
|---|---|---|
| Authoritative world state, physical truth, entity behavior | Experience/domain systems | Observes and presents; never substitutes a visual approximation for domain truth |
| Observer-relative representation, Event Horizon selection, bucket cadence and invalidation | Renderer | Supplies/hosts observer-facing surfaces; does not reimplement policy |
| Scene realization, geometry/material/effect assembly, retained image output and backend execution | Visualize | Hosts a presentation surface; does not absorb scene assembly |
| Semantic GUI tree, viewport/panel identity, layout, accessibility and interaction intent | GUI | Owns this contract and its adapters |
| Input acquisition, authorization, lifecycle composition and publication of authoritative changes | Experience host / input system | Represents semantic requests; does not authorize domain mutation |
| Visitor journey, canonical destinations, authored beats and continuity | StoryBuilder | Consumes canonical assignments; does not mint narrative identities |

The distinction matters: GUI is not a graphics backend, Visualize is not the world simulation, and Renderer is not a panel manager. A renderer-neutral frame is not a complete GUI viewport description; a viewport is not a scene identity; and pixels are not the authoritative semantic state.

## What GUI already contributes

The current Core surface includes:

- A recursive immutable semantic GUI tree and stable node identity.
- A semantic `Viewport` node and a Blazor host callback that delegates its visual child to a host-supplied fragment.
- Initial observer identity, pose, coordinate-space and projection snapshots.
- Viewport metrics and descriptive capability reports.
- Named coordinate spaces, spatial transforms, and immutable world-space GUI surface placement.
- Semantic interaction intents with sequence/lifecycle validation.

The Blazor hosted-surface contract preserves the viewport's stable GUI node identity and accessible region metadata while allowing the host to select an experience-owned surface. These contracts are useful integration inputs, not proof of automatic Renderer policy negotiation, hit testing, device input, GPU execution, or a complete immersive lifecycle.

See [hosted viewport boundary](VISUALIZE_HOSTED_VIEWPORT.md), [GUI spatial domain](../GUI_SPATIAL_DOMAIN.md), [semantic observers](../SEMANTIC_OBSERVERS.md), [semantic interaction intents](../SEMANTIC_INTERACTION_INTENTS.md), and [world-space GUI surfaces](../WORLD_SPACE_GUI.md).

## What Renderer and Visualize already establish

The companion repositories have a more specific pipeline than the older phrase "render a scene" suggests:

- Renderer models observer-relative Event Horizons and named processing buckets, including representation selection, cadence, invalidation, refresh/reuse decisions, and provenance-bearing frame contracts.
- Visualize treats output as incremental image assembly: newly produced bucket output is composed with still-valid retained output instead of assuming every object must be recomputed for every display frame.
- The Renderer-to-Visualize adapter preserves ordered draw commands, resource mappings, entity/part identity, retained-image descriptors, and source provenance. The current documented gap is observer provenance preservation in the Visualize adapter sidecar.
- Deterministic CPU/SVG proofs exercise important handoff and composition contracts. They are not evidence of production GPU performance, complete physical simulation, or a fully integrated live-world pipeline.

Primary source-owner documents:

- [Renderer presentation handoff](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/blob/development/docs/PRESENTATION_HANDOFF.md)
- [Renderer observer/frame/bucket provenance](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/blob/development/docs/OBSERVER_FRAME_BUCKET_CONTRACT.md)
- [Visualize bucketed image assembly](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/BUCKETED_IMAGE_ASSEMBLY.md)
- [Visualize GUI panel handoff](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/GUI_PANEL_HANDOFF.md)

Those documents remain authoritative for their respective packages. This GUI document records the consumer boundary, not a second copy of their APIs.

## GUI integration requirements

A complete host integration should make the following facts explicit at the boundary:

1. **Stable surface identity.** A GUI viewport/panel has its own stable identity. It must not be confused with a scene, entity, observer, horizon, bucket, or image identity.
2. **Observer binding.** The host supplies the observer identity and exact observer revision used for the view. If multiple observers inspect one source, their representation and retained-output state remain independent.
3. **Source rectangle and destination.** The logical content rectangle being projected is distinct from the destination surface and its mapping. Destination size must not be used to guess the source rectangle.
4. **Current coverage.** The host can determine whether a prepared representation covers the current observer revision and destination view before promotion.
5. **Continuity and fallback.** Existing valid output remains visible while replacement work is pending. Stale output may be retained only under an explicit validity policy; otherwise the host reports the missing/invalid state honestly.
6. **Semantic preservation.** Lower visual fidelity must not silently erase required entity identity, domain facts, accessibility descriptions, or agent-readable information.
7. **Interaction routing.** Pointer, gaze, controller, keyboard, and other device inputs resolve to semantic GUI interaction requests. The host validates and authorizes any resulting domain command.
8. **Lifecycle and capability.** Resize, hidden/visible transitions, focus, suspension, disposal, unsupported capabilities, and backend loss have explicit outcomes.
9. **Evidence.** Each claimed capability names the exact source revision, tests, host/device, backend, and limitations. A CPU/SVG fixture, a browser-host test, and a GPU execution proof are different evidence classes.

GUI should not add Renderer bucket IDs, Event Horizon policy, cache invalidation rules, image bytes, GPU handles, shader/material semantics, or Visualize resource-lifetime state to Core merely to make this integration convenient. Pass those owner-defined contracts through the host boundary.

## The Interface Observatory exhibit

The GUI Pages experience can teach this architecture without pretending to own the entire pipeline. The visitor should encounter a semantic viewport as an instrument window onto an experience-owned world, then inspect:

1. one semantic surface identity and its alternate manifestations;
2. one observer changing viewpoint while the source world remains authoritative;
3. a distant subject retaining recognizable identity and motion at economical fidelity;
4. a selected/approaching subject receiving a richer prepared representation;
5. a bucket refresh beside retained output that remains valid;
6. source, observer, and bucket provenance explaining why a result may be reused or must be refreshed;
7. the same semantic information remaining inspectable through an accessible or diagnostic presentation.

The exhibit should be an interactive experiment, not a wall of documentation. Explanatory instruments should be diegetic and optional. The visual sequence and canonical Workshop destination/route/scene/beat identities remain StoryBuilder-owned; GUI supplies the semantic surface, local interaction, adapter manifestations, and technical evidence after StoryBuilder assigns those identities.

## Creator-controlled micro-bundle inspection

A creator-facing configuration surface should make installed capabilities and instance-specific overrides understandable without turning GUI Core into a domain runtime. The [creator micro-bundle inspection contract](CREATOR_MICROBUNDLE_INSPECTION.md) defines the proposed boundary using a giant-mosquito example: the bundle contributes behavior and domain capabilities, an instance carries pinned configuration, and its owning organism/physics systems derive coupled consequences such as dimensions, feeding, metabolism, waste, wing kinematics, flight forces and air interaction.

The same exhibit should let a visitor inspect a rock at nose-to-surface distance—cracks, grains, moss filaments, insects and dust—while the Renderer reallocates a finite near-field detail budget and Visualize incrementally assembles changed output. GUI presents creator controls, derived facts, provenance, focus state and diagnostics; it does not implement the biology, physics, bucket policy or scene assembly. This remains a proposed integration contract until the host and domain owners supply executable, versioned contracts and exact evidence.

## Acceptance gates still open

This document does not close the GUI domain-definition gate. In particular, the following are not yet demonstrated as one complete GUI-hosted pipeline:

- Automatic binding of GUI observer/viewport revisions to Renderer evaluation and Visualize output.
- End-to-end source/observer/bucket provenance through the host and back into the GUI presentation lifecycle.
- Observer provenance preservation across the current Renderer-to-Visualize adapter boundary.
- A production retained-output residency and invalidation lifecycle in a real host.
- Spatial hit testing and FSM_UserIO-backed interaction through a live 3D scene.
- Cross-adapter accessibility, focus, alternate presentation, and capability conformance.
- Browser/headset/device acceptance and measured GPU performance.

The next implementation slice should be a host-owned integration specimen with one authoritative source, one observer, one GUI viewport, one Renderer-selected representation, one Visualize-produced output, and a revision-fenced promotion/fallback path. Add a second observer only after the first path proves provenance and lifecycle. Keep the specimen small enough that every identity and revision can be inspected.

## References

- [Full GUI Domain Coverage](../FULL_GUI_DOMAIN_COVERAGE.md)
- [GUI Spatial Contracts](../GUI_SPATIAL_CONTRACTS.md)
- [Renderer presentation handoff](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/blob/development/docs/PRESENTATION_HANDOFF.md)
- [Visualize bucketed image assembly](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/BUCKETED_IMAGE_ASSEMBLY.md)
- [StoryBuilder coordination issue #21](https://github.com/TrentBest/StoryBuilder/issues/21)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI" aria-label="Visit The Singularity Workshop GUI repository">
    <img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" />
  </a><br />
  <strong>The Singularity Workshop · GUI</strong><br />
  <em>Making software meaning visible to people.</em><br />
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI">Repository</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/START_HERE.md">Explore GUI</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/GALLERY.md">Visual Gallery</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues">Issues and ideas</a>
</p>
