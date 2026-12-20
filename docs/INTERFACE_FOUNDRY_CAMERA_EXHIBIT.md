# Interface Foundry: camera-network exhibit contract

**Status:** proposed consumer scenario; not a verified camera system, scene, or live feed. StoryBuilder #69 owns the eventual narrative and canonical identities. This document records the technical shape GUI can support without claiming that a surveillance domain already exists.

## Why cameras belong in this experience

A camera network makes the GUI domain tangible. A visitor must install and orient an instrument, connect it, interpret its state, compose several views, and act on evidence from those views. The important lesson is not "a screen shows a picture"; it is that the same semantic interface can be manifested on different physical surfaces while the host and domain retain authority.

The exhibit should be built in two honest increments:

1. **Deterministic teaching fixture.** A consuming host owns a small, explicitly labelled fixture with a few camera records and synthetic feed frames. It exercises semantic controls, layout, selection, zoom, feed-health indicators, and acknowledgement/refresh. Every surface and feed is visibly marked *SIMULATED*.
2. **Domain-backed camera network.** Only after a real Workshop domain owner is identified and its state/command contract is available may the host replace fixture data with authoritative camera inventory, placement, orientation, power/connectivity, feed revisions, and events. GUI must not become the camera simulator or surveillance authority.

Do not silently promote the fixture into a claim of live surveillance.

## First visitor task

The initial camera task should be deliberately small:

- A wall monitor shows a set of camera slots, including unavailable and unassigned slots.
- An equipment terminal lists installable camera units and their fixture/domain status.
- The visitor selects a camera, chooses an available mount, and adjusts its orientation using semantic controls.
- The host validates the placement and routes the request to the fixture/domain owner.
- The returned acknowledgement and authoritative state rebuild the equipment and monitor interfaces.
- The visitor assigns two available feeds to a monitoring wall, changes the layout, selects a feed, and observes a known test event.
- The interface identifies blind spots as *coverage unknown* rather than inventing geometry or claiming complete surveillance.

Keep the first slice to one camera, one mount, one display, and one acknowledged action. Add multi-feed composition only after the single path is tested.

## Semantic GUI surface vocabulary

The GUI tree should express meaning, not camera implementation:

| Surface | Semantic content |
|---|---|
| Equipment terminal | Inventory, selected unit, mount compatibility, install command, validation and acknowledgement |
| Camera service panel | Camera identity, declared location label, orientation controls, connection/power status, revision |
| Monitoring wall | Feed slots, selected feed, layout, zoom intent, freshness/availability, event annotations |
| Incident console | Observed event summary, source feed identity, timestamp/revision, acknowledge or route command |

Use stable semantic node IDs and stable command IDs. A command ID is a host routing key, not a capability token. GUI definitions are snapshots; they do not mutate camera state or authorize a command.

## Ownership and message flow

- **StoryBuilder:** canon, visitor continuity, scene/beat identities, Architect dialogue and authored triggers.
- **GUI:** semantic tree, controls, layout intent, accessibility semantics, world-surface descriptors, adapter manifestation.
- **Host (WebPage or another consuming host):** scene attachment, physical hit testing, observer/focus/capture/cancel, command routing, authorization, lifecycle, and mapping between GUI intent and the consuming domain.
- **Camera domain owner:** authoritative camera inventory, mount/placement rules, orientation, power/connectivity, feed identity/revision, and event truth. No owner has yet been established by this brief.
- **Visualize / Renderer:** scene execution, spatial representation, view and rendering output. They do not own surveillance semantics.
- **FSM_UserIO:** source-neutral interaction value boundary. Do not add a GUI dependency or package reference before the existing CiAi/WebPage gate permits it.

The intended flow is:

`device observation → FSM_UserIO value → host hit-test and policy → GUI semantic intent → host authorization → camera-domain command → authoritative acknowledgement/state → rebuilt GUI tree → adapter manifestation`

A camera feed may be represented by a fixture frame or by a domain-provided presentation resource. The feed's source identity, revision, freshness, and simulated/live classification must remain visible in the consumer contract. Visualize's panel work in #30 is the relevant presentation seam; do not invent a GUI-owned frame scheduler or renderer.

## The Architect

The Architect may request a feed, compare two supplied feed summaries, point out stale or missing evidence, or ask the visitor to resolve a discrepancy. It may only react to data actually delivered to its character/runtime. A staged line must be authored as fiction; a simulated feed must be labelled; a real event must retain source and revision provenance.

The character's probability language should describe uncertainty, not manufacture numeric confidence. Any displayed probability needs a defined source and interpretation. If no calibrated model exists, use qualitative language such as "insufficient evidence" rather than fabricated percentages.

## Evidence ladder

| Level | What may be claimed |
|---|---|
| GUI Core tests | Semantic identity, control definitions, layout constraints, and world-surface binding contracts pass tests. |
| Host fixture proof | A labelled deterministic fixture accepts an authorized host command and refreshes the semantic display. This is not a real camera. |
| Domain integration | A named domain owner supplies authoritative camera state and command acknowledgement; source/revision and failure paths are tested. |
| Visualize-backed world surface | The semantic GUI is actually manifested on a host-attached world-space surface using the Workshop rendering path. |
| Multi-feed operational proof | Multiple independently identified feeds are presented with freshness, failure, and partial-update behavior verified. |

A Pages artifact, static image, animation, or ordinary DOM click is not evidence of a spatial hit test or live camera integration.

## First implementation acceptance

- [ ] StoryBuilder #69 supplies canonical scene/beat identities and approves the narrative premise.
- [ ] A consuming host is selected; its scene attachment and spatial hit-test proof are explicit.
- [ ] The first feed is either visibly labelled as a deterministic fixture or supplied by an identified domain owner.
- [ ] One semantic control reaches a host-authorized command and receives an authoritative acknowledgement.
- [ ] The refreshed semantic tree is manifested on one world-space display.
- [ ] Stale feed, unavailable feed, denied command, focus loss, cancellation, resize, and teardown behavior are covered.
- [ ] A 2D accessible equivalent, keyboard path, captions/text, and reduced-motion behavior are available.
- [ ] Evidence names the exact source revision and distinguishes implemented, fixture, specified, and unverified behavior.

## Existing work to reuse

- [GUI #110](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/110) — world-space semantic workstation vertical slice.
- [GUI #112](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/112) — Interface Foundry experience.
- [StoryBuilder #69](https://github.com/TrentBest/StoryBuilder/issues/69) — narrative and Architect authorship.
- [Visualize #30](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/30) — multi-panel presentation seam.
- [Visualize #62](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/62) — browser-hosted scene/frame path.
- [WebPage #125](https://github.com/TrentBest/WebPage/issues/125) — browser input and host boundary; retain its CiAi dependency gate.

No NuGet publication, master mutation, PR merge, branch deletion, or workflow-gate bypass is part of this work.
