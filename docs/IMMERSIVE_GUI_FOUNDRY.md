# The Interface Foundry — immersive GUI Pages direction

**Status:** proposed experience and implementation brief; not an implemented runtime or StoryBuilder-approved canon.  
**Parent vertical slice:** [GUI #110 — world-space workstation](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/110).  
**Experience tracking:** [GUI #112 — playable Interface Foundry](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/112).

## The experience

The GUI showcase becomes a first-person, 3D workshop in which visitors play with and build interfaces in the environment. It should feel like a classic FPS instrument space: diegetic status/HUD framing, a reticle or focus cue, tactile monitor housings, console bezels, readable labels, purposeful state feedback, and a clear sense of physical scale. The skin is the wrapper, not the product. The actual product is live semantic GUI, visible and usable on world-embedded displays.

Visitors should be able to approach a workbench, compose a small interface from actual GUI semantic components, mount it on a physical display, operate a control, and observe a host-authorized state change reflected in the refreshed interface. The workstation and its interface must not be a static screenshot or an unrelated mock UI.

## First playable loop

1. **Orient:** enter the foundry and learn supported movement, inspect, select, and cancel interactions.
2. **Compose:** build a small semantic tree from containers, labels, buttons, value controls, layout, hierarchy, and accessibility semantics.
3. **Place:** mount the live interface on a monitor, console, wall display, or handheld slate.
4. **Connect:** connect one actionable control to a host-provided demonstration command. GUI expresses intent; the host validates and authorizes.
5. **Test:** activate the control, receive authoritative acknowledgement, and observe refreshed semantic presentation.
6. **Improve:** solve a bounded challenge involving hierarchy, legibility, resize, accessibility, or multiple aspect ratios.
7. **Explore:** compare actual adapter manifestations and inspect the source/tests behind the interface.

Start with one-screen terminal challenges. Expand to dashboards, multi-monitor desks, control walls, cockpit instrumentation, and kiosks only after the first real end-to-end slice works. Then provide a free-build sandbox.

## Gamification that teaches the domain

Progression should be earned by observable, reproducible GUI properties—not by arbitrary collectibles or simulated success. Example challenge checks:

- Required semantic nodes exist and have valid, unique identity.
- Hierarchy and containment match the task.
- Layout fits the declared surface bounds and survives a resize.
- A control is reachable and operable through the supported keyboard path.
- Focus, cancellation, and leave/cleanup behave correctly.
- An authorized host action returns an acknowledgement and the display refreshes.
- Adapter capability gaps are honestly surfaced rather than scored as parity.

Unlock new display geometries and composition tools as the visitor demonstrates these concepts. A guided first challenge should transition into an unrestricted build space. Save/reset/share operations must be explicit and deterministic.

## Ownership and implementation boundaries

- **GUI:** semantic tree, composition vocabulary, surface descriptors, adapter manifestation, GUI-specific diagnostics.
- **FSM_UserIO:** reusable semantic interaction envelope and device-source adaptation; GUI must not duplicate device polling.
- **Consuming host:** scene attachment, spatial hit testing, focus/capture/cancel, command routing, authorization, authoritative acknowledgement, lifecycle.
- **Visualize:** scene composition/execution and geometry.
- **Renderer:** observer-relative representation, materials, visibility, rendering policy.
- **StoryBuilder:** canonical destination/place/route/scene/revision/beat identities and shared visitor passage.
- **CiAi:** governed build, exact-source evidence, policy, and publication boundary.

Use the Workshop's existing technology. No Three.js, parallel scene graph, GUI-owned renderer, or screenshot-as-interaction shortcut.

## Accessibility and visitor control

Every essential activity must have a reachable 2D equivalent. Keyboard and touch paths, reduced-motion behavior, captions/equivalent text, silent comprehension, visible focus, cancellation, and assistive-technology acceptance are first-class requirements. Audio must never autoplay. A spatial interaction is not complete if the visitor cannot discover or leave it safely.

## Proposed cinematic (not canon)

A dark instrument bay resolves from silence. A dormant terminal wakes. Semantic building blocks assemble into a live interface. The visitor mounts it on a physical display, operates a control, and sees a host-owned system respond. The camera pulls back to reveal a room full of possible interfaces. Control passes to the visitor.

StoryBuilder alone authors the shared passage and assigns canonical identities. This document does not mint destination, route, scene, revision, or beat IDs.

## Readiness truth

The current Observatory, SVG gallery, and Visualize Soldier Field lab remain evidence surfaces, not the completed Interface Foundry. GUI #110 remains the technical vertical slice for a live world-space semantic workstation. Do not present proposed mechanics as implemented until a reproducible browser-hosted path and exact-source evidence exist; headset evidence follows when a supported host is available. Public Pages deployment remains separately authorization-gated.
