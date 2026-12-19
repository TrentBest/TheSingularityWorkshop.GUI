<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# WpfGuiLayoutRenderer — API contract

![WpfGuiLayoutRenderer class diagram](../../assets/uml/classes/WPF/WpfGuiLayoutRenderer.svg)

See [the UML class card and use cases](../../uml/WpfGuiLayoutRendererUML.md) for the verified relationship view.

`WpfGuiLayoutRenderer` manifests a renderer-neutral `GuiLayoutPlan` as native WPF controls. It consumes a semantic `GuiNode` tree and a plan produced by `GuiLayoutPlanner`; it does not calculate layout, observe resize, measure text, or own domain behavior.

## Public entry points

| Member | Contract |
|---|---|
| `Render(GuiNode root, GuiLayoutPlan plan)` | Validates the plan against the semantic tree and renders native controls at the planned logical rectangles. |
| `Render(GuiNode root, GuiLayoutPlan plan, Action<string> commandDispatcher)` | Also routes declared Button activation command IDs to the supplied host callback. |
| `RenderWithValueDispatcher(GuiNode root, GuiLayoutPlan plan, Action<string, string?> controlDispatcher)` | Also routes typed TextInput, Select, and Toggle changes to the supplied host callback. |
| `Render(GuiNode root, GuiLayoutPlan plan, Action<string> commandDispatcher, Action<string, string?> controlDispatcher)` | Routes both command activation and typed value changes through separate host-owned callbacks. |

## Geometry and overflow

- Planned rectangles are mapped to nested WPF `Canvas` surfaces. Child coordinates are converted from the plan's parent-relative layout space to the containing Canvas origin.
- Semantic node identity remains attached to each native control through `WpfGuiIdentity`; child order follows the source tree and matching plan.
- `Visible` permits content to extend beyond the assigned region.
- `Clip` sets `ClipToBounds` on the region.
- `Scroll` wraps the planned content in a native `ScrollViewer` whose extent reflects the planned content dimensions.
- `Collapse` is rejected with `NotSupportedException`. The adapter does not infer which content is non-essential.

## Validation and failure behavior

- Null root or plan arguments are rejected with `ArgumentNullException`.
- A node ID or child-count mismatch between tree and plan is rejected with `ArgumentException`.
- Duplicate IDs are rejected within the rendered tree.
- Trees deeper than 256 edges are rejected with `InvalidOperationException`.
- Unsupported collapse behavior is rejected rather than silently omitting semantic content.

## Host responsibilities and limits

The host supplies usable viewport dimensions and optional intrinsic measurements, calls `GuiLayoutPlanner.Create`, and reruns the planner when the available area changes. The host also owns safe-area deductions outside the measured region, text measurement, localization and text scaling, accessibility/focus policy, command allow-listing, authorization, and authoritative domain-state updates.

This adapter does not own a resize observer, a window lifecycle, device breakpoints, typographic line breaking, or cross-adapter pixel parity. It is a tested initial manifestation path, not proof of a complete responsive WPF application.

## Source and executable evidence

The Windows layout-renderer tests also verify that a planned tree containing a semantic TextInput and actionable Button preserves both typed-value dispatch and activation-command dispatch through the adapter; layout manifestation does not replace or bypass the host-owned dispatch boundary.

- [Implementation](../../../src/WPF/WpfGuiLayoutRenderer.cs)
- [Source companion](../../../src/WPF/WpfGuiLayoutRenderer.md)
- [Windows contract tests](../../../tests/WPF.Tests/WpfGuiLayoutRendererTests.cs)
- [Core layout planner](../../../src/Core/GuiLayoutPlanner.cs)
- [WPF adapter guide](../../WPF_GUIDE.md)
- [UML class card and use cases](../../uml/WpfGuiLayoutRendererUML.md)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
