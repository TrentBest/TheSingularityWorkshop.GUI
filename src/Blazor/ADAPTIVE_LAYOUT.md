# Adaptive layout in Blazor

`BlazorGuiLayoutRenderer` is the first adapter manifestation of Core's renderer-neutral adaptive layout plan.

The host measures a usable logical viewport, constructs `GuiViewportMetrics`, optionally supplies intrinsic measurements (including text dimensions measured by the host), and calls `GuiLayoutPlanner.Create`. It then passes the same semantic `GuiNode` tree and resulting `GuiLayoutPlan` to `BlazorGuiLayoutRenderer.Render`.

The adapter:
- verifies that every plan node matches the corresponding semantic node identity and child count/order;
- preserves the original semantic IDs, text, resources, controls, properties, and child order;
- emits a positioned root container and absolutely positioned descendants using the planner's logical rectangles as CSS-pixel geometry;
- converts nested plan coordinates to parent-local CSS offsets;
- maps `Visible`, `Scroll`, and `Clip` to CSS overflow behavior; and
- rejects `Collapse` because the adapter cannot infer which content is non-essential; and
- offers a host-surface overload so semantic `Viewport` nodes continue to delegate to the host-owned Visualize/canvas surface inside the planned geometry.

The host remains responsible for measuring the usable viewport (including safe-area/system-chrome deductions), observing resize, re-running the planner, and deciding when to publish a refreshed render tree. Core does not measure fonts or select device breakpoints.

## Observatory instrument

The Pages showcase includes an [interactive adaptive-layout instrument](../../site/adaptive-layout-lab.html). It visualizes a deliberately limited equal-size child wrapping scenario in browser JavaScript so visitors can inspect viewport changes, track formation, logical rectangles, and overflow reporting.

The instrument is a teaching model, not execution of the .NET Core planner. It does not prove that the browser host observes its own viewport, measures text, invokes `GuiLayoutPlanner.Create`, or refreshes an application render tree. The implementation evidence remains the Core and Blazor source plus their tests. The exhibit explicitly identifies this boundary and links to those sources.

This is a first manifestation slice, not complete responsive parity. It does not implement native text measurement, typographic line breaking, accessibility-driven reordering, animation, WPF layout, SVG adaptive widgets, or physical-device acceptance. The adapter tests prove render-tree attributes and coordinate mapping; browser/device verification remains separate evidence.
