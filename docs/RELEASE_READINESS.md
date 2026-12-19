## Exact-head candidate verification — 2026-12-19 — 09d3f43

[PR #109](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/109) remains open/draft against `development`, exact head [`09d3f4392142b39daaf103094369f208bf9d5ca8`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/09d3f4392142b39daaf103094369f208bf9d5ca8). All eight PR workflows passed: Package GUI #2237, Core layout #316, Documentation quality #636, Solution UML #1294, source diagrams #1431, Physics SVG #309, CiAi evidence #785, and Pages #850. The Pages artifact was uploaded; deploy was skipped for the PR event. Push Core layout passed; Sith Policy remains fail-closed at 15 branches.

The candidate includes typed initial accessibility semantics and an interaction `SurfaceId` kept separate from `TargetId`, with lifecycle consistency tests. WPF native UI Automation role mapping is explicitly limited to the native element's control type; the platform-neutral role hint is not translated there yet.

**Release remains BLOCKED.** GUI #110's world-space workstation is now the next proving slice, and is not implemented end-to-end. Missing evidence includes a real host-owned scene/display, generic Visualize panel/surface handoff, browser/device input, target hit testing, focus/capture/cancellation, host authorization, domain acknowledgement, refreshed manifestation, and accessible 2D fallback. The exact-two-branch policy is also not satisfied. NuGet publication, master promotion, and public Pages deployment remain unauthorized.

## Accessibility implementation slice — candidate validation pending

PR #109 now contains an initial immutable `GuiAccessibilitySemantics` contract, Blazor/WPF/SVG mappings, and cross-adapter tests. This does not close the accessibility release gate: exact-head CI is pending, and relationships, robust focus management, keyboard routing, assistive-technology acceptance, localization/bidi/scaling, and alternate spatial presentation remain open. See [Accessibility and Alternate Presentation](ACCESSIBILITY_AND_ALTERNATE_PRESENTATION.md).

<!-- Exact-head checkpoint 8938e131e31befaaee93c0f5f0b9dc4e0220e83c -->
## Current candidate and evidence checkpoint — 2026-12-18 — 8938e13

The active candidate is [PR #109](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/109), open/draft against `development`, exact head `8938e131e31befaaee93c0f5f0b9dc4e0220e83c`. All eight PR workflows passed on the immediately preceding source head `486fa06ec29b219b6605e67516e54cf65c46b7b1`; the current head adds documentation-only evidence and governance checkpoint updates, and its own eight exact-head workflows are queued. Do not project the previous green result onto this documentation head until its workflows finish.

Previous exact-head Pages run [#838](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/50421287554) successfully assembled and validated the Interface Observatory artifact, generated the GUI.SVG gallery from the actual adapter, verified the pinned Visualize Renderer policy, included runnable browser demonstrations, stamped Jazz Hands, validated exact-source evidence and local resources, and uploaded the artifact. Deploy was skipped for the PR event; no public deployment is claimed.

The push-triggered Core layout validation #282 passed. Sith Policy #1038 failed closed because the live inventory remains 15 branches (13 feature branches plus `development` and `master`). The exactly-two-branch rule remains intact; no branch was deleted and no PR closed.

**Domain status remains OPEN.** Current implementation includes the immutable renderer-neutral semantic tree, typed text/select/toggle controls with host-dispatched values, initial viewport/observer/world-surface/interaction contracts, deterministic adaptive layout planning, and tested Blazor/WPF plan manifestations and host resize lifecycles. These do not establish full domain coverage. Open gates include intrinsic text measurement/typographic line breaking; localization, Unicode/bidirectional layout and text scaling; advanced accessibility semantics, focus management and reachable actions (initial typed semantics are implemented on the candidate but await exact-head validation); safe-area/usable viewport inputs; semantic input routing, target resolution and host authorization; general transforms/projection; world-space host interaction; broad adapter conformance; and end-to-end owner-backed adaptive-fidelity and creator micro-bundle specimens.

StoryBuilder issue [#21](https://github.com/TrentBest/StoryBuilder/issues/21) contains the Interface Observatory handoff. No StoryBuilder-authored response or canonical destination/route/place/scene/revision/beat assignments have been observed. GUI does not mint shared narrative IDs.

No merge, release, NuGet publication, public Pages deployment, privileged workflow dispatch, branch deletion, or `master` mutation occurred.

---

<!-- Exact-head checkpoint 025aaa46805618b27f59712449977bf70f9a598f -->
## Exact-head checkpoint — 2026-12-17 — 025aaa4

The active candidate is [PR #109](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/109), open/draft against `development`. All eight pull-request workflows completed successfully against this exact source head:

- [Package GUI #2200](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120892): Core 172, Blazor 26, Markdown 7, SVG 95, adapter conformance 9, and **WPF 77** tests passed. The new STA WPF host test proves nested ScrollViewer extent/scrollbar behavior and nested Canvas clipping after measurement. Real Chromium Blazor-host acceptance, package metadata, clean-consumer verification, and WPF archive-only consumer verification passed. NuGet publication was skipped.
- [Documentation quality #604](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120910), [Core layout validation #232](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120863), [Solution-derived UML #1263](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120843), [Source-derived diagrams #1400](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120882), and [Physics Contact Impulse SVG #278](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120874) passed.
- [CiAi Commit Evidence #751](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120831) passed and uploaded exact-source observation/provenance artifact [17082003684](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979120831/artifacts/17082003684), SHA-256 `3821dbc2cc441a0b4fb1a761b2a3d669c5d8ebd9e3318e482e8a94ae6c3708c6`.
- [Interface Observatory Pages build #819](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979121554) passed. It assembled the full site, verified the Visualize Renderer-policy input, generated the GUI.SVG gallery, stamped Jazz Hands across all 10 HTML pages, validated all local resources, and uploaded artifact [17081139601](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979121554/artifacts/17081139601), 3,683,015 bytes, SHA-256 `06c06215ae6f8d7d4e7168a88108110d3eb31f87434a06a7e6356f69bafeef0f`. The deploy job was skipped; this is not a public deployment.

The push-triggered [Sith Policy #1004](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49979115225) correctly failed closed: the live inventory is 15 branches (13 feature branches plus `development` and `master`). No branch was deleted, no PR closed, and the policy was not weakened.

Remaining domain work includes text measurement/typographic line breaking, localization/text scaling, accessibility/focus and reachable primary actions, safe-area/usable-viewport inputs, broader cross-adapter capability conformance, and owner acceptance of the domain definition. The GUI domain-definition gate remains OPEN. StoryBuilder owns shared destination/route/place/scene/revision/beat identities and visitor passage; Interface Observatory remains a GUI-local exhibit name pending StoryBuilder canon. No merge, release, NuGet publication, Pages deployment, workflow dispatch, branch deletion, or `master` mutation occurred.

---

## Current evidence checkpoint — 2026-12-16

The active adaptive-layout candidate remains [PR #109](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/109), open and draft against `development`. Exact-source implementation verification passed on [`68f4c0c27c0eee48698beeab0535f92c82f482a4`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/68f4c0c27c0eee48698beeab0535f92c82f482a4):

- [Package GUI #2193](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49965531353): Core 172, Blazor 26, Markdown 7, SVG 95, adapter conformance 9, and Windows WPF 76 tests passed. Real consuming-host Playwright/Chromium acceptance passed; packed-package metadata and clean-consumer checks passed. NuGet publication was skipped.
- [Documentation quality #597](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49965531244), [Core layout validation #218](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49965531269), [Solution-derived UML inventory #1256](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49965531246), [Physics Contact Impulse SVG #271](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49965531307), [Source-derived diagrams #1393](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49965531268), and [CiAi Commit Evidence #744](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49965531247) all passed.
- [GUI showcase build #812](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49965531743) built, validated, and uploaded Pages artifact `github-pages` (ID `17076383901`, 3,680,073 bytes, SHA-256 `6b778c11b63ce7b0adb7c26cbd4cfa6c98f189d469f2790875bfd941e693271d`). Its deploy job was skipped. This is not a public deployment.
- The Windows WPF suite includes the new STA window-host collapsed-to-visible and resize lifecycle test for optional `WpfGuiAdaptiveLayoutView`; the suite passed all 76 tests. The WPF archive-only consumer passed.

After that exact-source verification, documentation-only alignment commits updated `docs/PLATFORM_ADAPTERS.md` ([`7aea345`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/7aea34593ff7253ceb1df39cc35dbd977056a310)) and `docs/FULL_GUI_DOMAIN_COVERAGE.md` ([`3cbbb4d`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/3cbbb4dd7447a88d2f8c260e5c9e5c76bf574b4b)) to replace stale claims that browser acceptance and WPF host resizing were outstanding. These follow-up documentation commits require their own exact-head quality/evidence verification; the earlier green results are not projected onto them.

The remaining capability work includes broader WPF nested scroll/clip host acceptance, intrinsic text measurement and typographic line breaking, localization/text scaling, accessibility/focus and reachable primary actions, SVG adaptive-widget decisions, and broad cross-adapter capability conformance. The GUI domain-definition gate remains **OPEN**; passing CI does not constitute owner acceptance or release approval.

The live branch inventory remains 15: `development`, `master`, and 13 feature branches. Sith Policy correctly remains fail-closed against the exact-two-branch rule. No branch has been deleted or PR closed as part of this work. PR #109 remains draft; no merge, NuGet publication, Pages deployment, workflow dispatch, release, or `master` mutation has occurred.

---

## Current evidence checkpoint — 2026-12-15

The adaptive-layout implementation and documentation candidate is [PR #109](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/109), an open draft targeting `development`. The latest inspected head is [`9e929a2637114164003f31a5a852c3d01854c2fa`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/9e929a2637114164003f31a5a852c3d01854c2fa).

### Exact-head pull-request evidence

All eight pull-request workflows completed successfully for that exact head:

- [Core layout validation #49490490434](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49490490434).
- [Package GUI #49490490528](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49490490528): package/test and Windows WPF jobs passed.
- [Documentation quality #49490490575](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49490490575).
- [Source-derived diagrams #49490490504](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49490490504).
- [Solution-derived UML inventory #49490490447](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49490490447).
- [CiAi Commit Evidence #49490490441](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49490490441).
- [Physics Contact Impulse SVG #49490490438](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49490490438).
- [Build and deploy GUI showcase #49490491031](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49490491031): the 3,673,313-byte Pages artifact was built, validated, and uploaded (SHA-256 `0b377e5a722e0aca58421c85a827bc2c3ee40c3052917eaa8672dff26e97dd20`); the deploy job was skipped. This is artifact validation, not a public Pages deployment.

The push-triggered [Core layout validation #49490481138](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49490481138) passed. Push-triggered [Sith Policy #49490481085](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/49490481085) failed because the repository still has 15 branches rather than the required `master` and `development`. This is a branch-topology/governance blocker, not a source-build failure. Branch preservation/deletion decisions remain owner-controlled; no branches were deleted.

### Implementation status represented by this candidate

- Core provides typed immutable layout intent and deterministic nested vertical/horizontal planning, including constraints, weighted growth/shrinkage, wrapping, alignment, adapter-supplied intrinsic sizes, and explicit overflow reporting.
- Blazor validates matching tree/plan identity and order, manifests logical rectangles as CSS geometry, and includes a packaged ResizeObserver component lifecycle for measure → replan → render refresh → observer disposal.
- WPF validates matching tree/plan identity and order, manifests parent-local geometry through nested Canvas elements, maps visible/clip/scroll behavior, rejects unsupported collapse, and propagates multi-level visible descendant overflow into ancestor scroll extents while containing nested scroll/clip regions.
- The Pages artifact includes the Observatory and its adaptive-layout exhibit with source/test/documentation links. The browser teaching instrument remains distinct from execution of the .NET planner or native adapters.

### Remaining acceptance and release gates

Real consuming-host/browser acceptance for the Blazor component and a real resizing WPF host remain outstanding. Text measurement and typographic line breaking, localization/text scaling, accessibility/focus behavior, SVG adaptive widgets, physical-device acceptance, and broad cross-adapter capability conformance remain open. Hosts still own usable viewport measurements, safe-area deductions outside the measured region, and intrinsic text measurements.

The GUI domain-definition gate remains **OPEN**. Successful exact-head workflows do not establish that the full GUI domain has been accepted, select a release candidate, approve package scope/version/channel, close the release checklist, or authorize publication. The extra feature branches also leave Sith Policy failed.

No NuGet publication or Pages deployment is claimed by these runs. PR #109 remains a draft; merge, release, branch deletion, and `master` mutation remain separate owner-controlled decisions.

## .NET 10 compatibility refresh — 2026-11-20

The maintained development tree has been migrated to .NET 10: the 19 inspected project files target `net10.0` or `net10.0-windows`, and the maintained .NET workflows install the .NET 10 SDK. The migration baseline at development commit [`314ca6cb46742a3717ce93285c0b998b135eae3c`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/314ca6cb46742a3717ce93285c0b998b135eae3c) passed its package, Windows WPF, Pages-build, CiAi-evidence, source-diagram, and solution-UML validation lanes. Separately, PR [#80](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/80) now validates its exact PR evidence lane on .NET 10: all five workflows passed on [`3017960e14f06cf2c443d831515dd4f98fa9b101`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/3017960e14f06cf2c443d831515dd4f98fa9b101); NuGet publication and Pages deployment were skipped.

The older four-package archive inspection below records `.NET 8` assets and is historical implementation evidence only. It is **not** evidence for a .NET 10 release candidate. The current development head at this refresh, [`b0740094e4b98534670d9f71289da90a6b801d61`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/b0740094e4b98534670d9f71289da90a6b801d61), has no associated workflow runs or combined statuses returned by GitHub at the time of this audit. Therefore, rerun the full candidate gates—including Windows-native WPF and exact archive-only consumer verification—against the selected .NET 10 candidate. This note does not select a candidate, close the GUI domain-definition gate, or authorize publication.

**Prioritized execution queue:** [Next-Release Work Queue](NEXT_RELEASE_WORK_QUEUE.md). **Renderer/package coverage audit:** [GUI Surface Coverage Audit](GUI_SURFACE_COVERAGE_AUDIT.md). Use the queue to sequence implementation and the audit to track current adapter contracts and gaps; this checklist remains the authoritative release gate.

This is the release gate for the packages produced by `TrentBest/TheSingularityWorkshop.GUI`. It is a working checklist, not a claim that a release is currently approved. Check an item only when the evidence is available for the exact release candidate commit.

**Current CI snapshot (2026-11-03):** Commit [`bd8f5889e38c1c2f692ebb895fb19d8ac8c78b55`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/bd8f5889e38c1c2f692ebb895fb19d8ac8c78b55) passed the following five push-triggered workflows: The workflows completed successfully on that exact commit: [Package GUI](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/41711327585), [Solution-derived UML inventory](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/41711327427), [Documentation quality](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/41711327389), [Source-derived diagrams](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/41711327228), and [Build and deploy GUI showcase](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/41711327227). This is a documentation-identity commit and a CI health snapshot; it does **not** supersede the older package-artifact evidence, prove live Pages rendering, close the GUI domain-definition gate, select a release candidate, or authorize publication. The domain gate remains open and owner acceptance is still required.

## Development-only package-family extension — 2026-11-23

`GUI.Markdown` is now a fifth development assembly/package candidate. It consumes the neutral Core badge contract and provides target-relative Markdown badge rendering with missing-asset diagnostics. Its project, tests, package metadata, clean-consumer verification, and five-project source-UML inventory are being added to the development validation path.

This is an implementation decision, **not** a release-scope or publication decision. The previously owner-approved package scope remains Core, Blazor, SVG, and WPF. `GUI.Markdown` must receive an explicit release-scope decision and exact-candidate archive review before any release. NuGet publication remains disabled.

## Pre-release owner gate: fully define the GUI domain

**Blocking decision: no release candidate or package version/channel is to be selected until the GUI domain is fully defined and documented.** This gate is independent of package builds, green CI, archive inspection, and the previously recorded readiness estimate.

“Fully defined” does not mean that every envisioned capability must already be implemented. It means the domain boundary is explicit enough that a user can distinguish what GUI owns, what it deliberately does not own, what the current API actually supports, what is only specified or proposed, and what evidence would be required to claim more. The definition must cover the neutral semantic model and identity/composition; properties and styling; semantic input and interaction; observation versus authoritative domain state; lifecycle and multiple observers; 2D spatial concepts and coordinate transforms; 3D/immersive representation; expressive media and charting; adapter-specific capability/limitations; accessibility and host behavior; source-derived UML and interactive editing; and the boundaries with FSM_COS, WebPage/WebApp, Visualize, and Renderer.

For each capability, record its owner, non-goals, status (**implemented/tested**, **implemented/partial evidence**, **specified**, **proposed**, **unverified**, or **owned elsewhere/not in this package**), relevant public types/source, tests, runnable consumer/example, known failure modes, and the evidence needed to close any gap. Theory chapters must explain assumptions, trade-offs, counterexamples, implementation mapping, evidence and limits, and further reading using the current [FSM_COS Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md).



**Progress (2026-11-02; documentation-only, partial):** Audited the existing theory path and the related [issue #6: semantic observer/camera views and LOD](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/6). Added [Chapter 8 — Semantic Presentation and Composition](THEORY/08_SEMANTIC_PRESENTATION_AND_COMPOSITION.md), indexed it in the [Theory Guide](THEORY_GUIDE.md), and aligned the [Theory Textbook Map](THEORY_TEXTBOOK_MAP.md) to the eight-chapter sequence. The new chapter maps current Core builders, immutable node snapshots, adapter responsibilities, and test evidence while explicitly keeping camera/view/viewport/LOD capabilities marked as specified or proposed. Source review was against development revision [064ea84](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/064ea84a24bbf3fd045882de3a95ac893989a936); documentation commits are [chapter](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/314b833a2610f0ef3ecc97d10a4bb2ea83389725), [guide index](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/4a2252bd7290c8177f0ea48f3815d288fadbf5cd), and [textbook map](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/64f702ccd3d836429f0370b116d1f1225da154ee). This closes one learning-path slice only; the full domain inventory, remaining chapter review, consumer-facing use cases, and owner acceptance remain open. CI verification for these documentation commits is not yet confirmed.

The existing domain documents are a useful starting point, not acceptance evidence by themselves. The earlier [Full GUI Domain Coverage Map PR #40](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/40) was closed without merge. Its reconciliation is being continued in [PR #109](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/109), which refreshes the adaptive-layout capability/evidence map and associated adapter documentation against the current implementation. This is one bounded domain slice, not a complete GUI domain definition or owner acceptance. The governing work item remains [issue #63: GUI theory learning path](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/63). **This gate remains open until the full inventory and theory path are reviewed and explicitly accepted by the owner.**

**Review branch:** `development`. **Last recorded readiness estimate: 80% as of 2026-10-22; stale and not a current release decision.** This was a qualitative release-gate estimate, not a test pass percentage. The new pre-release domain-definition gate above supersedes the estimate for decision purposes; do not interpret 80% as current readiness. The increase reflects three verified deliverables: all 69 compiler-backed type pages and 69 UML SVGs are committed with automated regeneration/promotion; WPF has a Windows consumer test that restores and runs from packed Core/WPF archives only; and all 60 explicit SVG renderer node mappings now have representative executable coverage plus a vocabulary-to-test matrix. Human-authored use cases and final candidate validation remain open.

**Latest green implementation commit (2026-10-22):** [`31f48f3`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/31f48f30625cd6d7a18b5e41169d7972fd5e2765). [Package GUI run 39863597646](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39863597646), [Source-derived diagrams run 39863597714](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39863597714), [Solution-derived UML inventory run 39863597699](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39863597699), and [Documentation quality run 39863597680](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39863597680) all passed on this exact development commit. The package run passed Core, Blazor, SVG, shared consumer, and Windows WPF tests, including the new archive-only WPF consumer; `publish_nuget` was skipped. The four-project UML promotion and corrected inventory links passed in [run 39863162020](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39863162020), with generated pages committed at [`5492595`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/5492595d83b828c1ce7e874f98601028f03fec4b).

**Committed compiler-backed UML baseline:** 69 types across Core (31), Blazor (6), SVG (9), and WPF (23). The promotion run committed 69 Markdown type pages, 69 SVG diagrams, four project inventories, four type indexes, and the solution-level index under [`docs/uml/source-files`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/tree/development/docs/uml/source-files). The generation/promotion workflow builds all four projects, reconciles exact-build type metadata, runs promotion safety tests, promotes only manifest-owned output, and verifies generated-output drift. These pages are source-derived technical inventory; they are not a substitute for the required human-authored use-case pages.

**Verified diagram behavior:** consumers above the focal type, the focal card vertically centered, dependencies below, external/framework types to the right; compact cards show declaration kind/name, namespace, and a member-count hint; relationship labels are concise, type-conduit colors are identity-stable, receiving stubs are rotated 180 degrees, and the SVG canvas is opaque for readable labels. Source-backed cards link to a source file at an immutable commit SHA and line number. This is a one-hop neighborhood view, not a complete project graph or runtime trace.

**Current development package declarations:** Core `0.1.0`; Blazor `0.1.0`; WPF `0.1.0`; SVG `0.1.0-alpha.1`; Markdown `0.1.0` (new, development-only candidate; not release-approved). **Public NuGet versions last verified 2026-10-18:** Core `0.1.0-alpha.4`; Blazor `0.1.0-alpha.8`; WPF `0.1.0-alpha.6`. See [Core](https://www.nuget.org/packages/TheSingularityWorkshop.GUI.Core), [Blazor](https://www.nuget.org/packages/TheSingularityWorkshop.GUI.Blazor/), and [WPF](https://www.nuget.org/packages/TheSingularityWorkshop.GUI.WPF/). SVG publication status remains unverified. The mismatch must be reconciled by an explicit release-version decision; do not infer the desired channel or version.

**Latest four-package archive inspection (2026-10-22; implementation artifact, not selected release candidate):** downloaded and inspected [`gui-nuget-packages` from run 39863597646](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39863597646), outer ZIP SHA-256 `4940f032f59205043b413c31eb554234be9afe354e361db1a09e7b9a2680f865`. It contains exactly four `.nupkg` files: Core `0.1.0` (SHA-256 `721ed30e0d6d864b6e6c98a47fe8bd9963481c867b3443123c16aec3f356c9ce`), Blazor `0.1.0` (`254629d4f8d66b43cc25e458b3149827b3c8f3addd03a0d94b4541716b230ac0`), SVG `0.1.0-alpha.1` (`e8ced6f9cfee2dec2c195841eabaee9705b031b723230ee9cf93419db73b2e9d`), and WPF `0.1.0` (`ec2caabada7a261b03404c256414f005d9c089d53dc585c870d0ed4d63687bbe`). All four contain a README, matching DLL and XML documentation, MIT license expression, repository URL `https://github.com/TrentBest/TheSingularityWorkshop.GUI`, and repository commit `31f48f30625cd6d7a18b5e41169d7972fd5e2765`. Core targets `net8.0` and has no package dependencies; Blazor targets `net8.0` and depends on Core `0.1.0` plus ASP.NET Core Components/Web `8.0.31`; SVG targets `net8.0`, depends on Core `0.1.0`, and includes `docs/SVG_ADAPTER.md` plus the generated gallery; WPF targets `net8.0-windows7.0` and depends on Core `0.1.0`. No unexpected source/build files were present. These are verified implementation archives, not selected-candidate sign-off; published-version mismatch and the explicit release version/channel decision remain open.

**Still blocking release:** human-authored per-type UML/use-case pages and a consumer-facing canonical type-documentation pass; approved-scope candidate archive inspection and archive-only consumer verification against that exact candidate; release version/channel alignment; remaining hostile-input regression review; candidate-version WebPage/Blazor integration; and final owner approval. WPF archive-only consumption and SVG vocabulary-to-test coverage are verified for the current implementation, but not yet all release-candidate gates. The generated inventory is committed, but the generated pages are not claimed to complete the separate use-case documentation requirement. No release candidate has been selected, and publication remains disabled.

**Owner-approved scope and policy:** Core, Blazor, SVG, and WPF are included in the previously approved next package family; MIT is approved. GUI.Markdown is a fifth development candidate only and is not yet included in an approved release scope. Publication remains disabled until the exact candidate passes the hard gates and receives explicit approval. Older implementation snapshots and audit logs are intentionally not duplicated here; the current evidence and unresolved gates are recorded above and in the checklist below.

## 1. Decide what this release contains

- [ ] Decide the release version and channel for each approved package; record whether this is an alpha, preview, or stable release.
- [ ] Decide explicitly whether the new GUI.Markdown package joins the release scope; implementation and CI packing do not imply approval.
- [x] Scope decision: Core, Blazor, SVG, and WPF are all included in the next GUI package-family release.
- [x] WPF is included as the current initial renderer/builder package; do not imply adapter parity beyond the implementation and tests.
- [ ] Record the exact candidate commit and intended source branch. Release from the reviewed candidate only; do not infer release readiness from `development` alone.
- [ ] Confirm the intended public package IDs and version relationships:
  - `TheSingularityWorkshop.GUI.Core`
  - `TheSingularityWorkshop.GUI.Blazor`
  - `TheSingularityWorkshop.GUI.SVG`
  - `TheSingularityWorkshop.GUI.WPF` (only if included)
  - `TheSingularityWorkshop.GUI.Markdown` (development-only candidate; release-scope decision open)

## 2. Implementation and contract audit

- [ ] **Per-type documentation and UML coverage:** every declared production type in Core, Blazor, SVG, WPF, and (if approved) Markdown has a dedicated Markdown page and an embedded, source-grounded UML class-diagram SVG. XML API comments and packaged XML files do not satisfy this gate by themselves.
- [ ] A complete type/source/page/diagram inventory is checked against actual source declarations; internal and nested maintained types are included or explicitly dispositioned.
- [ ] Every type page documents purpose and architectural boundaries, relevant members and invariants, verified relationships, failure behavior, and representative tests.
- [ ] Every SVG has accessible title/description and a textual fallback; links and assets validate, and CI fails on missing pages/diagrams or a deliberate negative fixture.
- [ ] The diagram generation/maintenance path and source-to-diagram review are documented; no conceptual or invented relationship is presented as implementation fact.
- [ ] Record the exact commit and workflow run proving coverage before checking these items.



- [ ] Review Core for accidental platform dependencies and confirm the neutral-model boundary remains intact.
- [ ] Verify public API and XML documentation for all APIs intended to be consumed in this release.
- [ ] Review breaking changes and compatibility implications against the last published version of each package.
- [ ] Confirm adapter behavior is documented as implemented, tested, specified, or unresolved; do not present proposed roadmap items as shipped functionality.
- [ ] Confirm the shared contract tests cover the promised semantic invariants, and list remaining adapter-specific differences.
- [ ] Confirm duplicate-ID and depth-limit behavior is consistent with the documented adapter-boundary rules.
- [ ] Review property mapping, source/media handling, text, child order, identity, unsupported-property behavior, accessibility, and interaction/event behavior. Explicitly mark unsupported or unverified behavior rather than implying parity.
- [x] Reconcile the top-level README's Core-to-WPF status with current code. The README and Start Here guide now describe the tested initial WPF renderer accurately; the broader documentation consistency audit remains open below.
- [x] Audit cross-repository integration claims against workflow evidence. WebPage's NuGet-mode and repository-source jobs both passed on commit [`217cc4d`](https://github.com/TrentBest/WebPage/commit/217cc4dbc0312bc0ec005293cb70d29b961a5e2c), [run 39180999142](https://github.com/TrentBest/WebPage/actions/runs/39180999142). This proves the current published dependency set and source-integration path pass; it does not verify a future GUI candidate package version.

## 3. Tests and verification evidence

- [x] Run Core tests in Release configuration. Verified in [workflow run 39180369067](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39180369067) on commit `0f237f2`.
- [x] Run Blazor tests in Release configuration. Verified in [workflow run 39180369067](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39180369067) on commit `0f237f2`.
- [x] Run SVG tests in Release configuration. Verified in [workflow run 39180369067](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39180369067) on commit `0f237f2`.
- [x] Run shared adapter conformance tests in Release configuration. Verified in [workflow run 39180369067](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39180369067) on commit `0f237f2`.
- [x] Run WPF renderer tests on Windows; confirm the native test job actually executes, not just that the project compiles. The Windows `test-wpf` job passed in [workflow run 39180369067](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39180369067) on commit `0f237f2`.
- [x] Run the repository documentation-link checker. The workflow's `Check repository-local documentation links` step passed in [run 39180369067](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39180369067).
- [x] Regenerate the SVG feature gallery and verify it matches the committed artifact byte-for-byte. The generator and `cmp` verification passed in [run 39180369067](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39180369067).
- [ ] Build all in-scope projects in Release configuration with no unexpected warnings or errors.
- [ ] Record test counts, warnings/errors, workflow URL, and exact commit SHA. A local test result is not CI evidence; a green workflow only verifies the checks it actually ran.
- [ ] Review the full workflow result for the candidate commit and resolve every failure relevant to release.

## 4. Package metadata and artifact inspection

- [ ] Align the version in each in-scope project file with the intended release version. Investigate any mismatch between package declarations and documentation before packing.
- [ ] Inspect package IDs, target frameworks, authors, descriptions, repository metadata, MIT license, tags, readme configuration, and dependency versions.
- [ ] Ensure every approved package has an appropriate NuGet README and useful package-facing documentation. SVG explicitly packs a README, adapter guide, and generated gallery; verify this in the actual `.nupkg`. Review equivalent package documentation for Core, Blazor, WPF, and (if approved) Markdown.
- [ ] Pack each in-scope package from the candidate commit into a clean output directory.
- [ ] Inspect every `.nupkg` archive and its `.nuspec`: verify the intended files, framework assets, dependency groups/versions, and absence of accidental source, build output, secrets, or unrelated files.
- [ ] Verify package-to-package dependency versions are coherent and the dependency graph does not rely on uncommitted project references.
- [ ] Confirm the workflow packs every approved package; inspect each archive and ensure WPF remains Windows-targeted. The development workflow now also packs GUI.Markdown for verification, without selecting it for release.
- [x] Install each package from the produced artifacts into a clean consumer project targeting the supported framework(s), then compile and run a minimal representative use case. Core, Blazor, and SVG passed the workflow's clean .NET 8 consumer in [run 39180369067](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39180369067); this is not full WebPage integration.
- [ ] For Blazor, verify the documented renderer path in a real consumer host; for SVG, verify the package can render the documented sample without relying on repository-only files.
- [ ] Record package filenames, versions, hashes if used, and the artifact/workflow run from which they came.

## 5. Dependency and consumer compatibility

- [ ] Confirm the supported .NET target framework policy for the release and ensure it is stated consistently in package docs.
- [ ] Review Blazor's ASP.NET Core component dependency versions and verify they are appropriate for the intended consumer runtime.
- [ ] Test a clean restore with only the published/in-scope package dependencies available; no accidental dependence on sibling repository source should remain.
- [ ] Check downstream consumers that matter to this release, especially WebPage, against the explicitly selected candidate package versions. Baseline WebPage NuGet-mode and repository-source CI both passed on commit [`217cc4d`](https://github.com/TrentBest/WebPage/commit/217cc4dbc0312bc0ec005293cb70d29b961a5e2c), [run 39180999142](https://github.com/TrentBest/WebPage/actions/runs/39180999142), but that run uses WebPage's current published package versions rather than a not-yet-selected GUI candidate.
- [ ] Verify repository-source development mode and NuGet/package mode are clearly distinguished where applicable.
- [ ] Document known limitations and compatibility constraints instead of silently expanding the support promise.

## 6. Documentation and release communication

- [ ] Ensure README, `docs/START_HERE.md`, architecture guide, model guide, adapter guide, testing guide, roadmap, and package READMEs tell one consistent story.
- [ ] Update version examples and package installation instructions to the actual release versions.
- [ ] Ensure the SVG gallery and any advertised “living” examples are generated from the checked-in generator and validated in CI.
- [ ] Verify all local documentation links and package-included documentation paths.
- [ ] Distinguish current implementation from proposed Core contracts, including typed properties, lifecycle/execution, capability negotiation, semantic input, localization, accessibility, and broader spatial contracts.
- [ ] Add release notes describing shipped behavior, compatibility changes, known gaps, and migration steps where needed.
- [ ] Update the roadmap only for work whose implementation and evidence now justify a status change.

## 7. CI, publication safety, and release approval

- [ ] Confirm Linux checks and Windows WPF checks pass for the exact candidate commit.
- [ ] Confirm package artifacts are retained and correspond to that same commit.
- [ ] Confirm NuGet Trusted Publishing permissions/configuration are valid without enabling an unreviewed publish path.
- [ ] Keep `publish_nuget` disabled while readiness is being established. Do not remove the safety gate as part of routine readiness work.
- [ ] Review the exact packages and versions to be published and obtain explicit release approval.
- [ ] Merge/promote the reviewed candidate according to the repository's release policy, then verify the target branch and commit before publishing.
- [ ] Publish only after approval and only the inspected artifacts; verify each package/version on NuGet.org after publication.
- [ ] If publication is not authorized or fails, leave the publish gate disabled and record the outcome without claiming release completion.

## Release decision record

Complete this section for each candidate.

- Candidate commit:
- Intended release channel:
- Package IDs and versions:
- CI workflow run:
- Package inspection / clean-consumer evidence:
- Known limitations accepted for this release:
- Remaining unchecked hard gates:
- Release decision: **Not reviewed / Ready for approval / Approved / Published**
- Approval and publication evidence:

A package is ready only when all hard gates for the selected package scope are checked, exceptions are explicitly accepted, and the exact candidate has been reviewed. An unchecked item is not implicitly waived.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>


## Development validation evidence — 2026-11-23

[Package GUI run 45097249375](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/45097249375) completed successfully on source revision `644c7a0c58665f16199da7181b392162475c99f8`. Core, Blazor, Markdown, SVG, shared adapter conformance, WPF, and the Bot Studio sample passed. All five development package archives passed metadata checks, and a clean archive-only consumer restored and exercised the packed packages. The Windows WPF lane also passed.

The workflow uploaded package artifacts for inspection and **skipped `publish_nuget`**. This evidence does not change the approved release scope: GUI.Markdown remains a development-only candidate until explicitly approved, and no NuGet package was published.
