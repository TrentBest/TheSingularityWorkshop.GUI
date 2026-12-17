using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.WPF;

/// <summary>
/// Hosts a semantic GUI tree in WPF and replans it whenever the host's usable size changes.
/// </summary>
/// <remarks>
/// The host measures its WPF content area in device-independent units and owns the resize
/// lifecycle. Core remains renderer-neutral; <see cref="WpfGuiLayoutRenderer"/> manifests each
/// resulting plan. Text measurement and domain-command authorization remain host responsibilities.
/// A zero-sized or collapsed host does not produce a plan; a later positive size triggers planning.
/// </remarks>
public sealed class WpfGuiAdaptiveLayoutView : ContentControl
{
    private readonly GuiNode _root;
    private readonly string _viewportId;
    private readonly string _observerId;
    private readonly IReadOnlyDictionary<string, GuiIntrinsicSize>? _intrinsicSizes;
    private readonly Action<string>? _commandDispatcher;
    private readonly Action<string, string?>? _controlDispatcher;
    private double _lastWidth = double.NaN;
    private double _lastHeight = double.NaN;

    /// <summary>Creates a host that measures, replans, and manifests the supplied semantic tree.</summary>
    public WpfGuiAdaptiveLayoutView(
        GuiNode root,
        string viewportId,
        string observerId,
        IReadOnlyDictionary<string, GuiIntrinsicSize>? intrinsicSizes = null,
        Action<string>? commandDispatcher = null,
        Action<string, string?>? controlDispatcher = null)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentException.ThrowIfNullOrWhiteSpace(viewportId);
        ArgumentException.ThrowIfNullOrWhiteSpace(observerId);

        _root = root;
        _viewportId = viewportId;
        _observerId = observerId;
        _intrinsicSizes = intrinsicSizes;
        _commandDispatcher = commandDispatcher;
        _controlDispatcher = controlDispatcher;

        SizeChanged += OnSizeChanged;
        Loaded += OnLoaded;
    }

    /// <summary>Gets the most recent plan, or null until the host has a positive usable size.</summary>
    public GuiLayoutPlan? CurrentPlan { get; private set; }

    /// <summary>Gets the stable viewport identity used for each plan.</summary>
    public string ViewportId => _viewportId;

    /// <summary>Gets the observer identity used for each plan.</summary>
    public string ObserverId => _observerId;

    private void OnLoaded(object sender, RoutedEventArgs args) => ReplanForCurrentSize();

    private void OnSizeChanged(object sender, SizeChangedEventArgs args) => ReplanForCurrentSize();

    private void ReplanForCurrentSize()
    {
        var width = ActualWidth;
        var height = ActualHeight;
        if (!double.IsFinite(width) || !double.IsFinite(height) || width <= 0d || height <= 0d)
            return;

        if (width.Equals(_lastWidth) && height.Equals(_lastHeight))
            return;

        var metrics = new GuiViewportMetrics(_viewportId, _observerId, width, height);
        var plan = GuiLayoutPlanner.Create(_root, metrics, _intrinsicSizes);
        FrameworkElement manifestation = (_commandDispatcher, _controlDispatcher) switch
        {
            ({ } command, { } control) => WpfGuiLayoutRenderer.Render(_root, plan, command, control),
            ({ } command, null) => WpfGuiLayoutRenderer.Render(_root, plan, command),
            (null, { } control) => WpfGuiLayoutRenderer.RenderWithValueDispatcher(_root, plan, control),
            _ => WpfGuiLayoutRenderer.Render(_root, plan)
        };

        CurrentPlan = plan;
        _lastWidth = width;
        _lastHeight = height;
        Content = manifestation;
    }
}
