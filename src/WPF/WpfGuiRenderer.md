<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# WpfGuiRenderer

**User moniker:** Trent Best  
**Purpose:** Adapt the renderer-neutral `GuiNode` tree into native Windows Presentation Foundation controls.

## Contract

`WpfGuiRenderer.Render(GuiNode)` validates the complete tree before creating controls. The `Action<string>` overload wires button activation commands; `RenderWithValueDispatcher` wires typed value-control changes; and the three-argument `Render` overload wires both channels in one recursive pass.

- A null root (or null dispatcher for the overload) throws `ArgumentNullException`.
- Node IDs must be unique within the rendered tree; duplicates throw `ArgumentException`.
- Tree depth is limited to 256 edges from the root; excessive depth throws `InvalidOperationException`.
- Known kinds map to native WPF controls: Button, Text, Column, Panel, Warning, and Image. Unknown kinds fall back to a simple bordered vertical content panel.
- Children are rendered in source order. Buttons with children receive a vertical content panel containing their label and rendered children.
- Node identity is preserved through `WpfGuiIdentity`; a legal WPF `Name` is also assigned where possible.
- Invalid or unsupported image sources degrade to visible placeholder text for the handled URI, decoding, and WPF image exceptions.
- The renderer is an adapter, not an application host: it does not create a window, start a dispatcher, persist state, or define domain authorization.

## Command and trust boundary

The command-dispatch overload forwards a nonblank `onClickCommand` property from a Button to the host callback. Value controls (`TextInput`, `Select`, and `Toggle`) forward their declared change-command ID and changed value through the value dispatcher. The combined overload accepts both callbacks and recursively routes each control through its matching channel. These callbacks are integration boundaries, **not** authorization systems. Hosts must map command IDs through explicit allow-lists, validate values, and perform authorization at the point of action. Do not treat arbitrary manifest properties as trusted commands.

## UML class card

See [WpfGuiRenderer UML and use cases](../../docs/uml/WpfGuiRendererUML.md), alongside the [compiler-derived relationship diagram](../../docs/uml/source-files/WPF/TheSingularityWorkshop-GUI-WPF-WpfGuiRenderer-09d386773a.svg).

## Practical use case

A Windows host obtains a `GuiNode` tree from its application layer, calls `Render`, and places the returned `FrameworkElement` inside a window or panel. For a mixed authoring surface, use `Render(node, commandDispatcher, controlDispatcher)` so buttons and editable controls share one tree while retaining separate host dispatch channels. Resolve every command ID against host-owned policy and validate every value before mutating domain state. The same semantic tree remains independent of WPF until this adapter boundary.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
