<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# BlazorGuiRenderer — source companion

**Purpose:** map the implementation file to its human-authored contract and UML/use-case documentation.

- **Implementation:** [BlazorGuiRenderer.cs](BlazorGuiRenderer.cs)
- **Adaptive layout implementation:** [BlazorGuiLayoutRenderer.cs](BlazorGuiLayoutRenderer.cs)
- **Adaptive layout contract:** [ADAPTIVE_LAYOUT.md](ADAPTIVE_LAYOUT.md)
- **API contract:** [BlazorGuiRenderer contract](../../docs/api/Blazor/BlazorGuiRenderer.md)
- **UML and use cases:** [BlazorGuiRendererUML.md](../../docs/uml/BlazorGuiRendererUML.md)
- **Tests:** [BlazorGuiRendererTests.cs](../../tests/Blazor.Tests/BlazorGuiRendererTests.cs), [BlazorGuiRendererConformanceTests.cs](../../tests/Blazor.Tests/BlazorGuiRendererConformanceTests.cs), and [BlazorGuiLayoutRendererTests.cs](../../tests/Blazor.Tests/BlazorGuiLayoutRendererTests.cs)

The base adapter converts a Core `GuiNode` tree into a Blazor `RenderFragment`. Its implemented guarantees include null-root validation, unique IDs, a 256-level depth ceiling, ordered child rendering, typed control dispatch through explicit host callbacks, and optional host-owned `Viewport` delegation.

The adaptive-layout companion consumes a matching Core `GuiLayoutPlan`, validates node identity and child order, and maps logical rectangles to CSS-pixel geometry. It does not own browser measurement, resize observation, intrinsic text measurement, planner reruns, or host refresh lifecycle. See the adaptive layout contract for the exact boundary.

Neither renderer is a complete application host or a sanitizer for arbitrary model input.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
