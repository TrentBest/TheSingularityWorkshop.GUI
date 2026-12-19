using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.JSInterop;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.GUI.Blazor.Tests;

public sealed class GuiAdaptiveLayoutViewTests
{
    [Fact]
    public async Task View_waits_for_positive_measurement_then_replans_on_resize_and_disposes_observer()
    {
        var js = new RecordingJsRuntime();
        using var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IJSRuntime>(js)
            .BuildServiceProvider();
        using var loggerFactory = LoggerFactory.Create(_ => { });
        using var renderer = new TestRenderer(services, loggerFactory);

        var component = (GuiAdaptiveLayoutView)renderer.CreateComponent(typeof(GuiAdaptiveLayoutView));
        var componentId = renderer.AttachRoot(component);
        var root = CreateTree();
        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(GuiAdaptiveLayoutView.Root)] = root,
            [nameof(GuiAdaptiveLayoutView.ViewportId)] = "main",
            [nameof(GuiAdaptiveLayoutView.ObserverId)] = "reader"
        });

        await renderer.Dispatcher.InvokeAsync(() => renderer.RenderRoot(componentId, parameters));

        Assert.Null(component.CurrentPlan);
        Assert.Equal(0, component.MeasuredWidth);
        Assert.Contains(renderer.Frames(componentId).Array, frame =>
            frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "data-gui-layout-state"
            && Equals(frame.AttributeValue, "awaiting-measurement"));

        var callback = Assert.IsType<DotNetObjectReference<GuiAdaptiveLayoutView>>(js.Module.Callback);
        await renderer.Dispatcher.InvokeAsync(() => callback.Value.OnViewportResized(0, 100));
        Assert.Null(component.CurrentPlan);

        await renderer.Dispatcher.InvokeAsync(() => callback.Value.OnViewportResized(240, 100));
        var firstPlan = Assert.IsType<GuiLayoutPlan>(component.CurrentPlan);
        Assert.Equal(240, component.MeasuredWidth);
        Assert.Equal(100, component.MeasuredHeight);
        Assert.Contains(renderer.Frames(componentId).Array, frame =>
            frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "style"
            && frame.AttributeValue?.ToString()?.Contains("position:relative;width:240px;height:100px", StringComparison.Ordinal) == true);

        await renderer.Dispatcher.InvokeAsync(() => callback.Value.OnViewportResized(240, 100));
        Assert.Same(firstPlan, component.CurrentPlan);

        await renderer.Dispatcher.InvokeAsync(() => callback.Value.OnViewportResized(120, 100));
        Assert.NotSame(firstPlan, component.CurrentPlan);
        Assert.Equal(120, component.MeasuredWidth);
        Assert.Contains(renderer.Frames(componentId).Array, frame =>
            frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "style"
            && frame.AttributeValue?.ToString()?.Contains("position:relative;width:120px;height:100px", StringComparison.Ordinal) == true);

        await renderer.Dispatcher.InvokeAsync(async () => await component.DisposeAsync());

        Assert.True(js.Module.Observer.Disposed);
        Assert.True(js.Module.Disposed);
        Assert.Throws<ObjectDisposedException>(() => _ = callback.Value);
    }

    [Fact]
    public async Task View_replans_against_new_semantic_parameters_after_first_measurement()
    {
        var js = new RecordingJsRuntime();
        using var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IJSRuntime>(js)
            .BuildServiceProvider();
        using var loggerFactory = LoggerFactory.Create(_ => { });
        using var renderer = new TestRenderer(services, loggerFactory);

        var component = (GuiAdaptiveLayoutView)renderer.CreateComponent(typeof(GuiAdaptiveLayoutView));
        var componentId = renderer.AttachRoot(component);
        var firstRoot = CreateTree("first-action");
        var parameters = new Dictionary<string, object?>
        {
            [nameof(GuiAdaptiveLayoutView.Root)] = firstRoot
        };

        await renderer.Dispatcher.InvokeAsync(() =>
            renderer.RenderRoot(componentId, ParameterView.FromDictionary(parameters)));
        var callback = Assert.IsType<DotNetObjectReference<GuiAdaptiveLayoutView>>(js.Module.Callback);
        await renderer.Dispatcher.InvokeAsync(() => callback.Value.OnViewportResized(300, 120));

        Assert.Contains(renderer.Frames(componentId).Array, frame =>
            frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "id"
            && Equals(frame.AttributeValue, "first-action"));

        var secondRoot = CreateTree("second-action");
        parameters[nameof(GuiAdaptiveLayoutView.Root)] = secondRoot;
        await renderer.Dispatcher.InvokeAsync(() =>
            renderer.RenderRoot(componentId, ParameterView.FromDictionary(parameters)));

        Assert.Contains(renderer.Frames(componentId).Array, frame =>
            frame.FrameType == RenderTreeFrameType.Attribute
            && frame.AttributeName == "id"
            && Equals(frame.AttributeValue, "second-action"));

        await renderer.Dispatcher.InvokeAsync(async () => await component.DisposeAsync());
    }

    private static GuiNode CreateTree(string childId = "action") =>
        GuiBuilder.Create("Panel", "root")
            .WithLayout(new GuiLayoutIntent(
                direction: GuiLayoutDirection.Vertical,
                alignment: GuiLayoutAlignment.Stretch))
            .Child("Button", childId, child => child
                .WithLayout(new GuiLayoutIntent(
                    width: new GuiLayoutAxis(preferred: 100),
                    height: new GuiLayoutAxis(preferred: 24))))
            .Build();

    private sealed class TestRenderer : Renderer
    {
        public TestRenderer(IServiceProvider services, ILoggerFactory loggerFactory)
            : base(services, loggerFactory) { }
        public override Microsoft.AspNetCore.Components.Dispatcher Dispatcher { get; } =
            Microsoft.AspNetCore.Components.Dispatcher.CreateDefault();

        public IComponent CreateComponent(Type componentType) => InstantiateComponent(componentType);
        public int AttachRoot(IComponent component) => AssignRootComponentId(component);
        public Task RenderRoot(int componentId, ParameterView parameters) =>
            RenderRootComponentAsync(componentId, parameters);
        public ArrayRange<RenderTreeFrame> Frames(int componentId) =>
            GetCurrentRenderTreeFrames(componentId);

        protected override Task UpdateDisplayAsync(in RenderBatch renderBatch) => Task.CompletedTask;
        protected override void HandleException(Exception exception) => throw exception;
    }

    private sealed class RecordingJsRuntime : IJSRuntime
    {
        public RecordingJsModule Module { get; } = new();

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
            InvokeAsync<TValue>(identifier, CancellationToken.None, args);

        public ValueTask<TValue> InvokeAsync<TValue>(
            string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            Assert.Equal("import", identifier);
            return ValueTask.FromResult((TValue)(object)Module);
        }
    }

    private sealed class RecordingJsModule : IJSObjectReference
    {
        public RecordingJsObserver Observer { get; } = new();
        public object? Callback { get; private set; }
        public bool Disposed { get; private set; }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
            InvokeAsync<TValue>(identifier, CancellationToken.None, args);

        public ValueTask<TValue> InvokeAsync<TValue>(
            string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            Assert.Equal("observe", identifier);
            Assert.NotNull(args);
            Callback = args![1];
            return ValueTask.FromResult((TValue)(object)Observer);
        }

        public ValueTask DisposeAsync()
        {
            Disposed = true;
            return ValueTask.CompletedTask;
        }
    }

    private sealed class RecordingJsObserver : IJSObjectReference
    {
        public bool Disposed { get; private set; }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
            InvokeAsync<TValue>(identifier, CancellationToken.None, args);

        public ValueTask<TValue> InvokeAsync<TValue>(
            string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            Assert.Equal("dispose", identifier);
            Disposed = true;
            return ValueTask.FromResult(default(TValue)!);
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
