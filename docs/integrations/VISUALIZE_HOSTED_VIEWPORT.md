# Visualize and Renderer: hosted viewport boundary

This document defines the first executable seam between GUI's semantic presentation model and an experience-owned visual scene.

## Ownership

- **GUI.Core** describes a semantic `Viewport` region in the interface tree. It does not own the scene, observer policy, GPU resources, or simulation state.
- **GUI.Blazor** can delegate a `Viewport` node to a host-supplied Blazor `RenderFragment`.
- **Renderer** selects observer-aware representation and computation policy.
- **Visualize** executes the selected visual representation, including browser WebGPU work when the browser and device support it.
- **The host** composes those systems, supplies the surface fragment, routes permitted input, and owns lifecycle and authorization.

The direction is intentionally one-way: GUI offers a place to present an experience-owned surface; it does not take a dependency on Visualize or Renderer.

## Implemented contract

`BlazorGuiRenderer.RenderWithHostedSurface(GuiNode, Func<GuiNode, RenderFragment?>)` walks the normal immutable GUI tree. When it encounters a node whose kind is `Viewport`, it:

1. asks the host callback for a presentation fragment;
2. requires a non-null fragment rather than silently rendering an empty viewport;
3. wraps the fragment in a semantic `section` with the stable node ID;
4. exposes `role="region"`, an accessible label, and `data-gui-viewport="true"`;
5. forwards ordinary presentation properties while protecting identity, role, accessible label, and host-command attributes.

The callback receives the original `GuiNode`, so the host can use its stable ID and authored properties to select the appropriate scene or renderer. Other nodes continue through the existing Blazor renderer. Nested viewports are supported.

Example:

```csharp
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using TheSingularityWorkshop.Workshop.Gui;

var page = GuiBuilders.Panel("experience")
    .Child(GuiBuilders.Viewport("battlefield", "Battlefield view")
        .Property("class", "battlefield-viewport"))
    .Build();

var content = BlazorGuiRenderer.RenderWithHostedSurface(
    page,
    viewport => builder =>
    {
        builder.OpenComponent<BattlefieldSurface>(0);
        builder.CloseComponent();
    });
```

`BattlefieldSurface` is host-owned. It may compose Visualize, consume Renderer policy, or provide another presentation implementation. The GUI package does not inspect or control that component.

## Pages demonstration

The GUI Pages workflow assembles two distinct Visualize browser previews from pinned sibling source revisions:

1. it checks out Visualize at `dc13f84b5508e5ebf3664d0c9a53365fd6c2aa88` and its required FSM_API project dependency at `cee81bdc095edd940334d6e229f01e145a63d905`; the latter is placed at Visualize's expected `FSM_API/FSM_API/FSM_API.csproj` path, rather than relying on an absent sibling checkout;
2. it runs the Soldier Field `renderer-policy.test.mjs` contract against the checked-in Renderer/FSM manifest and copies the complete Soldier Field WebGPU runner into `visualization-lab/`;
3. it runs Visualize's `browser-submission.test.mjs` and `browser-webgpu-backend.test.mjs` contract suites;
4. it runs the Visualize C# `FrameEnvelopeGenerator`, which creates a deterministic three-command `VisualizerFrame`, logical geometry/material resources, and source provenance through `VisualizerFrameSubmissionExporter`;
5. it copies the Visualize-owned `visualizer-frame.html`, decoder, and WebGPU backend into `frame-submission-lab/`, alongside the generated JSON and exact source revision;
6. the GUI Observatory links to the frame-submission lab; visitors download its generated JSON, open the browser host, and submit the frame.

The frame-submission preview is stronger than a procedural camera-only sample: the browser decoder validates the versioned `visualize.browser-submission.v1` envelope and the Visualize WebGPU backend submits its ordered draws in a shared depth-tested pass. The pinned provider revision also includes the tested instanced-draw path, including instance-resource validation, per-instance transform/color binding, revision-aware buffer reuse, and disposal coverage; this GUI-generated three-command specimen remains non-instanced. It remains a file-fed, one-shot proof. It does not yet consume a live Renderer frame, provide multi-frame updates, render a GUI semantic tree onto a world-space panel, or prove physical-GPU behavior. The Soldier Field sample remains a separate procedural scene/camera experience.

Both browser previews run on the visitor's browser/device, not on GitHub Pages. The copied static pages demonstrate source-pinned hosting and provenance; they are distinct from the Blazor `RenderWithHostedSurface` unit tests and do not claim that the static pages execute the Blazor adapter.

## What this does not claim

This seam is not yet a complete spatial GUI contract. It does not establish:

- typed camera, projection, transform, or coordinate-space semantics;
- automatic Renderer policy negotiation or level-of-detail selection;
- WebGPU availability, GPU timing, or a particular graphics backend;
- pointer, gaze, controller, keyboard, or spatial hit-testing integration;
- resize observation, focus transfer, suspension, disposal, or GPU resource lifecycle;
- cross-adapter parity with SVG or WPF.

The host must still validate commands and authorize all domain changes. A viewport's stable GUI identity is not a scene identity, and a host fragment is not permission to mutate the represented domain.

## Verification

The Blazor renderer tests verify nested viewport delegation, stable wrapper identity, accessible region metadata, presentation-property forwarding, null callback rejection, and the requirement that every delegated viewport receive a host fragment.

Core also provides `GuiBuilders.Viewport(id, accessibleLabel)` so callers can create a labelled viewport without repeating the raw kind string. The next vertical slice is a real Blazor host that supplies a Visualize-owned world-space surface as its viewport implementation, with explicit camera/transform, resize, focus, hit-test/input handoff, capability, and disposal behavior. The host must bridge the semantic GUI target identity to the surface-local hit result and preserve authorization/domain ownership; a static iframe or the current file-fed frame proof is not that integration. Browser execution must be tested on an actual supported browser/device; a .NET unit test cannot prove GPU execution.

## References

- [GUI spatial domain](../GUI_SPATIAL_DOMAIN.md)
- [GUI spatial contracts](../GUI_SPATIAL_CONTRACTS.md)
- [GUI execution model](../GUI_EXECUTION_MODEL.md)
- [Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development)
- [Renderer](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/tree/development)

## Workshop browser reference: Learning campus

The Workshop now has a useful first-person browser presentation reference in
[TheSingularityWorkshop.Learning](https://github.com/TrentBest/TheSingularityWorkshop.Learning/tree/development):

- [Campus GPU backend notes](https://github.com/TrentBest/TheSingularityWorkshop.Learning/blob/development/docs/CAMPUS_GPU_RENDERER.md)
- [CampusWebGpuBackend.cs](https://github.com/TrentBest/TheSingularityWorkshop.Learning/blob/development/apps/FsmApiShowcase/CampusWebGpuBackend.cs)
- [CampusExperience.razor](https://github.com/TrentBest/TheSingularityWorkshop.Learning/blob/development/apps/FsmApiShowcase/CampusExperience.razor)

This is a real first-person campus presentation using Visualize's public
`IVisualizerBackend` and `VisualizerFrame` contracts, with a browser-owned
WebGPU device, indexed geometry, depth testing, mouse-look, touch controls,
and host-authored classroom/workbench interactions. Its backend is
Learning-owned; it is not the generic Visualize browser runtime, and GUI must
not copy it or claim ownership of its GPU lifecycle.

The campus is a presentation reference, **not yet a GUI integration proof**.
Its Razor experience uses host-authored markup and does not currently consume
`BlazorGuiRenderer`, `GuiBuilders`, or `RenderWithHostedSurface`. It therefore
does not demonstrate a GUI semantic tree manifested in-world, stable GUI target
hit resolution, or the authorized semantic command/acknowledgement loop.
The backend's current capability declaration also keeps instancing disabled
pending a real browser/device validation, despite the implementation and
focused tests for the instance path.

For new consumers, prefer Visualize's shared
[`visualize.browser-submission.v1` live-frame runtime](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/BROWSER_LIVE_FRAME_HOST_V1.md)
over copying the campus-specific backend. The host still supplies the accepted
observer sample, evaluates that exact source/observer pair through Renderer,
exports the selected frame and resolved resources, and submits the immutable
envelope through the shared runtime.

The GUI workstation acceptance gap is unchanged: a host must resolve a real
pointer/ray against the exact presented scene/frame to a stable scene target,
preserve scene and GUI content revision provenance, validate the semantic
target with GUI Core, and then apply host authorization before domain dispatch.
The domain must acknowledge the transition and publish refreshed state. The
campus walkabout, static SVG, and offscreen Vulkan proofs are not substitutes
for that end-to-end interaction evidence.


## Renderer snapshot-to-browser handoff: current boundary

Visualize now exposes a concrete adapter seam for hosts that already own an
immutable Renderer scene snapshot:

- `IRenderSceneSnapshotSource.CaptureSnapshot()` is the Renderer-side source
  capability. The source owns its identity, monotonic revision, stable entity
  identities, and detached immutable snapshot.
- `RenderSceneSnapshot` carries source identity/revision, coordinate frame,
  spatial unit, entity transforms, geometry/material/optional instance resource
  IDs, and resource-kind/revision declarations. It rejects invalid references
  and resources from a future source revision.
- `RendererFrameAdapter.AdaptSnapshot(snapshot, view, observerId,
  observerRevision)` stamps the exact source snapshot and host-supplied
  observer sample onto the adapted frame. It does not choose the observer,
  evaluate representation policy, or resolve resource content.
- `RendererFrameSubmissionExporter.ExportSnapshot(..., resources)` adapts
  and exports the provenance-preserving `visualize.browser-submission.v1`
  envelope. The caller must supply an `IVisualizerResourceProvider` that
  resolves the exact mapped geometry, material, and optional instance IDs.

The last point is a real ownership boundary, not a minor plumbing detail.
`RenderSceneSnapshot.Resources` declares resource identity, kind, and source
revision; it does not contain the geometry buffers, material descriptions, or
instance payloads. `IVisualizerResourceProvider` resolves those backend-neutral
descriptions separately. The adapter's default numeric identity mapper only
preserves ID values; it does not prove that a Visualize resource with that ID
exists or contains the matching source-revision content. A production host
therefore needs an explicit ID mapping and a revision-coherent resource
provider, or an immutable provider snapshot bound to the exact Renderer source
revision. Replacing entries in a mutable catalog between frame export and
browser consumption would not establish that guarantee.

**GUI status:** this snapshot-to-browser route is an identified integration
contract, not an implemented GUI workstation producer. The GUI Pages sample
still uses its deterministic Visualize fixture path. No current GUI evidence
shows a source implementing `IRenderSceneSnapshotSource` feeding successive
`RenderSceneSnapshot` revisions through `ExportSnapshot` with matching
resource payloads into the shared browser runtime.

Before adding Renderer and its transitive source checkouts to the GUI Pages
workflow, a focused integration proof must demonstrate all of the following:

1. Capture two distinct immutable snapshots from one authoritative source,
   with strictly increasing source revisions and stable semantic entity IDs.
2. Resolve every referenced geometry/material/instance resource from a
   provider bound to that snapshot's source revision; reject missing, wrong-kind,
   or mismatched-revision resources rather than falling back to fixture content.
3. Export each snapshot for an explicit host-owned observer identity/revision
   and verify both browser-v1 envelopes retain source, observer, coordinate-frame,
   and spatial-unit provenance.
4. Submit both envelopes through the existing shared Visualize browser runtime
   and verify ordered frame replacement, stale-frame rejection, and recovery
   behavior without relabeling a single fixture as a live frame.

Only after that proof should GUI Pages consume the live Renderer producer.
Spatial hit testing and the authorized GUI action/acknowledgement loop remain
separate acceptance gates; a successful frame handoff does not complete issue
#110 or #112.


### New upstream producer evidence: Capsule Clinic (2026-12-30)

The Experiences repository has since added a materially stronger candidate:
[CapsuleClinicRenderSceneSnapshotFactory.cs](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/development/integrations/CapsuleClinic.VisualizeIntegration/CapsuleClinicRenderSceneSnapshotFactory.cs)
and its focused
[factory test](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/development/tests/CapsuleClinic.VisualizeIntegration.Tests/CapsuleClinicRenderSceneSnapshotFactoryTests.cs).

This advances the earlier audit: it is no longer accurate to say that the Workshop has no source-owned RenderSceneSnapshot production path. The factory projects a session-issued CapsuleClinicPresentationSnapshot into a Renderer RenderSceneSnapshot, builds a fresh VisualizerResourceCatalog from that same presentation capture, and exports with the caller-supplied observer identity/revision. Its test exercises two distinct accepted source revisions, stable board-cell entity IDs, resource lookup for both snapshots, and source/observer/coordinate-frame/spatial-unit provenance in both exported JSON envelopes. Rejected intents are also checked not to advance the source revision.

The current proof still stops short of GUI's browser-runtime acceptance gate:

- The factory is a domain projection helper, not an implementation of IRenderSceneSnapshotSource; CapsuleClinicLocalSession owns and captures the authoritative presentation snapshot, while the factory converts it.
- The resource catalog is newly built per capture, which is a useful isolation property, but it remains a mutable VisualizerResourceCatalog. The RenderSceneResource.SourceRevision declarations are not attached to or enforced by the catalog's geometry/material payload lookup. The focused test proves that the IDs resolve in the paired catalog, not that a provider rejects cross-revision payload substitution or mutation.
- The test inspects the two exported envelopes, but does not submit them through the shared browser runtime or verify browser-side ordered replacement, stale-frame rejection, and recovery.
- It remains a Capsule Clinic scene proof, not GUI semantic controls, spatial hit testing, or the authorized GUI command/acknowledgement loop.

The Experiences development head at this audit is dc601b9223cc2ae5ef2a48ded3ec15e9a67eb857. Its latest push runs include a successful Capsule Clinic browser-slice workflow ([#52880329291](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/actions/runs/52880329291)), while the broader Observatory verification, build, and Sith Policy runs reported failures. Do not treat the focused workflow success as proof that the entire repository is green.

**Updated next gate:** reuse this existing factory and its paired catalog in a focused browser-host proof; do not create a parallel renderer adapter in GUI. Before promoting it as a revision-coherent provider, add a testable immutable or revision-bound provider contract that rejects wrong-kind, missing, and cross-revision resource resolution. Then submit two successive exports through the shared Visualize runtime and capture browser evidence. GUI Pages remains fixture-backed until those checks pass.
