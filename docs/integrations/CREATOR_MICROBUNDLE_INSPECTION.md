![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Creator-controlled micro-bundle inspection and configuration

> Install a capability. Configure an instance. Let its owning domain explain the consequences. Let GUI make those facts understandable and inspectable.

**Status:** proposed GUI contract and integration direction. This document does not claim that GUI currently installs micro-bundles, executes biological/physical models, or drives a production Renderer/Visualize pipeline.

## The creator's promise

A creator should be able to add a mosquito micro-bundle to an experience, place an instance in a world, and configure a deliberate variation such as a giant prehistoric mosquito. The result must not be a normal mosquito mesh enlarged by a presentation transform.

The installed bundle should contribute the domain capabilities that make a mosquito a mosquito: identity and lifecycle, anatomy/geometry descriptions, feeding behavior, metabolism, waste production, movement and flight behavior, environmental interactions, and any declared dependencies. The experience/domain systems own the actual semantics and execution. GUI presents the bundle's declared configuration surface, validates edits against the owning contract, and makes derived consequences visible.

A scale override is an input to the domain model, not a command to multiply every number by the same factor. The owning model decides which quantities are directly configurable, which are derived, which require a different allometric or species-specific rule, and which combinations are invalid.

## Separate the source bundle from the configured instance

The conceptual chain is:

```text
Installed micro-bundle artifact + pinned revision
                 │
                 ▼
       Instance configuration
       (creator-owned overrides)
                 │
                 ▼
    Domain validation and derivation
    (biology, mechanics, environment)
                 │
                 ▼
      Authoritative instance state
                 │
       ┌─────────┴─────────┐
       ▼                   ▼
 Renderer policy       GUI inspector
       │                   │
       ▼                   ▼
 Visualize output      controls, facts,
       │                provenance, status
       └─────────┬─────────┘
                 ▼
         Host presentation
```

The source bundle remains immutable. A configured instance references its bundle identity, exact artifact revision/hash, configuration revision, and any explicit overrides. One creator's giant-mosquito instance must not mutate the installed mosquito bundle or silently change another world.

## Configuration is a typed domain surface

The GUI-facing contract should be able to describe:

- **Identity and provenance:** bundle ID, artifact revision/hash, instance ID, configuration revision, author, and compatibility/dependency declarations.
- **Inputs:** stable parameter IDs, types, units, allowed ranges/enumerations, defaults, descriptions, and whether the creator may override them.
- **Derived facts:** values calculated by the domain model, their units, the derivation/model revision, and the inputs on which they depend.
- **Validation:** accepted, warning, rejected, or pending states with actionable explanations; no silent clamping or guessed defaults.
- **Capabilities:** behavior providers and supported interactions contributed by the bundle, distinct from visual assets.
- **Lifecycle:** install, configure, validate, activate, suspend, replace, and remove outcomes, owned by the relevant host/composition system.

The GUI semantic model should represent controls and read-only derived facts without embedding mosquito-specific fields in GUI Core. Adapters may manifest the same semantic configuration in different ways; unsupported controls or units must be reported rather than silently misrepresented.

## Giant mosquito: a coupled-change example

The creator selects a mosquito bundle and sets an instance scale override. The domain model then evaluates a coherent set of consequences. A review surface might show:

| Concern | GUI should expose | Who determines the truth |
|---|---|---|
| Body and appendage dimensions | configured scale and derived dimensions | organism/anatomy domain |
| Mass and inertia | derived estimates and model assumptions | organism/physics domain |
| Feeding | food intake requirements and feeding behavior | organism/metabolism domain |
| Metabolism and waste | rates, outputs, and environmental effects | organism/metabolism domain |
| Wing motion | kinematics, frequency/range, articulated state | organism/flight domain |
| Flight forces | lift/drag/thrust and force direction by axis, with units | flight/physics domain |
| Air interaction | displaced air, wake and local effects when modeled | fluid/physics domain |
| Visual detail | anatomy, surface detail, particles and effects selected for the observer | Renderer + Visualize |

For example, the domain might derive a different food requirement and waste rate from the configured organism model. Flight behavior might calculate forces from wing kinematics and the surrounding air, with vector components resolved along the simulation's declared axes. Neither relationship should be invented by GUI or reduced to a generic scale multiplier.

The inspector should distinguish **creator override**, **domain-derived value**, **measured runtime value**, and **illustrative estimate**. These are not interchangeable. It should show units, source/model revision, and validation status wherever the host supplies them.

## Hyper-detail is a finite near-field service

The player may press close to a rock and expect to discover cracks, granular structure, fuzzy moss, tiny insects, dust and fine particle behavior. That does not mean every object in the world receives maximum detail.

The observer-facing experience should expose a bounded near-field detail budget:

- A finite set of subjects or regions can occupy the highest-detail working set at once.
- Renderer owns observer-relative horizons, bucket selection, cadence, prioritization and invalidation.
- Visualize owns realization and incremental composition, retaining still-valid output while changed buckets are rebuilt.
- The host supplies observer/source revisions and lifecycle; GUI presents the viewport and diagnostic surface.
- Semantic identity and required domain behavior survive economical distant representation even when microscopic appearance is not currently realized.
- Selection, gaze, safety, narrative importance or explicit creator intent may affect priority; distance is not the only signal.
- Budget pressure, promotion delay, eviction and fallback should be observable. A subject must not flicker or lose identity merely because a richer representation is waiting.

A useful GUI instrument would let a visitor focus on one rock surface, inspect the reason it received detail, then move focus to a nearby insect and watch the working set rebalance. A diagnostic overlay could expose the selected subject, representation state, bucket/cadence summary, source and observer revisions, retained-output validity, and promotion/fallback reason. GUI displays owner-supplied facts; it does not invent Renderer policy or claim to measure GPU cost unless the host provides real measurements.

## Acceptance path

The first honest vertical slice should remain small and evidence-bearing:

1. Install or reference one pinned sample micro-bundle through its owning composition/artifact path.
2. Configure one instance with one validated creator override.
3. Ask the domain owner to return authoritative derived facts and validation results.
4. Present the inputs, derived values, units, provenance and warnings in one GUI semantic inspector.
5. Bind one observer and one GUI viewport to the host-owned source.
6. Show one subject at economical fidelity and one focused subject at richer fidelity, using actual Renderer-selected representations and Visualize-produced output.
7. Exercise a revision change while replacement output is pending; prove continuity, stale-result rejection and valid fallback.
8. Record exact source revisions, tests, host/backend, artifact hashes and limitations.

Do not present a static mock-up, CPU/SVG artifact, or explanatory animation as a live biological simulation, production GPU result, or integrated runtime. Label fixtures, design targets, and verified behavior distinctly.

## Ownership boundaries

| Domain | Owns |
|---|---|
| Micro-bundle repository/composition | artifact identity, installation, dependency resolution and pinned bundle revisions |
| Organism/experience domain | anatomy, lifecycle, feeding, metabolism, waste, behavior and authoritative instance state |
| Physics/flight/fluid domains | forces, kinematics, air interaction and simulation truth |
| Renderer | observer-relative Event Horizons, finite detail allocation, buckets, cadence, invalidation and representation choice |
| Visualize | geometry/material/effect realization, retained output and image assembly |
| GUI | semantic configuration/inspection surfaces, viewport and panel identity, layout, accessibility, interaction intent and diagnostics presentation |
| Host | authorization, runtime lifecycle, source/observer revisions and connection of owner contracts |
| StoryBuilder | canonical visitor journey, destination/route/place/scene/revision/beat identities and narrative continuity |

GUI must not embed biological equations, fluid solvers, Renderer bucket policy, Visualize resource residency, or a second micro-bundle registry. It should consume versioned owner contracts and make their consequences legible.

## References

- [Hyper-detailed visualization handoff](HYPER_DETAILED_VISUALIZATION_HANDOFF.md)
- [Full GUI Domain Coverage](../FULL_GUI_DOMAIN_COVERAGE.md)
- [GUI runtime composition roadmap](../../ROADMAP.md)
- [StoryBuilder coordination issue #21](https://github.com/TrentBest/StoryBuilder/issues/21)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI" aria-label="Visit The Singularity Workshop GUI repository">
    <img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" />
  </a><br />
  <strong>The Singularity Workshop · GUI</strong><br />
  <em>Making software meaning visible to people.</em><br />
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI">Repository</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/START_HERE.md">Explore GUI</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues">Issues and ideas</a>
</p>
