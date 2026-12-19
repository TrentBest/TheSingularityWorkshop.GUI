# Adaptive layout in Blazor

Blazor now has two explicit adaptive-layout surfaces:

- `BlazorGuiLayoutRenderer` manifests an already-created Core plan as positioned DOM elements.
- `GuiAdaptiveLayoutView` is the host component that measures its own content box, creates/recreates the Core plan, and refreshes the Blazor render tree when the measured size changes.

## Host lifecycle

Use `GuiAdaptiveLayoutView` when the browser container itself should drive layout:

```razor
<GuiAdaptiveLayoutView
    Root="semanticTree"
    ViewportId="main"
    ObserverId="primary"
    IntrinsicSizes="measuredContent" />
```

The component:

1. renders a measurable, full-size host element;
2. imports the adapter's packaged ResizeObserver module after the first interactive render;
3. observes the element's content box and ignores zero, invalid, or unchanged dimensions;
4. constructs `GuiViewportMetrics` from positive CSS-pixel dimensions;
5. calls `GuiLayoutPlanner.Create` with the current semantic tree and optional host-supplied intrinsic sizes;
6. manifests the plan with `BlazorGuiLayoutRenderer`; and
7. disconnects the observer and releases JS interop references when disposed.

A hidden or zero-sized container remains in the `awaiting-measurement` state. When it becomes measurable, ResizeObserver supplies the next positive dimensions and the component creates the first plan. Parameter changes re-run planning against the latest positive measurement. Measurements are deduplicated both in the browser bridge and the .NET component; each component instance owns its own observer and callback target.

The ResizeObserver module is packaged as a Blazor static web asset at `_content/TheSingularityWorkshop.GUI.Blazor/gui-layout-observer.js`; consumers do not need to copy a sample script into their own application.

## Measurement and ownership boundaries

The component measures the element's CSS-pixel content box. The surrounding application remains responsible for sizing the component's containing layout region and for any safe-area/system-chrome deductions outside the element. It does not yet perform intrinsic text measurement: supply `GuiIntrinsicSize` values when content-aware sizing is needed. It does not infer typographic line breaks or device breakpoints.

The host remains authoritative for semantic state, intrinsic measurements, command allow-listing and authorization, and any hosted scene surface. A supplied `HostedSurfaceRenderer` continues to delegate semantic `Viewport` nodes to the host. GUI does not own the scene, renderer, or GPU lifecycle.

## Plan manifestation

The adapter:
- verifies that every plan node matches the corresponding semantic node identity and child count/order;
- preserves the original semantic IDs, text, resources, controls, properties, and child order;
- emits a positioned root container and absolutely positioned descendants using the planner's logical rectangles as CSS-pixel geometry;
- converts nested plan coordinates to parent-local CSS offsets;
- maps `Visible`, `Scroll`, and `Clip` to CSS overflow behavior;
- rejects `Collapse` because the adapter cannot infer which content is non-essential; and
- offers a host-surface overload so semantic `Viewport` nodes continue to delegate to the host-owned Visualize/canvas surface inside the planned geometry.

## Observatory instrument

The Pages showcase includes an [interactive adaptive-layout instrument](../../site/adaptive-layout-lab.html). It visualizes a deliberately limited equal-size child wrapping scenario in browser JavaScript so visitors can inspect viewport changes, track formation, logical rectangles, and overflow reporting.

The instrument is a teaching model, not execution of the .NET Core planner. It does not prove the browser host's ResizeObserver lifecycle or text measurement. The implementation evidence remains the Core and Blazor source plus their tests. The exhibit explicitly identifies this boundary and links to those sources.

This is a first responsive host slice, not complete adaptive parity. It does not implement native text measurement, typographic line breaking, accessibility-driven reordering, device breakpoints, WPF layout, SVG adaptive widgets, cross-adapter parity, or physical-device acceptance.


## Real-browser acceptance

The Bot Studio sample contains a loopback-only CI route at `/adaptive-layout-acceptance`. The Package GUI workflow starts the actual Blazor Server host and runs `tests/browser/adaptive-layout-acceptance.mjs` with pinned Playwright 1.57.0 and Chromium.

The browser scenario mounts the component in a hidden host, verifies the initial `awaiting-measurement` state, reveals it and observes the first CSS geometry, changes its width while hidden and verifies a fresh plan after reveal, resizes it while visible, then unmounts it and verifies the observer disconnect. This traverses the real browser ResizeObserver, JS interop, .NET planner, and rendered DOM rather than substituting a fake `IJSRuntime`.

The harness was added at candidate source head `ef0785cd7189f631e29fdfb2c35f3d3d2e80ace6`; Package GUI run [#49693499423](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49693499423) was queued at the time of this documentation update. **No browser pass is claimed until that exact-source run succeeds.** The route is loopback-only and is not part of the public Pages experience. Live WPF window resize acceptance remains separate and open.
