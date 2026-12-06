# Operational repository marker

The [Operational Mine SVG](assets/operational-mine.svg) is the Workshop's shared visual marker for an actively maintained repository or worksite.

It is the visual counterpart to the [Abandoned Mine](ABANDONED_REPOSITORY_MARKER.md): one preserves a closed chapter; the other signals a live worksite.

## Meaning

- **Active worksite:** implementation or experience work is currently being carried forward.
- **Systems alive:** the visual language uses illumination, motion, machinery, signals, and material flow to suggest activity.
- **Not a health badge:** the image does not prove that a build, test, deployment, service, or integration is currently healthy.
- **Evidence remains authoritative:** build/test status, release availability, deployment state, and live integration must be shown separately and tied to exact evidence.
- **No implied authority:** the marker does not authorize releases, deployments, branch changes, or external actions.

## Usage

Embed the marker near the repository title or in its experience introduction:

```markdown
[![Operational Mine — active worksite](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/operational-mine.svg)](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/OPERATIONAL_REPOSITORY_MARKER.md)
```

Repositories may use the marker when they are active workstreams. Pair it with factual status cards so that operational identity is never confused with verified health.

## Visual contract

The SVG is self-contained and dependency-free. Its motion is illustrative, not a telemetry feed. It includes accessible title and description text and a reduced-motion fallback. Keep animation decorative; never encode essential status exclusively through movement or color.

## Ownership

GUI owns the shared SVG and its visual contract. Each repository owns its actual status and evidence. StoryBuilder owns the coherent visitor journey and may use the marker to distinguish active worksites from archived destinations.
