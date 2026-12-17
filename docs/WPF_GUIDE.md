# GUI.WPF Guide

GUI.WPF is the Windows-specific manifestation and native-builder package for the platform-neutral GUI model.

> **Current status:** initial, actively tested adapter; not a claim of complete parity with Core, Blazor, or SVG. This guide describes the current development tree, not the historical `GuiHub` implementation found on older branches.

## Responsibility boundary

The supported semantic path is:

```text
GuiNode / Core builders + GuiLayoutPlanner
        |
        v
 WpfGuiAdaptiveLayoutView (optional host)
        |
        v
 WpfGuiLayoutRenderer / WpfGuiRenderer
        |
        v
 native WPF controls
```

- **GUI.Core** owns the neutral semantic model and platform-independent builder contracts.
- **GUI.WPF** owns WPF controls, WPF-specific layout, native window behavior, and the mapping from supported semantic nodes to WPF.
- **The consuming host** owns application/domain meaning, authoritative runtime lifecycle, and composition of its experience.

WPF-specific capability does not automatically become a cross-platform Core primitive. Core must remain independent of WPF assemblies and types.

## Current package surface

The WPF adapter targets `net10.0-windows` and is tested on Windows. The package project and workflow are the authority for the current target framework.

The current `src/WPF` project includes:

- `WpfGuiRenderer` for rendering supported Core nodes to native WPF controls, including typed `TextInput`, `Select`, and `Toggle` controls.
- `WpfGuiLayoutRenderer` for applying a matching Core `GuiLayoutPlan` as nested native Canvas geometry, including explicit visible, clipped, and scrollable overflow behavior.
- `WpfGuiAdaptiveLayoutView` as an optional `ContentControl` host that observes `Loaded` and `SizeChanged`, measures positive host dimensions, replans through Core, and manifests the updated plan.
- Native layout/building surfaces including Canvas, Grid, Dock, Stack, UniformGrid, Wrap, and panel builders.
- Native window and identity/configuration support through `WpfWindowBuilder`, `WpfGuiIdentity`, and `GuiConfiguration` / `GuiMode`.
- WPF-native numeric and enum value-control builders.

The exact behavior of each type is defined by its source and tests; this overview is not a promise of complete semantic-kind coverage or feature parity. Consult the source and the per-type documentation as that inventory is completed.

## Semantic command and value dispatch

The renderer exposes separate host-owned dispatch channels:

- `Render(node, commandDispatcher)` routes declared Button activation command IDs.
- `RenderWithValueDispatcher(node, controlDispatcher)` routes typed TextInput, Select, and Toggle changes.
- `Render(node, commandDispatcher, controlDispatcher)` routes both channels from the same tree.

Value payloads are the new text, selected stable option ID, or `true` / `false`. Without a value dispatcher, text input is read-only and selection/toggle controls are disabled. The renderer does not execute commands or authorize callers; the host must allow-list command IDs, validate values, authorize each operation, and update authoritative domain state. The combined-dispatch contract is covered by Windows tests, including mixed Button, TextInput, Select, and Toggle trees.

## Adaptive layout manifestation

`WpfGuiLayoutRenderer.Render(root, plan)` validates that the plan describes the same semantic node identities and child ordering, then positions native WPF manifestations using the planner's logical rectangles. Nested rectangles are converted to parent-local Canvas coordinates. The overloads that accept command and value dispatchers preserve the same host-owned authorization boundary as `WpfGuiRenderer`.

Overflow is explicit: `Visible` permits content outside the region, `Clip` clips at the region boundary, and `Scroll` wraps the planned content in a native `ScrollViewer`. `Collapse` throws `NotSupportedException`; the adapter does not guess which semantic content can be discarded. Tests cover geometry, identity/order, scroll and clip behavior, collapse rejection, and mismatched plans.

`WpfGuiLayoutRenderer` itself is a plan-manifestation adapter and does not observe resize. For hosts that want this lifecycle packaged, `WpfGuiAdaptiveLayoutView` observes its own `Loaded` and `SizeChanged` events, uses positive `ActualWidth` / `ActualHeight` values (WPF device-independent units) to construct viewport metrics, calls `GuiLayoutPlanner.Create`, and replaces its content with the new manifestation. It waits while collapsed or zero-sized and plans when a positive size becomes available. Callers may provide intrinsic-size measurements; WPF does not yet measure text, perform typographic line breaking, deduct safe areas, or select device breakpoints.

See the [WpfGuiLayoutRenderer contract](api/WPF/WpfGuiLayoutRenderer.md) for the public API and evidence boundary.

## Use the package intentionally

Use Core builders for interface meaning that should remain platform-neutral. Use WPF-native builders when the requirement is specifically Windows desktop behavior, such as native layout, window configuration, or native value controls.

Keep WPF types and dependencies inside the WPF adapter. Do not put WPF controls, application-specific services, or runtime orchestration into GUI.Core.

## Verification

The current Windows test project is `tests/WPF.Tests`. It includes renderer conformance coverage, builder tests, value-control builder tests, and STA window-host acceptance for collapsed-to-visible activation, resize replanning, and nested scroll/clip manifestation. On implementation head `025aaa46805618b27f59712449977bf70f9a598f`, the Windows suite passed **77/77**; the added nested-host test verifies the ScrollViewer's content extent and horizontal scrollbar, then verifies that a nested clipped Canvas remains at its declared 400-unit viewport while a non-shrinkable 500-unit descendant exceeds it. The WPF archive-only package consumer also passed. The package workflow builds/tests the WPF adapter on Windows; current workflow results must be checked against the exact commit under review.

Passing WPF tests demonstrates only the contracts those tests exercise. It does not establish complete adapter parity, a universal accessibility abstraction, portable native-control behavior, or release authorization.

## Known boundaries

- WPF is Windows-only and targets the configured Windows framework.
- The renderer is an initial implementation; unsupported or unknown semantic kinds must not be described as having a correct native interpretation without test evidence.
- Host lifecycle and recursive experience composition are not owned by a GUI Hub API in the current implementation. See [Nested Experiences](GUI_NESTED_EXPERIENCES.md), which marks that model as a proposal rather than a callable contract.
- Release readiness, package versions, and publication authorization are tracked separately in [Release Readiness](RELEASE_READINESS.md). Passing CI does not authorize publication.

## Related documentation

- [WPF project README](../src/WPF/README.md)
- [WpfGuiLayoutRenderer contract](api/WPF/WpfGuiLayoutRenderer.md)
- [WpfGuiLayoutRenderer source companion](../src/WPF/WpfGuiLayoutRenderer.md)
- [WPF Builder Pattern Audit](WPF_BUILDER_PATTERN_AUDIT.md)
- [Platform Adapters](PLATFORM_ADAPTERS.md)
- [GUI Model](GUI_MODEL.md)
- [Per-Type Documentation and UML Standard](CLASS_DOCUMENTATION_STANDARD.md)
- [Release Readiness](RELEASE_READINESS.md)
