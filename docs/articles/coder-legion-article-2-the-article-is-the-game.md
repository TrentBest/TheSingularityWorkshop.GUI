# Can a CoderLegion Article Host a WebApp?

This is an isolated iframe compatibility test.

The article renderer has already shown that it does not preserve arbitrary styled HTML controls in the preview. Rather than trying to execute GUI code in the article body, this experiment asks a narrower question:

**Will CoderLegion preserve an iframe and display a separately hosted web application inside the article?**

## Embedded Workshop surface

<iframe
  src="https://trentbest.github.io/TheSingularityWorkshop.GUI/"
  title="The Singularity Workshop GUI Observatory"
  width="100%"
  height="720"
  loading="lazy">
</iframe>

## What to observe

- If the GUI Observatory appears inside this article, the iframe survived and the hosted page loaded.
- If an empty frame or browser refusal appears, inspect the hosted page's framing policy and browser console before concluding that CoderLegion removed the iframe.
- If the iframe markup disappears from Preview or the published article, the article editor or renderer is filtering it.
- If Preview shows it but the published article does not, the editor and publication pipeline have different policies.

This test intentionally contains only one iframe. No wrapper div, inline style, script, JavaScript event handler, external library, or fallback link is included. The source application owns its own HTML, CSS, JavaScript, and any runtime it needs.

## Why this matters

If this works, CoderLegion can act as a presentation host for a separately deployed Workshop WebApp. The article does not need to execute the GUI itself.

That opens a path to richer experiments: a small GUI interaction, then a Visualize/Renderer experience, then a browser-hosted application assembled from the Workshop's micro-bundles.

A browser-hosted client could also communicate with a separately hosted service. That is the architectural direction behind the more ambitious ServerApp thought experiment. An embedded page does not itself provide server hosting, persistent compute, or a game ladder; those would require an independently deployed and secured backend.

The first gate is much simpler: does this iframe render here?

---

<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop" width="520" />
  </a>
</p>

<p align="center">
  **[The Singularity Workshop GUI](https://github.com/TrentBest/TheSingularityWorkshop.GUI)** · **[CoderLegion profile](https://coderlegion.com/user/The+Singularity+Workshop)**
</p>

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/workflows/sith-policy.yml">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/master/assets/sith-policy.svg" alt="Sith Policy branch compliance badge" width="360" />
  </a>
</p>

**AI elbow grease and Jazz hands.**
