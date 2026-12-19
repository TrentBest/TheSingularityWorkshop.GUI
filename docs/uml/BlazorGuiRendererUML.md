<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Blazor GUI adapter — UML and use cases

**Purpose:** document the boundary that turns a renderer-neutral `GuiNode` tree into Blazor render instructions, including the first adaptive-layout manifestation.

## UML class diagram

![Compiler-derived class relationship diagram for BlazorGuiRenderer](source-files/Blazor/TheSingularityWorkshop-Workshop-Gui-BlazorGuiRenderer-43313af0a7.svg)

The base renderer consumes Core's `GuiNode`; its output type is Blazor's `RenderFragment`, and its implementation uses `RenderTreeBuilder`. `BlazorGuiLayoutRenderer` consumes the same semantic tree plus Core's immutable `GuiLayoutPlan`, validates their structural correspondence, and delegates final node manifestation to the base renderer. The linked diagram is compiler-derived structural evidence, not a runtime sequence diagram; the layout renderer may not yet be represented in the generated class card.

## Use cases

### Render a semantic tree in a Blazor component

1. Build a Core `GuiNode` tree.
2. Call `BlazorGuiRenderer.Render(node)` to obtain a `RenderFragment`.
3. Render the fragment from a Blazor component.
4. Let Blazor execute the fragment into its render tree.

**Expected result:** supported nodes are expressed as corresponding HTML elements, with identity, source, properties, text, and children applied according to the renderer contract.

### Manifest a deterministic adaptive layout plan

1. The host measures the usable viewport in logical layout units.
2. The host supplies optional intrinsic measurements for content whose dimensions depend on the platform.
3. Call `GuiLayoutPlanner.Create(root, metrics, intrinsicSizes)` to obtain an immutable plan.
4. Call `BlazorGuiLayoutRenderer.Render(root, plan)` and render the resulting fragment.
5. When viewport or measurements change, the host—not the renderer—must repeat the measurement, planning, and rendering sequence.

**Expected result:** the adapter validates that the plan corresponds to the semantic tree and emits positioned CSS geometry from the planner's rectangles. The adapter does not claim automatic resize response.

### Preserve a host-owned visualization viewport

1. Build a semantic `Viewport` node in Core.
2. Create a layout plan for the tree.
3. Call the hosted-surface overload of `BlazorGuiLayoutRenderer.Render`.
4. Return the host-owned Visualize/canvas fragment for the viewport node.

**Expected result:** the semantic viewport retains its planned geometry while the scene/surface remains owned by the host and its renderer integration.

### Reject malformed identity or excessive nesting

1. Supply a tree with repeated IDs or depth beyond 256.
2. Call `Render`.
3. Observe the validation exception before the fragment is returned.

**Expected result:** malformed trees are rejected before Blazor render-tree construction. The layout adapter also rejects a plan whose node identity, child count, or child order differs from the semantic tree.

## Explicit limits

- Neither renderer owns application state, routing, persistence, or host lifecycle.
- Unknown kinds currently fall back to `div`; this is not a guarantee of semantic equivalence.
- The layout adapter interprets logical plan units as CSS pixels; the host must use consistent logical units for viewport and intrinsic measurements.
- `GuiAdaptiveLayoutView` owns browser resize observation and planner reruns for its measured Blazor content box; direct `BlazorGuiLayoutRenderer` consumers must supply updated plans. The host still owns outer container sizing, safe-area deductions, and intrinsic text measurements. Typographic line breaking and device breakpoint selection are not implemented.
- The renderer does not define an allow-list for arbitrary properties or URL schemes. Treat model input as untrusted until the consuming application applies its policy.
- See the [authored API contract](../api/Blazor/BlazorGuiRenderer.md), [base implementation](../../src/Blazor/BlazorGuiRenderer.cs), [layout implementation](../../src/Blazor/BlazorGuiLayoutRenderer.cs), and [tests](../../tests/Blazor.Tests/BlazorGuiRendererTests.cs).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
