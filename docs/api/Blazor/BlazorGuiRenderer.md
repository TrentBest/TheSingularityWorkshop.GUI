<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# BlazorGuiRenderer and adaptive layout manifestation

**Purpose.** The Blazor adapter turns Core `GuiNode` trees into Blazor render fragments. The base renderer handles semantic node manifestation and explicit host dispatch; `BlazorGuiLayoutRenderer` applies a renderer-neutral Core layout plan to the same semantic tree. Neither class is a complete application host, state store, or navigation system.

## UML class card

![BlazorGuiRenderer UML relationship diagram](../../uml/source-files/Blazor/TheSingularityWorkshop-Workshop-Gui-BlazorGuiRenderer-43313af0a7.svg)

See the [focused UML and use cases](../../uml/BlazorGuiRendererUML.md).

## Base renderer contract

- `Render(GuiNode node)` rejects a null root, validates the tree, and returns a fragment that renders the tree when Blazor executes it.
- Validation uses an explicit stack, rejects duplicate node IDs using ordinal comparison, and rejects trees deeper than 256 levels before rendering.
- The renderer writes each node's ID from `GuiNode.Id`. A property named `id` is ignored case-insensitively so a property cannot override node identity.
- A nonblank `Source` becomes `src`; properties are added as attributes; non-null text becomes content; children are rendered in order.
- Current tag mapping: `Panel` → `div`, `Button` → `button`, `Image` → `img`, `Text` → `span`, `Warning` → `aside`, and unknown kinds → `div`.
- Typed TextInput, Select, and Toggle controls render native HTML controls and dispatch stable command IDs plus values only when a host dispatcher is supplied.
- `RenderWithHostedSurface` delegates semantic `Viewport` content to a host-supplied fragment; it does not create or own a scene.
- Render-tree sequence numbers are fixed source positions rather than iteration indexes, so changing optional text, properties, or children does not shift later sequence positions.

## Adaptive layout contract

`BlazorGuiLayoutRenderer.Render(GuiNode root, GuiLayoutPlan plan)` and its hosted-surface overload:

1. Require non-null semantic root and plan.
2. Validate the complete plan tree against the semantic tree by node ID, child count, and source-child order.
3. Preserve semantic identity, text, source, controls, properties, and child order in a projected tree.
4. Apply planner rectangles as CSS-pixel geometry: root container is positioned relative; descendants are absolutely positioned using offsets relative to their immediate parent's plan bounds.
5. Map `Visible` to CSS `overflow:visible`, `Scroll` to `overflow:auto`, and `Clip` to `overflow:hidden`.
6. Reject `Collapse` with `NotSupportedException`; the adapter has no contract identifying which semantic content is non-essential.
7. When the hosted-surface overload is used, preserve the host's viewport renderer inside the planned viewport element.

The planner's logical units are interpreted as CSS pixels by this adapter. The host is responsible for ensuring that viewport and intrinsic measurements use the same logical unit.

## Host responsibilities and explicit limits

The host must size the containing region, account for safe-area/system-chrome deductions outside the component, and supply intrinsic sizes when required. When using `BlazorGuiLayoutRenderer` directly, the host also supplies updated viewport metrics, reruns `GuiLayoutPlanner.Create`, and publishes the refreshed fragment/tree. When using `GuiAdaptiveLayoutView`, the component observes its own browser content box with the packaged ResizeObserver module, reruns the planner, and refreshes the render tree. The renderer alone does not observe resize; neither path measures text, calculates typographic line breaks, or chooses device breakpoints. A component-level implementation and render-tree tests are not a substitute for real consuming-host/browser acceptance.

The renderer is not an HTML sanitizer or browser security policy. The application remains responsible for deciding which properties, URL schemes, sources, and content may enter the model. Command identifiers are declarations, not permissions; the host owns allow-listing, validation, authorization, and domain changes.

## Failure boundaries

| Condition | Behavior |
|---|---|
| Null root or plan | `ArgumentNullException` |
| Duplicate ID in rendered tree | `ArgumentException` |
| Depth greater than 256 | `InvalidOperationException` |
| Plan node ID mismatch | `ArgumentException` |
| Plan child count/order mismatch | `ArgumentException` |
| `Collapse` overflow policy | `NotSupportedException` |
| Unrecognized node kind | Rendered as a `div` |

## Verification

See [Blazor renderer tests](../../../tests/Blazor.Tests/BlazorGuiRendererTests.cs), [Blazor conformance tests](../../../tests/Blazor.Tests/BlazorGuiRendererConformanceTests.cs), [adaptive layout renderer tests](../../../tests/Blazor.Tests/BlazorGuiLayoutRendererTests.cs), [adaptive layout source](../../../src/Blazor/BlazorGuiLayoutRenderer.cs), [adaptive layout guide](../../../src/Blazor/ADAPTIVE_LAYOUT.md), and the [package workflow](../../../.github/workflows/package.yml).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
