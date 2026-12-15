<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# WpfGuiLayoutRenderer

## Purpose

`WpfGuiLayoutRenderer` is the WPF manifestation of the Core layout plan. It keeps the planning algorithm and semantic intent in GUI.Core while translating the resulting rectangles into native WPF controls.

## Contract

- Input is an immutable `GuiNode` tree and a `GuiLayoutPlan` produced for that tree.
- The renderer validates node identity and child counts/order before constructing controls.
- Nested plan rectangles are mapped to parent-local Canvas coordinates.
- The renderer preserves the existing WPF command/value dispatch boundary.
- Visible, clipped, and scrollable overflow are manifested explicitly; collapse is rejected.

## Evidence

The Windows test suite covers planned geometry, node identity, child ordering, scroll and clip behavior, collapse rejection, plan/tree mismatch, and preservation of host-owned Button activation plus typed TextInput value dispatch through the layout renderer. See [the API contract](../../docs/api/WPF/WpfGuiLayoutRenderer.md) and [the tests](../../tests/WPF.Tests/WpfGuiLayoutRendererTests.cs).

## Deliberate limits

The host supplies viewport and intrinsic measurements and reruns the planner when the available area changes. This adapter does not observe window resizing, measure text, infer typographic line breaks or device breakpoints, deduct outer safe areas, or claim cross-adapter parity.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
