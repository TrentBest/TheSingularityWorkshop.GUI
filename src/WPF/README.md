<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# GUI WPF

The WPF project provides Windows-native manifestation and builder support for the shared GUI model.

**Package:** `TheSingularityWorkshop.GUI.WPF`  
**Project target:** `.NET 10.0-windows`  
**Package version in project:** `0.1.0`

See the [GUI.WPF Guide](../../docs/WPF_GUIDE.md), [WpfGuiRenderer contract](WpfGuiRenderer.md), and [WpfGuiLayoutRenderer contract](WpfGuiLayoutRenderer.md) for the current semantic boundary and verification scope.

## What it is

- A Windows Presentation Foundation adapter.
- A consumer of `TheSingularityWorkshop.GUI.Core` and its platform-neutral `GuiNode` model.
- An initial renderer with Windows-targeted tests for the behavior currently implemented.

## Current manifestation scope

The `WpfGuiRenderer` currently supports:

- Recursive rendering of Button, Text, Column, Row, Panel, Warning, and Image kinds; unknown kinds fall back to a bordered vertical content panel.
- Semantic node identity, child order, and a maximum tree depth of 256 edges; duplicate IDs are rejected.
- Platform-specific layout, color, typography, alignment, dimensions, and spacing properties as described in the WPF guide.
- Button activation through a host-supplied `Action<string>` command dispatcher.
- Typed `TextInput`, `Select`, and `Toggle` controls through a host-supplied value dispatcher.
- A combined `Render(node, commandDispatcher, controlDispatcher)` overload that routes button activation and value changes from one semantic tree.
- `WpfGuiLayoutRenderer` applies a matching Core `GuiLayoutPlan` as nested native Canvas geometry, preserving node identity and child order.
- `WpfGuiAdaptiveLayoutView` is an optional `ContentControl` host that observes `Loaded` and `SizeChanged`, measures its own positive `ActualWidth` / `ActualHeight` in WPF device-independent units, reruns the Core planner, and replaces its manifested content with the new plan.
- The adaptive host accepts caller-supplied intrinsic-size measurements and optional command/value dispatchers; it does not measure text or authorize domain operations.
- Adaptive layout maps `Visible` and `Clip` to Canvas behavior, maps `Scroll` to a native `ScrollViewer`, and rejects `Collapse` until non-essential-content semantics exist.
- Planned rendering overloads preserve the same host-owned command/value dispatch boundaries as `WpfGuiRenderer`.
- Automation name/help-text metadata for typed controls where supplied by the model.

Without a dispatcher, typed value controls are deliberately non-mutating: text input is read-only and selection/toggle controls are disabled. WPF's native TextBox has no built-in placeholder-text property, so the current adapter exposes the placeholder through Tag/ToolTip metadata; a theme-specific visible watermark remains future work. Validation text is exposed through automation help text/ToolTip metadata, not a complete validation framework.

The WPF adapter is not a cross-platform renderer and does not own application windows, domain state, command authorization, persistence, or execution lifecycle. `WpfGuiLayoutRenderer` remains a plan-manifestation component; `WpfGuiAdaptiveLayoutView` is the optional host that observes its own `Loaded` / `SizeChanged` lifecycle and replans for positive host dimensions. A collapsed or zero-sized host produces no new plan until a positive size is available. Intrinsic sizes remain caller-supplied; the host does not measure text, calculate safe-area deductions, or choose device breakpoints. Broader accessibility, focus/keyboard, resource lifecycle, and cross-adapter parity remain separate verification work.

## Host theme resources

`WpfGuiRenderer` accepts `resource:ResourceKey` values for the `background` and `foreground` properties. It applies WPF dynamic resource references instead of converting them to fixed brushes. The host can therefore supply theme resources and update them without moving theme ownership into GUI.Core. Literal brush values such as `#FF336699` remain supported. Resource keys must be provided by the host application; missing keys are a host configuration issue, not silently replaced with a library-owned theme.

Example semantic node:

```csharp
var status = GuiBuilder.Create("Panel", "status-panel")
    .Property("background", "resource:PanelBackgroundColor")
    .Child("Text", "status-title", text => text
        .Text("SYSTEM STATUS")
        .Property("foreground", "resource:AccentColor"))
    .Build();

var view = WpfGuiRenderer.Render(status);
```

## Build and test

Build with the .NET 10 SDK on Windows:

```powershell
dotnet build src/WPF/TheSingularityWorkshop.GUI.WPF.csproj --configuration Release
dotnet test tests/WPF.Tests/TheSingularityWorkshop.GUI.WPF.Tests.csproj --configuration Release
```

Run the WPF tests on Windows, as in the `test-wpf` workflow job. A successful cross-target build on Linux is not a substitute for running the Windows test suite.

## Package status

The project currently declares package version `0.1.0`. The next release candidate must reconcile this with the public NuGet version before packaging. WPF is in scope for the planned GUI package-family release. Its package is Windows-specific (`net10.0-windows`) and is built/tested on Windows; Linux CI may cross-target it for package production.

This README is configured as the WPF package README. The release workflow must verify that the resulting `.nupkg` contains it and declares the repository's MIT license. Treat archive inspection and Windows test results as release evidence, not assumptions.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
