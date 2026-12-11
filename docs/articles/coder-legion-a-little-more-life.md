<!-- The Singularity Workshop animated moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="900" />
  </a>
</p>

<p align="center">
  <a href="https://coderlegion.com/user/The+Singularity+Workshop">
    <img src="https://coderlegion.com/cl_badge_logo1.png" alt="Join The Singularity Workshop on CoderLegion" height="42" />
  </a>
  &nbsp;&nbsp;
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/workflows/sith-policy.yml">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/assets/sith-policy.svg" alt="Sith Policy branch compliance badge" width="440" />
  </a>
</p>

# A Little GUI, a Lot of Life

I've been having entirely too much fun making interfaces come alive.

A few things from the Workshop that make me grin:

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/weekend-workshop.svg" alt="An animated maker-world with a rocket, robot, controller, growing plant, sparks, and conveyor." width="100%" />
</p>

A tiny maker-world, full of things in motion. Because sometimes an interface should feel less like a form and more like an invitation.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/operational-mine.svg" alt="An animated underground mine with illuminated tunnels, moving conveyors, ore, fans, and machinery." width="100%" />
</p>

And its other side: a mine that has come alive. There's also an [abandoned version](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/assets/abandoned-mine.svg). Same world, very different story.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/living-event-horizons.svg" alt="Generated Renderer and FSM_API representation states with animated state markers." width="100%" />
</p>

This one is more than decoration. Its representation markers come from generated Renderer computation-machine state; the animation is presentation layered over that snapshot, not live telemetry.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/renderer-composition.svg" alt="Animated explanation of observer-relative selection, representation buckets, and RenderFrame assembly." width="100%" />
</p>

And here's the bigger idea behind Renderer: select the work that matters to an observer, organize it by representation, and assemble a platform-neutral frame for a host to consume.

## The little engine behind the pictures

[GUI.SVG](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/SVG_ADAPTER.md) takes a semantic GUI description and gives it an SVG manifestation. Gradients, patterns, clipping, reusable symbols, filters, and animation can all be part of that visual language.

The [adapter gallery](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/assets/svg-adapter-gallery.svg) is a generated example, not a hand-drawn screenshot. The [GUI gallery](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/Gallery.md) has more.

## Yes, there are badges. And yes, there is a Sith policy.

The Workshop has a very particular idea of branch discipline:

- Exactly two branches: `development` and `master`. No third branch—temporary or permanent.
- `development` is the active workbench: current implementation, dependency source, and source-based integration.
- `master` is the deliberately promoted, immutable published state. For package repositories, that is the NuGet release state—not a place for experiments.
- No feature, fix, experiment, or release branches. Work directly on `development`.
- Legacy branches are surfaced for owner review; don't mass-delete them blindly.
- A green build is not permission to publish. Promotion and release remain deliberate, owner-controlled steps.

We call it the **Sith policy**. The badge is generated from the repository's actual branch inventory by the Sith Policy workflow. When the rule is satisfied, the training-ground duel continues; when it isn't, the arena is empty. The animated moniker is the welcome mat; the Sith badge is the bouncer.

And the CoderLegion badge? That's your invitation. Come say hello, compare notes, and build with us.

## What if the article itself could be an app?

The next experiment is to put a small interactive Workshop experience directly inside an article: an SVG scene with play/pause, reset, a few sliders, and a state readout. The fox-and-sheepdog simulation is a natural candidate.

The likely web technology is an HTML `iframe`: it can host a separately deployed app inside an article. Whether CoderLegion permits arbitrary iframe markup (rather than only supported embeds) still needs a live test, and the app host must allow framing. So this is a direction we're exploring—not a claim that an interactive app is already embedded here.

For now, the scenes above are ready to explore, and the code is there to inspect. We're still building. There is plenty more life to put into this thing.

**[Explore TheSingularityWorkshop.GUI](https://github.com/TrentBest/TheSingularityWorkshop.GUI)** · **[Join us on CoderLegion](https://coderlegion.com/user/The+Singularity+Workshop)**
