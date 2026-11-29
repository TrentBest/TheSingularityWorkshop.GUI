using System;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>
/// A normalized quaternion describing orientation independently of a rendering platform.
/// </summary>
public readonly record struct GuiOrientation
{
    /// <summary>Creates a normalized quaternion orientation.</summary>
    public GuiOrientation(double x, double y, double z, double w)
    {
        if (!double.IsFinite(x))
            throw new ArgumentOutOfRangeException(nameof(x), "Orientation components must be finite.");
        if (!double.IsFinite(y))
            throw new ArgumentOutOfRangeException(nameof(y), "Orientation components must be finite.");
        if (!double.IsFinite(z))
            throw new ArgumentOutOfRangeException(nameof(z), "Orientation components must be finite.");
        if (!double.IsFinite(w))
            throw new ArgumentOutOfRangeException(nameof(w), "Orientation components must be finite.");

        var lengthSquared = x * x + y * y + z * z + w * w;
        if (!double.IsFinite(lengthSquared) || Math.Abs(lengthSquared - 1d) > 1e-6)
            throw new ArgumentException("Orientation quaternion must have unit length.");

        X = x;
        Y = y;
        Z = z;
        W = w;
    }

    /// <summary>Gets the X component.</summary>
    public double X { get; }

    /// <summary>Gets the Y component.</summary>
    public double Y { get; }

    /// <summary>Gets the Z component.</summary>
    public double Z { get; }

    /// <summary>Gets the W component.</summary>
    public double W { get; }

    /// <summary>Gets whether this value is a finite unit quaternion.</summary>
    public bool IsValid =>
        double.IsFinite(X) && double.IsFinite(Y) &&
        double.IsFinite(Z) && double.IsFinite(W) &&
        double.IsFinite(X * X + Y * Y + Z * Z + W * W) &&
        Math.Abs(X * X + Y * Y + Z * Z + W * W - 1d) <= 1e-6;

    /// <summary>Gets the identity orientation.</summary>
    public static GuiOrientation Identity { get; } = new(0d, 0d, 0d, 1d);
}
