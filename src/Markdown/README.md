<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# TheSingularityWorkshop.GUI.Markdown

Markdown serialization for the renderer-neutral semantic GUI badge contracts in GUI.Core.

## Purpose

- Render an ordered `BadgeSet` as a Markdown-compatible inline fragment.
- Preserve semantic badge roles, stable identities, accessible alt text, optional descriptions, and optional destinations.
- Resolve repository asset/link paths relative to the target Markdown document, wherever that document lives in the repository.
- Report missing repository assets when the host supplies a repository path inventory.

## Minimal usage

```csharp
using TheSingularityWorkshop.Workshop.Gui;
using TheSingularityWorkshop.Workshop.Gui.Markdown;

var badges = BadgeSet.Empty
    .WithBadge(new BadgeDefinition(
        "lod-1",
        BadgeRole.Classification,
        "LOD 1",
        "LOD 1 classification badge",
        GuiAssetReference.Repository("docs/assets/rulebook-lod-1.svg")))
    .WithBadge(new BadgeDefinition(
        "dungeons-cover",
        BadgeRole.ArtifactIdentity,
        "Dungeons and Underground",
        "Dungeons and Underground sourcebook cover",
        GuiAssetReference.Repository("docs/books/covers/dungeons-and-underground.svg")));

var renderer = new MarkdownBadgeRenderer();
var result = renderer.Render(
    badges,
    new MarkdownDocumentTarget("docs/books/dungeons-and-underground.md"),
    existingRepositoryPaths);
```

The renderer resolves the LOD asset as `../assets/rulebook-lod-1.svg` and the cover as `covers/dungeons-and-underground.svg` for that target document.

## Ownership

GUI.Core owns the semantic badge contract. GUI.Markdown owns Markdown serialization and target-relative path resolution. The consuming domain owns descriptor schemas, policy, and content validation. The consuming repository's workflow owns publication and deployment.

This package does not read the filesystem, fetch external resources, interpret SURPS descriptors, or publish documents.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI" aria-label="Visit The Singularity Workshop GUI repository">
    <img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" />
  </a><br />
  <strong>The Singularity Workshop · GUI</strong><br />
  <em>Making software meaning visible to people.</em><br />
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI">Repository</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/START_HERE.md">Explore GUI</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues">Issues and ideas</a>
</p>
