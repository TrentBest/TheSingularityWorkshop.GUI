<!-- The Singularity Workshop animated moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="900" />
  </a>
</p>

# A Little GUI, a Lot of Life

Across The Singularity Workshop, SVGs do more than decorate a page. We use them to communicate identity, show whether a worksite is active or deliberately retired, explain architecture and data transformations, expose policy states, and make complicated systems easier to see. This is a rapid tour of a few different ways we use vector graphics to help ourselves—and other developers—understand what our technology is doing.

The examples range from hand-authored animated scenes to workflow-generated badges and visualizations derived from real system state. Each one has a practical field-guide chapter showing how to recreate the visual technique.

## A workshop should look like an invitation

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/weekend-workshop.svg" alt="An animated maker-world with orbiting ideas, a rocket, robot, controller, growing plant, sparks, and conveyor." width="100%" />
</p>

This is a hand-authored maker-world: a little factory of ideas, with recognizable objects and motion that make the scene feel welcoming. It is illustration, not a screenshot of a running application and not output from the GUI.SVG adapter.

**[Tutorial: recreate the Weekend Workshop SVG](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#weekend-workshop)**

## A visual language for work that continues—and work that is preserved

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/operational-mine.svg" alt="The Workshop's active underground mine." width="100%" />
</p>

The Operational Mine represents a repository that is alive and eligible for continued development. Its lights, machinery, conveyors, and moving ore say: this is an active worksite.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/abandoned-mine.svg" alt="The Workshop's sealed and preserved abandoned mine." width="100%" />
</p>

The Abandoned Mine means something quite different: an earlier idea or creation is preserved as history, but deliberately retired from further agent development. It is not deleted, worthless, or simply broken—and it is not an invitation for an LLM to reopen the work. This vocabulary grew from a practical need to keep valuable history without accidentally resurrecting work the owner had chosen to close. Developers can create their own visual language for the states and boundaries that matter to them.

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

---

The field guide continues beyond these examples, from SVG foundations and badge families to UML and the wider SVG fleet. The point is not that every SVG should look alike. It is that a carefully chosen visual can make an idea, a boundary, or a system state much easier to understand.

**[Explore the Workshop SVG Field Guide](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html)** · **[GUI repository](https://github.com/TrentBest/TheSingularityWorkshop.GUI)** · **[CoderLegion profile](https://coderlegion.com/user/The+Singularity+Workshop)**

**AI elbow grease and Jazz hands.**
