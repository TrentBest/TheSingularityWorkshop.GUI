using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>Readiness and capability snapshot reported by the embedded Visualize runner.</summary>
public sealed record SoldierFieldObserverCapabilities(
    int SchemaVersion,
    string SceneId,
    string CoordinateSpaceId,
    string Status,
    IReadOnlyDictionary<string, string> Capabilities,
    string? ActiveObserverId,
    int ObserverCount,
    string? Error)
{
    /// <summary>
    /// Converts the renderer's live report into GUI capability semantics.
    /// Only renderer-reported observer pose and perspective projection are advertised after Visualize reports ready.
    /// </summary>
    /// <remarks>
    /// This mapping intentionally covers only capabilities reported by Visualize. The host reports
    /// its own measured pointer-capture and resize-observation behavior independently; hit testing,
    /// world projection, and simultaneous multi-view are not inferred from this renderer snapshot.
    /// </remarks>
    public GuiViewportCapabilities ToGuiViewportCapabilities(string adapterId, string viewportId)
    {
        if (!string.Equals(Status, "ready", StringComparison.Ordinal) ||
            SchemaVersion != 1 ||
            !string.Equals(SceneId, SoldierFieldObserverStateMapper.SceneId, StringComparison.Ordinal) ||
            !string.Equals(CoordinateSpaceId, SoldierFieldObserverStateMapper.CoordinateSpaceId, StringComparison.Ordinal))
            return new GuiViewportCapabilities(adapterId, viewportId);

        var supported = new List<GuiViewportCapability>();
        var unsupported = new List<GuiViewportCapability>();
        AddReportedCapability("observerPoseUpdate", GuiViewportCapability.ObserverPoseUpdates, supported, unsupported);
        AddReportedCapability("perspectiveProjection", GuiViewportCapability.PerspectiveProjection, supported, unsupported);
        AddReportedCapability("orthographicProjection", GuiViewportCapability.OrthographicProjection, supported, unsupported);

        return new GuiViewportCapabilities(adapterId, viewportId, supported, unsupported);
    }

    private void AddReportedCapability(
        string reportKey,
        GuiViewportCapability capability,
        ICollection<GuiViewportCapability> supported,
        ICollection<GuiViewportCapability> unsupported)
    {
        if (Capabilities is null || !Capabilities.TryGetValue(reportKey, out var value))
            return;

        if (string.Equals(value, "supported", StringComparison.Ordinal))
            supported.Add(capability);
        else if (string.Equals(value, "unsupported", StringComparison.Ordinal))
            unsupported.Add(capability);
    }
}

/// <summary>Result returned by a Visualize observer operation.</summary>
public sealed record SoldierFieldObserverOperationResult(bool Accepted, string Status, string? Error);

/// <summary>
/// Blazor JS-interop client for the same-origin Soldier Field observer API.
/// </summary>
/// <remarks>
/// This client maps GUI semantic state to the Visualize v1 contract. Visualize retains ownership
/// of camera application and projection. The host must provide an iframe served from the same
/// origin, measure its viewport, and separately own pointer capture, hit testing, coordinate
/// projection, authorization, and domain mutation. No capability is inferred from UI presence.
/// </remarks>
public sealed class SoldierFieldObserverClient : IAsyncDisposable
{
    private const string ModulePath = "./_content/TheSingularityWorkshop.GUI.Blazor/js/soldier-field-observer.js";
    private readonly IJSRuntime _jsRuntime;
    private IJSObjectReference? _module;
    private ElementReference _iframe;
    private bool _initialized;
    private bool _disposed;

    /// <summary>Creates a client using the host's Blazor JS runtime.</summary>
    public SoldierFieldObserverClient(IJSRuntime jsRuntime)
        => _jsRuntime = jsRuntime ?? throw new ArgumentNullException(nameof(jsRuntime));

    /// <summary>Loads the bridge module and associates it with a same-origin runner iframe.</summary>
    public async ValueTask InitializeAsync(ElementReference iframe, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _iframe = iframe;
        _module ??= await _jsRuntime.InvokeAsync<IJSObjectReference>(
            "import", cancellationToken, ModulePath);
        _initialized = true;
    }

    /// <summary>Waits for the embedded runner to report a ready WebGPU observer API.</summary>
    public ValueTask<SoldierFieldObserverCapabilities> WaitUntilReadyAsync(
        TimeSpan timeout,
        CancellationToken cancellationToken = default)
    {
        EnsureInitialized();
        if (timeout <= TimeSpan.Zero || timeout > TimeSpan.FromMinutes(2))
            throw new ArgumentOutOfRangeException(nameof(timeout), "Timeout must be greater than zero and no more than two minutes.");

        return _module!.InvokeAsync<SoldierFieldObserverCapabilities>(
            "waitForReady", cancellationToken, _iframe, checked((int)timeout.TotalMilliseconds));
    }

    /// <summary>Reads the current readiness and capability report from the embedded runner.</summary>
    public ValueTask<SoldierFieldObserverCapabilities> GetCapabilitiesAsync(
        CancellationToken cancellationToken = default)
    {
        EnsureInitialized();
        return _module!.InvokeAsync<SoldierFieldObserverCapabilities>(
            "getCapabilities", cancellationToken, _iframe);
    }

    /// <summary>Reads a validated renderer-owned observer snapshot without changing the active camera.</summary>
    public ValueTask<SoldierFieldObserverSnapshot?> GetObserverStateAsync(
        string observerId,
        CancellationToken cancellationToken = default)
    {
        EnsureInitialized();
        ArgumentException.ThrowIfNullOrWhiteSpace(observerId);
        return _module!.InvokeAsync<SoldierFieldObserverSnapshot?>(
            "getObserverState", cancellationToken, _iframe, observerId);
    }

    /// <summary>Maps and submits a GUI observer snapshot using host-measured viewport dimensions.</summary>
    public ValueTask<SoldierFieldObserverOperationResult> SetObserverStateAsync(
        GuiObserverState observer,
        GuiViewportMetrics viewport,
        CancellationToken cancellationToken = default)
    {
        EnsureInitialized();
        if (!SoldierFieldObserverStateMapper.TryMap(observer, viewport, out var snapshot, out var error))
            return ValueTask.FromResult(new SoldierFieldObserverOperationResult(false, "unsupported", error));

        return _module!.InvokeAsync<SoldierFieldObserverOperationResult>(
            "setObserverState", cancellationToken, _iframe, snapshot);
    }

    /// <summary>
    /// Updates only the viewport dimensions of an existing renderer-owned observer snapshot.
    /// The current pose and projection are read back from Visualize and preserved unchanged.
    /// </summary>
    public ValueTask<SoldierFieldObserverOperationResult> UpdateViewportAsync(
        string observerId,
        double width,
        double height,
        CancellationToken cancellationToken = default)
    {
        EnsureInitialized();
        ArgumentException.ThrowIfNullOrWhiteSpace(observerId);
        if (!double.IsFinite(width) || width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Viewport width must be positive and finite.");
        if (!double.IsFinite(height) || height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height), "Viewport height must be positive and finite.");

        return _module!.InvokeAsync<SoldierFieldObserverOperationResult>(
            "updateViewport", cancellationToken, _iframe, observerId, width, height);
    }

    /// <summary>Selects a previously registered observer in this runner instance.</summary>
    public ValueTask<SoldierFieldObserverOperationResult> SelectObserverAsync(
        string observerId,
        CancellationToken cancellationToken = default)
    {
        EnsureInitialized();
        ArgumentException.ThrowIfNullOrWhiteSpace(observerId);
        return _module!.InvokeAsync<SoldierFieldObserverOperationResult>(
            "selectObserver", cancellationToken, _iframe, observerId);
    }

    private void EnsureInitialized()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (!_initialized || _module is null)
            throw new InvalidOperationException("Initialize the observer client with the runner iframe before invoking it.");
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;
        _disposed = true;
        if (_module is not null)
        {
            try
            {
                await _module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // The Blazor circuit is already gone; there is no live JS module to release.
            }
        }
    }
}
