# GUI Gallery

The Singularity Workshop GUI explores a portable semantic description of interface intent, with platform-specific manifestations kept at explicit boundaries. This gallery is an index of demonstrable capabilities in this repository—not a claim that every planned rendering or interaction capability is complete.

## Interactive visualization proving ground

**The next major demonstration target:** an explorable scene that visitors can manipulate rather than merely watch. The ambition is to compete with the presentation quality of modern real-time character showcases while proving the Workshop's additional strength: inspectable interaction, stable identity, multiple observers, and visible state changes.

- [Interactive Visualization Showcase](docs/INTERACTIVE_VISUALIZATION_SHOWCASE.md) defines the engineering contract, evidence labels, and the plan to host Visualize's existing 3D Soldier Field scene.
- [Semantic Interaction Intents](docs/SEMANTIC_INTERACTION_INTENTS.md) documents the first typed, platform-neutral interaction lifecycle contract.
- [Semantic Observers and Views](docs/SEMANTIC_OBSERVERS.md) defines independent observer state, host-measured viewport dimensions, derived aspect ratios, and explicit supported/unsupported/unknown capability reports.
- [Blazor Viewport Pointer Adapter](docs/BLAZOR_VIEWPORT_POINTER_ADAPTER.md) documents the implemented browser-pointer-to-semantic-intent adapter and its tested lifecycle.
- [Soldier Field Blazor Observer Adapter](docs/SOLDIER_FIELD_OBSERVER_ADAPTER.md) documents the first typed consumer bridge from GUI observer/viewport state to Visualize's same-origin v1 observer API.
- [Soldier Field Host sample](samples/SoldierFieldHost/README.md) is the dedicated DOM-owning Blazor host: it embeds the existing runner, observes its canvas size, owns pointer capture/release, and records GUI semantic pointer lifecycle intents in viewport-local coordinates.
- [GUI issue #94](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/94) tracks the GUI proving ground.
- [Visualize issue #52](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/52) tracks the renderer-owned observer API required for host-controlled camera integration.
- GUI owns semantic interaction and hosted viewports; Visualize owns general scene representation, camera application, and rendering backends. The GUI.Blazor consumer bridge maps supported observer state and gates capabilities on renderer readiness. The dedicated host mounts the same-origin runner, measures its viewport, captures browser pointers, records viewport-local semantic intents, and maps left-drag orbit, right/middle-drag pan, and wheel dolly into Visualize observer snapshots around an explicit world-space pivot. Camera transform math and the host input path have automated coverage; real browser/device acceptance remains outstanding. Scene hit testing and pointer-to-world projection remain unsupported.

## Weekend invitation

[It's the weekend. What are you building?](docs/articles/weekend-what-are-you-building.md) — a short invitation accompanied by a living SVG. The SVG is an authored illustration; the [GUI.SVG adapter](docs/SVG_GUIDE.md) shows how to manifest semantic GUI trees as SVG documents.

## 01 — Semantic model to SVG

**What it demonstrates:** a semantic GUI model can be represented independently of a native widget tree, then manifested as SVG.

- Start with the [repository README](README.md) for the semantic-model boundary and a minimal builder example.
- Inspect the [generated SVG adapter feature gallery](docs/assets/svg-adapter-gallery.svg), which is produced from the runnable sample and checked against the renderer output in CI.
- SVG is an artifact/manifestation path; it should not be described as a full browser interaction host unless an implementation and test prove that behavior.

## 02 — Core builders

**What it demonstrates:** compose a GUI model from named semantic nodes such as columns, text, buttons, panels, and warnings.

```csharp
using TheSingularityWorkshop.Workshop.Gui;

var settings = GuiBuilders.Column("settings")
    .Child(GuiBuilders.Text("title", "Settings"))
    .Child(GuiBuilders.Button("save", "Save"))
    .Child(GuiBuilders.Warning("status", "Changes are not saved yet."))
    .Build();
```

This constructs semantic data. It does not by itself create platform widgets, run an interaction loop, or persist application state.

## 03 — Platform manifestations

The repository separates several concerns:

- **GUI.Core** — semantic GUI model and builders.
- **GUI.Blazor** — Blazor renderer and browser-hosted manifestation.
- **GUI.WPF** — WPF renderer and deliberately WPF-specific native builder capabilities.
- **GUI.SVG** — SVG artifacts and visual documentation.

These packages should be evaluated independently for API coverage, tests, supported scenarios, and package readiness. A capability in one renderer must not be assumed to exist in another.

## 04 — Verification lanes

The package workflow defines dedicated restore, test/build, and pack lanes for Core, Blazor, SVG, and WPF. Core, Blazor, and SVG have test projects in that workflow; WPF currently has a Windows build/pack lane, with its test lane explicitly deferred until a WPF test project exists.

See [Package GUI workflow](.github/workflows/package.yml) for the executable quality gates. Workflow success is evidence for the commands it runs, not proof of untested behavior.

## 05 — Architectural boundaries

The current design separates:

- **Meaning** — what a node represents.
- **Composition** — how nodes form a tree.
- **Manifestation** — how a renderer expresses that tree.
- **Hosting and interaction** — runtime behavior that must be explicitly provided by a host.
- **Persistence and serialization** — separate contracts; not implied by the in-memory tree.

Typed properties, portable capability negotiation, and a common cross-renderer interaction contract should be treated as future work unless the corresponding API and tests are present.

## Deeper documentation

- [README — package overview and first example](README.md)
- [Generated SVG adapter feature gallery](docs/assets/svg-adapter-gallery.svg)
- [Package workflow](.github/workflows/package.yml)

## Gallery maintenance rule

Each gallery entry must point to a real source file, runnable example, test, workflow, or generated artifact. Update this page when implementation changes; clearly label planned capabilities and do not promote architecture direction into a claim of shipped functionality.
