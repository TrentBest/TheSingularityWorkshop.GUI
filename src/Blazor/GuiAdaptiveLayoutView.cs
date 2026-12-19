using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.JSInterop;

namespace TheSingularityWorkshop.Workshop.Gui;

/// <summary>
/// Hosts a semantic GUI tree in a measured Blazor container and automatically replans it
/// when the container's usable CSS-pixel content box changes.
/// </summary>
/// <remarks>
/// The component owns only the browser measurement/plan/render loop. The host still owns
/// semantic state, safe-area deductions outside this element, intrinsic text measurements,
/// command authorization, and any hosted scene surface. Zero-sized (hidden) measurements
/// are ignored until the container becomes measurable.
/// </remarks>
public sealed class GuiAdaptiveLayoutView : ComponentBase, IAsyncDisposable
{
    private const string ObserverModulePath = "./_content/TheSingularityWorkshop.GUI.Blazor/gui-layout-observer.js";

    private ElementReference _container;

    [Inject]
    private IJSRuntime JS { get; set; } = default!;
    private IJSObjectReference? _module;
    private IJSObjectReference? _observer;
    private DotNetObjectReference<GuiAdaptiveLayoutView>? _self;
    private double _width;
    private double _height;
    private GuiLayoutPlan? _plan;
    private bool _disposed;

    /// <summary>Gets or sets the semantic tree to lay out.</summary>
    [Parameter, EditorRequired]
    public GuiNode Root { get; set; } = default!;

    /// <summary>Gets or sets the stable viewport identity. Defaults to the root node ID.</summary>
    [Parameter]
    public string? ViewportId { get; set; }

    /// <summary>Gets or sets the identity of the observer presented in this viewport.</summary>
    [Parameter]
    public string ObserverId { get; set; } = "primary";

    /// <summary>Gets or sets optional host-measured intrinsic sizes keyed by semantic node ID.</summary>
    [Parameter]
    public IReadOnlyDictionary<string, GuiIntrinsicSize>? IntrinsicSizes { get; set; }

    /// <summary>Gets or sets the optional host-owned renderer for semantic Viewport nodes.</summary>
    [Parameter]
    public Func<GuiNode, RenderFragment?>? HostedSurfaceRenderer { get; set; }

    /// <summary>Gets the latest positive content-box width in CSS pixels, or zero before measurement.</summary>
    public double MeasuredWidth => _width;

    /// <summary>Gets the latest positive content-box height in CSS pixels, or zero before measurement.</summary>
    public double MeasuredHeight => _height;

    /// <summary>Gets the most recent plan, or null while the host element is hidden/unmeasured.</summary>
    public GuiLayoutPlan? CurrentPlan => _plan;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        ArgumentNullException.ThrowIfNull(Root);
        ArgumentException.ThrowIfNullOrWhiteSpace(ObserverId);
        if (_width > 0d && _height > 0d)
            Replan();
    }

    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "div");
        builder.AddAttribute(1, "data-gui-adaptive-layout", "true");
        builder.AddAttribute(2, "data-gui-layout-state", _plan is null ? "awaiting-measurement" : "measured");
        builder.AddAttribute(3, "style",
            "position:relative;width:100%;height:100%;min-width:0;min-height:0;overflow:visible;");
        builder.AddElementReferenceCapture(4, element => _container = element);
        if (_plan is not null)
        {
            var fragment = HostedSurfaceRenderer is null
                ? BlazorGuiLayoutRenderer.Render(Root, _plan)
                : BlazorGuiLayoutRenderer.Render(Root, _plan, HostedSurfaceRenderer);
            builder.AddContent(5, fragment);
        }
        builder.CloseElement();
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender || _disposed)
            return;

        _module = await JS.InvokeAsync<IJSObjectReference>("import", ObserverModulePath);
        _self = DotNetObjectReference.Create(this);
        _observer = await _module.InvokeAsync<IJSObjectReference>(
            "observe", _container, _self);
    }

    /// <summary>Receives a browser ResizeObserver measurement for this component's content box.</summary>
    [JSInvokable]
    public Task OnViewportResized(double width, double height)
    {
        if (_disposed)
            return Task.CompletedTask;
        if (!double.IsFinite(width) || !double.IsFinite(height) || width <= 0d || height <= 0d)
            return Task.CompletedTask;
        if (Math.Abs(width - _width) < 0.01d && Math.Abs(height - _height) < 0.01d)
            return Task.CompletedTask;

        _width = width;
        _height = height;
        Replan();
        return InvokeAsync(StateHasChanged);
    }

    private void Replan()
    {
        if (_width <= 0d || _height <= 0d)
        {
            _plan = null;
            return;
        }

        _plan = GuiLayoutPlanner.Create(
            Root,
            new GuiViewportMetrics(ViewportId ?? Root.Id, ObserverId, _width, _height),
            IntrinsicSizes);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;
        _disposed = true;

        if (_observer is not null)
        {
            try { await _observer.InvokeVoidAsync("dispose"); }
            catch (JSDisconnectedException) { }
            try { await _observer.DisposeAsync(); }
            catch (JSDisconnectedException) { }
        }

        if (_module is not null)
        {
            try { await _module.DisposeAsync(); }
            catch (JSDisconnectedException) { }
        }

        _self?.Dispose();
    }
}
