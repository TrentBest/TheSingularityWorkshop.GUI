<!-- The Singularity Workshop animated moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="900" />
  </a>
</p>

<p align="center">
  <a href="https://coderlegion.com/user/The+Singularity+Workshop">
    <img src="https://coderlegion.com/cl_badge_logo1.png" alt="The Singularity Workshop on CoderLegion" height="42" />
  </a>
  &nbsp;&nbsp;
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/workflows/sith-policy.yml">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/master/assets/sith-policy.svg" alt="Sith Policy branch compliance badge" width="440" />
  </a>
</p>

# Can an Article Host GUI?

This is a minimal compatibility test for interactive HTML inside a CoderLegion article.

The objective is not to embed another website, launch an external application, or demonstrate a finished Workshop experience. The objective is to determine whether the article renderer preserves a native HTML control and allows its event handler to execute.

## Test 01 — button to dialog

Click the button. A native HTML dialog should open in place, displaying **Hello Workshop!**. Close it using the dialog's close button.

<button type="button" onclick="document.getElementById('workshop-hello-dialog').showModal()" style="padding:10px 16px;border:1px solid #4aa3c7;border-radius:8px;background:#102b3a;color:#e8f7ff;font-weight:600;cursor:pointer;">
  Open Workshop
</button>

<dialog id="workshop-hello-dialog" style="max-width: min(420px, 85vw);padding:24px;border:1px solid #4aa3c7;border-radius:12px;background:#0b1722;color:#e8f7ff;box-shadow:0 18px 60px #0009;">
  <h2>Hello Workshop!</h2>
  <p>The button event ran, and the browser opened this dialog inside the article.</p>
  <button type="button" onclick="document.getElementById('workshop-hello-dialog').close()" style="padding:8px 14px;border:1px solid #4aa3c7;border-radius:7px;background:#17394b;color:#fff;cursor:pointer;">
    Close
  </button>
</dialog>

## What this test tells us

There are three distinct outcomes:

1. **The button and dialog both work.** The article preserves the HTML elements and permits the inline event handlers needed for this interaction.
2. **The button appears, but clicking does nothing.** The markup survived, but the event handler may have been removed or blocked by the platform's content-security policy.
3. **The button or dialog is missing.** The editor or article renderer sanitized the relevant HTML.

This first probe intentionally uses the browser's native `<dialog>` element and inline `onclick` handlers. It has no external dependencies, iframe, script library, network request, or separate application host.

A successful result would establish a small but useful foundation: GUI behavior can execute in the article's own document. The next test can then add state and richer interaction incrementally. If this fails, the next experiment should isolate whether CoderLegion allows HTML elements but blocks inline handlers, rather than adding complexity.

## Scope

This is a compatibility probe, not a claim that arbitrary scripts or complete applications are supported. The result must be observed in the published article, not inferred from how the markup looks in the editor.

---

<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop" width="520" />
  </a>
</p>

<p align="center">
  **[The Singularity Workshop GUI](https://github.com/TrentBest/TheSingularityWorkshop.GUI)** · **[CoderLegion profile](https://coderlegion.com/user/The+Singularity+Workshop)**
</p>

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/workflows/sith-policy.yml">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/master/assets/sith-policy.svg" alt="Sith Policy branch compliance badge" width="360" />
  </a>
</p>

**AI elbow grease and Jazz hands.**
