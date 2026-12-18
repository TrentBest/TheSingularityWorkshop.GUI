<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# GUI Pages deployment protocol

This document describes the operator boundary for the GUI Observatory hosted at
[trentbest.github.io/TheSingularityWorkshop.GUI](https://trentbest.github.io/TheSingularityWorkshop.GUI/).

## Two separate operations

The Pages workflow deliberately separates producing a candidate site from publishing it.

| Event | Build and validate artifact | Deploy to GitHub Pages |
|---|---:|---:|
| Push to `development` | Yes | Yes, after build succeeds (owner-authorized) |
| Pull request targeting `development` | Yes | No |
| Manual dispatch with `deploy=false` | Yes | No |
| Manual dispatch on `development` with `deploy=true` | Yes | Yes, after build succeeds |

A green build means the site artifact passed the repository's build and resource checks.
It does not by itself mean the site was published. A push to `development` is the
owner-authorized automatic publication path: the deploy job becomes eligible only after
the build succeeds. A skipped deploy job is expected for pull requests and manual
dispatches where the input remains false.

## Publishing procedure

A push to `development` is the normal owner-authorized publication path. A maintainer
can also request a manual build/deploy run when an explicit rerun is useful:

1. Open **Actions** in the GUI repository.
2. Select **Build and deploy GUI showcase**.
3. Select **Run workflow** and choose the `development` branch.
4. Review the selected branch and workflow run context.
5. Set **Authorize deployment of this Pages artifact from development** to true.
6. Start the workflow and verify that the build job succeeds before the deploy job runs.
7. Inspect the deployment result and then verify the hosted experience separately.

The manual-dispatch authorization input defaults to false. Do not treat a pull-request
check or a manual dispatch with the default input as permission to publish.

This is an explicit workflow dispatch boundary for manual runs. The owner-authorized
push path is separately encoded in the workflow condition. It is not a claim that every
person with repository write access has an independent environment approval requirement;
any additional GitHub Environment protection must be configured and verified separately.

## Build provenance

The showcase includes the Visualize Soldier Field WebGPU experience. The Pages workflow
checks out Visualize at the immutable source revision recorded in the workflow's
`VISUALIZE_SOURCE_SHA`, verifies that the checked-out commit matches that value, and
writes the exact revision to:

`visualization-lab/source-revision.txt`

Changing this pin is a source update and requires reviewing the new Visualize commit
and its evidence. The GUI build must not silently follow the Visualize `development`
branch.

The caller builds and validates the Pages artifact before invoking the pinned reusable
CiAi deployment workflow. The reusable workflow reference is an immutable commit SHA;
do not replace it with a floating branch or tag without reviewing that dependency.

## Artifact evidence manifest

Every uploaded Pages artifact includes `build-evidence.json`. The workflow writes it
from the GitHub Actions context and the immutable Visualize source pin. It records:

- the GUI source commit SHA, ref, and triggering event;
- the workflow name, run ID, attempt, and canonical run URL; and
- the exact Visualize source SHA assembled into the browser lab.

The artifact validator checks the manifest schema, repository identity, full commit
identifiers, and consistency of the workflow URL. The Observatory header reads this
manifest and links directly to the producing workflow run. If the manifest cannot be
loaded or validated by the browser, the header reports that evidence is unavailable;
it does not fall back to an “online” or “healthy” claim.

The manifest is provenance for an artifact that passed the build's validation and
upload sequence. It is not a deployment receipt, public-route probe, browser acceptance
result, or device/GPU compatibility report. Those remain separate evidence domains.
A visitor seeing a valid manifest can identify the source checkpoint and inspect the
workflow, but cannot infer that the currently served page is the newest artifact unless
publication and live-route verification are independently established.

## What validation establishes

The build checks include:

- the GUI.SVG gallery is generated from the actual adapter and matches its committed
  reference artifact;
- the pinned Visualize renderer policy test passes and required runner assets exist;
- required Observatory, capability atlas, lab, badges, SVG, and demonstration files
  are present in the assembled artifact; and
- `scripts/validate-pages.py` confirms that local HTML resource references resolve
  within the Pages artifact, local HTML fragment links resolve to real IDs, and IDs
  are unique within each HTML page. Its focused regression tests run in CI.

These checks do not establish browser/device WebGPU compatibility or prove that camera
gestures work on a visitor's hardware. Those require separate browser/device acceptance.

## Safety boundaries

- Pull requests never publish the site.
- A push to `development` may publish only after the build and validation jobs succeed,
  under the owner's standing authorization for this repository.
- A manually requested deployment occurs only from `development` with `deploy=true`.
- A failed build prevents the deploy job from running.
- No package release or NuGet publication is implied by a Pages deployment.
- The `master` branch remains the prior published/released state; this workflow
  operates from `development`.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI" aria-label="Visit The Singularity Workshop GUI repository">
    <img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" />
  </a><br />
  <strong>The Singularity Workshop · GUI</strong><br />
  <em>Making software meaning visible to people.</em><br />
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI">Repository</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/START_HERE.md">Explore GUI</a> · <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues">Issues and ideas</a>
</p>


## Owner-authorized development publication

The repository owner has explicitly authorized the GUI Pages experience to publish from `development` without a separate per-run approval. The Pages workflow therefore deploys a successfully validated artifact after a push to `development`. Pull requests remain build/validation only. Manual dispatch remains available for an explicitly requested build/deploy run. This permission applies to GUI Pages publication only; it does not authorize package releases, branch promotion, or deployment of another repository.
