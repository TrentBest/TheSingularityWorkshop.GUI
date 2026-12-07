![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# GUI Model Contract

This document describes the current neutral GUI representation and the direction in which it is expected to evolve.

## Current node contract

GuiNode currently contains:

| Concept | Representation |
| --- | --- |
| Kind | string |
| Identity | string |
| Text | optional string |
| Source | optional string |
| Control | optional typed `GuiControlDefinition` (`TextInput`, `Select`, or `Toggle`) |
| Properties | read-only string-to-string map |
| Children | ordered recursive list |

GuiBuilder is a fluent construction API over that model. `WithControl(...)` attaches the typed value-control definition; `GuiBuilders.TextInput`, `GuiBuilders.Select`, and `GuiBuilders.Toggle` are convenience factories.

## Invariants

1. A node must have a non-empty kind.
2. A node must have a non-empty identity.
3. Child order is significant.
4. A built node is a snapshot.
5. Core properties are copied when the node is constructed.
6. Core does not execute platform callbacks.
7. Core does not own a rendering lifecycle.

## What neutral means

Neutral does not mean the lowest common denominator of HTML and WPF.

It means the model represents intent rather than implementation.

For example:

- kind = Button is intent.
- onclick = JavaScript callback is implementation.
- role = primary-action can be intent if its meaning is defined by the contract.
- display:flex is implementation.
- position = 50,50 can be intent when expressed through a documented coordinate contract.

This distinction is critical. If a Core property is merely a disguised HTML attribute, the architecture has already leaked.

## Typed value controls

`GuiNode.Control` carries a typed, immutable definition for the first three value controls:

| Definition | Semantic value | Stable host command payload |
| --- | --- | --- |
| `TextInputDefinition` | Current text, placeholder, read-only state, optional validation message | New text |
| `SelectDefinition` | Ordered options with unique stable IDs, selected option ID, read-only state, optional validation message | Selected option ID |
| `ToggleDefinition` | Boolean state, read-only state, optional validation message | `true` or `false` |

The command ID is a stable declaration, not executable code. Core stores no delegates and applies no domain changes. A renderer only dispatches a changed value when the host supplies a dispatcher; without one, the control is rendered non-mutating. The host must allow-list the command, validate the value, authorize the caller, and update the authoritative domain model. Select options are snapshotted and their IDs must be unique; the selected ID must refer to an available option. Value-control nodes are leaves and cannot contain child nodes.

Blazor and WPF render interactive controls when a dispatcher is supplied. SVG renders a static, accessible visual preview only; it does not pretend that an SVG image is an interactive form or own an event lifecycle. The same typed value and validation metadata remain observable to all adapters.

## Semantic document badges

`BadgeDefinition` and `BadgeSet` extend the neutral model beyond widgets into reusable document presentation:

- Each badge has a stable ID, a semantic `BadgeRole`, a concise fallback label, accessible alternative text, an explicit asset reference, and an optional description and destination.
- Asset and destination references are typed as either repository-relative paths or absolute HTTPS URIs. Ambiguous positional image/path strings are not accepted.
- `BadgeSet` is immutable and preserves declaration order. Duplicate badge IDs are rejected.
- Roles distinguish classification (for example, an LOD badge) from artifact identity (for example, a sourcebook cover). GUI does not own SURPS categories, LOD policy, or book descriptor schemas.

`GUI.Markdown` serializes the same composition to a Markdown fragment. The caller supplies a `MarkdownDocumentTarget`, so every repository-relative asset and destination is resolved from the target document's directory. The adapter can receive a repository path inventory and reports missing assets with diagnostics and a text fallback. It performs no filesystem access, descriptor parsing, publication, or deployment.

The SURPS Dungeons and Underground descriptor is the first acceptance fixture. The same composition contract is also tested against a Markdown file several directories below the repository root, so README-relative assumptions cannot pass unnoticed.

## Planned contract growth

The model should evolve deliberately toward explicit concepts rather than adding arbitrary string properties forever.

Candidate future concepts include:

- typed layout constraints;
- semantic interaction declarations;
- accessibility intent;
- resource references;
- data/state bindings;
- visibility and enabled state;
- measurement and sizing intent;
- capability negotiation;
- animation intent;
- localization;
- deterministic serialization.

Each candidate should first acquire a platform-neutral meaning and tests before entering Core.

## Serialization

Serialization is a future capability, not an implicit requirement of the current GuiNode API.

When introduced, serialized GUI trees should preserve semantic intent and stable identities without serializing platform objects or delegates.

## Structured diagrams and data cards

`DataCard` is the first explicit, platform-neutral structured-diagram primitive. It provides stable identity, semantic kind, primary and optional secondary header text, an initial expansion preference, and ordered child cards. Its child sequence is snapshotted at construction, like `GuiNode`.

`DataCard` deliberately does not own source-code ASTs, access-control policy, edit commands, current expansion state, or renderer elements. For C# source, a real AST/syntax model belongs to the code/creation domain. A code-domain projection should present ordered `using` directive cards, then a true namespace containment hierarchy whose contents include class, struct, and other type declarations. Member groups are ordered Public, Protected, Private; public groups and declarations are expanded by default, while the Usings section and protected/private groups are collapsed. Expanding a property reveals accessor and initializer details. Accepted visibility edits regenerate the card projection so the member moves groups without losing identity.

A collapsed section/group may show a derived count such as `Collapsed (4)`. In edit mode, an explicit add-to-region action may target that collapsed region without forcing expansion first; an empty region should not offer a pointless disclosure control. View/inspect modes must not expose mutation affordances. Counts are derived from the current projected children, not independently mutable state. The Core `DataCard` contract now exposes `GetCollapsedSummary(isExpanded)`, which returns a direct-child count such as `Collapsed (4)` only when the presentation is collapsed and the card has children. It also exposes `CanRequestChildInsertion` as a capability hint for an add affordance, including on an empty region. This hint is not authorization: the domain command handler must validate each requested edit. The Core contract does not itself render controls or know whether the user is in view, inspect, or edit mode; adapters must gate mutation affordances on the active mode and domain capabilities.

Exact C# modifiers such as `internal`, `protected internal`, and `private protected` must remain represented even where the display policy groups them. The code/creation domain owns the authoritative definition; the editor/command handler validates and applies edits; SVG/WPF/Blazor adapters manifest the model. Semantic add/edit actions and explicit header/body presentation regions remain follow-up work rather than being disguised as arbitrary string properties. See [UML-Inspired Data Cards](DATA_CARDS_AND_UML.md) for the intended boundary and acceptance criteria.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI" aria-label="Visit The Singularity Workshop GUI repository">
    <img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" />
  </a><br />
  <strong>The Singularity Workshop · GUI</strong><br />
  <em>Making software meaning visible to people.</em><br />
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI">Repository</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/START_HERE.md">Explore GUI</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/GALLERY.md">Visual Gallery</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues">Issues and ideas</a>
</p>
