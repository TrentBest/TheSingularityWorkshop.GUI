<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# TheSingularityWorkshop.Workshop.Gui.GuiInteractionSequenceValidator

> Generated from compiler-backed source analysis. Do not edit by hand.

- Repository: `TrentBest/TheSingularityWorkshop.GUI`
- Revision: [`05215934466d8a769517ef2cd456657d041f19cb`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/tree/05215934466d8a769517ef2cd456657d041f19cb)
- Project: `src/Core/TheSingularityWorkshop.GUI.Core.csproj`
- Type ID: `type:TheSingularityWorkshop.GUI.Core, Version=0.1.0.0, Culture=neutral, PublicKeyToken=null:global::TheSingularityWorkshop.Workshop.Gui.GuiInteractionSequenceValidator`
- Metadata name: `GuiInteractionSequenceValidator`
- Kind: `class`
- Generic arity: 0

## UML diagram

![UML relationship graph for this type](TheSingularityWorkshop-Workshop-Gui-GuiInteractionSequenceValidator-865befddb9.svg)

## Source declarations

- [`src/Core/GuiInteractionSequenceValidator.cs:34-123`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/05215934466d8a769517ef2cd456657d041f19cb/src/Core/GuiInteractionSequenceValidator.cs#L34-123)

## Members

| Kind | Signature | Source |
|---|---|---|
| `Method` | `TheSingularityWorkshop.Workshop.Gui.GuiInteractionSequenceValidator.ResetSession()` | [`src/Core/GuiInteractionSequenceValidator.cs:49-55`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/05215934466d8a769517ef2cd456657d041f19cb/src/Core/GuiInteractionSequenceValidator.cs#L49-55) |
| `Method` | `TheSingularityWorkshop.Workshop.Gui.GuiInteractionSequenceValidator.TryAccept(TheSingularityWorkshop.Workshop.Gui.GuiInteractionIntent, out TheSingularityWorkshop.Workshop.Gui.GuiInteractionSequenceRejection)` | [`src/Core/GuiInteractionSequenceValidator.cs:58-122`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/05215934466d8a769517ef2cd456657d041f19cb/src/Core/GuiInteractionSequenceValidator.cs#L58-122) |
| `Field` | `TheSingularityWorkshop.Workshop.Gui.GuiInteractionSequenceValidator._entries` | [`src/Core/GuiInteractionSequenceValidator.cs:39-39`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/05215934466d8a769517ef2cd456657d041f19cb/src/Core/GuiInteractionSequenceValidator.cs#L39-39) |
| `Field` | `TheSingularityWorkshop.Workshop.Gui.GuiInteractionSequenceValidator._sync` | [`src/Core/GuiInteractionSequenceValidator.cs:38-38`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/05215934466d8a769517ef2cd456657d041f19cb/src/Core/GuiInteractionSequenceValidator.cs#L38-38) |

## Relationships

| Direction | Kind | Related type | Resolution | Evidence |
|---|---|---|---|---|
| outgoing | `Association` | `TheSingularityWorkshop.Workshop.Gui.GuiInteractionSequenceValidator.Entry` | `Resolved` | [`src/Core/GuiInteractionSequenceValidator.cs:39-39`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/05215934466d8a769517ef2cd456657d041f19cb/src/Core/GuiInteractionSequenceValidator.cs#L39-39) |
| incoming | `Association` | `TheSingularityWorkshop.Workshop.Gui.GuiWorldSurfaceInteractionSession` | `Resolved` | [`src/Core/GuiWorldSurfaceRevisionBinding.cs:164-164`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/05215934466d8a769517ef2cd456657d041f19cb/src/Core/GuiWorldSurfaceRevisionBinding.cs#L164-164) |
| outgoing | `Dependency` | `TheSingularityWorkshop.Workshop.Gui.GuiInteractionIntent` | `Resolved` | [`src/Core/GuiInteractionSequenceValidator.cs:58-122`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/05215934466d8a769517ef2cd456657d041f19cb/src/Core/GuiInteractionSequenceValidator.cs#L58-122) |
| outgoing | `Dependency` | `TheSingularityWorkshop.Workshop.Gui.GuiInteractionSequenceRejection` | `Resolved` | [`src/Core/GuiInteractionSequenceValidator.cs:58-122`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/05215934466d8a769517ef2cd456657d041f19cb/src/Core/GuiInteractionSequenceValidator.cs#L58-122) |

[Back to the generated type index](index.md)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

