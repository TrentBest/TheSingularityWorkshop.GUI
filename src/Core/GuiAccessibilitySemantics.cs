using System;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>
/// Immutable, platform-neutral accessibility intent for a semantic GUI node.
/// Adapters translate this intent into their native accessibility and focus systems.
/// </summary>
public sealed class GuiAccessibilitySemantics
{
    /// <summary>Creates validated accessibility intent.</summary>
    public GuiAccessibilitySemantics(
        string? accessibleName = null,
        string? description = null,
        string? role = null,
        bool isHidden = false,
        bool? isFocusable = null,
        int? tabIndex = null)
    {
        if (accessibleName is not null && string.IsNullOrWhiteSpace(accessibleName))
            throw new ArgumentException("Accessible name must be non-empty when supplied.", nameof(accessibleName));
        if (description is not null && string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Accessibility description must be non-empty when supplied.", nameof(description));
        if (role is not null && string.IsNullOrWhiteSpace(role))
            throw new ArgumentException("Accessibility role must be non-empty when supplied.", nameof(role));
        if (isHidden && isFocusable == true)
            throw new ArgumentException("A hidden GUI node cannot be focusable.", nameof(isFocusable));
        if (tabIndex.HasValue && isFocusable != true)
            throw new ArgumentException("A tab index requires explicit focusability.", nameof(tabIndex));

        AccessibleName = accessibleName;
        Description = description;
        Role = role;
        IsHidden = isHidden;
        IsFocusable = isFocusable;
        TabIndex = tabIndex;
    }

    /// <summary>Gets the accessible name announced by assistive technology.</summary>
    public string? AccessibleName { get; }
    /// <summary>Gets the longer accessible description.</summary>
    public string? Description { get; }
    /// <summary>Gets the semantic role hint, interpreted by each platform adapter.</summary>
    public string? Role { get; }
    /// <summary>Gets whether the node is omitted from visual presentation and accessibility navigation.</summary>
    public bool IsHidden { get; }
    /// <summary>Gets the optional explicit keyboard-focusability intent.</summary>
    public bool? IsFocusable { get; }
    /// <summary>Gets the optional tab-order index; only valid when focusability is explicitly true.</summary>
    public int? TabIndex { get; }
}
