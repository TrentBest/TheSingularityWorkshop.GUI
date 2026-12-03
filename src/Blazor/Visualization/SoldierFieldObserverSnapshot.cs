using System;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>A versioned observer snapshot accepted by the Soldier Field Visualize runner.</summary>
public sealed record SoldierFieldObserverSnapshot(
    int SchemaVersion,
    string SceneId,
    string ObserverId,
    string CoordinateSpaceId,
    double[] Position,
    double[] Orientation,
    SoldierFieldPerspectiveProjection Projection,
    SoldierFieldViewportSnapshot Viewport);

/// <summary>Perspective projection values expressed in the units required by Visualize v1.</summary>
public sealed record SoldierFieldPerspectiveProjection(
    string Kind,
    double VerticalFieldOfViewRadians,
    double Near,
    double Far);

/// <summary>Host-measured logical viewport dimensions for Visualize v1.</summary>
public sealed record SoldierFieldViewportSnapshot(double Width, double Height);

/// <summary>Maps GUI semantic observer and viewport state to the Visualize Soldier Field v1 contract.</summary>
public static class SoldierFieldObserverStateMapper
{
    /// <summary>The stable scene identity exposed by the Visualize Soldier Field runner.</summary>
    public const string SceneId = "soldier-field.exoskeleton";

    /// <summary>The only coordinate space accepted by the Visualize Soldier Field runner.</summary>
    public const string CoordinateSpaceId = "soldier-field.world";

    /// <summary>Maps supported GUI state without inventing coordinate transforms or projection behavior.</summary>
    public static bool TryMap(
        GuiObserverState observer,
        GuiViewportMetrics viewport,
        out SoldierFieldObserverSnapshot? snapshot,
        out string? error)
    {
        ArgumentNullException.ThrowIfNull(observer);
        ArgumentNullException.ThrowIfNull(viewport);
        snapshot = null;
        error = null;

        if (!IsVisualizeIdentifier(observer.ObserverId))
        {
            error = "Observer ID must use the stable identifier characters accepted by Visualize v1.";
            return false;
        }

        if (!string.Equals(observer.SceneId, SceneId, StringComparison.Ordinal))
        {
            error = $"Observer scene '{observer.SceneId}' does not match Visualize scene '{SceneId}'.";
            return false;
        }

        if (!string.Equals(observer.Position.CoordinateSpaceId, CoordinateSpaceId, StringComparison.Ordinal))
        {
            error = $"Observer coordinates must already be expressed in '{CoordinateSpaceId}'.";
            return false;
        }

        if (!string.Equals(viewport.ObserverId, observer.ObserverId, StringComparison.Ordinal))
        {
            error = "Viewport metrics must reference the observer being mapped.";
            return false;
        }

        if (observer.Projection != GuiProjectionKind.Perspective)
        {
            error = "Visualize Soldier Field v1 supports perspective projection only.";
            return false;
        }

        var fovRadians = observer.VerticalFieldOfViewDegrees!.Value * (Math.PI / 180d);
        if (!double.IsFinite(fovRadians) || fovRadians <= 0.1d || fovRadians >= 2.8d)
        {
            error = "Visualize Soldier Field v1 requires vertical field of view in radians between 0.1 and 2.8.";
            return false;
        }

        snapshot = new SoldierFieldObserverSnapshot(
            SchemaVersion: 1,
            SceneId: SceneId,
            ObserverId: observer.ObserverId,
            CoordinateSpaceId: CoordinateSpaceId,
            Position: [observer.Position.X, observer.Position.Y, observer.Position.Z],
            Orientation: [observer.Orientation.X, observer.Orientation.Y, observer.Orientation.Z, observer.Orientation.W],
            Projection: new SoldierFieldPerspectiveProjection(
                "perspective", fovRadians, observer.NearClip, observer.FarClip),
            Viewport: new SoldierFieldViewportSnapshot(viewport.Width, viewport.Height));
        return true;
    }

    private static bool IsVisualizeIdentifier(string value)
    {
        if (string.IsNullOrEmpty(value) || value.Length > 128 ||
            !IsIdentifierStart(value[0]))
            return false;

        for (var index = 1; index < value.Length; index++)
        {
            var character = value[index];
            if (!IsIdentifierStart(character) && character is not '.' and not '_' and not ':' and not '-')
                return false;
        }

        return true;
    }

    private static bool IsIdentifierStart(char value)
        => value is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9';
}
