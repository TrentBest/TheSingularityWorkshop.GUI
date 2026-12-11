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
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/master/assets/sith-policy.svg" alt="Sith Policy branch compliance badge" width="440" />
  </a>
</p>

# What If the Article *Was* the Game?

My mom played my Minesweeper game.

Not only did she play it—she beat it. Then she called me, absolutely convinced she'd placed a flag, only for the square to explode. She swore the game had betrayed her.

Honestly? That's a pretty good game review.

But it got me thinking: why should I send someone an article *about* a game when I could send them an article that **contains the game**?

So let's try something a little different. You're not looking at a screenshot or a mock-up. The panel below is intended to load the actual Mine Keeper browser application, right here in the article.

## Your mission: clear the mine

<iframe
  src="https://trentbest.github.io/GitHackforFun/minekeeper/"
  title="Play Mine Keeper — the browser-local Minesweeper game from GitHackforFun"
  width="100%"
  height="780"
  loading="lazy"
  style="display:block;width:100%;max-width:100%;min-height:620px;border:1px solid #29485a;border-radius:12px;background:#08121f;">
</iframe>

If the game doesn't appear in this article, [open Mine Keeper directly](https://trentbest.github.io/GitHackforFun/minekeeper/). That fallback is the same deployed application, not a different demo.

## This is the real game, not an article-sized imitation

Mine Keeper is a browser-local Blazor WebAssembly client built from the existing GitHackforFun C# projects. The game rules live in the shared `GitHackforFun.Core` implementation; the browser UI is a host-facing client, not a second JavaScript Minesweeper engine.

Choose your survey:

- **Recruit:** 9 × 9, 10 mines.
- **Surveyor:** 16 × 16, 40 mines.
- **Commander:** 30 × 16, 99 mines.

Reveal cells, place and remove flags, watch the counters, and see whether you clear the field or uncover a mine. On touch devices, use the game's explicit flag mode. On desktop, right-click is available for flagging.

The game is single-player and runs locally in the visitor's browser. This isn't the planned multiplayer Beacon Run, and it isn't yet the dimensional 2D-to-3D mine transformation. We're showing what is implemented, not pretending the roadmap is already playable.

## Wait… can an article host an application?

That's the experiment.

An HTML `iframe` creates a separate browser document inside the page that contains it. In this case, the article supplies the frame, while GitHub Pages supplies the actual game. The game keeps its own application code, styles, and WebAssembly runtime.

That separation is useful: the article doesn't need to execute game scripts, understand the board, or duplicate the rules. It just needs to display the hosted application.

There are two gates:

1. **The article platform must allow this iframe.** Some editors preserve it; others sanitize or remove it.
2. **The game host must permit framing.** Browser security headers and content-security policies can prevent a page from being embedded even when the article preserves the tag.

The iframe markup is deliberately kept to one element. No inline scripts, no custom JavaScript injected into the article, and no wrapper framework. If the platform accepts it, the game runs as its own document.

## Why this matters beyond Minesweeper

If this works, an article can become a delivery surface for much more than prose:

- A playable simulation embedded beside its explanation.
- An interactive SVG or renderer demo readers can manipulate.
- A small FSM experience that lets readers trigger transitions and inspect state.
- A browser-local tool that readers can use without leaving the story.

The article becomes the doorway. The hosted application is the room beyond it.

And the same principle applies to the Workshop: build the experience once, host it properly, and let different surfaces present it without reimplementing its domain.

## The experiment is not declared successful yet

This article contains the real iframe attempt, but the final proof is how CoderLegion handles it after the markup is pasted into its editor and the published article is viewed.

If the frame survives and the game loads, we've done it: a playable Minesweeper application inside an article.

If the editor strips the tag, or the browser blocks the frame, we'll know which boundary stopped us and can adjust the hosting or publishing approach. The direct game link remains available either way.

So, Mom: if you're reading this, the flags are still your responsibility. 😉

---

<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop" width="520" />
  </a>
</p>

<p align="center">
  **[Explore GitHackforFun](https://github.com/TrentBest/GitHackforFun)** · **[Play Mine Keeper](https://trentbest.github.io/GitHackforFun/minekeeper/)** · **[Join The Singularity Workshop on CoderLegion](https://coderlegion.com/user/The+Singularity+Workshop)**
</p>

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/workflows/sith-policy.yml">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/master/assets/sith-policy.svg" alt="Sith Policy branch compliance badge" width="360" />
  </a>
</p>

**AI elbow grease and Jazz hands.**
