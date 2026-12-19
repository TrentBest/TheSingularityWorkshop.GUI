# GUI Architecture

![The engineering boundary](assets/gui-engineering-boundary.jpg)

*The semantic model is the protected boundary; native platform details remain in manifestations and adapters.*

## Purpose

The GUI repository owns the engineering boundary between GUI intent and platform manifestation.

A consuming application should be able to describe a user interface without choosing WPF, Blazor, Unity UI Toolkit, or another presentation technology at the point where the domain experience is authored.

The central question is not how to make a WPF button and a Blazor button look similar. It is:

> What is the smallest, stable representation of a GUI that can be interpreted correctly by multiple platforms?

## Layers

### 1. Core model

src/Core contains platform-neutral primitives.

The current model is a recursive, immutable semantic tree:

- a node has a kind and stable identity;
- a node may have text, a source, semantic properties, typed layout intent, and ordered children;
- builders construct trees recursively and snapshot mutable builder state;
- separate Core contracts describe semantic interaction requests and their sequence validation, accessible naming/description/role/focus intent, observer/scene snapshots, named coordinate spaces and spatial transforms, viewport metrics/capabilities, and categorical chart definitions;
- these contracts describe intent and constraints, not native controls, physical input translation, domain authorization, scene execution, or rendering.

The exact supported surface is documented in the [full domain coverage map](FULL_GUI_DOMAIN_COVERAGE.md); that map distinguishes implemented/tested behavior from partial evidence, specified concepts, proposals, and responsibilities owned elsewhere.

Core must not reference WPF, Blazor, HTML, CSS, JavaScript, XAML, Unity, or another presentation framework.

### 2. Platform adapters

Platform projects translate the neutral model into native constructs.

A platform adapter owns:

- native element creation;
- platform-specific layout;
- event wiring;
- accessibility APIs;
- rendering lifecycle;
- resource management;
- platform capability differences.

A platform adapter must not force platform-native concepts into Core merely because the target platform exposes them.

### 3. Domain builders

A consuming application may provide builders such as FsmForgeGuiBuilder or SpatialWorldGuiBuilder.

These builders express domain intent. They belong in the consuming repository because the GUI repository should not know what a Forge, workshop, laboratory, or AEC office means.

## Recursive construction

Recursion is the fundamental composition mechanism.

A builder can create a node and configure children, and each child can recursively create more children. This means a GUI can be assembled from small builders without requiring a monolithic page builder.

Conceptually:

Experience -> Panel -> Panel -> Button -> Text

The same structural intent can then be materialized by different adapters.

## Spatial semantics belong at the same boundary

Spatial concepts such as coordinate intent, views, viewports, cameras, transforms, and semantic interaction targets belong in Core only when their meaning can be stated independently of a rendering platform. Their concrete manifestation belongs to adapters.

The detailed spatial contract is maintained in [GUI Spatial Contracts](GUI_SPATIAL_CONTRACTS.md).

## Stable boundary

The following concepts belong in Core only when they have platform-independent semantics:

- identity and hierarchy;
- textual content and semantic properties;
- resource/source references;
- typed layout intent and renderer-neutral layout planning inputs;
- semantic interaction requests and sequence-validation contracts;
- accessible name/description/role, hidden-state, focusability, and tab-order intent;
- observer/scene identity, named coordinate spaces, spatial points/transforms, and viewport metrics/capabilities;
- typed chart definitions and other explicitly documented semantic extensions.

These are not a claim that every adapter supports every contract. State binding, advanced accessibility relationships and complete cross-platform focus orchestration, general GUI lifecycle orchestration, physical-device input translation, hit testing, authorization, and cross-adapter focus synchronization remain separate or open responsibilities. Consult the domain coverage map for the current evidence and limitations.

The following do not belong in Core:

- RenderFragment;
- DependencyObject;
- DOM nodes;
- XAML;
- CSS declarations;
- JavaScript callbacks;
- Unity-specific UI objects.

## Structured diagrams and data cards

The shared data-card/diagram representation belongs at the platform-neutral semantic boundary; code-specific definitions remain in the consuming code/creation domain. SVG, WPF, and Blazor are manifestations, not owners of the diagram contract. See [UML-Inspired Data Cards](DATA_CARDS_AND_UML.md) for the ownership boundary, expansion defaults, edit modes, and acceptance criteria.

## Design principle

Core should be boring.

The sophistication belongs in the contracts and in the adapters, not in a hidden dependency on one rendering technology.
