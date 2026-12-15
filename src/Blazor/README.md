<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# TheSingularityWorkshop.GUI.Blazor

A Blazor manifestation adapter for the renderer-neutral GUI model.

**Package:** `TheSingularityWorkshop.GUI.Blazor`  
**Project target:** `.NET 10.0`  
**Package version in project:** `0.1.0`

## Implemented manifestation paths

- `BlazorGuiRenderer.Render(GuiNode)` creates a recursive Blazor `RenderFragment`.
- `Render(GuiNode, Action<string>)` additionally dispatches declared Button activation commands to a host callback.
- `RenderWithValueDispatcher(GuiNode, Action<string, string?>)` dispatches typed TextInput, Select, and Toggle changes as stable command ID plus string value.
- The event-receiver overload of `RenderWithValueDispatcher` lets a host component participate in Blazor's event lifecycle and re-render after handling a change.
- `RenderWithHostedSurface` delegates a semantic `Viewport` node to a host-supplied render fragment. The host may provide Visualize, canvas, or another presentation surface without transferring scene ownership to GUI.
- `BlazorGuiLayoutRenderer.Render(GuiNode, GuiLayoutPlan)` manifests a Core layout plan as CSS-pixel geometry. Its overload with a hosted-surface renderer preserves host-owned `Viewport` content inside the planned tree.\n- `GuiAdaptiveLayoutView` measures its own browser content box with ResizeObserver, replans on usable size changes, refreshes the render tree, and releases its observer during async disposal.

## Adaptive layout manifestation

Core's `GuiLayoutPlanner.Create` consumes the semantic tree, a host-measured `GuiViewportMetrics` snapshot, and optional adapter-supplied `GuiIntrinsicSize` values. The resulting immutable `GuiLayoutPlan` contains logical rectangles and overflow intent; the Blazor adapter validates that the plan still matches the source tree before applying it.

```csharp
var viewport = new GuiViewportMetrics("main", "primary-observer", width: 1280, height: 720);
var measurements = new Dictionary<string, GuiIntrinsicSize>
{
    ["title"] = new GuiIntrinsicSize(360, 48)
};
var plan = GuiLayoutPlanner.Create(tree, viewport, measurements);
var fragment = BlazorGuiLayoutRenderer.Render(tree, plan);
```

The example uses illustrative host measurements. In a real application, the host measures the usable logical viewport and intrinsic content, then reruns the planner when those measurements change.

The adapter:
- verifies node identity and child count/order against the plan;
- preserves semantic IDs, text, resources, controls, properties, and child order;
- emits a positioned root and absolutely positioned descendants using parent-local offsets;
- maps `Visible`, `Scroll`, and `Clip` to CSS overflow behavior; and
- rejects `Collapse` because the adapter cannot infer which content is non-essential.

**The host lifecycle is now available through `GuiAdaptiveLayoutView`.** It observes the component's CSS-pixel content box with a packaged ResizeObserver module, ignores hidden/zero-sized measurements, reruns the Core planner when usable dimensions change, refreshes the render tree, and disconnects on disposal. The host still supplies intrinsic text measurements and owns safe-area deductions, semantic state, command authorization, and hosted scene surfaces. See [adaptive layout details](ADAPTIVE_LAYOUT.md).

## Known node mapping

The recursive renderer maps these kinds to HTML elements:

| GUI kind | HTML manifestation |
|---|---|
| `Panel` | `div` |
| `Button` | `button` |
| `Image` | `img` |
| `Text` | `span` |
| `Warning` | `aside` |
| `Progress` | `progress` |
| `Viewport` | Host-owned content inside an accessible `section`, only when a hosted-surface renderer is supplied |
| Other kinds | `div` fallback |

Typed value controls render as HTML text input, select, and checkbox elements. Their value changes are dispatched only when the host supplies a value dispatcher. Without one, text input is read-only and selection/toggle controls are disabled. Button activation and value changes are separate overload paths; this renderer does not currently provide one combined overload for both dispatch channels.

## Minimal examples

### Static semantic tree

```csharp
using TheSingularityWorkshop.Workshop.Gui;

var tree = GuiBuilder.Create("Panel", "settings")
    .Child("Button", "save", button => button.Text("Save"))
    .Build();

var fragment = BlazorGuiRenderer.Render(tree);
// Render the fragment from a Blazor component/host.
```

### Typed control with host dispatch

```csharp
var name = GuiBuilders.TextInput(
    "pilot-name",
    new TextInputDefinition("Pilot", "bot.name.changed", "Enter a name"))
    .Text("Pilot name")
    .Build();

var fragment = BlazorGuiRenderer.RenderWithValueDispatcher(
    name,
    (commandId, value) =>
    {
        // Host-owned allow-list, validation, authorization, and state update.
    });
```

### Host-owned viewport

```csharp
var viewport = GuiBuilders.Viewport("scene", "3D scene preview").Build();

var fragment = BlazorGuiRenderer.RenderWithHostedSurface(
    viewport,
    node => RenderSceneOwnedByTheHost(node));
```

## Boundaries and limits

- The renderer is an adapter, not an application host. It does not own domain state, execution lifecycle, command authorization, persistence, or scene rendering.
- Node identity is emitted as HTML `id`; a property named `id` is ignored. The reserved `onClickCommand` property is not emitted as an ordinary attribute.
- Other node properties are forwarded as render attributes by this compatibility implementation. That is not a portable property contract: SVG and WPF map their own recognized properties.
- Duplicate IDs within a rendered tree and trees deeper than 256 edges are rejected.
- A `Viewport` requires a host-supplied renderer; returning null is an error. GUI does not implement the scene or GPU backend.
- Typed-control command IDs are declarations, not permissions. Hosts must explicitly allow-list commands, validate values, authorize callers, and apply domain changes.
- `BlazorGuiLayoutRenderer` applies an existing plan; `GuiAdaptiveLayoutView` adds the Blazor host measurement, ResizeObserver, planner-rerun, and render-refresh lifecycle. Browser integration/device acceptance and cross-adapter parity remain outstanding.
- Broad cross-adapter parity remains unresolved.

## Documentation

- [Adaptive layout details](ADAPTIVE_LAYOUT.md)
- [Platform adapter guide](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/PLATFORM_ADAPTERS.md)
- [GUI model contract](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/GUI_MODEL.md)
- [Testing strategy](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/TESTING.md)
- [Release readiness checklist](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/RELEASE_READINESS.md)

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
