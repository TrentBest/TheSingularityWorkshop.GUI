# Workshop SVG Showcase Catalogue

Working inventory for the CoderLegion rapid-fire SVG article and its live Pages tutorial series. This is a strategic survey of visual roles across the ecosystem, not an exhaustive UML catalogue.

## Editorial rule

The article moves quickly: **short context → SVG → live Pages tutorial**. Each example should demonstrate a distinct communication job or visual technique. Group near-identical examples. Do not turn every generated UML class diagram into an article/tutorial.

Repository paths identify ownership and source. They are not tutorial destinations. The article links only to verified, deployed Pages tutorial chapters.

## Candidate sequence and families

| Visual role | Owner / source asset | What it communicates | Editorial treatment |
|---|---|---|---|
| Workshop identity | Renderer: docs/assets/moniker.svg | Animated Workshop identity mark | Opening moniker; identity/brand tutorial |
| Creative invitation | GUI: docs/assets/weekend-workshop.svg | Maker-world: ideas, rocket, robot, controller, plant, sparks, conveyor | First full example; composition, gradients, layering and motion |
| Operational state | GUI: docs/assets/operational-mine.svg | Active mine with lit tunnels, conveyors, ore, fans and machinery | Pair with abandoned mine |
| Preserved state | GUI: docs/assets/abandoned-mine.svg | Mine as abandoned/preserved rather than operational | Contrast with active mine; state storytelling |
| Character/action study | GUI: docs/assets/fox-sheepdog-10x10.svg | Movement and behavior in a bounded space | Behavioral concept illustration |
| Semantic boundary | GUI: docs/assets/concepts/gui-semantic-boundary.svg | Semantic GUI intent versus platform manifestation | Architectural boundary without UML overload |
| Living concept | GUI: docs/assets/concepts/living-energy-vortex.svg | Animated conceptual visualization | Distinguish illustrative motion from telemetry |
| Adapter output | GUI: docs/assets/svg-adapter-gallery.svg | Actual GUI.SVG adapter-generated output | SVG as a GUI manifestation |
| Governance badge | GUI: assets/sith-policy.svg and workflow states | UNVERIFIED, NON-COMPLIANT, COMPLIANT | Three-state visual mini-sequence |
| Autonomous status | GUI: assets/autonomous-design/*.svg | Working, review, unavailable, dependency-ready/waiting/failed/unknown, off | Group as a coherent status-badge family |
| Renderer representation | Renderer: docs/assets/living-event-horizons.svg | Five computation machines advanced through FSM/API to Semantic, Aggregate, Distant, Near and Interactive representations | Generated state snapshot; glow/pulse is presentation, not live telemetry |
| Renderer composition | Renderer: docs/assets/renderer-composition.svg | Observer-relative selection, representation buckets, selected work and RenderFrame handoff | Explain pipeline with one visual |
| Frame inspection | Renderer: docs/assets/render-frame-inspector.svg | Inspectable RenderFrame representation | Compact technical example |
| Visualize showcase | Visualize: docs/assets/visualize-showcase.svg | Visualize's visual domain | Generated/visualized output; confirm claims with owner |
| Living showcase | Visualize: docs/assets/living-showcase.svg | Living scene/visualization | Include only if distinct from showcase |
| Universe-scale journey | Visualize: docs/assets/universe-scale-journey.svg | Scale transition and spatial representation | Strong visual storytelling candidate |
| Geometry preview | Visualize: docs/assets/hemisphere-normals-preview.svg | Surface orientation and normals | SVG explaining geometric data |
| Micro-bundle composition | FSM_COS: docs/assets/fsm-cos-overview.svg | FSM_COS purpose and composition boundary | Plain-language assembly role |
| Runtime assembly | FSM_COS: docs/assets/runtime-assembly-handoff.svg | Handoff from composed bundle to runtime host | Pair only if distinct from overview |
| Dependency resolution | FSM_COS: docs/assets/dependency-resolution.svg | Dependency resolution through composition | Process example |
| Micro-bundle cartridge | FSM_COS: docs/assets/microbundle-cartridge.svg | Micro-bundle as assembled deliverable | Assembly metaphor |
| Ecosystem map | CiAi: docs/assets/ci-ai-ecosystem-map.svg | Relationships among ecosystem components | Cross-repository structure |
| Evidence flow | CiAi: docs/assets/ci-ai-evidence-flow.svg | Evidence through autonomous development | Process example; verify current terminology |
| Authority boundary | CiAi: docs/assets/ci-ai-authority-boundary.svg | Automated work versus owner-controlled authority | Safety/governance example |
| Creator Network | CreatorNetwork: docs/assets/creator-network-overview.svg | Creator-facing production/distribution domain | Domain illustration |
| AnyApp composition | AnyApp: docs/assets/anyapp-composition.svg | Local application/compute composition | Local compute concept |
| City arrival | SingularityCity: assets/images/singularity-city-arrival.svg | Arrival into a persistent city experience | Environment/experience visual |
| Living city atlas | SingularityCity: assets/images/living-city-atlas.svg | City-scale map and spatial information | SVG as map/atlas |
| Underground system | FSM_Dungeon: docs/assets/underground-environment-system-map.svg | Underground environment composition | World/system map |
| Economy boundary | Economy: docs/assets/economy-boundary.svg | Economic domain boundary | Short domain illustration |
| Ontology layers | Ontology: docs/nine-layer-model.svg | Nine-layer semantic model | Conceptual architecture |
| Semantic resolution | Ontology: docs/semantic-resolution.svg | Resolution of semantic references | Process/meaning illustration |
| Laboratory lifecycle | SingularityLaboratories: docs/assets/laboratory-lifecycle.svg | Laboratory lifecycle and state progression | State/process example |
| Campus map | SingularityLaboratories: docs/assets/teaching-research-campus-map.svg | Teaching/research campus spatial organization | Map/wayfinding |
| Experience manifestations | Experiences: docs/assets/experience-manifestations.svg | Ways experiences are manifested | Cross-domain experience visual |
| Casino floor | Experiences: docs/assets/casino-floor.svg | In-world floor/space representation | Environment/layout |
| Publication lineage | StoryBuilder: docs/assets/InWorldPublicationLineage.svg | Publication lineage and provenance | Editorial/publishing visual |
| Story-forge evidence | StoryBuilder: docs/assets/story-forge-evidence-wall.svg | Evidence assembled into a story | Narrative/presentation visual |
| Story-forge temporal model | StoryBuilder: docs/assets/story-forge-temporal-model.svg | Time and continuity in StoryBuilder | Temporal storytelling |

## Confirmed repository families

The initial development-tree survey confirmed SVG assets in GUI, Renderer, Visualize, FSM_COS, CiAi, CreatorNetwork, AnyApp, SingularityCity, FSM_Dungeon, Economy, Ontology, SingularityLaboratories, Experiences, StoryBuilder, and Gauntlet.

GUI also contains a large generated UML SVG family; Visualize contains generated primitive-gallery SVGs. Catalogue these as families, but do not automatically expand each generated class/primitive into its own article item. Continue surveying the remaining installed repositories before freezing the selection.

## Tutorial contract

Every selected image or deliberately grouped family gets a stable tutorial chapter on a deployed GitHub Pages experience. Each tutorial must:

1. Identify the owning repository and exact source asset.
2. Explain what the visual communicates and who it serves.
3. Show the composition techniques: shapes, paths, text, gradients, masks, filters, layering, animation, data binding or generated geometry, as applicable.
4. Include source/code and a reproducible path for making a similar SVG.
5. Distinguish authored illustration, generated output, runtime-derived snapshot and decorative animation.
6. Link back to the article and owning source.
7. Be verified at its deployed URL before the article links to it.

Repository Markdown may support a tutorial; it is not the tutorial destination.

## Ownership

- GUI coordinates the catalogue, article sequence and GUI-owned tutorial experience.
- Each repository retains ownership of its artwork and technical truth.
- Renderer, Visualize, FSM_COS, CiAi and other owners supply/review their own explanations.
- StoryBuilder coordinates the larger Pages narrative and cross-repository presentation; it does not implement another repository's domain.

## Sith Policy states

- **UNVERIFIED** — branch inventory unavailable; no pass/fail conclusion.
- **NON-COMPLIANT** — inventory obtained, exact two-branch policy failed.
- **COMPLIANT** — inventory confirms exactly development and master.

Show all three state illustrations as a mini-sequence. Only the current generated badge may be described as live status; other state artwork must be labelled as illustrative unless independently emitted by the live workflow.

## Implemented GUI Pages tutorial path

The GUI-owned live field guide is now published at:
https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html

Its article-linked chapters cover SVG foundations, Weekend Workshop, Operational Mine, Abandoned Mine, Sith Policy's three states, GUI.SVG, data-driven SVG, UML diagrams, Living Event Horizons, and Renderer Composition. It also contains a badge-family lesson and a fleet map that routes the wider SVG families to their relevant recreation tracks.

The weekend article was rewritten at `docs/articles/weekend-what-are-you-building.md` using the requested sequence: animated moniker, title, concise overall opening, first SVG transition and tutorial, then each subsequent SVG with its own context/image/tutorial, Sith states interleaved with their explanations, and concise ecosystem signoff.

- GUI Pages build and deployment succeeded for commit `84a07daef291717e755d1fc3c2c9fb95cb5c7ad5` (run [48884496717](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/48884496717)).
- The follow-up fleet-map build exposed one unresolved local asset reference (`../assets/sith-policy.svg`); the page is being corrected to use the authoritative master-branch live badge URL before redeployment.
- Renderer shared-chapter review is requested in [Renderer issue #41](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/issues/41).
- Ecosystem-wide owner coordination is tracked in [StoryBuilder issue #46](https://github.com/TrentBest/StoryBuilder/issues/46).

The exact tutorial route is in the deployed artifact; direct HTTP reachability could not be checked from the current execution environment, so retain deployment evidence separately from browser acceptance.

## Deployment boundary

The repository owner has explicitly authorized GUI Pages publication from `development` pushes after build and resource validation. Pull requests remain build/validation only. Manual dispatch remains available. This authorization applies only to GUI Pages; it does not authorize package releases, branch promotion, or deployment of another repository.

## Status

- Initial multi-repository tree survey: complete for repositories listed above.
- Exhaustive ecosystem survey: open.
- Final article selection: pending curation.
- GUI article and initial Pages tutorial chapters: implemented; first deployment succeeded; follow-up fleet-map deployment awaits correction/revalidation.
- Cross-repository owner tutorials: coordination opened through StoryBuilder issue #46; Renderer review requested through issue #41.
- CoderLegion article rewrite: pending verified tutorial destinations.
