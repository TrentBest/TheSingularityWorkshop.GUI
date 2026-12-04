function inspectApi(iframe) {
    if (!iframe)
        return { api: null, status: "unavailable", error: "A runner iframe is required." };

    try {
        const frameWindow = iframe.contentWindow;
        if (!frameWindow)
            return { api: null, status: "unavailable", error: "The runner iframe has no content window." };

        const api = frameWindow.SoldierFieldObserver;
        if (!api?.getCapabilities)
            return { api: null, status: "not-ready", error: "The runner has not exposed its observer API yet." };

        return { api, status: "ready", error: null };
    } catch {
        return { api: null, status: "unavailable", error: "The runner must be hosted on the same origin as the Blazor host." };
    }
}

function unavailable(status, error) {
    return {
        schemaVersion: 1,
        sceneId: "soldier-field.exoskeleton",
        coordinateSpaceId: "soldier-field.world",
        status,
        capabilities: {
            observerPoseUpdate: "unknown",
            perspectiveProjection: "unknown",
            orthographicProjection: "unsupported",
            viewportResize: "unknown",
            multipleObserverIdentities: "unknown"
        },
        activeObserverId: null,
        observerCount: 0,
        error
    };
}

export function getCapabilities(iframe) {
    const inspected = inspectApi(iframe);
    if (!inspected.api)
        return unavailable(inspected.status, inspected.error);

    try {
        return inspected.api.getCapabilities();
    } catch (error) {
        return unavailable("error", String(error?.message ?? error));
    }
}

export async function waitForReady(iframe, timeoutMilliseconds) {
    const deadline = Date.now() + timeoutMilliseconds;
    do {
        const capabilities = getCapabilities(iframe);
        if (capabilities.status === "ready" || capabilities.status === "error" ||
            capabilities.status === "unavailable")
            return capabilities;
        await new Promise(resolve => setTimeout(resolve, 100));
    } while (Date.now() < deadline);

    return { ...getCapabilities(iframe), status: "timeout", error: "The WebGPU observer API did not become ready before the host timeout." };
}

export function getObserverState(iframe, observerId) {
    const inspected = inspectApi(iframe);
    if (!inspected.api)
        return null;

    if (typeof observerId !== "string" || !/^[A-Za-z0-9][A-Za-z0-9._:-]{0,127}$/.test(observerId))
        return null;

    try {
        const capabilities = inspected.api.getCapabilities();
        if (capabilities.schemaVersion !== 1 ||
            capabilities.sceneId !== "soldier-field.exoskeleton" ||
            capabilities.coordinateSpaceId !== "soldier-field.world" ||
            capabilities.status !== "ready" ||
            capabilities.capabilities?.observerPoseUpdate !== "supported" ||
            capabilities.capabilities?.perspectiveProjection !== "supported")
            return null;

        return inspected.api.getObserverState(observerId);
    } catch {
        return null;
    }
}

export function setObserverState(iframe, snapshot) {
    const inspected = inspectApi(iframe);
    if (!inspected.api)
        return { accepted: false, status: inspected.status, error: inspected.error };

    try {
        return inspected.api.setObserverState(snapshot);
    } catch (error) {
        return { accepted: false, status: "error", error: String(error?.message ?? error) };
    }
}

export function selectObserver(iframe, observerId) {
    const inspected = inspectApi(iframe);
    if (!inspected.api)
        return { accepted: false, status: inspected.status, error: inspected.error };

    try {
        return inspected.api.selectObserver(observerId);
    } catch (error) {
        return { accepted: false, status: "error", error: String(error?.message ?? error) };
    }
}

export function updateViewport(iframe, observerId, width, height) {
    const inspected = inspectApi(iframe);
    if (!inspected.api)
        return { accepted: false, status: inspected.status, error: inspected.error };

    if (typeof observerId !== "string" || !/^[A-Za-z0-9][A-Za-z0-9._:-]{0,127}$/.test(observerId))
        return { accepted: false, status: "invalid", error: "A valid registered observer ID is required." };

    if (!Number.isFinite(width) || !Number.isFinite(height) || width <= 0 || height <= 0)
        return { accepted: false, status: "invalid", error: "Viewport dimensions must be positive finite logical pixels." };

    try {
        const capabilities = inspected.api.getCapabilities();
        if (capabilities.schemaVersion !== 1 ||
            capabilities.sceneId !== "soldier-field.exoskeleton" ||
            capabilities.coordinateSpaceId !== "soldier-field.world")
            return { accepted: false, status: "unsupported", error: "The runner observer contract identity does not match Visualize v1." };

        if (capabilities.status !== "ready")
            return { accepted: false, status: "not-ready", error: "The Visualize observer API is not ready." };

        if (capabilities.capabilities?.viewportResize !== "supported")
            return { accepted: false, status: "unsupported", error: "The renderer does not report viewport resize support." };

        const current = inspected.api.getObserverState(observerId);
        if (!current)
            return { accepted: false, status: "unknown-observer", error: "The requested observer is not registered." };

        // Preserve the renderer-owned pose and projection. Only replace host-measured dimensions.
        return inspected.api.setObserverState({
            ...current,
            viewport: { width, height }
        });
    } catch (error) {
        return { accepted: false, status: "error", error: String(error?.message ?? error) };
    }
}
