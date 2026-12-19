# Accessibility and alternate-presentation contract

## Purpose and ownership

GUI owns the renderer-neutral meaning needed to make an interface understandable and operable through more than one presentation mode. It does not own operating-system accessibility policy, assistive-technology behavior, physical input acquisition, focus arbitration across windows, or host authorization.

`GuiAccessibilitySemantics` is an immutable optional value on `GuiNode`. It currently carries:

| Field | Meaning |
|---|---|
| `AccessibleName` | Concise name announced for the node |
| `Description` | Longer explanatory text |
| `Role` | Platform-neutral role hint for adapter translation |
| `IsHidden` | Exclude the node from presentation and accessibility navigation |
| `IsFocusable` | Optional explicit focusability intent |
| `TabIndex` | Optional explicit tab-order index; requires `IsFocusable: true` |

A hidden node cannot be focusable. A tab index is accepted only when focusability is explicitly enabled. The value is immutable and can be authored through `GuiBuilder.WithAccessibility(...)` or the `GuiNode` constructor.

## Adapter manifestations

- **Blazor:** emits ARIA name/description/role, `aria-hidden`, the HTML `hidden` attribute, and `tabindex`. Native text/select/toggle controls retain their native element semantics; the typed accessible name overrides the fallback label.
- **WPF:** maps name and description to `AutomationProperties`, focusability to `Focusable`/`IsTabStop`, tab order to `KeyboardNavigation`, and hidden state to collapsed visibility. WPF's UI Automation control type is derived from the native element; the platform-neutral `Role` hint is not currently translated because WPF does not expose a supported setter for localized control type in this adapter.
- **SVG:** serializes role, accessible name/description, focusability and tab order on a semantic group. Hidden nodes are omitted from the serialized drawing.

These are adapter mappings, not a guarantee of identical platform behavior. In particular, SVG output is a static document and does not create an interactive keyboard-operable control. The current SVG adapter omits hidden nodes rather than preserving them as hidden metadata.

## Current evidence and remaining work

The implementation and cross-adapter tests are present on the active PR #109 candidate. Their exact-head CI result must be checked before this increment is called validated.

Still open:

- Accessible relationships such as labelled-by/described-by references, grouping, live regions, error association and table/grid navigation.
- A complete role vocabulary and validation against platform role taxonomies.
- Focus order across dynamic content, focus restoration, modal containment, roving tab index and focus-visible presentation.
- Keyboard command vocabulary and host-owned routing from key observations to semantic actions.
- Screen-reader/browser/OS acceptance with representative assistive technologies.
- Localization, bidirectional text, scalable typography, contrast and reduced-motion preferences.
- A meaningful non-visual and non-pointer alternate presentation for spatial/world-space GUI.
- A shared adapter capability/conformance matrix that reports unsupported semantics rather than silently degrading them.

The host remains responsible for deciding whether an action is allowed and for executing it. Accessibility metadata never grants command authority.