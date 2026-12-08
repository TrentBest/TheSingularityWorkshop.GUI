<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# GuiBuilder

**Author:** Trent Best

## Purpose

`GuiBuilder` is the fluent, platform-neutral builder for an immutable `GuiNode` tree. It expresses presentation structure and stable interaction intent without depending on WPF, Blazor, AnyApp, or a domain package.

## Composition and ownership

A builder instance has one containment location in a built semantic tree. Do not attach the same mutable child builder to multiple parents or add it more than once: `Build()` rejects repeated builder instances instead of silently producing a shared-node graph. Create a separate builder for each occurrence. This preserves the tree-shaped containment contract while still allowing an already-built immutable `GuiNode` to be copied into a parent through `Child(GuiNode)`.

Builder cycles are also rejected. Each `Build()` produces an immutable snapshot; later changes to the mutable builder do not change an earlier snapshot.

## Layout composition

Use semantic `Row` and `Column` nodes to describe horizontal and vertical composition. The WPF adapter renders `Row` as a horizontal `StackPanel`; the optional `orientation` property accepts WPF-compatible `Horizontal` or `Vertical` values when a host needs to override the default.

```csharp
var toolbar = GuiBuilder.Create("Row", "scene-toolbar")
    .Child("Button", "save", button => button.Text("Save"))
    .Child("Button", "cancel", button => button.Text("Cancel"))
    .Build();
```

Layout kinds describe structure only. Spacing, sizing, and theme properties remain renderer-adapter contracts; GUI.Core does not reference platform UI types.

## Presentation state

Use the string-valued `isEnabled` property to express whether a rendered control should appear and behave as enabled in the current view:

```csharp
var unavailable = GuiBuilder.Create("Button", "publish")
    .Text("Publish")
    .Property("isEnabled", "false")
    .Build();
```

The WPF renderer maps valid `true`/`false` values to the native control's enabled state. This is presentation state, not authorization: a host must still validate every requested operation at its execution boundary.

## Interaction contract

Use `WithOnClick(commandId)` to declare the command identity associated with activating a node:

```csharp
var button = GuiBuilders.Button("create-scene", "Create Scene")
    .WithOnClick("storybuilder.scene.create")
    .Build();
```

The builder records the identity as the `onClickCommand` string property. It does not execute the command, discover methods by reflection, or grant permission to perform the operation. The consuming host must explicitly map recognized command IDs to allowed operations.

The WPF adapter can bind the declaration through `WpfGuiRenderer.Render(node, commandDispatcher)`. Rendering without a dispatcher intentionally does not connect semantic command declarations to host operations.

## Typed value controls

Use `WithControl` or the matching `GuiBuilders` factory to attach an immutable, typed value-control definition to a node. The node kind must match the definition, and value-control nodes are leaves.

```csharp
var name = GuiBuilders.TextInput(
    "pilot-name",
    new TextInputDefinition(
        value: "Pilot",
        changeCommandId: "bot.name.changed",
        placeholder: "Enter a name",
        validationMessage: "Name is required"));

var mode = GuiBuilders.Select(
    "race-mode",
    new SelectDefinition(
        new[]
        {
            new GuiSelectOption("random", "Random"),
            new GuiSelectOption("fixed", "Fixed")
        },
        selectedOptionId: "random",
        changeCommandId: "bot.race.mode.changed"));

var enabled = GuiBuilders.Toggle(
    "bot-enabled",
    new ToggleDefinition(
        isChecked: true,
        changeCommandId: "bot.enabled.changed"));

var settings = GuiBuilders.Panel("bot-settings")
    .Child(name)
    .Child(mode)
    .Child(enabled)
    .Build();
```

The typed definitions preserve the current value, stable option IDs, read-only state, and optional validation text. Blazor and WPF can report changes through host-supplied value dispatchers; SVG renders an accessible static preview. A missing dispatcher leaves the interactive adapters non-mutating. The command ID is not a callback or permission: the host must allow-list it, validate the supplied value, authorize the caller, and update authoritative domain state.

`GuiBuilder.WithControl(...)` is also available when constructing a node directly. The `GuiBuilders.TextInput`, `GuiBuilders.Select`, and `GuiBuilders.Toggle` helpers are convenience factories over that same Core contract.

## Use cases

- Build reusable semantic GUI trees independent of platform.
- Declare a stable action identity that survives the renderer boundary.
- Let an application host decide which commands are recognized and authorized.
- Keep domain state and execution authority outside GUI.Core.

## UML

See [GuiBuilder UML](../../docs/uml/GuiBuilderUML.md) for the builder's role and use cases.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
