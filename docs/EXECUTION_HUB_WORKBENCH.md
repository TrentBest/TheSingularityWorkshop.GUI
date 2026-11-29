# Execution Hub workbench contract

The GUI Hub is the human-facing workbench for discovering, observing, and issuing explicit intents to hosted Experiences and their execution owners. It is not an execution engine.

## Ownership

| Concern | Owner |
|---|---|
| Experience discovery and selection | Hub / host composition |
| Semantic workbench tree and platform manifestation | GUI |
| Workflow submission, lifecycle, scheduling, cancellation, and authoritative outcome | Execution owner (for example, FSM_Execution / Foundry) |
| Command allow-listing, authorization, and transport | Host adapter |
| Experience rules and interactive state | The Experience and its domain runtime |

The Hub may host an interactive Experience surface, but it must not absorb game rules or create a second runner.

## First GUI contract slice

`ExecutionHubSnapshot` is an immutable presentation observation containing a run identity, title, execution owner, lifecycle status, optional submission/start/completion timestamps, phase/progress/result/failure details, and the actions currently exposed by the execution owner.

`ExecutionHubGuiBuilder.Build(snapshot)` projects that observation into the existing renderer-neutral `GuiNode` tree. It does not retain a runner, scheduler, workflow handle, mutable state store, or callback into the execution engine.

Action command identifiers are declarations, not authority. The Blazor renderer only dispatches a declared command when the host explicitly supplies a dispatcher. The host must still allow-list and authorize the command before calling the execution owner. Disabled actions are rendered without a command identity.

The initial status vocabulary is `Accepted`, `Running`, `Succeeded`, `Failed`, `Cancelled`, `TimedOut`, and `Invalid`. Progress is optional and only valid when both completed and total units are present, non-negative, and completed does not exceed total. Failed snapshots require failure detail.

## Host adapter mapping

A Foundry adapter should:

1. Submit a workflow through the execution owner's public coordinator contract.
2. Convert the returned immutable execution snapshot into `ExecutionHubSnapshot`.
3. Refresh the observation from the execution owner; do not infer lifecycle from GUI state.
4. Map each exposed command identifier to a narrow host action such as start, cancel, or inspect.
5. Validate the current snapshot and authorization policy before invoking the coordinator.
6. Refresh the snapshot after the action and render the new observation.

The adapter is intentionally outside GUI.Core. This first slice does not add a Foundry project dependency, remote transport, polling loop, scheduler, or workflow runner to GUI.

## Relationship to interactive Experiences

The execution workbench contract is separate from the generic interactive Experience presentation contract. The Hub can contain a hosted Experience viewport, but it does not interpret board state, player actions, game rules, or world simulation. Those remain in the Experience and its host-owned runtime.

## Current limitations

This is the first reusable semantic projection, not yet a complete browser-hosted Hub. A consuming host still needs to provide:
- discovery/catalogue data and selection;
- an adapter that reads execution-owned snapshots;
- an authorized command dispatcher;
- a hosted surface for the selected Experience;
- refresh/event delivery appropriate to its execution owner.

No Pages deployment, package release, or autonomous execution action is implied by this contract.
