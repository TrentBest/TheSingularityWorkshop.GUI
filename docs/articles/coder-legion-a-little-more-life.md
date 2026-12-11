<!-- The Singularity Workshop animated moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="900" />
  </a>
</p>

# A Little GUI, a Lot of Life

Across The Singularity Workshop, SVGs do more than decorate a page. We use them to communicate identity, show whether a worksite is active or deliberately retired, explain architecture and data transformations, expose policy states, and make complicated systems easier to see. This is a rapid tour of a few different ways we use vector graphics to help ourselves—and other developers—understand what our technology is doing.

The examples range from hand-authored animated scenes to workflow-generated badges and visualizations derived from real system state. Each one has a practical field-guide chapter showing how to recreate the visual technique. The animated moniker above is one of those SVGs: Renderer keeps each letter as text and gives the glyphs staggered motion, rather than flattening the identity into a static bitmap. **[Tutorial: animate the Workshop moniker](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#workshop-moniker)**

## A workshop should look like an invitation

The first scene is a maker-world: ideas orbit the headline while a rocket, robot, controller, growing plant, sparks, and conveyor make the invitation feel alive. Its layered groups, gradients, filters, and declarative motion are all part of the SVG composition. This is a hand-authored illustration—not a screenshot of a running application and not output from the GUI.SVG adapter.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/weekend-workshop.svg" alt="An animated maker-world with orbiting ideas, a rocket, robot, controller, growing plant, sparks, and conveyor." width="100%" />
</p>

**[Tutorial: recreate the Weekend Workshop SVG](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#weekend-workshop)**

## A visual language for work that continues—and work that is preserved

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/operational-mine.svg" alt="The Workshop's active underground mine." width="100%" />
</p>

The Operational Mine represents a repository that is alive and eligible for continued development. Its lights, machinery, conveyors, and moving ore say: this is an active worksite.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/abandoned-mine.svg" alt="The Workshop's sealed and preserved abandoned mine." width="100%" />
</p>

The Abandoned Mine means something quite different: an earlier idea or creation is preserved as history, but deliberately retired from further agent development. It is not deleted, worthless, or simply broken—and it is not an invitation for an LLM to reopen the work. I created repositories in earlier years and sometimes never committed the work back; some of those ideas were effectively lost even though I still wanted to hold on to what they represented. The Abandoned Mine lets me preserve that history while keeping my LLMs from continuing work I have intentionally closed. The Operational Mine says “this worksite is alive”; the Abandoned Mine says “this idea is retained, but the worksite is closed.” Some projects have a genuinely trinary nature, and a simple active/inactive label cannot express every distinction. My mine markers are a badge vocabulary customized for my own workflow and vision—not a universal taxonomy I expect anyone else to reuse. Another developer can use the same technology to invent their own badge system, document their own distinctions, and codify the boundaries their agents should respect. The customization is the story.

**[Tutorial: Operational Mine](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#operational-mine)** · **[Tutorial: Abandoned Mine](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#abandoned-mine)**

## Badges can carry meaning, not just branding

The animated moniker is the Workshop's visual signature and entry point to the source ecosystem. The CoderLegion badge is the community doorway: it takes readers to the Workshop profile.

<p align="center"><a href="https://coderlegion.com/user/The+Singularity+Workshop"><img src="https://coderlegion.com/cl_badge_logo1.png" alt="The Singularity Workshop on CoderLegion" height="48" /></a></p>

The Sith Policy badge has a different job—it reports the result of a specific repository-governance check and links to the workflow that produces the evidence.

The Sith Policy asks one narrow question: does the repository have exactly the two permanent branches, `development` and `master`? It does not measure build health, code quality, or whether a project is operational.

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/workflows/sith-policy.yml">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/master/assets/sith-policy.svg" alt="Current live GUI Sith Policy branch-governance badge; follow it for the latest evaluation." width="440" />
  </a>
</p>

If the workflow cannot obtain a reliable branch inventory, the result is **UNVERIFIED**. No pass or fail is claimed.

<p align="center"><img src="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/assets/sith-unverified.svg" alt="UNVERIFIED state example: the training ground is veiled." width="440" /></p>

If the inventory is available but the branch set is not exactly `development` and `master`, the result is **NON-COMPLIANT**.

<p align="center"><img src="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/assets/sith-non-compliant.svg" alt="NON-COMPLIANT state example: the training ground is empty." width="440" /></p>

If the inventory confirms exactly those two branches, the result is **COMPLIANT**: the Sith Lord and apprentice duel in the training ground.

<p align="center"><img src="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/assets/sith-compliant.svg" alt="COMPLIANT state example: the Sith Lord and apprentice duel." width="440" /></p>

Those three illustrations explain the possible states; they are not three simultaneous live readings. Only the linked generated badge reports the repository's current result. The workflow does not delete legacy branches—it exposes the evidence for owner review.

**[Tutorial: Sith Policy badge and its three states](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#sith-policy)**

## SVG can be a user interface projection

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/svg-adapter-gallery.svg" alt="Gallery generated by the GUI.SVG adapter." width="100%" />
</p>

GUI.SVG takes a semantic GUI description and gives it an SVG manifestation. This gallery is generated by the actual adapter; it is not a hand-drawn mock-up. That distinction matters: the SVG is the output of a renderer translating GUI meaning into a visual representation.

**[Tutorial: GUI.SVG adapter and generated gallery](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#gui-svg)**

## SVG can explain data and system behavior

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/living-event-horizons.svg" alt="Generated Renderer computation-machine representation states." width="100%" />
</p>

This Renderer visualization shows five computation machines advanced through FSM/API execution to their requested representations: Semantic, Aggregate, Distant, Near, and Interactive. The underlying representation states come from generated execution results. The glow and pulse are presentation layered over that snapshot—not live telemetry.

**[Tutorial: data-driven SVG and Renderer event horizons](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#event-horizons)**

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/renderer-composition.svg" alt="Renderer composition showing observer-relative selection, representation buckets, selected work and RenderFrame assembly." width="100%" />
</p>

The composition view explains how Renderer selects work relative to an observer, organizes representations into near, mid, and far buckets, and assembles a platform-neutral RenderFrame for a host adapter. Its animated pulses are illustrative; they do not claim to be a live runtime trace.

**[Tutorial: Renderer composition and RenderFrame handoff](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#renderer-composition)**

The RenderFrame inspector is a generated diagnostic view of a real CPU-side frame object: observer position, ordered draw commands, resource IDs, index ranges, semantic entity IDs, and representation decisions. It is not a GPU rendering result.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/render-frame-inspector.svg" alt="Generated CPU-side RenderFrame inspector with observer and draw-command data." width="100%" /></p>

**[Tutorial: RenderFrame inspector](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#renderer-frame-inspector)**

## Different domains, different visual jobs

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/universe-scale-journey.svg" alt="Conceptual journey from the universe through a target cell, Milky Way, Solar System and Earth to the Workshop moniker." width="100%" /></p>

Visualize uses this animated storyboard to move the viewer from the universe outside toward an intrinsic view where the observer is part of the universe. It is a conceptual journey, not a live 3D renderer or a scientifically scaled model.

**[Tutorial: Visualize's Universe Scale Journey](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#universe-scale-journey)**

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.FSM_COS/development/docs/assets/fsm-cos-overview.svg" alt="FSM_COS composition kernel between a RuntimeManifest request and RuntimeAssembly handoff." width="100%" /></p>

FSM_COS uses an architecture visual to make its responsibility boundary explicit: the manifest requests, FSM_COS composes, FSM_Execution owns workflow execution when connected, and hosts own manifestation. Composition is not execution, and the diagram calls out an adapter that is not yet implemented.

**[Tutorial: FSM_COS composition boundary](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#fsm-cos-composition)**

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.CiAi/development/docs/assets/ci-ai-authority-boundary.svg" alt="CiAi responsibility and authority boundary with repository-owner approval." width="100%" /></p>

CiAi makes a safety boundary visible: coordination and evidence do not grant permission. Protocol and grammar contracts, evidence coordination, model invocation, host authorization, and repository-owner approval remain distinct responsibilities.

**[Tutorial: CiAi authority boundaries](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#ciai-authority-boundary)**

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.SingularityCity/development/assets/images/living-city-atlas.svg" alt="Conceptual coastal city systems atlas showing civic, workshop, commerce, greenbelt, waterfront, water and energy systems." width="100%" /></p>

SingularityCity uses SVG as a systems atlas: geography, infrastructure, institutions, ecology, economy, and everyday life appear together. It is explicitly conceptual—not a surveyed or authoritative city plan.

**[Tutorial: SingularityCity's Living Atlas](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#living-city-atlas)**

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Ontology/development/docs/nine-layer-model.svg" alt="Nine ordered ontology levels from Paradigm through Species." width="100%" /></p>

Ontology uses a nine-level visual model to order concepts from the broadest frame, Paradigm, to the most specific, Species. Relationships, context, manifestations, and nested MicroBundles are deliberately shown as structures outside those nine levels.

**[Tutorial: the nine-layer ontology](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#ontology-nine-layers)**

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/development/docs/assets/laboratory-lifecycle.svg" alt="Research lifecycle from question and method through evidence, interpretation, correction and a new question." width="100%" /></p>

SingularityLaboratories turns inquiry into a loop: question, method, design, challenge, observation, evidence, interpretation, and correction. The return path matters—evidence can change the question itself. It is a conceptual lifecycle, not a claim that every investigation is a controlled experiment.

**[Tutorial: the living laboratory lifecycle](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#laboratory-lifecycle)**

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/StoryBuilder/development/docs/assets/InWorldPublicationLineage.svg" alt="Publication outlet issuing an immutable first edition and a separate correction edition." width="100%" /></p>

StoryBuilder uses a lineage diagram to show that a correction is a new immutable edition, not a rewrite of the original. Issuance is also kept separate from delivery, receipt, and observer knowledge.

**[Tutorial: in-world publication lineage](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#publication-lineage)**


## Publication, commerce, and experience composition

CreatorNetwork's diagram separates a versioned publication from replaceable content hosts and discovery providers, while many independent clients consume the same publication. It makes the stable contract visible without tying the creator to one provider.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/development/docs/assets/creator-network-overview.svg" alt="Creator identity and versioned publication connected to replaceable content hosts, discovery providers and clients." width="100%" /></p>

**[Tutorial: CreatorNetwork publication architecture](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#creator-network)**

Economy's responsibility diagram keeps the Experience's presentation, inventory, and policy separate from shared commerce vocabulary, execution choices, and outcome reconciliation.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Economy/development/docs/assets/economy-boundary.svg" alt="Economy responsibility boundary between Experience policy, shared commerce vocabulary, execution, and reconciliation." width="100%" /></p>

**[Tutorial: Economy responsibility boundary](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#economy-boundary)**

Experiences uses a diagram to show one shared Experience definition feeding a manifest/configuration that FSM_COS can compose for browser, native, and VR presentations. The image explains the composition path; it does not claim complete parity across hosts.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Experiences/development/docs/assets/experience-manifestations.svg" alt="One Experience definition composed into browser, native and VR manifestations." width="100%" /></p>

**[Tutorial: Experience manifestations](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#experience-manifestations)**

Visualize uses a lit tessellated hemisphere to make vertex-normal directions visible alongside surface shading. The source labels this an illustrative preview; it is not a live renderer capture.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/hemisphere-normals-preview.svg" alt="Visualize surface normals" width="100%" /></p>

**[Tutorial: Visualize surface normals](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#visualize-surface-normals)**

FSM_COS makes the preflight barrier explicit: resolve and validate the complete reachable dependency graph before any bundle is loaded. The pictured C → B → D → A order is illustrative, not a live runtime trace.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.FSM_COS/development/docs/assets/dependency-resolution.svg" alt="FSM_COS dependency order" width="100%" /></p>

**[Tutorial: FSM_COS dependency order](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#fsm-cos-dependency-order)**

A second FSM_COS diagram shows repeated arbitration rounds until a complete round reports no changes, producing a stable assembly for handoff. The moving connectors illustrate iteration; they are not runtime telemetry.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.FSM_COS/development/docs/assets/arbitration-convergence.svg" alt="FSM_COS arbitration and convergence" width="100%" /></p>

**[Tutorial: FSM_COS arbitration and convergence](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#fsm-cos-arbitration)**

CiAi turns an exact commit's workflow runs, jobs, steps, and logs into collected and verified evidence for an AI consumer. Evidence is not authorization: consequential actions remain behind a separate authority gate.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.CiAi/development/docs/assets/ci-ai-evidence-flow.svg" alt="CiAi evidence flow" width="100%" /></p>

**[Tutorial: CiAi evidence flow](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#ciai-evidence-flow)**

StoryBuilder separates the chronology of events inside a world from the order in which readers encounter chapters, then shows how editions cover story time. One timeline cannot accurately represent all three concepts.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/StoryBuilder/development/docs/assets/story-forge-temporal-model.svg" alt="StoryBuilder temporal model" width="100%" /></p>

**[Tutorial: StoryBuilder temporal model](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#storybuilder-temporal-model)**

The Story Forge evidence wall links source notes, events, characters, and claims through typed relationships with provenance. The connections are meaningful assertions, not decorative lines.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/StoryBuilder/development/docs/assets/story-forge-evidence-wall.svg" alt="StoryBuilder evidence wall" width="100%" /></p>

**[Tutorial: StoryBuilder evidence wall](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#storybuilder-evidence-wall)**

---

The field guide continues beyond these examples, from SVG foundations and badge families to UML and the wider SVG fleet. The point is not that every SVG should look alike. It is that a carefully chosen visual can make an idea, a boundary, or a system state much easier to understand.

**[Explore the Workshop SVG Field Guide](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html)** · **[GUI repository](https://github.com/TrentBest/TheSingularityWorkshop.GUI)** · **[CoderLegion profile](https://coderlegion.com/user/The+Singularity+Workshop)**

**AI elbow grease and Jazz hands.**
