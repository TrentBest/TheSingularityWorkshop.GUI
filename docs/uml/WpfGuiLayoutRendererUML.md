<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# WpfGuiLayoutRenderer — UML class card

## Focused class diagram

![WpfGuiLayoutRenderer class diagram](../assets/uml/classes/WPF/WpfGuiLayoutRenderer.svg)

The target class consumes a semantic `GuiNode` tree and its matching `GuiLayoutPlan`. It delegates the construction of each shallow native control to `WpfGuiRenderer`, places controls in nested WPF `Canvas` surfaces, and wraps scroll-policy content in `ScrollViewer`. Optional command and value callbacks remain host-owned.

```mermaid
classDiagram
    direction TB
    class WpfGuiLayoutRenderer {
      <<static>>
      +Render(GuiNode, GuiLayoutPlan) FrameworkElement
      +Render(GuiNode, GuiLayoutPlan, Action~string~) FrameworkElement
      +RenderWithValueDispatcher(GuiNode, GuiLayoutPlan, Action~string,string~) FrameworkElement
      -ValidateTreeAndPlan(GuiNode, GuiLayoutPlanNode)
      -BuildNode(GuiNode, GuiLayoutPlanNode)
    }
    class GuiNode {
      +Id
      +Kind
      +Properties
      +Control
      +Layout
      +Children
    }
    class GuiLayoutPlan {
      +ViewportId
      +ObserverId
      +Root
    }
    class WpfGuiRenderer {
      <<static>>
      +Render(GuiNode) FrameworkElement
    }
    class Canvas
    class ScrollViewer
    WpfGuiLayoutRenderer --> GuiNode : consumes
    WpfGuiLayoutRenderer --> GuiLayoutPlan : applies
    WpfGuiLayoutRenderer --> WpfGuiRenderer : delegates control creation
    WpfGuiLayoutRenderer --> Canvas : positions native controls
    WpfGuiLayoutRenderer --> ScrollViewer : maps Scroll overflow
```

## Use cases

1. **Manifest a planned screen:** create a `GuiLayoutPlan` from the semantic tree and host-measured viewport metrics, then call `WpfGuiLayoutRenderer.Render(root, plan)`.
2. **Preserve host command authority:** use the command and/or value-dispatch overloads; the renderer forwards stable command IDs and new values but does not authorize them.
3. **Handle intentional overflow:** choose `Visible`, `Clip`, or `Scroll` in semantic intent. The adapter maps each policy explicitly and rejects `Collapse`.
4. **Reject stale or mismatched plans:** a plan with a different node identity or child count/order is rejected before WPF control construction.

## Responsibility boundary

Core owns semantic layout intent and deterministic rectangle planning. GUI.WPF owns the native manifestation. The host measures usable viewport dimensions, supplies intrinsic sizes, reruns planning when the usable area changes, and owns command authorization, focus policy, and application state.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
