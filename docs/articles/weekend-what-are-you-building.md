<!-- Workshop identity: animated moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" />
  </a>
</p>

# A Little GUI, a Lot of Life

A software project can be more than source code and a status light. It can have an identity, a visible working world, a history worth preserving, and clear boundaries that tell people—and AI agents—what kind of work is welcome. In the Workshop, GUI gives meaning a visible form; SVG makes that form portable; adapters turn semantic intent into different manifestations; and the wider ecosystem contributes state machines, observer-relative computation, and evidence-backed policy.

The pictures in this tour are not all made the same way. Some are hand-authored illustrations, one is a workflow-generated governance badge, and the Renderer exhibits explain state and architecture from a different repository. Their common thread is that each image has a purpose, an owner, and a tutorial that shows how to recreate it.

## The Workshop comes alive

The first scene is an invitation to make something: a small factory of ideas, tools, and motion. The glowing headline, orbiting symbols, rocket, robot, controller, growing plant, and moving conveyor are composed as SVG groups, reusable definitions, gradients, filters, and declarative animation. It is an authored illustration—not a screenshot of a running simulation.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/weekend-workshop.svg" alt="Animated maker-world with glowing invitation lettering, orbiting ideas, a rocket, robot, game controller, growing plant and moving conveyor." width="960" />
</p>

<p align="center"><strong><a href="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#weekend-workshop">Follow the Weekend Workshop SVG tutorial →</a></strong></p>

## A repository that is operational

The Operational Mine is the opposite of a static archive. Its lights are on, its conveyors move, and its machinery is working. In the Workshop's own vocabulary, this means the repository is alive and eligible for continued development. It is a deliberate visual signal about whether work may proceed—not a generic claim that every test is green.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/operational-mine.svg" alt="Operational underground mine with illuminated tunnels, conveyors, ore, fans and machinery." width="960" />
</p>

<p align="center"><strong><a href="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#operational-mine">Follow the Operational Mine SVG tutorial →</a></strong></p>

## An idea worth keeping, a worksite deliberately closed

The Abandoned Mine is not a broken build, a worthless project, or something to erase. It represents an earlier idea or repository that I deliberately preserve as history while retiring it from further agent development. I have created things in earlier years and never committed the work back; too many of those ideas were effectively lost. This convention lets me keep what still matters without inviting an LLM to start building it again.

That is the personal purpose of this badge. The broader idea may be useful to another developer: sometimes work has a trinary nature, or more than two meaningful conditions, and ordinary “active/inactive” labels cannot express the distinctions. Build a badge vocabulary that matches your own thinking and codifies your own agent boundaries. The Workshop's mine labels are my customization, not a universal taxonomy.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/abandoned-mine.svg" alt="Preserved abandoned mine with a sealed entrance, warning sign and archive plaque." width="960" />
</p>

<p align="center"><strong><a href="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#abandoned-mine">Follow the Abandoned Mine SVG tutorial →</a></strong></p>

## A badge that reports a specific policy

The Sith Policy badge asks one precise question: does the repository have exactly two permanent branches, `development` and `master`? It is evidence about branch governance—not build health, code quality, or whether a repository is operational. The live badge links to the workflow that evaluates the branch inventory.

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/workflows/sith-policy.yml">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/master/assets/sith-policy.svg" alt="Live Sith Policy branch-governance badge; follow the link for its workflow." width="720" />
  </a>
</p>

When the branch inventory cannot be obtained, the workflow reports **UNVERIFIED**. The training ground is veiled: this is uncertainty, not a pass or a failure.

<p align="center"><img src="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/assets/sith-unverified.svg" alt="UNVERIFIED example badge: the training ground is veiled." width="640" /></p>

When the inventory is available but the branch set is not exactly `development` and `master`, the workflow reports **NON-COMPLIANT**. The training ground is empty; the policy was evaluated and did not pass.

<p align="center"><img src="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/assets/sith-non-compliant.svg" alt="NON-COMPLIANT example badge: the training ground is empty." width="640" /></p>

When—and only when—the inventory contains exactly those two branches, the workflow reports **COMPLIANT**. The Sith Lord and apprentice duel in the training ground. This is an explanation of the compliant state, not a claim that the current live badge is compliant.

<p align="center"><img src="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/assets/sith-compliant.svg" alt="COMPLIANT example badge: the Sith Lord and apprentice duel." width="640" /></p>

<p align="center"><strong><a href="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#sith-policy">Follow the Sith Policy badge tutorial →</a></strong></p>

The animated moniker is the Workshop's identity and entry point. The CoderLegion author/profile badge identifies the community publishing this article. The Sith Policy badge points to live evidence for one narrowly defined governance rule. Each has a different job.

## One entity, different computational responsibilities

Renderer owns the next exhibit. Five `RendererComputationMachine` instances are advanced through FSM_API to their requested `CurrentRepresentation`: Semantic, Aggregate, Distant, Near, and Interactive. The representation states come from actual state-machine execution; the glow and pulse are presentation-only SVG effects. This is a generated snapshot, not a live telemetry display.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/living-event-horizons.svg" alt="Renderer-generated snapshot of Semantic, Aggregate, Distant, Near and Interactive representation states." width="960" />
</p>

<p align="center"><strong><a href="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#event-horizons">Follow the Living Event Horizons SVG tutorial →</a></strong></p>

## How the Renderer assembles its work

The final illustration follows an observer's needs through representation selection, independent work buckets, and a platform-neutral `RenderFrame` handoff to a host adapter. It explains the architecture and its boundaries. Its animated pulses are illustrative, not runtime telemetry. Renderer owns the diagram and the underlying contracts; GUI coordinates this learning path without taking over Renderer implementation.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/renderer-composition.svg" alt="Renderer architecture: observer-relative selection, independent representation buckets and neutral RenderFrame handoff." width="960" />
</p>

<p align="center"><strong><a href="https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#renderer-composition">Follow the Renderer Composition SVG tutorial →</a></strong></p>

## Keep following the thread

The [SVG Field Guide](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html) starts with simple SVG geometry and progresses through gradients, filters, animation, semantic GUI output, data-backed diagrams, and the more complex Workshop and Renderer exhibits. The [GUI Observatory](https://trentbest.github.io/TheSingularityWorkshop.GUI/) introduces the semantic interface; the [GUI.SVG demonstrations](https://trentbest.github.io/TheSingularityWorkshop.GUI/samples/demonstrations/index.html) show progressively richer recipes; and the [Renderer Light Foundry](https://trentbest.github.io/TheSingularityWorkshop.Renderer/) explores observer-relative computation.

Make something. Make it visible. Give it a little life. Then show somebody what you've been building.

**It's the weekend. What are you building?**

---

<p align="center">
  <a href="https://github.com/TrentBest/WebPage" aria-label="Visit The Singularity Workshop">
    <img src="https://raw.githubusercontent.com/TrentBest/WebPage/master/TheSingularityWorkshop/wwwroot/Images/TheSingularityWorkshopLivingAvatar.svg" alt="The Singularity Workshop living avatar" width="112" />
  </a>
</p>

<p align="center"><em>Tools for the curious, the bold, and the systemically inclined.</em><br /><strong>Because state shouldn't be a mess.</strong></p>

### Resources & Support

- **Workshop:** [Explore The Singularity Workshop](https://github.com/TrentBest/WebPage)
- **GUI:** [Explore the GUI repository](https://github.com/TrentBest/TheSingularityWorkshop.GUI)
- **SVG tutorials:** [Open the live field guide](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html)
- **Patreon:** [Support us on Patreon](https://www.patreon.com/c/TheSingularityWorkshop)
- **PayPal:** [Make a donation](https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J)
