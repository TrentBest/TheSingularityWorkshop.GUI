// Browser measurement bridge for GuiAdaptiveLayoutView.
export function observe(element, dotnet, observerId) {
    if (!(element instanceof Element)) {
        throw new TypeError("Adaptive layout observation requires a DOM element.");
    }

    let disposed = false;
    let lastWidth = -1;
    let lastHeight = -1;

    const publish = (width, height) => {
        if (disposed || !Number.isFinite(width) || !Number.isFinite(height)
            || width <= 0 || height <= 0) {
            return;
        }

        if (Math.abs(width - lastWidth) < 0.01 && Math.abs(height - lastHeight) < 0.01) {
            return;
        }

        lastWidth = width;
        lastHeight = height;
        dotnet.invokeMethodAsync("OnViewportResized", observerId, width, height)
            .catch(() => {
                // The .NET component may have been disposed while a resize was queued.
            });
    };

    const observer = new ResizeObserver(entries => {
        for (const entry of entries) {
            if (entry.target === element) {
                publish(entry.contentRect.width, entry.contentRect.height);
            }
        }
    });

    observer.observe(element);
    const initial = element.getBoundingClientRect();
    publish(initial.width, initial.height);

    return {
        dispose() {
            if (disposed) return;
            disposed = true;
            observer.disconnect();
        }
    };
}
