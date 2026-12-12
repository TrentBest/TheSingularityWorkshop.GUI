<!-- The Singularity Workshop animated moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="900" /></a></p>

# A Little GUI, a Lot of Life

SVG is one of the Workshop's working visual languages: identity, repository state, architecture, data, and experience design—all rendered in a form that can be inspected, animated, and shared. Here is a curated gallery of how different repositories put it to work.

## Identity and repository state

The Workshop moniker is our animated signature. Renderer keeps the letters as text and gives each glyph staggered motion instead of flattening the identity into a bitmap.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="Animated Workshop moniker" width="100%" /></p>

**[Tutorial: animate the Workshop moniker](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#workshop-moniker)**

The Weekend Workshop is an invitation into the maker-world: orbiting ideas, a rocket, robot, controller, growing plant, sparks, and conveyor. It is a hand-authored animated illustration, not a screenshot or GUI.SVG output.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/tutorials/assets/weekend-workshop.svg" alt="Animated maker-world with orbiting ideas, rocket, robot, controller, growing plant, sparks, and conveyor" width="100%" /></p>

**[Tutorial: Weekend Workshop SVG](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#weekend-workshop)**

The Operational Mine marks a repository alive and eligible for continued development. The Abandoned Mine preserves an idea as history while explicitly retiring it from further agent development; it does not mean deleted, worthless, or broken. These are Workshop-specific lifecycle markers, not a universal taxonomy.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/tutorials/assets/operational-mine.svg" alt="Operational Mine: active underground worksite" width="100%" /></p>

**[Tutorial: Operational Mine](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#operational-mine)**

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/tutorials/assets/abandoned-mine.svg" alt="Abandoned Mine: preserved and sealed worksite" width="100%" /></p>

**[Tutorial: Abandoned Mine](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#abandoned-mine)**

The CoderLegion badge is a community doorway to the Workshop profile. The live Sith Policy badge reports whether a repository has exactly the permanent `development` and `master` branches. It is governance evidence—not build health, code quality, or operational status.

<p align="center"><a href="https://coderlegion.com/user/The+Singularity+Workshop"><img src="https://coderlegion.com/cl_badge_logo1.png" alt="The Singularity Workshop on CoderLegion" height="48" /></a></p>
<p align="center"><a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/workflows/sith-policy.yml"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/master/assets/sith-policy.svg" alt="Live GUI Sith Policy branch-governance result; follow for current evaluation" width="440" /></a></p>

The three outcomes are **UNVERIFIED**, **NON-COMPLIANT**, and **COMPLIANT**. These are state examples, not simultaneous live readings. The workflow reports evidence; branch changes remain with the repository owner.

<table>
  <tbody>
    <tr>
      <td width="45%" align="center">
        <img src="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/assets/sith-unverified.svg" alt="UNVERIFIED state example" width="360" />
      </td>
      <td width="55%">
        <strong>UNVERIFIED</strong> — Branch inventory is unavailable, so policy compliance cannot be confirmed from current workflow data.
      </td>
    </tr>
    <tr>
      <td width="45%" align="center">
        <img src="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/assets/sith-non-compliant.svg" alt="NON-COMPLIANT state example" width="360" />
      </td>
      <td width="55%">
        <strong>NON-COMPLIANT</strong> — Branch inventory is available, but the repository branches differ from having strictly <code>development</code> and <code>master</code>.
      </td>
    </tr>
    <tr>
      <td width="45%" align="center">
        <img src="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/assets/sith-compliant.svg" alt="COMPLIANT state example" width="360" />
      </td>
      <td width="55%">
        <strong>COMPLIANT</strong> — Branch inventory confirms the repository has exactly the permanent <code>development</code> and <code>master</code> branches.
      </td>
    </tr>
  </tbody>
</table>

**[Tutorial: Sith Policy badge and its three states](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#sith-policy)**

## Interfaces, data, and architecture

GUI.SVG turns a semantic GUI description into an SVG manifestation. This gallery is generated by the adapter itself, not drawn as a mock-up.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/svg-adapter-gallery.svg" alt="Gallery generated by the GUI.SVG adapter" width="100%" /></p>

**[Tutorial: GUI.SVG adapter gallery](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#gui-svg)**

Renderer's event horizons show five computation machines advanced through FSM/API execution to requested representations: Semantic, Aggregate, Distant, Near, and Interactive. The states come from generated execution results; glow and pulse are presentation, not live telemetry.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/living-event-horizons.svg" alt="Generated Renderer computation-machine representation states" width="100%" /></p>

**[Tutorial: data-driven SVG and event horizons](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#event-horizons)**

Renderer's composition view follows observer-relative selection into near, mid, and far representation buckets, then a platform-neutral RenderFrame handoff. The animated pulses are illustrative, not a runtime trace.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/renderer-composition.svg" alt="Renderer composition, representation buckets, selected work, and RenderFrame assembly" width="100%" /></p>

**[Tutorial: Renderer composition](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#renderer-composition)**

The RenderFrame inspector exposes a real CPU-side frame object: observer position, ordered draw commands, resource IDs, index ranges, semantic entity IDs, and representation decisions. It is not a GPU rendering result.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/render-frame-inspector.svg" alt="Generated CPU-side RenderFrame inspector" width="100%" /></p>

**[Tutorial: RenderFrame inspector](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#renderer-frame-inspector)**

Visualize's Universe Scale Journey moves from the universe toward a target cell, the Milky Way, Solar System, Earth, and the Workshop moniker. It is a conceptual storyboard, not a scientifically scaled model or live 3D capture.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/universe-scale-journey.svg" alt="Visualize universe-scale journey storyboard" width="100%" /></p>

**[Tutorial: Universe Scale Journey](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#universe-scale-journey)**

FSM_COS's overview makes its boundary visible: a RuntimeManifest requests composition, FSM_COS assembles, FSM_Execution owns workflow execution when connected, and hosts own manifestation. Composition is not execution; the diagram also identifies an adapter that remains unimplemented.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.FSM_COS/development/docs/assets/fsm-cos-overview.svg" alt="FSM_COS composition request and RuntimeAssembly handoff" width="100%" /></p>

**[Tutorial: FSM_COS composition boundary](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#fsm-cos-composition)**

CiAi's authority map keeps coordination and evidence separate from permission. Protocol and grammar contracts, evidence coordination, model invocation, host authorization, and repository-owner approval remain distinct.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.CiAi/development/docs/assets/ci-ai-authority-boundary.svg" alt="CiAi responsibility and authority boundary" width="100%" /></p>

**[Tutorial: CiAi authority boundaries](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#ciai-authority-boundary)**

SingularityCity's Living Atlas puts geography, infrastructure, institutions, ecology, commerce, water, and energy into one conceptual systems view—not a surveyed city plan.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.SingularityCity/development/assets/images/living-city-atlas.svg" alt="SingularityCity conceptual systems atlas" width="100%" /></p>

**[Tutorial: SingularityCity Living Atlas](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#living-city-atlas)**

Ontology's nine-layer model orders concepts from Paradigm through Species. Relationships, context, manifestations, and nested MicroBundles are structures outside those nine levels.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Ontology/development/docs/nine-layer-model.svg" alt="Nine ordered ontology levels from Paradigm through Species" width="100%" /></p>

**[Tutorial: nine-layer ontology](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#ontology-nine-layers)**

SingularityLaboratories depicts inquiry as a loop from question and method through observation, evidence, interpretation, and correction—with the result feeding the next question. It is a conceptual lifecycle, not a claim that every investigation is a controlled experiment.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/development/docs/assets/laboratory-lifecycle.svg" alt="Research lifecycle from question through evidence and correction" width="100%" /></p>

**[Tutorial: laboratory lifecycle](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#laboratory-lifecycle)**

StoryBuilder's publication lineage distinguishes an immutable first edition from a separate correction edition, while keeping issuance separate from delivery, receipt, and observer knowledge.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/StoryBuilder/development/docs/assets/InWorldPublicationLineage.svg" alt="StoryBuilder immutable publication and correction lineage" width="100%" /></p>

**[Tutorial: publication lineage](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#publication-lineage)**

## Publishing, commerce, and experiences

CreatorNetwork separates a versioned publication from replaceable content hosts and discovery providers, allowing independent clients to consume the same creator-owned publication.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/development/docs/assets/creator-network-overview.svg" alt="CreatorNetwork publication, hosts, discovery providers, and clients" width="100%" /></p>

**[Tutorial: CreatorNetwork publication architecture](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#creator-network)**

Economy's boundary keeps Experience presentation, inventory, and policy apart from shared commerce vocabulary, execution choices, and outcome reconciliation.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Economy/development/docs/assets/economy-boundary.svg" alt="Economy responsibility boundary" width="100%" /></p>

**[Tutorial: Economy responsibility boundary](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#economy-boundary)**

Experiences shows one shared Experience definition feeding a manifest/configuration that FSM_COS can compose for browser, native, and VR presentations. The diagram explains the path; it does not claim host parity.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Experiences/development/docs/assets/experience-manifestations.svg" alt="Experience definition composed into browser, native, and VR manifestations" width="100%" /></p>

**[Tutorial: Experience manifestations](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#experience-manifestations)**

Visualize's hemisphere preview makes vertex-normal directions visible against tessellated surface shading. It is an illustrative preview, not a live renderer capture.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/hemisphere-normals-preview.svg" alt="Visualize hemisphere surface-normal preview" width="100%" /></p>

**[Tutorial: Visualize surface normals](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#visualize-surface-normals)**

The **Finite State Machine Compute Operating System (FSM_COS)** resolves and validates the complete reachable dependency graph before loading bundles. The pictured C → B → D → A order is illustrative, not a live runtime trace.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.FSM_COS/development/docs/assets/dependency-resolution.svg" alt="FSM_COS dependency resolution order" width="100%" /></p>

**[Tutorial: FSM_COS dependency order](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#fsm-cos-dependency-order)**

FSM_COS repeats arbitration rounds until a complete round reports no changes, yielding a stable assembly for handoff. The moving connectors illustrate iteration, not telemetry.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.FSM_COS/development/docs/assets/arbitration-convergence.svg" alt="FSM_COS arbitration and convergence" width="100%" /></p>

**[Tutorial: FSM_COS arbitration and convergence](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#fsm-cos-arbitration)**

CiAi collects workflow runs, jobs, steps, and logs for an exact commit into evidence for an AI consumer. Evidence is not authorization; consequential actions remain behind a separate authority gate.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.CiAi/development/docs/assets/ci-ai-evidence-flow.svg" alt="CiAi workflow evidence flow" width="100%" /></p>

**[Tutorial: CiAi evidence flow](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#ciai-evidence-flow)**

StoryBuilder separates events inside a world from the order readers encounter chapters and from the story-time span covered by editions. These are related timelines, not one interchangeable clock.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/StoryBuilder/development/docs/assets/story-forge-temporal-model.svg" alt="StoryBuilder temporal model" width="100%" /></p>

**[Tutorial: StoryBuilder temporal model](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#storybuilder-temporal-model)**

StoryBuilder's evidence wall connects source notes, events, characters, and claims through typed relationships with provenance. The lines represent assertions, not decoration.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/StoryBuilder/development/docs/assets/story-forge-evidence-wall.svg" alt="StoryBuilder evidence wall with typed relationships and provenance" width="100%" /></p>

**[Tutorial: StoryBuilder evidence wall](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#storybuilder-evidence-wall)**

---

This is a selection, not an inventory of every Workshop SVG. The [SVG Field Guide](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html) is the companion learning path; source repositories remain the authority for their implementations and technical details.


## Meet the repositories behind the gallery

The diagrams are windows into working projects, not standalone illustrations. If a name is unfamiliar, start with that project's README: it explains the repository's purpose, boundaries, and current implementation.

- [Renderer — observer-facing rendering and visibility](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/blob/development/README.md)
- [GUI — semantic interface and interaction boundary](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/README.md)
- [Visualize — visual-scene and geometry tooling](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/README.md)
- [Finite State Machine Compute Operating System (FSM_COS) — composition and assembly](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/README.md)
- [CiAi — autonomous development pipeline and evidence](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/blob/development/README.md)
- [SingularityCity — persistent world experience](https://github.com/TrentBest/TheSingularityWorkshop.SingularityCity/blob/development/README.md)
- [Ontology — world and concept model](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/blob/development/README.md)
- [SingularityLaboratories — laboratory lifecycle](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/blob/development/README.md)
- [StoryBuilder — narrative and evidence orchestration](https://github.com/TrentBest/StoryBuilder/blob/development/README.md)
- [CreatorNetwork — creator tools and network](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/blob/development/README.md)
- [Economy — shared commerce and outcome reconciliation](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/README.md)
- [Experiences — experience definitions and manifestations](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/development/README.md)


**[Explore the Workshop SVG Field Guide](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html)** · **[GUI repository](https://github.com/TrentBest/TheSingularityWorkshop.GUI)** · **[CoderLegion profile](https://coderlegion.com/user/The+Singularity+Workshop)**

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center">
  <a href="https://github.com/TrentBest" aria-label="Visit The Singularity Workshop on GitHub">
    <img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" />
  </a><br />
  <strong>The Singularity Workshop</strong><br />
  <em>Forging Software for the Singularity.</em><br />
  <a href="https://github.com/TrentBest">GitHub</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI">GUI repository</a> · <a href="https://coderlegion.com/user/The+Singularity+Workshop">CoderLegion</a>
</p>

**Published via The Singularity Workshop** · [Join the CoderLegion community](https://coderlegion.com/user/The+Singularity+Workshop)

**AI elbow grease and Jazz hands.**
