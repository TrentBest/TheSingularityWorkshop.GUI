<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceInteractionSession

> Generated from compiler-backed source analysis. Do not edit by hand.

- Repository: `TrentBest/TheSingularityWorkshop.GUI`
- Revision: [`6d748c240872c0ee55817eb9418b3cf49b29320e`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/tree/6d748c240872c0ee55817eb9418b3cf49b29320e)
- Project: `src/Core/TheSingularityWorkshop.GUI.Core.csproj`
- Type ID: `type:TheSingularityWorkshop.GUI.Core, Version=0.1.0.0, Culture=neutral, PublicKeyToken=null:global::TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceInteractionSession`
- Metadata name: `GuiWorldSurfaceInteractionSession`
- Kind: `class`
- Generic arity: 0

## UML diagram

![UML relationship graph for this type](TheSingularityWorkshop-Workshop-Gui-GuiWorldSurfaceInteractionSession-d6d8f11f0c.svg)

## Source declarations

- [`src/Core/GuiWorldSurfaceRevisionBinding.cs:161-217`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/6d748c240872c0ee55817eb9418b3cf49b29320e/src/Core/GuiWorldSurfaceRevisionBinding.cs#L161-217)

## Members

| Kind | Signature | Source |
|---|---|---|
| `Property` | `TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceInteractionSession.ActionId` | [`src/Core/GuiWorldSurfaceRevisionBinding.cs:174-174`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/6d748c240872c0ee55817eb9418b3cf49b29320e/src/Core/GuiWorldSurfaceRevisionBinding.cs#L174-174) |
| `Method` | `TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceInteractionSession.ActionId.get` | [`src/Core/GuiWorldSurfaceRevisionBinding.cs:174-174`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/6d748c240872c0ee55817eb9418b3cf49b29320e/src/Core/GuiWorldSurfaceRevisionBinding.cs#L174-174) |
| `Method` | `TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceInteractionSession.GuiWorldSurfaceInteractionSession(TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceRevisionBinding)` | [`src/Core/GuiWorldSurfaceRevisionBinding.cs:167-171`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/6d748c240872c0ee55817eb9418b3cf49b29320e/src/Core/GuiWorldSurfaceRevisionBinding.cs#L167-171) |
| `Method` | `TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceInteractionSession.TryAccept(TheSingularityWorkshop.Workshop.Gui.GuiInteractionIntent, string, out TheSingularityWorkshop.Workshop.Gui.GuiInteractionSequenceRejection, out TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceInteractionRejection)` | [`src/Core/GuiWorldSurfaceRevisionBinding.cs:180-216`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/6d748c240872c0ee55817eb9418b3cf49b29320e/src/Core/GuiWorldSurfaceRevisionBinding.cs#L180-216) |
| `Field` | `TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceInteractionSession._binding` | [`src/Core/GuiWorldSurfaceRevisionBinding.cs:163-163`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/6d748c240872c0ee55817eb9418b3cf49b29320e/src/Core/GuiWorldSurfaceRevisionBinding.cs#L163-163) |
| `Field` | `TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceInteractionSession._sequenceValidator` | [`src/Core/GuiWorldSurfaceRevisionBinding.cs:164-164`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/6d748c240872c0ee55817eb9418b3cf49b29320e/src/Core/GuiWorldSurfaceRevisionBinding.cs#L164-164) |

## Relationships

| Direction | Kind | Related type | Resolution | Evidence |
|---|---|---|---|---|
| outgoing | `Association` | `TheSingularityWorkshop.Workshop.Gui.GuiInteractionSequenceValidator` | `Resolved` | [`src/Core/GuiWorldSurfaceRevisionBinding.cs:164-164`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/6d748c240872c0ee55817eb9418b3cf49b29320e/src/Core/GuiWorldSurfaceRevisionBinding.cs#L164-164) |
| outgoing | `Association` | `TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceRevisionBinding` | `Resolved` | [`src/Core/GuiWorldSurfaceRevisionBinding.cs:163-163`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/6d748c240872c0ee55817eb9418b3cf49b29320e/src/Core/GuiWorldSurfaceRevisionBinding.cs#L163-163) |
| outgoing | `Dependency` | `TheSingularityWorkshop.Workshop.Gui.GuiInteractionIntent` | `Resolved` | [`src/Core/GuiWorldSurfaceRevisionBinding.cs:180-216`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/6d748c240872c0ee55817eb9418b3cf49b29320e/src/Core/GuiWorldSurfaceRevisionBinding.cs#L180-216) |
| outgoing | `Dependency` | `TheSingularityWorkshop.Workshop.Gui.GuiInteractionSequenceRejection` | `Resolved` | [`src/Core/GuiWorldSurfaceRevisionBinding.cs:180-216`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/6d748c240872c0ee55817eb9418b3cf49b29320e/src/Core/GuiWorldSurfaceRevisionBinding.cs#L180-216) |
| outgoing | `Dependency` | `TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceInteractionRejection` | `Resolved` | [`src/Core/GuiWorldSurfaceRevisionBinding.cs:180-216`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/6d748c240872c0ee55817eb9418b3cf49b29320e/src/Core/GuiWorldSurfaceRevisionBinding.cs#L180-216) |
| outgoing | `Dependency` | `TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceRevisionBinding` | `Resolved` | [`src/Core/GuiWorldSurfaceRevisionBinding.cs:167-171`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/6d748c240872c0ee55817eb9418b3cf49b29320e/src/Core/GuiWorldSurfaceRevisionBinding.cs#L167-171) |

[Back to the generated type index](index.md)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

