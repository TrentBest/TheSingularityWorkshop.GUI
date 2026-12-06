# Abandoned repository marker

The [Abandoned Mine SVG](assets/abandoned-mine.svg) is the Workshop's shared visual marker for repositories that have been intentionally retired.

It is an archival state, not a build diagnosis. A repository using this marker should be treated as preserved history unless its owner explicitly reactivates it.

## Meaning

- **Intentionally retired:** no active product roadmap or expectation of ongoing implementation.
- **History preserved:** source, decisions, and artifacts remain available for reference.
- **Closed worksite:** visitors should not interpret old workflows, package versions, or failing historical checks as a current support promise.
- **Not deleted:** retirement does not authorize deleting repositories, branches, releases, issues, or historical evidence.

## Usage

Embed the image near the repository title and link it to this document:

```markdown
[![Abandoned Mine — intentionally retired; history preserved](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/abandoned-mine.svg)](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/ABANDONED_REPOSITORY_MARKER.md)
```

Each repository should add a short plain-language retirement note stating why it was retired and, when known, what supersedes it. Do not imply that the marker itself establishes a replacement project.

## Visual contract

The mine entrance, sealed gate, warning sign, and archive plaque communicate a closed chapter. The SVG is self-contained, has accessible title and description text, and respects reduced-motion preferences. Keep it lightweight and dependency-free so archived repositories can reference it without adopting GUI packages or workflows.

GUI owns the reusable visual asset. Individual repositories own the factual retirement explanation. StoryBuilder may list archived destinations in the ecosystem experience, but must not present them as active workstreams.
